using Maynabunk.Core;
using Maynabunk.UI;
using Maynabunk.Utils;
using UnityEngine;

namespace Maynabunk.Scenes
{
    public class GoalAchievedSceneController : MonoBehaviour
    {
        public GoalAchievedView View;
        public PopupPanel Popup;
        public LoadingPanel Loading;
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
                View.OnCreateNewTargetClicked += HandleNewTarget;
                View.OnBackToListClicked += HandleBackToList;
            }
        }

        private void Start()
        {
            if (_session.CurrentUser == null)
            {
                _session.LoadScene(MaynabunkScenes.Auth);
                return;
            }

            if (_session.SelectedGoal != null)
                View?.Bind(_session.SelectedGoal, DreamImageResolver.Resolve(_session.SelectedGoal.ImagePath));
        }

        private void OnDisable()
        {
            if (View != null)
            {
                View.OnCreateNewTargetClicked -= HandleNewTarget;
                View.OnBackToListClicked -= HandleBackToList;
            }
        }

        private void HandleNewTarget() => _session.LoadScene(MaynabunkScenes.CreateDream);
        private void HandleBackToList() => _session.LoadScene(MaynabunkScenes.PersonalList);
    }
}

