using System;
using System.Collections.Generic;
using Maynabunk.Models;
using UnityEngine;
using UnityEngine.UI;

namespace Maynabunk.UI
{
    public class SharedGroupsView : MonoBehaviour
    {
        public Button BackButton;
        public Button MenuButton;
        public Button CreateGroupButton;
        public Button JoinGroupButton;
        public Transform GroupsContainer;
        public GroupCardView GroupCardTemplate;
        public GameObject EmptyStateObject;

        private readonly List<GroupCardView> _cards = new List<GroupCardView>();

        public event Action OnBackClicked;
        public event Action OnMenuClicked;
        public event Action OnCreateGroupClicked;
        public event Action OnJoinGroupClicked;
        public event Action<SavingsGroup> OnGroupSelected;

        private void Awake()
        {
            if (BackButton != null)
                BackButton.onClick.AddListener(() => OnBackClicked?.Invoke());
            if (MenuButton != null)
                MenuButton.onClick.AddListener(() => OnMenuClicked?.Invoke());
            if (CreateGroupButton != null)
                CreateGroupButton.onClick.AddListener(() => OnCreateGroupClicked?.Invoke());
            if (JoinGroupButton != null)
                JoinGroupButton.onClick.AddListener(() => OnJoinGroupClicked?.Invoke());
            if (GroupCardTemplate != null)
                GroupCardTemplate.gameObject.SetActive(false);
        }

        public void SetGroups(List<SavingsGroup> groups, string currentUid)
        {
            for (int i = 0; i < _cards.Count; i++)
            {
                if (_cards[i] != null)
                    Destroy(_cards[i].gameObject);
            }
            _cards.Clear();

            bool hasGroups = groups != null && groups.Count > 0;
            if (EmptyStateObject != null)
                EmptyStateObject.SetActive(!hasGroups);

            if (!hasGroups || GroupCardTemplate == null || GroupsContainer == null)
                return;

            for (int i = 0; i < groups.Count; i++)
            {
                GroupCardView card = Instantiate(GroupCardTemplate, GroupsContainer);
                card.gameObject.SetActive(true);
                card.Bind(groups[i], currentUid, g => OnGroupSelected?.Invoke(g));
                _cards.Add(card);
            }
        }
    }
}
