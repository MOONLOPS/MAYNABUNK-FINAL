using System;
using System.Collections.Generic;
using Maynabunk.Models;
using Maynabunk.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Maynabunk.UI
{
    public class PersonalDetailView : MonoBehaviour
    {
        [Header("Header")]
        public Button BackButton;
        public TMP_Text DayCounterText;

        [Header("Goal Card")]
        public Image DreamImage;
        public GameObject PlaceholderGroup;
        public TMP_Text GoalTitleText;
        public TMP_Text CollectedSummaryText;
        public RoundedProgressBar ProgressBar;
        public Image ProgressFillImage;
        public TMP_Text PercentText;
        public TMP_Text RemainingText;
        public Button RecordTodayButton;

        [Header("History")]
        public Transform HistoryListContainer;
        public PersonalDepositItemView HistoryItemTemplate;
        public GameObject EmptyHistoryObject;

        private readonly List<PersonalDepositItemView> _items = new List<PersonalDepositItemView>();

        public event Action OnBackClicked;
        public event Action OnRecordDepositClicked;

        private void Awake()
        {
            if (BackButton != null)
                BackButton.onClick.AddListener(() => OnBackClicked?.Invoke());
            if (RecordTodayButton != null)
                RecordTodayButton.onClick.AddListener(() => OnRecordDepositClicked?.Invoke());
            if (HistoryItemTemplate != null)
                HistoryItemTemplate.gameObject.SetActive(false);
        }

        public void BindGoal(PersonalGoal goal, Sprite customSprite)
        {
            if (goal == null) return;

            if (DayCounterText != null)
                DayCounterText.text = $"Hari Ke-{goal.DaysElapsed}";

            bool hasImage = !string.IsNullOrEmpty(goal.ImagePath) && customSprite != null;
            if (DreamImage != null)
            {
                DreamImage.sprite = customSprite;
                DreamImage.gameObject.SetActive(hasImage);
            }
            if (PlaceholderGroup != null)
                PlaceholderGroup.SetActive(!hasImage);

            if (GoalTitleText != null)
                GoalTitleText.text = goal.Title;

            if (CollectedSummaryText != null)
                CollectedSummaryText.text =
                    $"Terkumpul {CurrencyFormatter.FormatRupiah(goal.CollectedAmount)} dari {CurrencyFormatter.FormatRupiah(goal.TargetAmount)}";

            if (ProgressBar != null)
                ProgressBar.SetProgress(goal.Progress);
            else if (ProgressFillImage != null)
                ProgressFillImage.fillAmount = goal.Progress;

            if (PercentText != null)
                PercentText.text = $"{goal.ProgressPercent}% tercapai";

            if (RemainingText != null)
                RemainingText.text = $"Sisa {CurrencyFormatter.FormatRupiah(goal.RemainingAmount)}";

            if (RecordTodayButton != null)
                RecordTodayButton.interactable = !goal.IsAchieved;
        }

        public void SetDeposits(List<PersonalDeposit> deposits)
        {
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i] != null)
                    Destroy(_items[i].gameObject);
            }
            _items.Clear();

            bool hasItems = deposits != null && deposits.Count > 0;
            if (EmptyHistoryObject != null)
                EmptyHistoryObject.SetActive(!hasItems);

            if (!hasItems || HistoryItemTemplate == null || HistoryListContainer == null)
                return;

            for (int i = 0; i < deposits.Count; i++)
            {
                PersonalDepositItemView row = Instantiate(HistoryItemTemplate, HistoryListContainer);
                row.gameObject.SetActive(true);
                row.Bind(deposits[i]);
                _items.Add(row);
            }
        }
    }
}
