using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Maynabunk.UI
{
    public class ForgotPasswordPopup : MonoBehaviour
    {
        public GameObject OverlayRoot;
        public TMP_InputField EmailInput;
        public TMP_Text ErrorText;
        public Button SendButton;
        public Button CancelButton;

        public event Action<string> OnSubmitEmail;

        private void Awake()
        {
            if (SendButton != null)
                SendButton.onClick.AddListener(HandleSend);
            if (CancelButton != null)
                CancelButton.onClick.AddListener(Hide);

            Hide();
        }

        public void Open(string prefillEmail = "")
        {
            if (EmailInput != null)
                EmailInput.text = prefillEmail ?? string.Empty;

            SetError(string.Empty);
            SetBusy(false);

            GameObject target = OverlayRoot != null ? OverlayRoot : gameObject;
            if (target != null)
            {
                target.SetActive(true);
                target.transform.SetAsLastSibling();
            }
        }

        public void Hide()
        {
            GameObject target = OverlayRoot != null ? OverlayRoot : gameObject;
            if (target != null)
                target.SetActive(false);
        }

        public void SetBusy(bool busy)
        {
            if (SendButton != null) SendButton.interactable = !busy;
            if (CancelButton != null) CancelButton.interactable = !busy;
        }

        public void SetError(string message)
        {
            if (ErrorText == null) return;
            ErrorText.text = message ?? string.Empty;
            ErrorText.gameObject.SetActive(!string.IsNullOrEmpty(message));
        }

        private void HandleSend()
        {
            string email = EmailInput != null ? EmailInput.text.Trim() : string.Empty;
            if (string.IsNullOrEmpty(email) || !email.Contains("@"))
            {
                SetError("Masukkan alamat email yang valid.");
                return;
            }

            SetError(string.Empty);
            OnSubmitEmail?.Invoke(email);
        }
    }
}

