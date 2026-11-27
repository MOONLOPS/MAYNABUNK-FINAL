using System.Collections.Generic;
using Maynabunk.Core;
using Maynabunk.Models;
using Maynabunk.UI;
using UnityEngine;

namespace Maynabunk.Scenes
{
    public class SharedGroupsSceneController : MonoBehaviour
    {
        public SharedGroupsView View;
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
                _session.OnGroupsChanged += HandleGroupsChanged;

            if (View != null)
            {
                View.OnBackClicked += HandleBack;
                View.OnMenuClicked += HandleOpenMenu;
                View.OnCreateGroupClicked += HandleCreateOrJoin;
                View.OnJoinGroupClicked += HandleCreateOrJoin;
                View.OnGroupSelected += HandleSelectGroup;
            }

            if (SlideMenu != null)
            {
                SlideMenu.OnNavigateHome += HandleBack;
                SlideMenu.OnNavigatePersonal += HandleOpenPersonal;
                SlideMenu.OnNavigateShared += HandleMenuShared;
                SlideMenu.OnNavigateCreateDream += HandleOpenCreateDream;
                SlideMenu.OnNavigateCreateGroup += HandleCreateOrJoin;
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

            _session.ClearGroupListeners();
            SlideMenu?.BindUser(_session.CurrentUser.DisplayName, _session.CurrentUser.Email);

            if (!_session.HasLoadedGroups)
                Loading?.Show("Mohon tunggu, sedang mengambil data...");
            else
                Loading?.Hide();

            View?.SetGroups(_session.MyGroups, _session.CurrentUser.Uid);
        }

        private void OnDisable()
        {
            if (_session != null)
                _session.OnGroupsChanged -= HandleGroupsChanged;

            if (View != null)
            {
                View.OnBackClicked -= HandleBack;
                View.OnMenuClicked -= HandleOpenMenu;
                View.OnCreateGroupClicked -= HandleCreateOrJoin;
                View.OnJoinGroupClicked -= HandleCreateOrJoin;
                View.OnGroupSelected -= HandleSelectGroup;
            }

            if (SlideMenu != null)
            {
                SlideMenu.OnNavigateHome -= HandleBack;
                SlideMenu.OnNavigatePersonal -= HandleOpenPersonal;
                SlideMenu.OnNavigateShared -= HandleMenuShared;
                SlideMenu.OnNavigateCreateDream -= HandleOpenCreateDream;
                SlideMenu.OnNavigateCreateGroup -= HandleCreateOrJoin;
                SlideMenu.OnLogoutRequested -= ConfirmLogout;
            }
        }

        private void HandleGroupsChanged(List<SavingsGroup> groups)
        {
            Loading?.Hide();
            if (_session.CurrentUser != null)
                View?.SetGroups(groups, _session.CurrentUser.Uid);
        }

        private void HandleOpenMenu() => SlideMenu?.ButtonMenuOpen();
        private void HandleMenuShared() => SlideMenu?.ButtonMenuClose();
        private void HandleBack() => _session.LoadScene(MaynabunkScenes.HomeHub);
        private void HandleOpenPersonal() => _session.LoadScene(MaynabunkScenes.PersonalList);
        private void HandleOpenCreateDream() => _session.LoadScene(MaynabunkScenes.CreateDream);
        private void HandleCreateOrJoin() => _session.LoadScene(MaynabunkScenes.CreateOrJoinGroup);

        private void HandleSelectGroup(SavingsGroup group)
        {
            _session.SelectGroup(group);
            _session.LoadScene(MaynabunkScenes.GroupDetail);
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
