using System;
using System.Collections.Generic;
using Firebase.Firestore;
using Maynabunk.Models;
using Maynabunk.Services;
using Maynabunk.Utils;
using UnityEngine;

namespace Maynabunk.UI
{
    public class MaynabunkAppController : MonoBehaviour
    {
        [Header("Core")]
        public FirebaseBootstrap Bootstrap;
        public Sprite FallbackDreamSprite;

        [Header("12 Screens")]
        public AuthView AuthScreen;
        public HomeHubView HomeHubScreen;
        public PersonalListView PersonalListScreen;
        public CreateDreamView CreateDreamScreen;
        public PersonalDetailView PersonalDetailScreen;
        public RecordPersonalDepositView RecordPersonalDepositScreen;
        public GoalAchievedView GoalAchievedScreen;
        public SharedGroupsView SharedGroupsScreen;
        public CreateOrJoinGroupView CreateOrJoinGroupScreen;
        public GroupDetailView GroupDetailScreen;
        public GroupDepositView GroupDepositScreen;
        public ConfirmDepositsView ConfirmDepositsScreen;

        private readonly AuthService _authService = new AuthService();
        private readonly PersonalSavingsService _personalService = new PersonalSavingsService();
        private readonly SharedSavingsService _sharedService = new SharedSavingsService();

        private Models.UserProfile _currentUser;
        private List<PersonalGoal> _personalGoals = new List<PersonalGoal>();
        private PersonalGoal _selectedGoal;
        private List<SavingsGroup> _myGroups = new List<SavingsGroup>();
        private SavingsGroup _selectedGroup;
        private List<GroupDeposit> _selectedGroupPending = new List<GroupDeposit>();

        private ListenerRegistration _goalsListener;
        private ListenerRegistration _personalDepositsListener;
        private ListenerRegistration _groupsListener;
        private ListenerRegistration _groupMembersListener;
        private ListenerRegistration _groupDepositsListener;

        private void Awake()
        {
            if (FallbackDreamSprite != null)
                DreamImageResolver.SetFallbackSprite(FallbackDreamSprite);

            if (PersonalListScreen != null)
                PersonalListScreen.ConfigureSpriteResolver(DreamImageResolver.Resolve);

            WireScreenEvents();
            ShowOnly(AuthScreen != null ? AuthScreen.gameObject : null, "Auth");
        }

        private void Start()
        {
            if (Bootstrap != null)
            {
                Bootstrap.OnInitialized += HandleFirebaseReady;
                Bootstrap.Initialize();
            }
        }

        private void OnDestroy()
        {
            if (Bootstrap != null)
                Bootstrap.OnInitialized -= HandleFirebaseReady;
            DisposeAllListeners();
        }

        private void WireScreenEvents()
        {
            if (AuthScreen != null)
            {
                AuthScreen.OnLoginRequested += HandleLogin;
                AuthScreen.OnRegisterRequested += HandleRegister;
                AuthScreen.OnForgotPasswordRequested += HandleForgotPassword;
            }

            if (HomeHubScreen != null)
            {
                HomeHubScreen.OnPersonalSavingsClicked += OpenPersonalList;
                HomeHubScreen.OnSharedSavingsClicked += OpenSharedGroups;
                HomeHubScreen.OnLogoutClicked += HandleLogout;
            }

            if (PersonalListScreen != null)
            {
                PersonalListScreen.OnBackClicked += OpenHomeHub;
                PersonalListScreen.OnAddTargetClicked += OpenCreateDream;
                PersonalListScreen.OnGoalSelected += OpenPersonalDetail;
            }

            if (CreateDreamScreen != null)
            {
                CreateDreamScreen.OnBackClicked += OpenPersonalList;
                CreateDreamScreen.OnCreateDreamRequested += HandleCreateDream;
            }

            if (PersonalDetailScreen != null)
            {
                PersonalDetailScreen.OnBackClicked += OpenPersonalList;
                PersonalDetailScreen.OnRecordDepositClicked += OpenRecordPersonalDeposit;
            }

            if (RecordPersonalDepositScreen != null)
            {
                RecordPersonalDepositScreen.OnBackClicked += () =>
                {
                    if (_selectedGoal != null) OpenPersonalDetail(_selectedGoal);
                    else OpenPersonalList();
                };
                RecordPersonalDepositScreen.OnSaveDepositRequested += HandleSavePersonalDeposit;
            }

            if (GoalAchievedScreen != null)
            {
                GoalAchievedScreen.OnCreateNewTargetClicked += OpenCreateDream;
                GoalAchievedScreen.OnBackToListClicked += OpenPersonalList;
            }

            if (SharedGroupsScreen != null)
            {
                SharedGroupsScreen.OnBackClicked += OpenHomeHub;
                SharedGroupsScreen.OnCreateGroupClicked += OpenCreateOrJoinGroup;
                SharedGroupsScreen.OnJoinGroupClicked += OpenCreateOrJoinGroup;
                SharedGroupsScreen.OnGroupSelected += OpenGroupDetail;
            }

            if (CreateOrJoinGroupScreen != null)
            {
                CreateOrJoinGroupScreen.OnBackClicked += OpenSharedGroups;
                CreateOrJoinGroupScreen.OnCreateGroupRequested += HandleCreateGroup;
                CreateOrJoinGroupScreen.OnJoinGroupRequested += HandleJoinGroup;
            }

            if (GroupDetailScreen != null)
            {
                GroupDetailScreen.OnBackClicked += OpenSharedGroups;
                GroupDetailScreen.OnRecordDepositClicked += OpenGroupDeposit;
                GroupDetailScreen.OnConfirmDepositsClicked += OpenConfirmDeposits;
            }

            if (GroupDepositScreen != null)
            {
                GroupDepositScreen.OnBackClicked += () =>
                {
                    if (_selectedGroup != null) OpenGroupDetail(_selectedGroup);
                    else OpenSharedGroups();
                };
                GroupDepositScreen.OnSubmitDepositRequested += HandleSubmitGroupDeposit;
            }

            if (ConfirmDepositsScreen != null)
            {
                ConfirmDepositsScreen.OnBackClicked += () =>
                {
                    if (_selectedGroup != null) OpenGroupDetail(_selectedGroup);
                    else OpenSharedGroups();
                };
                ConfirmDepositsScreen.OnDepositDecision += HandleReviewGroupDeposit;
            }
        }

        private async void HandleFirebaseReady(bool ok, string error)
        {
            if (!ok)
            {
                AuthScreen?.SetStatus(error, true);
                return;
            }

            if (_authService.CurrentUser != null)
            {
                try
                {
                    _currentUser = await _authService.FetchUserProfileAsync(_authService.CurrentUser);
                    StartUserSession();
                }
                catch
                {
                    AuthScreen?.ResetForm();
                }
            }
        }

        private async void HandleLogin(string email, string password)
        {
            if (Bootstrap != null && !Bootstrap.IsReady)
            {
                AuthScreen?.SetStatus(Bootstrap.LastError, true);
                return;
            }

            AuthScreen?.SetBusy(true);
            AuthScreen?.SetStatus("Sedang masuk...", false);

            try
            {
                _currentUser = await _authService.SignInAsync(email, password);
                AuthScreen?.SetBusy(false);
                StartUserSession();
            }
            catch (Exception ex)
            {
                AuthScreen?.SetBusy(false);
                AuthScreen?.SetStatus(ex.Message, true);
            }
        }

        private async void HandleRegister(string email, string password, string displayName)
        {
            if (Bootstrap != null && !Bootstrap.IsReady)
            {
                AuthScreen?.SetStatus(Bootstrap.LastError, true);
                return;
            }

            AuthScreen?.SetBusy(true);
            AuthScreen?.SetStatus("Membuat akun...", false);

            try
            {
                _currentUser = await _authService.RegisterAsync(email, password, displayName);
                AuthScreen?.SetBusy(false);
                StartUserSession();
            }
            catch (Exception ex)
            {
                AuthScreen?.SetBusy(false);
                AuthScreen?.SetStatus(ex.Message, true);
            }
        }

        private async void HandleForgotPassword(string email)
        {
            AuthScreen?.SetBusy(true);
            try
            {
                await _authService.SendPasswordResetAsync(email);
                AuthScreen?.SetBusy(false);
                AuthScreen?.SetStatus($"Tautan reset kata sandi dikirim ke {email}.", false);
            }
            catch (Exception ex)
            {
                AuthScreen?.SetBusy(false);
                AuthScreen?.SetStatus(ex.Message, true);
            }
        }

        private void HandleLogout()
        {
            DisposeAllListeners();
            _authService.SignOut();
            _currentUser = null;
            _personalGoals.Clear();
            _myGroups.Clear();
            _selectedGoal = null;
            _selectedGroup = null;
            AuthScreen?.ResetForm();
            ShowOnly(AuthScreen != null ? AuthScreen.gameObject : null, "Auth");
        }

        private void StartUserSession()
        {
            if (_currentUser == null) return;

            DisposeAllListeners();
            _goalsListener = _personalService.ListenGoals(
                _currentUser.Uid,
                goals =>
                {
                    _personalGoals = goals;
                    PersonalListScreen?.SetGoals(_personalGoals);

                    if (_selectedGoal != null)
                    {
                        PersonalGoal refreshed = _personalGoals.Find(g => g.Id == _selectedGoal.Id);
                        if (refreshed != null)
                        {
                            _selectedGoal = refreshed;
                            PersonalDetailScreen?.BindGoal(_selectedGoal, DreamImageResolver.Resolve(_selectedGoal.ImagePath));
                        }
                    }
                },
                err => Debug.LogWarning("[Maynabunk] Goals listener: " + err));

            _groupsListener = _sharedService.ListenMyGroups(
                _currentUser.Uid,
                groups =>
                {
                    _myGroups = groups;
                    SharedGroupsScreen?.SetGroups(_myGroups, _currentUser.Uid);

                    if (_selectedGroup != null)
                    {
                        SavingsGroup refreshed = _myGroups.Find(g => g.Id == _selectedGroup.Id);
                        if (refreshed != null)
                        {
                            _selectedGroup = refreshed;
                            GroupDetailScreen?.BindGroup(_selectedGroup, _currentUser.Uid);
                        }
                    }
                },
                err => Debug.LogWarning("[Maynabunk] Groups listener: " + err));

            OpenHomeHub();
        }

        private void OpenHomeHub()
        {
            HomeHubScreen?.SetUserName(_currentUser != null ? _currentUser.DisplayName : "Penabung");
            ShowOnly(HomeHubScreen != null ? HomeHubScreen.gameObject : null, "HomeHub");
        }

        private void OpenPersonalList()
        {
            DisposePersonalDepositListener();
            PersonalListScreen?.SetGoals(_personalGoals);
            ShowOnly(PersonalListScreen != null ? PersonalListScreen.gameObject : null, "PersonalList");
        }

        private void OpenCreateDream()
        {
            CreateDreamScreen?.ResetForm();
            ShowOnly(CreateDreamScreen != null ? CreateDreamScreen.gameObject : null, "CreateDream");
        }

        private async void HandleCreateDream(string title, long targetAmount, string imagePath)
        {
            if (_currentUser == null) return;

            CreateDreamScreen?.SetBusy(true);
            try
            {
                PersonalGoal created = await _personalService.CreateGoalAsync(_currentUser.Uid, title, targetAmount, imagePath);
                CreateDreamScreen?.SetBusy(false);
                OpenPersonalDetail(created);
            }
            catch (Exception ex)
            {
                CreateDreamScreen?.SetBusy(false);
                CreateDreamScreen?.SetError(ex.Message);
            }
        }

        private void OpenPersonalDetail(PersonalGoal goal)
        {
            _selectedGoal = goal;
            if (_selectedGoal == null) return;

            PersonalDetailScreen?.BindGoal(_selectedGoal, DreamImageResolver.Resolve(_selectedGoal.ImagePath));
            ShowOnly(PersonalDetailScreen != null ? PersonalDetailScreen.gameObject : null, "PersonalDetail");

            DisposePersonalDepositListener();
            if (_currentUser != null)
            {
                _personalDepositsListener = _personalService.ListenDeposits(
                    _currentUser.Uid,
                    _selectedGoal.Id,
                    deposits => PersonalDetailScreen?.SetDeposits(deposits),
                    err => Debug.LogWarning("[Maynabunk] Personal deposits listener: " + err));
            }
        }

        private void OpenRecordPersonalDeposit()
        {
            if (_selectedGoal == null) return;
            RecordPersonalDepositScreen?.OpenForGoal(_selectedGoal);
            ShowOnly(RecordPersonalDepositScreen != null ? RecordPersonalDepositScreen.gameObject : null, "RecordPersonalDeposit");
        }

        private async void HandleSavePersonalDeposit(long amount)
        {
            if (_currentUser == null || _selectedGoal == null) return;

            RecordPersonalDepositScreen?.SetBusy(true);
            try
            {
                var (updatedGoal, justAchieved) = await _personalService.RecordDepositAsync(
                    _currentUser.Uid,
                    _selectedGoal.Id,
                    amount);

                RecordPersonalDepositScreen?.SetBusy(false);
                if (updatedGoal != null)
                    _selectedGoal = updatedGoal;

                if (justAchieved && _selectedGoal != null)
                {
                    GoalAchievedScreen?.Bind(_selectedGoal, DreamImageResolver.Resolve(_selectedGoal.ImagePath));
                    ShowOnly(GoalAchievedScreen != null ? GoalAchievedScreen.gameObject : null, "GoalAchieved");
                }
                else
                {
                    OpenPersonalDetail(_selectedGoal);
                }
            }
            catch (Exception ex)
            {
                RecordPersonalDepositScreen?.SetBusy(false);
                RecordPersonalDepositScreen?.SetError(ex.Message);
            }
        }

        private void OpenSharedGroups()
        {
            DisposeGroupDetailListeners();
            if (_currentUser != null)
                SharedGroupsScreen?.SetGroups(_myGroups, _currentUser.Uid);
            ShowOnly(SharedGroupsScreen != null ? SharedGroupsScreen.gameObject : null, "SharedGroups");
        }

        private void OpenCreateOrJoinGroup()
        {
            CreateOrJoinGroupScreen?.ResetForm();
            ShowOnly(CreateOrJoinGroupScreen != null ? CreateOrJoinGroupScreen.gameObject : null, "CreateOrJoinGroup");
        }

        private async void HandleCreateGroup(string name, long targetAmount, string deadline)
        {
            if (_currentUser == null) return;

            CreateOrJoinGroupScreen?.SetBusy(true);
            try
            {
                SavingsGroup group = await _sharedService.CreateGroupAsync(
                    _currentUser.Uid,
                    _currentUser.DisplayName,
                    name,
                    targetAmount,
                    deadline);

                CreateOrJoinGroupScreen?.SetBusy(false);
                OpenGroupDetail(group);
            }
            catch (Exception ex)
            {
                CreateOrJoinGroupScreen?.SetBusy(false);
                CreateOrJoinGroupScreen?.SetStatus(ex.Message, true);
            }
        }

        private async void HandleJoinGroup(string inviteCode)
        {
            if (_currentUser == null) return;

            CreateOrJoinGroupScreen?.SetBusy(true);
            try
            {
                SavingsGroup group = await _sharedService.JoinGroupByCodeAsync(
                    _currentUser.Uid,
                    _currentUser.DisplayName,
                    inviteCode);

                CreateOrJoinGroupScreen?.SetBusy(false);
                OpenGroupDetail(group);
            }
            catch (Exception ex)
            {
                CreateOrJoinGroupScreen?.SetBusy(false);
                CreateOrJoinGroupScreen?.SetStatus(ex.Message, true);
            }
        }

        private void OpenGroupDetail(SavingsGroup group)
        {
            _selectedGroup = group;
            if (_selectedGroup == null || _currentUser == null) return;

            GroupDetailScreen?.BindGroup(_selectedGroup, _currentUser.Uid);
            GroupDetailScreen?.SetPendingCount(_selectedGroupPending.Count);
            ShowOnly(GroupDetailScreen != null ? GroupDetailScreen.gameObject : null, "GroupDetail");

            DisposeGroupDetailListeners();
            _groupMembersListener = _sharedService.ListenMembers(
                _selectedGroup.Id,
                members => GroupDetailScreen?.SetMembers(members),
                err => Debug.LogWarning("[Maynabunk] Group members listener: " + err));

            _groupDepositsListener = _sharedService.ListenDeposits(
                _selectedGroup.Id,
                deposits =>
                {
                    _selectedGroupPending = deposits.FindAll(d => d.IsPending);
                    GroupDetailScreen?.SetPendingCount(_selectedGroupPending.Count);
                    ConfirmDepositsScreen?.SetPendingDeposits(_selectedGroupPending);
                },
                err => Debug.LogWarning("[Maynabunk] Group deposits listener: " + err));
        }

        private void OpenGroupDeposit()
        {
            if (_selectedGroup == null || _currentUser == null) return;
            GroupDepositScreen?.OpenForGroup(_selectedGroup, _currentUser.Uid);
            ShowOnly(GroupDepositScreen != null ? GroupDepositScreen.gameObject : null, "GroupDeposit");
        }

        private async void HandleSubmitGroupDeposit(long amount, string note)
        {
            if (_selectedGroup == null || _currentUser == null) return;

            GroupDepositScreen?.SetBusy(true);
            try
            {
                await _sharedService.SubmitDepositAsync(
                    _selectedGroup,
                    _currentUser.Uid,
                    _currentUser.DisplayName,
                    amount,
                    note);

                GroupDepositScreen?.SetBusy(false);
                OpenGroupDetail(_selectedGroup);
            }
            catch (Exception ex)
            {
                GroupDepositScreen?.SetBusy(false);
                GroupDepositScreen?.SetError(ex.Message);
            }
        }

        private void OpenConfirmDeposits()
        {
            if (_selectedGroup == null) return;
            ConfirmDepositsScreen?.BindGroupName(_selectedGroup.Name);
            ConfirmDepositsScreen?.SetPendingDeposits(_selectedGroupPending);
            ShowOnly(ConfirmDepositsScreen != null ? ConfirmDepositsScreen.gameObject : null, "ConfirmDeposits");
        }

        private async void HandleReviewGroupDeposit(GroupDeposit deposit, bool approve)
        {
            if (_selectedGroup == null || _currentUser == null) return;

            try
            {
                await _sharedService.ReviewDepositAsync(_selectedGroup.Id, deposit, _currentUser.Uid, approve);
                ConfirmDepositsScreen?.SetStatus(
                    approve ? "Setoran dikonfirmasi." : "Setoran ditolak.",
                    false);
            }
            catch (Exception ex)
            {
                ConfirmDepositsScreen?.SetStatus(ex.Message, true);
                ConfirmDepositsScreen?.SetPendingDeposits(_selectedGroupPending);
            }
        }

        private void ShowOnly(GameObject target, string screenName)
        {
            GameObject[] all = new[]
            {
                AuthScreen != null ? AuthScreen.gameObject : null,
                HomeHubScreen != null ? HomeHubScreen.gameObject : null,
                PersonalListScreen != null ? PersonalListScreen.gameObject : null,
                CreateDreamScreen != null ? CreateDreamScreen.gameObject : null,
                PersonalDetailScreen != null ? PersonalDetailScreen.gameObject : null,
                RecordPersonalDepositScreen != null ? RecordPersonalDepositScreen.gameObject : null,
                GoalAchievedScreen != null ? GoalAchievedScreen.gameObject : null,
                SharedGroupsScreen != null ? SharedGroupsScreen.gameObject : null,
                CreateOrJoinGroupScreen != null ? CreateOrJoinGroupScreen.gameObject : null,
                GroupDetailScreen != null ? GroupDetailScreen.gameObject : null,
                GroupDepositScreen != null ? GroupDepositScreen.gameObject : null,
                ConfirmDepositsScreen != null ? ConfirmDepositsScreen.gameObject : null
            };

            for (int i = 0; i < all.Length; i++)
            {
                if (all[i] != null)
                    all[i].SetActive(all[i] == target);
            }

            AnalyticsService.LogScreenView(screenName);
        }

        private void DisposePersonalDepositListener()
        {
            _personalDepositsListener?.Stop();
            _personalDepositsListener = null;
        }

        private void DisposeGroupDetailListeners()
        {
            _groupMembersListener?.Stop();
            _groupMembersListener = null;
            _groupDepositsListener?.Stop();
            _groupDepositsListener = null;
            _selectedGroupPending.Clear();
        }

        private void DisposeAllListeners()
        {
            _goalsListener?.Stop();
            _goalsListener = null;
            _groupsListener?.Stop();
            _groupsListener = null;
            DisposePersonalDepositListener();
            DisposeGroupDetailListeners();
        }
    }
}
