using System;
using Maynabunk.Models;
using Maynabunk.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Maynabunk.UI
{
    public class GroupDepositView : MonoBehaviour
    {
        public Button BackButton;
        public Image RoleBadgeBg;
        public TMP_Text RoleBadgeText;
        public TMP_Text GroupNameText;
        public TMP_InputField AmountInput;
        public TMP_Text DateValueText;
        public TMP_InputField NoteInput;
        public TMP_Text InfoBannerText;
        public TMP_Text ErrorText;
        public Button SubmitButton;

        private bool _isBusy;

        private static readonly Color AdminBgColor = new Color(0.839f, 0.675f, 0.173f, 1f);
        private static readonly Color MemberBgColor = new Color(0.737f, 0.902f, 0.729f, 1f);
        private static readonly Color MemberTextColor = new Color(0.129f, 0.420f, 0.349f, 1f);

        public event Action OnBackClicked;
        public event Action<long, string> OnSubmitDepositRequested;

        private void Awake()
        {
            if (BackButton != null)
                BackButton.onClick.AddListener(() => OnBackClicked?.Invoke());
            if (SubmitButton != null)
                SubmitButton.onClick.AddListener(HandleSubmit);
        }

        public void OpenForGroup(SavingsGroup group, string currentUid)
        {
            _isBusy = false;
            SetBusy(false);
            SetError(string.Empty);

            if (AmountInput != null) AmountInput.text = string.Empty;
            if (NoteInput != null) NoteInput.text = string.Empty;
            if (DateValueText != null) DateValueText.text = "Hari ini";

            if (group == null) return;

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

            if (InfoBannerText != null)
            {
                InfoBannerText.text = isAdmin
                    ? "Sebagai admin grup, setoranmu akan langsung tercatat dan terkonfirmasi."
                    : "Setoran berstatus Menunggu sampai dikonfirmasi admin grup.";
            }
        }

        public void SetBusy(bool busy)
        {
            _isBusy = busy;
            if (SubmitButton != null) SubmitButton.interactable = !busy;
        }

        public void SetError(string msg)
        {
            if (ErrorText == null) return;
            ErrorText.text = msg ?? string.Empty;
            ErrorText.gameObject.SetActive(!string.IsNullOrEmpty(msg));
        }

        private void HandleSubmit()
        {
            if (_isBusy) return;

            long amount = CurrencyFormatter.ParseRupiah(AmountInput != null ? AmountInput.text : string.Empty);
            string note = NoteInput != null ? NoteInput.text.Trim() : string.Empty;

            if (amount <= 0)
            {
                SetError("Masukkan nominal setoran lebih dari Rp 0.");
                return;
            }

            SetError(string.Empty);
            OnSubmitDepositRequested?.Invoke(amount, note);
        }
    }
}
