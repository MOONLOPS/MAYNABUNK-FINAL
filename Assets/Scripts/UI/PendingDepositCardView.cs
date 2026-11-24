using System;
using Maynabunk.Models;
using Maynabunk.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Maynabunk.UI
{
    public class PendingDepositCardView : MonoBehaviour
    {
        public TMP_Text MemberNameText;
        public TMP_Text NoteText;
        public TMP_Text AmountText;
        public Button RejectButton;
        public Button ConfirmButton;

        private GroupDeposit _deposit;
        private Action<GroupDeposit, bool> _onDecision;

        private void Awake()
        {
            if (RejectButton != null)
                RejectButton.onClick.AddListener(() => Decide(false));
            if (ConfirmButton != null)
                ConfirmButton.onClick.AddListener(() => Decide(true));
        }

        public void Bind(GroupDeposit deposit, Action<GroupDeposit, bool> onDecision)
        {
            _deposit = deposit;
            _onDecision = onDecision;

            if (MemberNameText != null)
                MemberNameText.text = deposit.MemberName;

            if (NoteText != null)
            {
                bool hasNote = !string.IsNullOrWhiteSpace(deposit.Note);
                NoteText.gameObject.SetActive(hasNote);
                if (hasNote) NoteText.text = deposit.Note;
            }

            if (AmountText != null)
                AmountText.text = CurrencyFormatter.FormatRupiah(deposit.Amount);

            SetInteractable(true);
        }

        public void SetInteractable(bool interactable)
        {
            if (RejectButton != null) RejectButton.interactable = interactable;
            if (ConfirmButton != null) ConfirmButton.interactable = interactable;
        }

        private void Decide(bool approve)
        {
            if (_deposit == null) return;
            SetInteractable(false);
            _onDecision?.Invoke(_deposit, approve);
        }
    }
}
