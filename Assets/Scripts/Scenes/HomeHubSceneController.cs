using Maynabunk.Core;
using Maynabunk.UI;
using UnityEngine;

namespace Maynabunk.Scenes
{
    public class HomeHubSceneController : MonoBehaviour
    {
        public HomeHubView View;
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
            if (View != null)
            {
                View.OnMenuClicked += HandleOpenMenu;
                View.OnPersonalSavingsClicked += OpenPersonalList;
                View.OnSharedSavingsClicked += OpenSharedGroups;
                View.OnLogoutClicked += ConfirmLogout;
            }

            if (SlideMenu != null)
            {
                SlideMenu.OnNavigateHome += HandleMenuHome;
                SlideMenu.OnNavigatePersonal += OpenPersonalList;
                SlideMenu.OnNavigateShared += OpenSharedGroups;
                SlideMenu.OnNavigateCreateDream += OpenCreateDream;
                SlideMenu.OnNavigateCreateGroup += OpenCreateOrJoinGroup;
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

            View?.SetUserName(_session.CurrentUser.DisplayName);
            SlideMenu?.BindUser(_session.CurrentUser.DisplayName, _session.CurrentUser.Email);
        }

        private void OnDisable()
        {
            if (View != null)
            {
                View.OnMenuClicked -= HandleOpenMenu;
                View.OnPersonalSavingsClicked -= OpenPersonalList;
                View.OnSharedSavingsClicked -= OpenSharedGroups;
                View.OnLogoutClicked -= ConfirmLogout;
            }

            if (SlideMenu != null)
            {
                SlideMenu.OnNavigateHome -= HandleMenuHome;
                SlideMenu.OnNavigatePersonal -= OpenPersonalList;
                SlideMenu.OnNavigateShared -= OpenSharedGroups;
                SlideMenu.OnNavigateCreateDream -= OpenCreateDream;
                SlideMenu.OnNavigateCreateGroup -= OpenCreateOrJoinGroup;
                SlideMenu.OnLogoutRequested -= ConfirmLogout;
            }
        }

        private void HandleOpenMenu() => SlideMenu?.ButtonMenuOpen();
        private void HandleMenuHome() => SlideMenu?.ButtonMenuClose();
        private void OpenPersonalList() => _session.LoadScene(MaynabunkScenes.PersonalList);
        private void OpenSharedGroups() => _session.LoadScene(MaynabunkScenes.SharedGroups);
        private void OpenCreateDream() => _session.LoadScene(MaynabunkScenes.CreateDream);
        private void OpenCreateOrJoinGroup() => _session.LoadScene(MaynabunkScenes.CreateOrJoinGroup);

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
