using System.Collections.Generic;
using Maynabunk.Core;
using Maynabunk.Models;
using Maynabunk.UI;
using UnityEngine;

namespace Maynabunk.Scenes
{
    public class GroupDetailSceneController : MonoBehaviour
    {
        public GroupDetailView View;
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
            if (_session != null)
            {
                _session.OnGroupsChanged += HandleGroupsChanged;
                _session.OnGroupMembersChanged += HandleMembersChanged;
                _session.OnGroupDepositsChanged += HandleDepositsChanged;
            }

            if (View != null)
            {
                View.OnBackClicked += HandleBack;
                View.OnRecordDepositClicked += HandleRecordDeposit;
                View.OnConfirmDepositsClicked += HandleConfirmDeposits;
                View.OnInviteCodeCopied += HandleCodeCopied;
            }
        }

        private void Start()
        {
            if (_session.CurrentUser == null)
            {
                _session.LoadScene(MaynabunkScenes.Auth);
                return;
            }

            if (_session.SelectedGroup == null)
            {
                _session.LoadScene(MaynabunkScenes.SharedGroups);
                return;
            }

            if (!_session.HasLoadedGroupMembers)
                Loading?.Show("Mohon tunggu, sedang mengambil data grup...");
            else
                Loading?.Hide();

            RefreshGroup();
            View?.SetMembers(_session.SelectedGroupMembers);
            View?.SetPendingCount(_session.SelectedGroupPendingDeposits.Count);
        }

        private void OnDisable()
        {
            if (_session != null)
            {
                _session.OnGroupsChanged -= HandleGroupsChanged;
                _session.OnGroupMembersChanged -= HandleMembersChanged;
                _session.OnGroupDepositsChanged -= HandleDepositsChanged;
            }

            if (View != null)
            {
                View.OnBackClicked -= HandleBack;
                View.OnRecordDepositClicked -= HandleRecordDeposit;
                View.OnConfirmDepositsClicked -= HandleConfirmDeposits;
                View.OnInviteCodeCopied -= HandleCodeCopied;
            }
        }

        private void RefreshGroup()
        {
            if (_session.SelectedGroup == null || _session.CurrentUser == null) return;
            View?.BindGroup(_session.SelectedGroup, _session.CurrentUser.Uid);
        }

        private void HandleGroupsChanged(List<SavingsGroup> _) => RefreshGroup();

        private void HandleMembersChanged(List<GroupMember> members)
        {
            Loading?.Hide();
            View?.SetMembers(members);
        }
        private void HandleDepositsChanged(List<GroupDeposit> pending) => View?.SetPendingCount(pending.Count);
        private void HandleBack() => _session.LoadScene(MaynabunkScenes.SharedGroups);
        private void HandleRecordDeposit() => _session.LoadScene(MaynabunkScenes.GroupDeposit);
        private void HandleConfirmDeposits() => _session.LoadScene(MaynabunkScenes.ConfirmDeposits);

        private void HandleCodeCopied(string code)
        {
            Popup?.ShowAlert("Kode Undangan Disalin", $"Kode \"{code}\" siap dibagikan ke temanmu.");
        }
    }
}

