using System.Collections.Generic;
using Maynabunk.Core;
using Maynabunk.Models;
using Maynabunk.UI;
using Maynabunk.Utils;
using UnityEngine;

namespace Maynabunk.Scenes
{
    public class PersonalDetailSceneController : MonoBehaviour
    {
        public PersonalDetailView View;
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
            {
                _session.OnGoalsChanged += HandleGoalsChanged;
                _session.OnGoalDepositsChanged += HandleDepositsChanged;
            }

            if (View != null)
            {
                View.OnBackClicked += HandleBack;
                View.OnRecordDepositClicked += HandleRecordDeposit;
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

            if (!_session.HasLoadedGoalDeposits)
                Loading?.Show("Mohon tunggu, sedang mengambil riwayat...");
            else
                Loading?.Hide();

            RefreshGoal();
            View?.SetDeposits(_session.SelectedGoalDeposits);
        }

        private void OnDisable()
        {
            if (_session != null)
            {
                _session.OnGoalsChanged -= HandleGoalsChanged;
                _session.OnGoalDepositsChanged -= HandleDepositsChanged;
            }

            if (View != null)
            {
                View.OnBackClicked -= HandleBack;
                View.OnRecordDepositClicked -= HandleRecordDeposit;
            }
        }

        private void RefreshGoal()
        {
            if (_session.SelectedGoal == null) return;
            View?.BindGoal(_session.SelectedGoal, DreamImageResolver.Resolve(_session.SelectedGoal.ImagePath));
        }

        private void HandleGoalsChanged(List<PersonalGoal> _) => RefreshGoal();

        private void HandleDepositsChanged(List<PersonalDeposit> deposits)
        {
            Loading?.Hide();
            View?.SetDeposits(deposits);
        }
        private void HandleBack() => _session.LoadScene(MaynabunkScenes.PersonalList);
        private void HandleRecordDeposit() => _session.LoadScene(MaynabunkScenes.RecordPersonalDeposit);
    }
}

