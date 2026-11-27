using System.Collections.Generic;
using Maynabunk.Core;
using Maynabunk.Models;
using Maynabunk.UI;
using Maynabunk.Utils;
using UnityEngine;

namespace Maynabunk.Scenes
{
    public class PersonalListSceneController : MonoBehaviour
    {
        public PersonalListView View;
        public PopupPanel Popup;
        public LoadingPanel Loading;
        public SlideMenuPanel SlideMenu;
        public Sprite FallbackDreamSprite;

        private MaynabunkSession _session;

        private void Awake()
        {
            _session = MaynabunkSession.EnsureExists(FallbackDreamSprite);
        }

        private void OnEnable()
        {
            if (_session != null)
                _session.OnGoalsChanged += HandleGoalsChanged;

            if (View != null)
            {
                View.ConfigureSpriteResolver(DreamImageResolver.Resolve);
                View.OnBackClicked += HandleBack;
                View.OnMenuClicked += HandleOpenMenu;
                View.OnAddTargetClicked += HandleAddTarget;
                View.OnGoalSelected += HandleSelectGoal;
            }

            if (SlideMenu != null)
            {
                SlideMenu.OnNavigateHome += HandleBack;
                SlideMenu.OnNavigatePersonal += HandleMenuPersonal;
                SlideMenu.OnNavigateShared += HandleOpenShared;
                SlideMenu.OnNavigateCreateDream += HandleAddTarget;
                SlideMenu.OnNavigateCreateGroup += HandleOpenCreateGroup;
                SlideMenu.OnLogoutRequested += ConfirmLogout;
            }
        }

        private void Start()
        {
            if (_session.CurrentUser == null)
            {
                _session.LoadScene(MaynabunkScenes.Auth);
                return;
            }

            _session.ClearGoalListener();
            SlideMenu?.BindUser(_session.CurrentUser.DisplayName, _session.CurrentUser.Email);

            if (!_session.HasLoadedGoals)
                Loading?.Show("Mohon tunggu, sedang mengambil data...");
            else
                Loading?.Hide();

            View?.SetGoals(_session.PersonalGoals);
        }

        private void OnDisable()
        {
            if (_session != null)
                _session.OnGoalsChanged -= HandleGoalsChanged;

            if (View != null)
            {
                View.OnBackClicked -= HandleBack;
                View.OnMenuClicked -= HandleOpenMenu;
                View.OnAddTargetClicked -= HandleAddTarget;
                View.OnGoalSelected -= HandleSelectGoal;
            }

            if (SlideMenu != null)
            {
                SlideMenu.OnNavigateHome -= HandleBack;
                SlideMenu.OnNavigatePersonal -= HandleMenuPersonal;
                SlideMenu.OnNavigateShared -= HandleOpenShared;
                SlideMenu.OnNavigateCreateDream -= HandleAddTarget;
                SlideMenu.OnNavigateCreateGroup -= HandleOpenCreateGroup;
                SlideMenu.OnLogoutRequested -= ConfirmLogout;
            }
        }

        private void HandleGoalsChanged(List<PersonalGoal> goals)
        {
            Loading?.Hide();
            View?.SetGoals(goals);
        }

        private void HandleOpenMenu() => SlideMenu?.ButtonMenuOpen();
        private void HandleMenuPersonal() => SlideMenu?.ButtonMenuClose();
        private void HandleBack() => _session.LoadScene(MaynabunkScenes.HomeHub);
        private void HandleAddTarget() => _session.LoadScene(MaynabunkScenes.CreateDream);
        private void HandleOpenShared() => _session.LoadScene(MaynabunkScenes.SharedGroups);
        private void HandleOpenCreateGroup() => _session.LoadScene(MaynabunkScenes.CreateOrJoinGroup);

        private void HandleSelectGoal(PersonalGoal goal)
        {
            _session.SelectGoal(goal);
            _session.LoadScene(MaynabunkScenes.PersonalDetail);
        }

        private void ConfirmLogout()
        {
            if (Popup != null)
            {
                Popup.ShowConfirm(
                    "Keluar Akun",
                    "Apakah kamu yakin ingin keluar dari akun MAYNABUNK?",
                    "Keluar",
                    "Batal",
                    () => _session.SignOutAndReset());
            }
            else
            {
                _session.SignOutAndReset();
            }
        }
    }
}
