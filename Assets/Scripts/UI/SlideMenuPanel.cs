using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Maynabunk.UI
{
    public class SlideMenuPanel : MonoBehaviour
    {
        public GameObject PanelMenu;
        public Animator Anim;
        public Button BackdropCloseButton;
        public Button CloseDrawerButton;
        public TMP_Text UserNameText;
        public TMP_Text UserEmailText;
        public Button HomeButton;
        public Button PersonalSavingsButton;
        public Button SharedSavingsButton;
        public Button CreateDreamButton;
        public Button CreateOrJoinGroupButton;
        public Button LogoutButton;

        public event Action OnNavigateHome;
        public event Action OnNavigatePersonal;
        public event Action OnNavigateShared;
        public event Action OnNavigateCreateDream;
        public event Action OnNavigateCreateGroup;
        public event Action OnLogoutRequested;

        private void Awake()
        {
            if (BackdropCloseButton != null)
                BackdropCloseButton.onClick.AddListener(ButtonMenuClose);
            if (CloseDrawerButton != null)
                CloseDrawerButton.onClick.AddListener(ButtonMenuClose);

            BindNavButton(HomeButton, () => OnNavigateHome?.Invoke());
            BindNavButton(PersonalSavingsButton, () => OnNavigatePersonal?.Invoke());
            BindNavButton(SharedSavingsButton, () => OnNavigateShared?.Invoke());
            BindNavButton(CreateDreamButton, () => OnNavigateCreateDream?.Invoke());
            BindNavButton(CreateOrJoinGroupButton, () => OnNavigateCreateGroup?.Invoke());
            BindNavButton(LogoutButton, () => OnLogoutRequested?.Invoke());
        }

        public void BindUser(string displayName, string email)
        {
            if (UserNameText != null)
                UserNameText.text = string.IsNullOrWhiteSpace(displayName) ? "Penabung" : displayName.Trim();
            if (UserEmailText != null)
                UserEmailText.text = email ?? string.Empty;
        }

        public void ButtonMenuOpen()
        {
            if (PanelMenu != null)
                PanelMenu.SetActive(true);
            if (Anim != null)
                Anim.SetBool("open", true);
        }

        public void ButtonMenuClose()
        {
            if (Anim != null)
                Anim.SetBool("open", false);
        }

        public void CloseImmediate()
        {
            if (Anim != null)
                Anim.SetBool("open", false);
            if (PanelMenu != null)
                PanelMenu.SetActive(false);
        }

        private void BindNavButton(Button button, Action callback)
        {
            if (button == null) return;
            button.onClick.AddListener(() =>
            {
                CloseImmediate();
                callback?.Invoke();
            });
        }
    }
}
