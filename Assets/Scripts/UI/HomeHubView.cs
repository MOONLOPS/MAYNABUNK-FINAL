using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Maynabunk.UI
{
    public class HomeHubView : MonoBehaviour
    {
        public TMP_Text GreetingText;
        public Button MenuButton;
        public Button PersonalSavingsButton;
        public Button SharedSavingsButton;
        public Button LogoutButton;

        public event Action OnMenuClicked;
        public event Action OnPersonalSavingsClicked;
        public event Action OnSharedSavingsClicked;
        public event Action OnLogoutClicked;

        private void Awake()
        {
            if (MenuButton != null)
                MenuButton.onClick.AddListener(() => OnMenuClicked?.Invoke());
            if (PersonalSavingsButton != null)
                PersonalSavingsButton.onClick.AddListener(() => OnPersonalSavingsClicked?.Invoke());
            if (SharedSavingsButton != null)
                SharedSavingsButton.onClick.AddListener(() => OnSharedSavingsClicked?.Invoke());
            if (LogoutButton != null)
                LogoutButton.onClick.AddListener(() => OnLogoutClicked?.Invoke());
        }

        public void SetUserName(string displayName)
        {
            string safeName = string.IsNullOrWhiteSpace(displayName) ? "Penabung" : displayName.Trim();
            if (GreetingText != null)
                GreetingText.text = $"Selamat Datang {safeName}";
        }
    }
}
