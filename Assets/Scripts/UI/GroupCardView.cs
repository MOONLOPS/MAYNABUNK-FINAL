using System;
using Maynabunk.Models;
using Maynabunk.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Maynabunk.UI
{
    public class GroupCardView : MonoBehaviour
    {
        public TMP_Text GroupNameText;
        public Image RoleBadgeBg;
        public TMP_Text RoleBadgeText;
        public TMP_Text MetaText;
        public RoundedProgressBar ProgressBar;
        public Image ProgressFillImage;
        public TMP_Text ProgressSummaryText;
        public TMP_Text PercentText;
        public Button CardButton;

        private SavingsGroup _group;
        private Action<SavingsGroup> _onSelected;

        private static readonly Color AdminBgColor = new Color(0.839f, 0.675f, 0.173f, 1f);
        private static readonly Color MemberBgColor = new Color(0.737f, 0.902f, 0.729f, 1f);
        private static readonly Color MemberTextColor = new Color(0.129f, 0.420f, 0.349f, 1f);

        private void Awake()
        {
            if (CardButton != null)
                CardButton.onClick.AddListener(() =>
                {
                    if (_group != null) _onSelected?.Invoke(_group);
                });
        }

        public void Bind(SavingsGroup group, string currentUid, Action<SavingsGroup> onSelected)
        {
            _group = group;
            _onSelected = onSelected;

            if (GroupNameText != null)
                GroupNameText.text = group.Name;

            bool isAdmin = group.IsAdmin(currentUid);
            if (RoleBadgeBg != null)
                RoleBadgeBg.color = isAdmin ? AdminBgColor : MemberBgColor;
            if (RoleBadgeText != null)
            {
                RoleBadgeText.text = isAdmin ? "Admin" : "Anggota";
                RoleBadgeText.color = isAdmin ? Color.white : MemberTextColor;
            }

            if (MetaText != null)
                MetaText.text = $"{group.MemberCount} anggota  -  tenggat {group.Deadline}";

            if (ProgressBar != null)
                ProgressBar.SetProgress(group.Progress);
            else if (ProgressFillImage != null)
                ProgressFillImage.fillAmount = group.Progress;

            if (ProgressSummaryText != null)
                ProgressSummaryText.text =
                    $"{CurrencyFormatter.FormatRupiah(group.CollectedAmount)} dari {CurrencyFormatter.FormatRupiah(group.TargetAmount)}";

            if (PercentText != null)
                PercentText.text = $"{group.ProgressPercent}%";
        }
    }
}
