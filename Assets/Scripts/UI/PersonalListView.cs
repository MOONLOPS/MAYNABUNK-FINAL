using System;
using System.Collections.Generic;
using Maynabunk.Models;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Maynabunk.UI
{
    public class PersonalListView : MonoBehaviour
    {
        public enum FilterTab { All, Active, Achieved }

        [Header("Navigation & Tabs")]
        public Button BackButton;
        public Button MenuButton;
        public Button TabAllButton;
        public Button TabActiveButton;
        public Button TabAchievedButton;
        public Image TabAllBg;
        public Image TabActiveBg;
        public Image TabAchievedBg;
        public TMP_Text TabAllText;
        public TMP_Text TabActiveText;
        public TMP_Text TabAchievedText;

        [Header("List Sections")]
        public TMP_Text ActiveSectionHeader;
        public Transform ActiveListContainer;
        public TMP_Text AchievedSectionHeader;
        public Transform AchievedListContainer;
        public GameObject EmptyStateObject;
        public PersonalGoalCardView CardTemplate;

        [Header("Footer")]
        public Button AddTargetButton;

        private readonly List<PersonalGoalCardView> _spawnedCards = new List<PersonalGoalCardView>();
        private List<PersonalGoal> _goals = new List<PersonalGoal>();
        private FilterTab _currentTab = FilterTab.All;
        private Func<string, Sprite> _spriteResolver;

        public event Action OnBackClicked;
        public event Action OnMenuClicked;
        public event Action OnAddTargetClicked;
        public event Action<PersonalGoal> OnGoalSelected;

        private static readonly Color ActiveTabBgColor = Color.white;
        private static readonly Color InactiveTabBgColor = new Color(1f, 1f, 1f, 0f);
        private static readonly Color ActiveTabTextColor = new Color(0.839f, 0.675f, 0.173f, 1f);
        private static readonly Color InactiveTabTextColor = new Color(0.129f, 0.420f, 0.349f, 1f);

        private void Awake()
        {
            if (BackButton != null)
                BackButton.onClick.AddListener(() => OnBackClicked?.Invoke());
            if (MenuButton != null)
                MenuButton.onClick.AddListener(() => OnMenuClicked?.Invoke());
            if (AddTargetButton != null)
                AddTargetButton.onClick.AddListener(() => OnAddTargetClicked?.Invoke());

            if (TabAllButton != null)
                TabAllButton.onClick.AddListener(() => SetTab(FilterTab.All));
            if (TabActiveButton != null)
                TabActiveButton.onClick.AddListener(() => SetTab(FilterTab.Active));
            if (TabAchievedButton != null)
                TabAchievedButton.onClick.AddListener(() => SetTab(FilterTab.Achieved));

            if (CardTemplate != null)
                CardTemplate.gameObject.SetActive(false);

            UpdateTabVisuals();
        }

        public void ConfigureSpriteResolver(Func<string, Sprite> resolver)
        {
            _spriteResolver = resolver;
        }

        public void SetGoals(List<PersonalGoal> goals)
        {
            _goals = goals ?? new List<PersonalGoal>();
            RebuildList();
        }

        public void SetTab(FilterTab tab)
        {
            _currentTab = tab;
            UpdateTabVisuals();
            RebuildList();
        }

        private void UpdateTabVisuals()
        {
            ApplyTabState(TabAllBg, TabAllText, _currentTab == FilterTab.All);
            ApplyTabState(TabActiveBg, TabActiveText, _currentTab == FilterTab.Active);
            ApplyTabState(TabAchievedBg, TabAchievedText, _currentTab == FilterTab.Achieved);
        }

        private static void ApplyTabState(Image bg, TMP_Text label, bool active)
        {
            if (bg != null) bg.color = active ? ActiveTabBgColor : InactiveTabBgColor;
            if (label != null) label.color = active ? ActiveTabTextColor : InactiveTabTextColor;
        }

        private void RebuildList()
        {
            for (int i = 0; i < _spawnedCards.Count; i++)
            {
                if (_spawnedCards[i] != null)
                    Destroy(_spawnedCards[i].gameObject);
            }
            _spawnedCards.Clear();

            var activeGoals = new List<PersonalGoal>();
            var achievedGoals = new List<PersonalGoal>();

            for (int i = 0; i < _goals.Count; i++)
            {
                if (_goals[i].IsAchieved)
                    achievedGoals.Add(_goals[i]);
                else
                    activeGoals.Add(_goals[i]);
            }

            bool showActive = (_currentTab == FilterTab.All || _currentTab == FilterTab.Active) && activeGoals.Count > 0;
            bool showAchieved = (_currentTab == FilterTab.All || _currentTab == FilterTab.Achieved) && achievedGoals.Count > 0;

            if (ActiveSectionHeader != null) ActiveSectionHeader.gameObject.SetActive(showActive);
            if (ActiveListContainer != null) ActiveListContainer.gameObject.SetActive(showActive);

            if (AchievedSectionHeader != null) AchievedSectionHeader.gameObject.SetActive(showAchieved);
            if (AchievedListContainer != null) AchievedListContainer.gameObject.SetActive(showAchieved);

            if (EmptyStateObject != null)
                EmptyStateObject.SetActive(!showActive && !showAchieved);

            if (CardTemplate == null) return;

            if (showActive && ActiveListContainer != null)
            {
                for (int i = 0; i < activeGoals.Count; i++)
                    SpawnCard(activeGoals[i], ActiveListContainer);
            }

            if (showAchieved && AchievedListContainer != null)
            {
                for (int i = 0; i < achievedGoals.Count; i++)
                    SpawnCard(achievedGoals[i], AchievedListContainer);
            }
        }

        private void SpawnCard(PersonalGoal goal, Transform parent)
        {
            PersonalGoalCardView card = Instantiate(CardTemplate, parent);
            card.gameObject.SetActive(true);
            Sprite spr = _spriteResolver != null ? _spriteResolver(goal.ImagePath) : null;
            card.Bind(goal, spr, g => OnGoalSelected?.Invoke(g));
            _spawnedCards.Add(card);
        }
    }
}
