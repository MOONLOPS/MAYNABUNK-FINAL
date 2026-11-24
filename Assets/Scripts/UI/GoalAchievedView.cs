using System;
using Maynabunk.Models;
using Maynabunk.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Maynabunk.UI
{
    public class GoalAchievedView : MonoBehaviour
    {
        public Image DreamImage;
        public TMP_Text PlaceholderImageLabel;
        public TMP_Text GoalTitleText;
        public TMP_Text TotalCollectedText;
        public TMP_Text DurationDaysText;
        public Button CreateNewTargetButton;
        public Button BackToListButton;

        public event Action OnCreateNewTargetClicked;
        public event Action OnBackToListClicked;

        private void Awake()
        {
            if (CreateNewTargetButton != null)
                CreateNewTargetButton.onClick.AddListener(() => OnCreateNewTargetClicked?.Invoke());
            if (BackToListButton != null)
                BackToListButton.onClick.AddListener(() => OnBackToListClicked?.Invoke());
        }

        public void Bind(PersonalGoal goal, Sprite customSprite)
        {
            if (goal == null) return;

            bool hasImage = !string.IsNullOrEmpty(goal.ImagePath) && customSprite != null;
            if (DreamImage != null)
            {
                DreamImage.sprite = customSprite;
                DreamImage.gameObject.SetActive(hasImage);
            }
            if (PlaceholderImageLabel != null)
                PlaceholderImageLabel.gameObject.SetActive(!hasImage);

            if (GoalTitleText != null)
                GoalTitleText.text = goal.Title;

            if (TotalCollectedText != null)
                TotalCollectedText.text = CurrencyFormatter.FormatRupiah(goal.CollectedAmount);

            if (DurationDaysText != null)
                DurationDaysText.text = $"{goal.DaysElapsed} hari";
        }
    }
}
