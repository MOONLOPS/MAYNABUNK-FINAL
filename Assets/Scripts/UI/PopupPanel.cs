using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Maynabunk.UI
{
    public class PopupPanel : MonoBehaviour
    {
        public GameObject OverlayRoot;
        public TMP_Text TitleText;
        public TMP_Text MessageText;
        public Button ConfirmButton;
        public TMP_Text ConfirmButtonText;
        public Button CancelButton;
        public TMP_Text CancelButtonText;

        private Action _onConfirm;
        private Action _onCancel;

        private void Awake()
        {
            if (ConfirmButton != null)
            {
                ConfirmButton.onClick.AddListener(() =>
                {
                    Action cb = _onConfirm;
                    Hide();
                    cb?.Invoke();
                });
            }

            if (CancelButton != null)
            {
                CancelButton.onClick.AddListener(() =>
                {
                    Action cb = _onCancel;
                    Hide();
                    cb?.Invoke();
                });
            }

            Hide();
        }

        public void ShowAlert(string title, string message, string okText = "OK", Action onOk = null)
        {
            _onConfirm = onOk;
            _onCancel = null;

            if (TitleText != null) TitleText.text = title ?? string.Empty;
            if (MessageText != null) MessageText.text = message ?? string.Empty;
            if (ConfirmButtonText != null) ConfirmButtonText.text = okText;

            if (ConfirmButton != null) ConfirmButton.gameObject.SetActive(true);
            if (CancelButton != null) CancelButton.gameObject.SetActive(false);

            ShowRoot();
        }

        public void ShowConfirm(string title, string message, string confirmText, string cancelText, Action onConfirm, Action onCancel = null)
        {
            _onConfirm = onConfirm;
            _onCancel = onCancel;

            if (TitleText != null) TitleText.text = title ?? string.Empty;
            if (MessageText != null) MessageText.text = message ?? string.Empty;
            if (ConfirmButtonText != null) ConfirmButtonText.text = confirmText;
            if (CancelButtonText != null) CancelButtonText.text = cancelText;

            if (ConfirmButton != null) ConfirmButton.gameObject.SetActive(true);
            if (CancelButton != null) CancelButton.gameObject.SetActive(true);

            ShowRoot();
        }

        public void ShowLoading(string message)
        {
            _onConfirm = null;
            _onCancel = null;

            if (TitleText != null) TitleText.text = "Mohon Tunggu";
            if (MessageText != null) MessageText.text = message ?? "Memproses...";
            if (ConfirmButton != null) ConfirmButton.gameObject.SetActive(false);
            if (CancelButton != null) CancelButton.gameObject.SetActive(false);

            ShowRoot();
        }

        public void Hide()
        {
            GameObject target = OverlayRoot != null ? OverlayRoot : gameObject;
            if (target != null) target.SetActive(false);
        }

        private void ShowRoot()
        {
            GameObject target = OverlayRoot != null ? OverlayRoot : gameObject;
            if (target != null)
            {
                target.SetActive(true);
                target.transform.SetAsLastSibling();
            }
        }
    }
}

