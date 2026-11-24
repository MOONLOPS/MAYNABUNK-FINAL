using System;
using System.Collections.Generic;
using Maynabunk.Models;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Maynabunk.UI
{
    public class ConfirmDepositsView : MonoBehaviour
    {
        public Button BackButton;
        public TMP_Text GroupNameText;
        public Transform PendingContainer;
        public PendingDepositCardView PendingCardTemplate;
        public GameObject EmptyStateObject;
        public TMP_Text StatusText;

        private readonly List<PendingDepositCardView> _cards = new List<PendingDepositCardView>();

        public event Action OnBackClicked;
        public event Action<GroupDeposit, bool> OnDepositDecision;

        private void Awake()
        {
            if (BackButton != null)
                BackButton.onClick.AddListener(() => OnBackClicked?.Invoke());
            if (PendingCardTemplate != null)
                PendingCardTemplate.gameObject.SetActive(false);
        }

        public void BindGroupName(string groupName)
        {
            if (GroupNameText != null)
                GroupNameText.text = groupName;
            SetStatus(string.Empty, false);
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

        public void SetPendingDeposits(List<GroupDeposit> pending)
        {
            for (int i = 0; i < _cards.Count; i++)
            {
                if (_cards[i] != null)
                    Destroy(_cards[i].gameObject);
            }
            _cards.Clear();

            bool hasItems = pending != null && pending.Count > 0;
            if (EmptyStateObject != null)
                EmptyStateObject.SetActive(!hasItems);

            if (!hasItems || PendingCardTemplate == null || PendingContainer == null)
                return;

            for (int i = 0; i < pending.Count; i++)
            {
                PendingDepositCardView card = Instantiate(PendingCardTemplate, PendingContainer);
                card.gameObject.SetActive(true);
                card.Bind(pending[i], (dep, approve) => OnDepositDecision?.Invoke(dep, approve));
                _cards.Add(card);
            }
        }
    }
}
