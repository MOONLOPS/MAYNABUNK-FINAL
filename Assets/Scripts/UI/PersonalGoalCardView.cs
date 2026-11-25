using System;
using Maynabunk.Models;
using Maynabunk.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Maynabunk.UI
{
    public class PersonalGoalCardView : MonoBehaviour
    {
        public Image ThumbnailImage;
        public TMP_Text TitleText;
        public GameObject ProgressBarContainer;
        public RoundedProgressBar ProgressBar;
        public Image ProgressFillImage;
        public TMP_Text StatsText;
        public TMP_Text AchievedDateText;
        public Button CardButton;

        private PersonalGoal _goal;
        private Action<PersonalGoal> _onSelected;

        private void Awake()
        {
            if (CardButton != null)
                CardButton.onClick.AddListener(() =>
                {
                    if (_goal != null) _onSelected?.Invoke(_goal);
                });
        }

        public void Bind(PersonalGoal goal, Sprite dreamSprite, Action<PersonalGoal> onSelected)
        {
            _goal = goal;
            _onSelected = onSelected;

            if (TitleText != null)
                TitleText.text = goal.Title;

            if (ThumbnailImage != null && dreamSprite != null)
                ThumbnailImage.sprite = dreamSprite;

            bool achieved = goal.IsAchieved;
            if (ProgressBarContainer != null)
                ProgressBarContainer.SetActive(!achieved);

            if (ProgressBar != null)
                ProgressBar.SetProgress(goal.Progress);
            else if (ProgressFillImage != null)
                ProgressFillImage.fillAmount = goal.Progress;

            if (StatsText != null)
                StatsText.text = $"{CurrencyFormatter.FormatRupiah(goal.CollectedAmount)} / {CurrencyFormatter.FormatRupiah(goal.TargetAmount)} - {goal.ProgressPercent}%";

            if (AchievedDateText != null)
            {
                AchievedDateText.gameObject.SetActive(achieved);
                if (achieved)
                {
                    string finishDate = CurrencyFormatter.FormatDateId(goal.AchievedAtUtc ?? DateTime.UtcNow);
                    AchievedDateText.text = $"Tercapai dalam {goal.DaysElapsed} hari - selesai {finishDate}";
                }
            }
        }
    }
}
