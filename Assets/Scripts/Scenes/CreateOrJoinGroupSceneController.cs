using System;
using Maynabunk.Core;
using Maynabunk.Models;
using Maynabunk.UI;
using UnityEngine;

namespace Maynabunk.Scenes
{
    public class CreateOrJoinGroupSceneController : MonoBehaviour
    {
        public CreateOrJoinGroupView View;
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
                View.OnCreateGroupRequested += HandleCreateGroup;
                View.OnJoinGroupRequested += HandleJoinGroup;
            }
        }

        private void Start()
        {
            if (_session.CurrentUser == null)
            {
                _session.LoadScene(MaynabunkScenes.Auth);
                return;
            }
            View?.ResetForm();
        }

        private void OnDisable()
        {
            if (View != null)
            {
                View.OnBackClicked -= HandleBack;
                View.OnCreateGroupRequested -= HandleCreateGroup;
                View.OnJoinGroupRequested -= HandleJoinGroup;
            }
        }

        private void HandleBack() => _session.LoadScene(MaynabunkScenes.SharedGroups);

        private async void HandleCreateGroup(string name, long targetAmount, string deadline)
        {
            if (_session.CurrentUser == null) return;

            View?.SetBusy(true);
            Loading?.Show("Mohon tunggu, membuat grup...");
            try
            {
                SavingsGroup group = await _session.SharedService.CreateGroupAsync(
                    _session.CurrentUser.Uid,
                    _session.CurrentUser.DisplayName,
                    name,
                    targetAmount,
                    deadline);

                View?.SetBusy(false);
                Loading?.Hide();
                _session.SelectGroup(group);
                _session.LoadScene(MaynabunkScenes.GroupDetail);
            }
            catch (Exception ex)
            {
                View?.SetBusy(false);
                Loading?.Hide();
                View?.SetStatus(ex.Message, true);
                Popup?.ShowAlert("Gagal Membuat Grup", ex.Message);
            }
        }

        private async void HandleJoinGroup(string inviteCode)
        {
            if (_session.CurrentUser == null) return;

            View?.SetBusy(true);
            Loading?.Show("Mohon tunggu, bergabung ke grup...");
            try
            {
                SavingsGroup group = await _session.SharedService.JoinGroupByCodeAsync(
                    _session.CurrentUser.Uid,
                    _session.CurrentUser.DisplayName,
                    inviteCode);

                View?.SetBusy(false);
                Loading?.Hide();
                _session.SelectGroup(group);
                Popup?.ShowAlert(
                    "Berhasil Bergabung",
                    $"Kamu sekarang bergabung di grup \"{group.Name}\".",
                    "Buka Grup",
                    () => _session.LoadScene(MaynabunkScenes.GroupDetail));
            }
            catch (Exception ex)
            {
                View?.SetBusy(false);
                Loading?.Hide();
                View?.SetStatus(ex.Message, true);
                Popup?.ShowAlert("Gagal Gabung Grup", ex.Message);
            }
        }
    }
}

