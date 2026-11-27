using System;
using Maynabunk.Core;
using Maynabunk.UI;
using UnityEngine;

namespace Maynabunk.Scenes
{
    public class GroupDepositSceneController : MonoBehaviour
    {
        public GroupDepositView View;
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
            if (View != null)
            {
                View.OnBackClicked += HandleBack;
                View.OnSubmitDepositRequested += HandleSubmit;
            }
        }

        private void Start()
        {
            if (_session.CurrentUser == null)
            {
                _session.LoadScene(MaynabunkScenes.Auth);
                return;
            }

            if (_session.SelectedGroup == null)
            {
                _session.LoadScene(MaynabunkScenes.SharedGroups);
                return;
            }

            View?.OpenForGroup(_session.SelectedGroup, _session.CurrentUser.Uid);
        }

        private void OnDisable()
        {
            if (View != null)
            {
                View.OnBackClicked -= HandleBack;
                View.OnSubmitDepositRequested -= HandleSubmit;
            }
        }

        private void HandleBack() => _session.LoadScene(MaynabunkScenes.GroupDetail);

        private async void HandleSubmit(long amount, string note)
        {
            if (_session.CurrentUser == null || _session.SelectedGroup == null) return;

            View?.SetBusy(true);
            Loading?.Show("Mohon tunggu, mengirim setoran...");
            try
            {
                await _session.SharedService.SubmitDepositAsync(
                    _session.SelectedGroup,
                    _session.CurrentUser.Uid,
                    _session.CurrentUser.DisplayName,
                    amount,
                    note);

                View?.SetBusy(false);
                Loading?.Hide();
                bool isAdmin = _session.SelectedGroup.IsAdmin(_session.CurrentUser.Uid);
                string msg = isAdmin
                    ? "Setoran kamu langsung tercatat dan terkonfirmasi."
                    : "Catatan setoran terkirim! Menunggu konfirmasi dari Admin grup.";

                Popup?.ShowAlert(
                    "Setoran Terkirim",
                    msg,
                    "Kembali ke Grup",
                    () => _session.LoadScene(MaynabunkScenes.GroupDetail));
            }
            catch (Exception ex)
            {
                View?.SetBusy(false);
                Loading?.Hide();
                View?.SetError(ex.Message);
                Popup?.ShowAlert("Gagal Mengirim Setoran", ex.Message);
            }
        }
    }
}

