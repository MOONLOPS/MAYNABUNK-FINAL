using System;
using Maynabunk.Core;
using Maynabunk.Models;
using Maynabunk.UI;
using UnityEngine;

namespace Maynabunk.Scenes
{
    public class CreateDreamSceneController : MonoBehaviour
    {
        public CreateDreamView View;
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
                View.OnCreateDreamRequested += HandleCreateDream;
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
                View.OnCreateDreamRequested -= HandleCreateDream;
            }
        }

        private void HandleBack() => _session.LoadScene(MaynabunkScenes.PersonalList);

        private async void HandleCreateDream(string title, long targetAmount, string imagePath)
        {
            if (_session.CurrentUser == null) return;

            View?.SetBusy(true);
            Loading?.Show("Mohon tunggu, menyimpan target...");
            try
            {
                PersonalGoal created = await _session.PersonalService.CreateGoalAsync(
                    _session.CurrentUser.Uid,
                    title,
                    targetAmount,
                    imagePath);

                View?.SetBusy(false);
                Loading?.Hide();
                _session.SelectGoal(created);
                _session.LoadScene(MaynabunkScenes.PersonalDetail);
            }
            catch (Exception ex)
            {
                View?.SetBusy(false);
                Loading?.Hide();
                View?.SetError(ex.Message);
                Popup?.ShowAlert("Gagal Membuat Target", ex.Message);
            }
        }
    }
}

