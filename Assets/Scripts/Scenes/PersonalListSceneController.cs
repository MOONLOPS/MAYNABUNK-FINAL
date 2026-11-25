using System.Collections.Generic;
using Maynabunk.Core;
using Maynabunk.Models;
using Maynabunk.UI;
using Maynabunk.Utils;
using UnityEngine;

namespace Maynabunk.Scenes
{
    public class PersonalListSceneController : MonoBehaviour
    {
        public PersonalListView View;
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
                _session.OnGoalsChanged += HandleGoalsChanged;

            if (View != null)
            {
                View.ConfigureSpriteResolver(DreamImageResolver.Resolve);
                View.OnBackClicked += HandleBack;
                View.OnAddTargetClicked += HandleAddTarget;
                View.OnGoalSelected += HandleSelectGoal;
            }
        }

        private void Start()
        {
            if (_session.CurrentUser == null)
            {
                _session.LoadScene(MaynabunkScenes.Auth);
                return;
            }

            _session.ClearGoalListener();
            View?.SetGoals(_session.PersonalGoals);
        }

        private void OnDisable()
        {
            if (_session != null)
                _session.OnGoalsChanged -= HandleGoalsChanged;

            if (View != null)
            {
                View.OnBackClicked -= HandleBack;
                View.OnAddTargetClicked -= HandleAddTarget;
                View.OnGoalSelected -= HandleSelectGoal;
            }
        }

        private void HandleGoalsChanged(List<PersonalGoal> goals) => View?.SetGoals(goals);
        private void HandleBack() => _session.LoadScene(MaynabunkScenes.HomeHub);
        private void HandleAddTarget() => _session.LoadScene(MaynabunkScenes.CreateDream);

        private void HandleSelectGoal(PersonalGoal goal)
        {
            _session.SelectGoal(goal);
            _session.LoadScene(MaynabunkScenes.PersonalDetail);
        }
    }
}

