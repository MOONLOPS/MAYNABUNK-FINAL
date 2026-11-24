using System;
using Maynabunk.Models;
using Maynabunk.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Maynabunk.UI
{
    public class RecordPersonalDepositView : MonoBehaviour
    {
        public Button BackButton;
        public TMP_InputField AmountInput;
        public Button Chip1Button;
        public TMP_Text Chip1Text;
        public Button Chip2Button;
        public TMP_Text Chip2Text;
        public Button Chip3Button;
        public TMP_Text Chip3Text;
        public TMP_Text DateValueText;
        public TMP_Text RemainingPreviewText;
        public TMP_Text ErrorText;
        public Button SaveButton;

        private PersonalGoal _goal;
        private readonly long[] _chipValues = new long[] { 10000L, 25000L, 50000L };
        private bool _isBusy;

        public event Action OnBackClicked;
        public event Action<long> OnSaveDepositRequested;

        private void Awake()
        {
            if (BackButton != null)
                BackButton.onClick.AddListener(() => OnBackClicked?.Invoke());
            if (SaveButton != null)
                SaveButton.onClick.AddListener(HandleSave);
            if (AmountInput != null)
                AmountInput.onValueChanged.AddListener(_ => UpdateRemainingPreview());

            if (Chip1Button != null) Chip1Button.onClick.AddListener(() => SelectChip(0));
            if (Chip2Button != null) Chip2Button.onClick.AddListener(() => SelectChip(1));
            if (Chip3Button != null) Chip3Button.onClick.AddListener(() => SelectChip(2));
        }

        public void OpenForGoal(PersonalGoal goal)
        {
            _goal = goal;
            _isBusy = false;
            SetBusy(false);
            SetError(string.Empty);

            if (AmountInput != null)
                AmountInput.text = string.Empty;

            if (DateValueText != null)
                DateValueText.text = "Hari ini";

            UpdateChipLabels();
            UpdateRemainingPreview();
        }

        public void SetBusy(bool busy)
        {
            _isBusy = busy;
            if (SaveButton != null) SaveButton.interactable = !busy;
        }

        public void SetError(string msg)
        {
            if (ErrorText == null) return;
            ErrorText.text = msg ?? string.Empty;
            ErrorText.gameObject.SetActive(!string.IsNullOrEmpty(msg));
        }

        private void UpdateChipLabels()
        {
            if (Chip1Text != null) Chip1Text.text = CurrencyFormatter.FormatRupiah(_chipValues[0]);
            if (Chip2Text != null) Chip2Text.text = CurrencyFormatter.FormatRupiah(_chipValues[1]);
            if (Chip3Text != null) Chip3Text.text = CurrencyFormatter.FormatRupiah(_chipValues[2]);
        }

        private void SelectChip(int index)
        {
            if (index < 0 || index >= _chipValues.Length || AmountInput == null)
                return;

            AmountInput.text = _chipValues[index].ToString();
            UpdateRemainingPreview();
        }

        private void UpdateRemainingPreview()
        {
            if (RemainingPreviewText == null || _goal == null)
                return;

            long inputAmount = CurrencyFormatter.ParseRupiah(AmountInput != null ? AmountInput.text : string.Empty);
            long newRemaining = Math.Max(0L, _goal.RemainingAmount - inputAmount);
            RemainingPreviewText.text =
                $"Setelah ini, sisa target menjadi <b>{CurrencyFormatter.FormatRupiah(newRemaining)}</b>.";
        }

        private void HandleSave()
        {
            if (_isBusy) return;

            long amount = CurrencyFormatter.ParseRupiah(AmountInput != null ? AmountInput.text : string.Empty);
            if (amount <= 0)
            {
                SetError("Masukkan nominal tabungan lebih dari Rp 0.");
                return;
            }

            SetError(string.Empty);
            OnSaveDepositRequested?.Invoke(amount);
        }
    }
}
