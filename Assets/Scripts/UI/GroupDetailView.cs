using System;
using System.Collections.Generic;
using Maynabunk.Models;
using Maynabunk.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Maynabunk.UI
{
    public class GroupDetailView : MonoBehaviour
    {
        [Header("Header")]
        public Button BackButton;
        public TMP_Text GroupTitleText;
        public Image RoleBadgeBg;
        public TMP_Text RoleBadgeText;

        [Header("Progress Card")]
        public TMP_Text CollectedSummaryText;
        public RoundedProgressBar ProgressBar;
        public Image ProgressFillImage;
        public TMP_Text PercentText;

        [Header("Invite Code")]
        public TMP_Text InviteCodeText;
        public Button CopyCodeButton;
        public TMP_Text CopyButtonText;

        [Header("Members List")]
        public Transform MembersContainer;
        public GroupMemberCardView MemberCardTemplate;

        [Header("Actions")]
        public Button RecordDepositButton;
        public Button ConfirmDepositsButton;
        public TMP_Text ConfirmDepositsButtonText;

        private readonly List<GroupMemberCardView> _memberCards = new List<GroupMemberCardView>();
        private SavingsGroup _group;

        private static readonly Color AdminBgColor = new Color(0.839f, 0.675f, 0.173f, 1f);
        private static readonly Color MemberBgColor = new Color(0.737f, 0.902f, 0.729f, 1f);
        private static readonly Color MemberTextColor = new Color(0.129f, 0.420f, 0.349f, 1f);

        public event Action OnBackClicked;
        public event Action OnRecordDepositClicked;
        public event Action OnConfirmDepositsClicked;
        public event Action<string> OnInviteCodeCopied;

        private void Awake()
        {
            if (BackButton != null)
                BackButton.onClick.AddListener(() => OnBackClicked?.Invoke());
            if (CopyCodeButton != null)
                CopyCodeButton.onClick.AddListener(HandleCopyCode);
            if (RecordDepositButton != null)
                RecordDepositButton.onClick.AddListener(() => OnRecordDepositClicked?.Invoke());
            if (ConfirmDepositsButton != null)
                ConfirmDepositsButton.onClick.AddListener(() => OnConfirmDepositsClicked?.Invoke());
            if (MemberCardTemplate != null)
                MemberCardTemplate.gameObject.SetActive(false);
        }

        public void BindGroup(SavingsGroup group, string currentUid)
        {
            _group = group;
            if (group == null) return;

            if (GroupTitleText != null)
                GroupTitleText.text = group.Name;

            bool isAdmin = group.IsAdmin(currentUid);
            if (RoleBadgeBg != null)
                RoleBadgeBg.color = isAdmin ? AdminBgColor : MemberBgColor;
            if (RoleBadgeText != null)
            {
                RoleBadgeText.text = isAdmin ? "Admin" : "Anggota";
                RoleBadgeText.color = isAdmin ? Color.white : MemberTextColor;
            }

            if (CollectedSummaryText != null)
                CollectedSummaryText.text =
                    $"Terkumpul {CurrencyFormatter.FormatRupiah(group.CollectedAmount)} dari {CurrencyFormatter.FormatRupiah(group.TargetAmount)}";

            if (ProgressBar != null)
                ProgressBar.SetProgress(group.Progress);
            else if (ProgressFillImage != null)
                ProgressFillImage.fillAmount = group.Progress;

            if (PercentText != null)
                PercentText.text = $"{group.ProgressPercent}% Terkumpul";

            if (InviteCodeText != null)
                InviteCodeText.text = group.InviteCode;

            if (CopyButtonText != null)
                CopyButtonText.text = "SALIN";

            if (ConfirmDepositsButton != null)
                ConfirmDepositsButton.gameObject.SetActive(isAdmin);
        }

        public void SetPendingCount(int pendingCount)
        {
            if (ConfirmDepositsButtonText != null)
                ConfirmDepositsButtonText.text = $"Konfirmasi Setoran [{pendingCount}]";
        }

        public void SetMembers(List<GroupMember> members)
        {
            for (int i = 0; i < _memberCards.Count; i++)
            {
                if (_memberCards[i] != null)
                    Destroy(_memberCards[i].gameObject);
            }
            _memberCards.Clear();

            if (members == null || MemberCardTemplate == null || MembersContainer == null)
                return;

            for (int i = 0; i < members.Count; i++)
            {
                GroupMemberCardView card = Instantiate(MemberCardTemplate, MembersContainer);
                card.gameObject.SetActive(true);
                card.Bind(members[i]);
                _memberCards.Add(card);
            }
        }

        private void HandleCopyCode()
        {
            if (_group == null || string.IsNullOrEmpty(_group.InviteCode))
                return;

            GUIUtility.systemCopyBuffer = _group.InviteCode;
            if (CopyButtonText != null)
                CopyButtonText.text = "TERSALIN!";
            OnInviteCodeCopied?.Invoke(_group.InviteCode);
        }
    }
}
