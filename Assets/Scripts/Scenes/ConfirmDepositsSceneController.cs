using System;
using System.Collections.Generic;
using Maynabunk.Core;
using Maynabunk.Models;
using Maynabunk.UI;
using Maynabunk.Utils;
using UnityEngine;

namespace Maynabunk.Scenes
{
    public class ConfirmDepositsSceneController : MonoBehaviour
    {
        public ConfirmDepositsView View;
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
                _session.OnGroupDepositsChanged += HandleDepositsChanged;

            if (View != null)
            {
                View.OnBackClicked += HandleBack;
                View.OnDepositDecision += HandleDecisionRequested;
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

            View?.BindGroupName(_session.SelectedGroup.Name);
            View?.SetPendingDeposits(_session.SelectedGroupPendingDeposits);
        }

        private void OnDisable()
        {
            if (_session != null)
                _session.OnGroupDepositsChanged -= HandleDepositsChanged;

            if (View != null)
            {
                View.OnBackClicked -= HandleBack;
                View.OnDepositDecision -= HandleDecisionRequested;
            }
        }

        private void HandleDepositsChanged(List<GroupDeposit> pending)
        {
            View?.SetPendingDeposits(pending);
        }

        private void HandleBack() => _session.LoadScene(MaynabunkScenes.GroupDetail);

        private void HandleDecisionRequested(GroupDeposit deposit, bool approve)
        {
            if (Popup != null)
            {
                string actionWord = approve ? "Konfirmasi" : "Tolak";
                Popup.ShowConfirm(
                    $"{actionWord} Setoran?",
                    $"{actionWord} setoran sebesar {CurrencyFormatter.FormatRupiah(deposit.Amount)} dari {deposit.MemberName}?",
                    actionWord,
                    "Batal",
                    () => ExecuteDecision(deposit, approve),
                    () => View?.SetPendingDeposits(_session.SelectedGroupPendingDeposits));
            }
            else
            {
                ExecuteDecision(deposit, approve);
            }
        }

        private async void ExecuteDecision(GroupDeposit deposit, bool approve)
        {
            if (_session.SelectedGroup == null || _session.CurrentUser == null) return;

            Loading?.Show("Mohon tunggu, memproses setoran...");
            try
            {
                await _session.SharedService.ReviewDepositAsync(
                    _session.SelectedGroup.Id,
                    deposit,
                    _session.CurrentUser.Uid,
                    approve);

                Loading?.Hide();
                View?.SetStatus(approve ? "Setoran dikonfirmasi." : "Setoran ditolak.", false);
            }
            catch (Exception ex)
            {
                Loading?.Hide();
                View?.SetStatus(ex.Message, true);
                View?.SetPendingDeposits(_session.SelectedGroupPendingDeposits);
                Popup?.ShowAlert("Gagal Memproses", ex.Message);
            }
        }
    }
}

