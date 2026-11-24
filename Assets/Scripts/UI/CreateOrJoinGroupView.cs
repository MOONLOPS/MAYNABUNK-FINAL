using System;
using Maynabunk.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Maynabunk.UI
{
    public class CreateOrJoinGroupView : MonoBehaviour
    {
        public Button BackButton;

        [Header("Create Group")]
        public TMP_InputField GroupNameInput;
        public TMP_InputField TargetAmountInput;
        public TMP_InputField DeadlineInput;
        public Button CreateGroupButton;

        [Header("Join Group")]
        public TMP_InputField InviteCodeInput;
        public Button JoinGroupButton;

        [Header("Status")]
        public TMP_Text StatusText;

        private bool _isBusy;

        public event Action OnBackClicked;
        public event Action<string, long, string> OnCreateGroupRequested;
        public event Action<string> OnJoinGroupRequested;

        private void Awake()
        {
            if (BackButton != null)
                BackButton.onClick.AddListener(() => OnBackClicked?.Invoke());
            if (CreateGroupButton != null)
                CreateGroupButton.onClick.AddListener(HandleCreate);
            if (JoinGroupButton != null)
                JoinGroupButton.onClick.AddListener(HandleJoin);
        }

        public void ResetForm()
        {
            _isBusy = false;
            SetBusy(false);
            if (GroupNameInput != null) GroupNameInput.text = string.Empty;
            if (TargetAmountInput != null) TargetAmountInput.text = string.Empty;
            if (DeadlineInput != null) DeadlineInput.text = string.Empty;
            if (InviteCodeInput != null) InviteCodeInput.text = string.Empty;
            SetStatus(string.Empty, false);
        }

        public void SetBusy(bool busy)
        {
            _isBusy = busy;
            if (CreateGroupButton != null) CreateGroupButton.interactable = !busy;
            if (JoinGroupButton != null) JoinGroupButton.interactable = !busy;
        }

        public void SetStatus(string msg, bool isError)
        {
            if (StatusText == null) return;
            StatusText.text = msg ?? string.Empty;
            StatusText.gameObject.SetActive(!string.IsNullOrEmpty(msg));
            StatusText.color = isError
                ? new Color(0.75f, 0.18f, 0.18f, 1f)
                : new Color(0.13f, 0.42f, 0.35f, 1f);
        }

        private void HandleCreate()
        {
            if (_isBusy) return;

            string name = GroupNameInput != null ? GroupNameInput.text.Trim() : string.Empty;
            long target = CurrencyFormatter.ParseRupiah(TargetAmountInput != null ? TargetAmountInput.text : string.Empty);
            string deadline = DeadlineInput != null ? DeadlineInput.text.Trim() : string.Empty;

            if (string.IsNullOrEmpty(name))
            {
                SetStatus("Masukkan nama grup terlebih dahulu.", true);
                return;
            }
            if (target <= 0)
            {
                SetStatus("Masukkan target jumlah lebih dari Rp 0.", true);
                return;
            }
            if (string.IsNullOrEmpty(deadline))
            {
                deadline = CurrencyFormatter.FormatDateId(DateTime.UtcNow.AddMonths(1));
            }

            SetStatus(string.Empty, false);
            OnCreateGroupRequested?.Invoke(name, target, deadline);
        }

        private void HandleJoin()
        {
            if (_isBusy) return;

            string code = InviteCodeInput != null ? InviteCodeInput.text.Trim().ToUpperInvariant() : string.Empty;
            if (string.IsNullOrEmpty(code) || code.Length < 4)
            {
                SetStatus("Masukkan kode undangan yang valid.", true);
                return;
            }

            SetStatus(string.Empty, false);
            OnJoinGroupRequested?.Invoke(code);
        }
    }
}
