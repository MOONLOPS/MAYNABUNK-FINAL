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
                View.OnCreateGroupClicked += HandleCreateOrJoin;
                View.OnJoinGroupClicked += HandleCreateOrJoin;
                View.OnGroupSelected += HandleSelectGroup;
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
            View?.SetGroups(_session.MyGroups, _session.CurrentUser.Uid);
        }

        private void OnDisable()
        {
            if (_session != null)
                _session.OnGroupsChanged -= HandleGroupsChanged;

            if (View != null)
            {
                View.OnBackClicked -= HandleBack;
                View.OnCreateGroupClicked -= HandleCreateOrJoin;
                View.OnJoinGroupClicked -= HandleCreateOrJoin;
                View.OnGroupSelected -= HandleSelectGroup;
            }
        }

        private void HandleGroupsChanged(List<SavingsGroup> groups)
        {
            if (_session.CurrentUser != null)
                View?.SetGroups(groups, _session.CurrentUser.Uid);
        }

        private void HandleBack() => _session.LoadScene(MaynabunkScenes.HomeHub);
        private void HandleCreateOrJoin() => _session.LoadScene(MaynabunkScenes.CreateOrJoinGroup);

        private void HandleSelectGroup(SavingsGroup group)
        {
            _session.SelectGroup(group);
            _session.LoadScene(MaynabunkScenes.GroupDetail);
        }
    }
}

