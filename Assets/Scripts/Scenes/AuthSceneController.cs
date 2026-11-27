using System;
using Maynabunk.Core;
using Maynabunk.UI;
using UnityEngine;

namespace Maynabunk.Scenes
{
    public class AuthSceneController : MonoBehaviour
    {
        public AuthView View;
        public ForgotPasswordPopup ForgotPopup;
        public PopupPanel Popup;
        public LoadingPanel Loading;
        public Sprite FallbackDreamSprite;

        private MaynabunkSession _session;

        private void Awake()
        {
            _session = MaynabunkSession.EnsureExists(FallbackDreamSprite);
        }

        private void OnEnable()
        {
            if (_session != null)
                _session.OnFirebaseReady += HandleFirebaseReady;

            if (View != null)
            {
                View.OnLoginRequested += HandleLogin;
                View.OnRegisterRequested += HandleRegister;
                View.OnForgotPasswordRequested += HandleOpenForgotPopup;
            }

            if (ForgotPopup != null)
                ForgotPopup.OnSubmitEmail += HandleSendPasswordReset;
        }

        private void Start()
        {
            if (_session.Bootstrap != null)
            {
                if (_session.Bootstrap.IsReady)
                    HandleFirebaseReady(true, string.Empty);
                else if (_session.Bootstrap.HasError)
                    HandleFirebaseReady(false, _session.Bootstrap.LastError);
            }
        }

        private void OnDisable()
        {
            if (_session != null)
                _session.OnFirebaseReady -= HandleFirebaseReady;

            if (View != null)
            {
                View.OnLoginRequested -= HandleLogin;
                View.OnRegisterRequested -= HandleRegister;
                View.OnForgotPasswordRequested -= HandleOpenForgotPopup;
            }

            if (ForgotPopup != null)
                ForgotPopup.OnSubmitEmail -= HandleSendPasswordReset;
        }

        private async void HandleFirebaseReady(bool ok, string error)
        {
            if (!ok)
            {
                View?.SetStatus(error, true);
                return;
            }

            if (_session.AuthService.CurrentUser != null)
            {
                Loading?.Show("Mohon tunggu, sedang masuk...");
                try
                {
                    var profile = await _session.AuthService.FetchUserProfileAsync(_session.AuthService.CurrentUser);
                    Loading?.Hide();
                    _session.StartUserSession(profile);
                    _session.LoadScene(MaynabunkScenes.HomeHub);
                }
                catch
                {
                    Loading?.Hide();
                    View?.ResetForm();
                }
            }
        }

        private async void HandleLogin(string email, string password)
        {
            if (_session.Bootstrap != null && !_session.Bootstrap.IsReady)
            {
                Popup?.ShowAlert("Firebase Belum Siap", _session.Bootstrap.LastError);
                return;
            }

            View?.SetBusy(true);
            View?.SetStatus("Sedang masuk...", false);
            Loading?.Show("Mohon tunggu, sedang masuk...");

            try
            {
                var profile = await _session.AuthService.SignInAsync(email, password);
                View?.SetBusy(false);
                Loading?.Hide();
                _session.StartUserSession(profile);
                _session.LoadScene(MaynabunkScenes.HomeHub);
            }
            catch (Exception ex)
            {
                View?.SetBusy(false);
                Loading?.Hide();
                View?.SetStatus(ex.Message, true);
                Popup?.ShowAlert("Gagal Masuk", ex.Message);
            }
        }

        private async void HandleRegister(string email, string password, string displayName)
        {
            if (_session.Bootstrap != null && !_session.Bootstrap.IsReady)
            {
                Popup?.ShowAlert("Firebase Belum Siap", _session.Bootstrap.LastError);
                return;
            }

            View?.SetBusy(true);
            View?.SetStatus("Membuat akun...", false);
            Loading?.Show("Mohon tunggu, membuat akun...");

            try
            {
                var profile = await _session.AuthService.RegisterAsync(email, password, displayName);
                View?.SetBusy(false);
                Loading?.Hide();
                _session.StartUserSession(profile);
                _session.LoadScene(MaynabunkScenes.HomeHub);
            }
            catch (Exception ex)
            {
                View?.SetBusy(false);
                Loading?.Hide();
                View?.SetStatus(ex.Message, true);
                Popup?.ShowAlert("Gagal Daftar", ex.Message);
            }
        }

        private void HandleOpenForgotPopup(string prefillEmail)
        {
            if (ForgotPopup != null)
                ForgotPopup.Open(prefillEmail);
        }

        private async void HandleSendPasswordReset(string email)
        {
            if (_session.Bootstrap != null && !_session.Bootstrap.IsReady)
            {
                ForgotPopup?.SetError(_session.Bootstrap.LastError);
                return;
            }

            ForgotPopup?.SetBusy(true);
            Loading?.Show("Mengirim tautan pemulihan...");
            try
            {
                await _session.AuthService.SendPasswordResetAsync(email);
                ForgotPopup?.SetBusy(false);
                Loading?.Hide();
                ForgotPopup?.Hide();
                Popup?.ShowAlert("Email Terkirim", $"Tautan reset kata sandi telah dikirim ke {email}.");
            }
            catch (Exception ex)
            {
                ForgotPopup?.SetBusy(false);
                Loading?.Hide();
                ForgotPopup?.SetError(ex.Message);
            }
        }
    }
}

