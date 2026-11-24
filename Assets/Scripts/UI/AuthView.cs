using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Maynabunk.UI
{
    public class AuthView : MonoBehaviour
    {
        [Header("Inputs")]
        public GameObject DisplayNameRow;
        public TMP_InputField DisplayNameInput;
        public TMP_InputField EmailInput;
        public TMP_InputField PasswordInput;

        [Header("Buttons & Labels")]
        public TMP_Text HeadingText;
        public TMP_Text SubheadingText;
        public Button ForgotPasswordButton;
        public Button SubmitButton;
        public TMP_Text SubmitButtonText;
        public Button ToggleModeButton;
        public TMP_Text TogglePromptText;
        public TMP_Text ToggleActionText;
        public TMP_Text StatusText;

        private bool _isRegisterMode;
        private bool _isBusy;

        public event Action<string, string> OnLoginRequested;
        public event Action<string, string, string> OnRegisterRequested;
        public event Action<string> OnForgotPasswordRequested;

        private void Awake()
        {
            if (SubmitButton != null)
                SubmitButton.onClick.AddListener(HandleSubmit);
            if (ToggleModeButton != null)
                ToggleModeButton.onClick.AddListener(ToggleMode);
            if (ForgotPasswordButton != null)
                ForgotPasswordButton.onClick.AddListener(HandleForgotPassword);

            ApplyModeUI();
            SetStatus(string.Empty, false);
        }

        public void ResetForm()
        {
            _isRegisterMode = false;
            SetBusy(false);
            if (DisplayNameInput != null) DisplayNameInput.text = string.Empty;
            if (PasswordInput != null) PasswordInput.text = string.Empty;
            ApplyModeUI();
            SetStatus(string.Empty, false);
        }

        public void SetBusy(bool busy)
        {
            _isBusy = busy;
            if (SubmitButton != null) SubmitButton.interactable = !busy;
            if (ToggleModeButton != null) ToggleModeButton.interactable = !busy;
            if (ForgotPasswordButton != null) ForgotPasswordButton.interactable = !busy;
        }

        public void SetStatus(string message, bool isError)
        {
            if (StatusText == null) return;
            StatusText.text = message ?? string.Empty;
            StatusText.gameObject.SetActive(!string.IsNullOrEmpty(message));
            StatusText.color = isError
                ? new Color(0.75f, 0.18f, 0.18f, 1f)
                : new Color(0.13f, 0.42f, 0.35f, 1f);
        }

        private void ToggleMode()
        {
            if (_isBusy) return;
            _isRegisterMode = !_isRegisterMode;
            ApplyModeUI();
            SetStatus(string.Empty, false);
        }

        private void ApplyModeUI()
        {
            if (DisplayNameRow != null)
                DisplayNameRow.SetActive(_isRegisterMode);

            if (ForgotPasswordButton != null)
                ForgotPasswordButton.gameObject.SetActive(!_isRegisterMode);

            if (HeadingText != null)
                HeadingText.text = _isRegisterMode ? "Buat Akun Baru" : "Selamat Datang";

            if (SubheadingText != null)
                SubheadingText.text = _isRegisterMode
                    ? "Daftar untuk mulai menyisihkan tabungan impianmu."
                    : "Masuk Untuk Lanjut Menabung Barang Impianmu.";

            if (SubmitButtonText != null)
                SubmitButtonText.text = _isRegisterMode ? "Daftar" : "Masuk";

            if (TogglePromptText != null)
                TogglePromptText.text = _isRegisterMode ? "Sudah punya akun?" : "Belum punya akun?";

            if (ToggleActionText != null)
                ToggleActionText.text = _isRegisterMode ? "Masuk" : "Daftar";
        }

        private void HandleSubmit()
        {
            if (_isBusy) return;

            string email = EmailInput != null ? EmailInput.text.Trim() : string.Empty;
            string password = PasswordInput != null ? PasswordInput.text : string.Empty;
            string displayName = DisplayNameInput != null ? DisplayNameInput.text.Trim() : string.Empty;

            if (string.IsNullOrEmpty(email) || !email.Contains("@"))
            {
                SetStatus("Masukkan alamat email yang valid.", true);
                return;
            }

            if (string.IsNullOrEmpty(password) || password.Length < 6)
            {
                SetStatus("Kata sandi minimal 6 karakter.", true);
                return;
            }

            if (_isRegisterMode)
            {
                if (string.IsNullOrEmpty(displayName))
                {
                    SetStatus("Masukkan nama lengkapmu.", true);
                    return;
                }
                OnRegisterRequested?.Invoke(email, password, displayName);
            }
            else
            {
                OnLoginRequested?.Invoke(email, password);
            }
        }

        private void HandleForgotPassword()
        {
            if (_isBusy) return;
            string email = EmailInput != null ? EmailInput.text.Trim() : string.Empty;
            if (string.IsNullOrEmpty(email) || !email.Contains("@"))
            {
                SetStatus("Masukkan email terlebih dahulu untuk reset kata sandi.", true);
                return;
            }
            OnForgotPasswordRequested?.Invoke(email);
        }
    }
}
