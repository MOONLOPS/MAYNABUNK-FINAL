using System;
using Maynabunk.Core;
using Maynabunk.UI;
using UnityEngine;

namespace Maynabunk.Scenes
{
    public class RecordPersonalDepositSceneController : MonoBehaviour
    {
        public RecordPersonalDepositView View;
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
                View.OnSaveDepositRequested += HandleSave;
            }
        }

        private void Start()
        {
            if (_session.CurrentUser == null)
            {
                _session.LoadScene(MaynabunkScenes.Auth);
                return;
            }

            if (_session.SelectedGoal == null)
            {
                _session.LoadScene(MaynabunkScenes.PersonalList);
                return;
            }

            View?.OpenForGoal(_session.SelectedGoal);
        }

        private void OnDisable()
        {
            if (View != null)
            {
                View.OnBackClicked -= HandleBack;
                View.OnSaveDepositRequested -= HandleSave;
            }
        }

        private void HandleBack() => _session.LoadScene(MaynabunkScenes.PersonalDetail);

        private async void HandleSave(long amount)
        {
            if (_session.CurrentUser == null || _session.SelectedGoal == null) return;

            View?.SetBusy(true);
            Loading?.Show("Mohon tunggu, menyimpan setoran...");
            try
            {
                var (updatedGoal, justAchieved) = await _session.PersonalService.RecordDepositAsync(
                    _session.CurrentUser.Uid,
                    _session.SelectedGoal.Id,
                    amount);

                View?.SetBusy(false);
                Loading?.Hide();
                if (updatedGoal != null)
                    _session.UpdateSelectedGoal(updatedGoal);

                if (justAchieved)
                    _session.LoadScene(MaynabunkScenes.GoalAchieved);
                else
                    _session.LoadScene(MaynabunkScenes.PersonalDetail);
            }
            catch (Exception ex)
            {
                View?.SetBusy(false);
                Loading?.Hide();
                View?.SetError(ex.Message);
                Popup?.ShowAlert("Gagal Menyimpan", ex.Message);
            }
        }
    }
}

