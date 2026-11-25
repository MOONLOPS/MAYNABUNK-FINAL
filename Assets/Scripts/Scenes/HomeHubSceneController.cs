using Maynabunk.Core;
using Maynabunk.UI;
using UnityEngine;

namespace Maynabunk.Scenes
{
    public class HomeHubSceneController : MonoBehaviour
    {
        public HomeHubView View;
        public PopupPanel Popup;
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
                View.OnPersonalSavingsClicked += OpenPersonalList;
                View.OnSharedSavingsClicked += OpenSharedGroups;
                View.OnLogoutClicked += ConfirmLogout;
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
        }

        private void OnDisable()
        {
            if (View != null)
            {
                View.OnPersonalSavingsClicked -= OpenPersonalList;
                View.OnSharedSavingsClicked -= OpenSharedGroups;
                View.OnLogoutClicked -= ConfirmLogout;
            }
        }

        private void OpenPersonalList() => _session.LoadScene(MaynabunkScenes.PersonalList);
        private void OpenSharedGroups() => _session.LoadScene(MaynabunkScenes.SharedGroups);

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

