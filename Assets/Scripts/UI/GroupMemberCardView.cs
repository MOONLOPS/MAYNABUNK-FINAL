using Maynabunk.Models;
using Maynabunk.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Maynabunk.UI
{
    public class GroupMemberCardView : MonoBehaviour
    {
        public TMP_Text InitialsText;
        public TMP_Text MemberNameText;
        public TMP_Text TotalText;
        public Image StatusBadgeBg;
        public TMP_Text StatusBadgeText;

        private static readonly Color ConfirmedBg = new Color(0.839f, 0.675f, 0.173f, 1f);
        private static readonly Color PendingBg = new Color(0.961f, 0.886f, 0.624f, 1f);
        private static readonly Color PendingText = new Color(0.129f, 0.420f, 0.349f, 1f);

        public void Bind(GroupMember member)
        {
            if (InitialsText != null)
                InitialsText.text = CurrencyFormatter.GetInitials(member.DisplayName);

            if (MemberNameText != null)
                MemberNameText.text = member.DisplayName;

            if (TotalText != null)
                TotalText.text = $"Total {CurrencyFormatter.FormatRupiah(member.TotalConfirmed)}";

            bool hasPending = member.HasPending;
            if (StatusBadgeBg != null)
                StatusBadgeBg.color = hasPending ? PendingBg : ConfirmedBg;

            if (StatusBadgeText != null)
            {
                StatusBadgeText.text = hasPending ? "Menunggu" : "Dikonfirmasi";
                StatusBadgeText.color = hasPending ? PendingText : Color.white;
            }
        }
    }
}
