using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Maynabunk.Models;
using Maynabunk.Services;
using Maynabunk.Utils;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Maynabunk.Core
{
    public class MaynabunkSession : MonoBehaviour
    {
        public static MaynabunkSession Instance { get; private set; }

        public FirebaseBootstrap Bootstrap { get; private set; }
        public AuthService AuthService { get; private set; }
        public PersonalSavingsService PersonalService { get; private set; }
        public SharedSavingsService SharedService { get; private set; }

        public Models.UserProfile CurrentUser { get; set; }
        public List<PersonalGoal> PersonalGoals { get; private set; } = new List<PersonalGoal>();
        public PersonalGoal SelectedGoal { get; private set; }
        public List<PersonalDeposit> SelectedGoalDeposits { get; private set; } = new List<PersonalDeposit>();

        public List<SavingsGroup> MyGroups { get; private set; } = new List<SavingsGroup>();
        public SavingsGroup SelectedGroup { get; private set; }
        public List<GroupMember> SelectedGroupMembers { get; private set; } = new List<GroupMember>();
        public List<GroupDeposit> SelectedGroupDeposits { get; private set; } = new List<GroupDeposit>();
        public List<GroupDeposit> SelectedGroupPendingDeposits { get; private set; } = new List<GroupDeposit>();

        public Sprite FallbackDreamSprite { get; set; }

        public bool HasLoadedGoals { get; private set; }
        public bool HasLoadedGroups { get; private set; }
        public bool HasLoadedGoalDeposits { get; private set; }
        public bool HasLoadedGroupMembers { get; private set; }

        public event Action<bool, string> OnFirebaseReady;
        public event Action<List<PersonalGoal>> OnGoalsChanged;
        public event Action<List<PersonalDeposit>> OnGoalDepositsChanged;
        public event Action<List<SavingsGroup>> OnGroupsChanged;
        public event Action<List<GroupMember>> OnGroupMembersChanged;
        public event Action<List<GroupDeposit>> OnGroupDepositsChanged;

        private readonly ConcurrentQueue<Action> _mainThreadQueue = new ConcurrentQueue<Action>();
        private Action _unsubscribeGoals;
        private Action _unsubscribePersonalDeposits;
        private Action _unsubscribeGroups;
        private Action _unsubscribeGroupMembers;
        private Action _unsubscribeGroupDeposits;

        public static MaynabunkSession EnsureExists(Sprite fallbackDreamSprite = null)
        {
            if (Instance != null)
            {
                if (fallbackDreamSprite != null && Instance.FallbackDreamSprite == null)
                {
                    Instance.FallbackDreamSprite = fallbackDreamSprite;
                    DreamImageResolver.SetFallbackSprite(fallbackDreamSprite);
                }
                return Instance;
            }

            var existing = FindFirstObjectByType<MaynabunkSession>();
            if (existing != null)
            {
                if (fallbackDreamSprite != null)
                {
                    existing.FallbackDreamSprite = fallbackDreamSprite;
                    DreamImageResolver.SetFallbackSprite(fallbackDreamSprite);
                }
                return existing;
            }

            var go = new GameObject("MaynabunkSession");
            var session = go.AddComponent<MaynabunkSession>();
            if (fallbackDreamSprite != null)
            {
                session.FallbackDreamSprite = fallbackDreamSprite;
                DreamImageResolver.SetFallbackSprite(fallbackDreamSprite);
            }
            return session;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            AuthService = new AuthService();
            PersonalService = new PersonalSavingsService();
            SharedService = new SharedSavingsService();

            Bootstrap = GetComponent<FirebaseBootstrap>();
            if (Bootstrap == null)
                Bootstrap = gameObject.AddComponent<FirebaseBootstrap>();

            Bootstrap.OnInitialized += HandleFirebaseReady;
            Bootstrap.Initialize();
        }

        private void Update()
        {
            while (_mainThreadQueue.TryDequeue(out Action action))
                action?.Invoke();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                if (Bootstrap != null)
                    Bootstrap.OnInitialized -= HandleFirebaseReady;
                DisposeAllListeners();
                RtdbClient.ShutdownAllListeners();
                Instance = null;
            }
        }

        private void OnApplicationQuit()
        {
            DisposeAllListeners();
            RtdbClient.ShutdownAllListeners();
        }

        private void RunOnMainThread(Action action)
        {
            if (action != null)
                _mainThreadQueue.Enqueue(action);
        }

        private void HandleFirebaseReady(bool ok, string err)
        {
            OnFirebaseReady?.Invoke(ok, err);
        }

        public void LoadScene(string sceneName)
        {
            AnalyticsService.LogScreenView(sceneName);
            SceneManager.LoadScene(sceneName);
        }

        public void StartUserSession(Models.UserProfile profile)
        {
            CurrentUser = profile;
            if (CurrentUser == null) return;

            DisposeAllListeners();
            HasLoadedGoals = false;
            HasLoadedGroups = false;
            HasLoadedGoalDeposits = false;
            HasLoadedGroupMembers = false;

            _unsubscribeGoals = PersonalService.ListenGoals(
                CurrentUser.Uid,
                goals => RunOnMainThread(() =>
                {
                    HasLoadedGoals = true;
                    PersonalGoals = goals ?? new List<PersonalGoal>();
                    if (SelectedGoal != null)
                    {
                        PersonalGoal refreshed = PersonalGoals.Find(g => g.Id == SelectedGoal.Id);
                        if (refreshed != null) SelectedGoal = refreshed;
                    }
                    OnGoalsChanged?.Invoke(PersonalGoals);
                }),
                err => RunOnMainThread(() =>
                {
                    HasLoadedGoals = true;
                    Debug.LogWarning("[Maynabunk] Goals listener: " + err);
                    OnGoalsChanged?.Invoke(PersonalGoals);
                }));

            _unsubscribeGroups = SharedService.ListenMyGroups(
                CurrentUser.Uid,
                groups => RunOnMainThread(() =>
                {
                    HasLoadedGroups = true;
                    MyGroups = groups ?? new List<SavingsGroup>();
                    if (SelectedGroup != null)
                    {
                        SavingsGroup refreshed = MyGroups.Find(g => g.Id == SelectedGroup.Id);
                        if (refreshed != null) SelectedGroup = refreshed;
                    }
                    OnGroupsChanged?.Invoke(MyGroups);
                }),
                err => RunOnMainThread(() =>
                {
                    HasLoadedGroups = true;
                    Debug.LogWarning("[Maynabunk] Groups listener: " + err);
                    OnGroupsChanged?.Invoke(MyGroups);
                }));
        }

        public void SelectGoal(PersonalGoal goal)
        {
            SelectedGoal = goal;
            SelectedGoalDeposits = new List<PersonalDeposit>();
            HasLoadedGoalDeposits = false;
            ClearGoalListener();

            if (CurrentUser == null || SelectedGoal == null) return;

            _unsubscribePersonalDeposits = PersonalService.ListenDeposits(
                CurrentUser.Uid,
                SelectedGoal.Id,
                deposits => RunOnMainThread(() =>
                {
                    HasLoadedGoalDeposits = true;
                    SelectedGoalDeposits = deposits ?? new List<PersonalDeposit>();
                    OnGoalDepositsChanged?.Invoke(SelectedGoalDeposits);
                }),
                err => RunOnMainThread(() =>
                {
                    HasLoadedGoalDeposits = true;
                    Debug.LogWarning("[Maynabunk] Personal deposits listener: " + err);
                    OnGoalDepositsChanged?.Invoke(SelectedGoalDeposits);
                }));
        }

        public void UpdateSelectedGoal(PersonalGoal goal)
        {
            if (goal != null)
                SelectedGoal = goal;
        }

        public void ClearGoalListener()
        {
            _unsubscribePersonalDeposits?.Invoke();
            _unsubscribePersonalDeposits = null;
        }

        public void SelectGroup(SavingsGroup group)
        {
            SelectedGroup = group;
            SelectedGroupMembers = new List<GroupMember>();
            SelectedGroupDeposits = new List<GroupDeposit>();
            SelectedGroupPendingDeposits = new List<GroupDeposit>();
            HasLoadedGroupMembers = false;
            ClearGroupListeners();

            if (CurrentUser == null || SelectedGroup == null) return;

            _unsubscribeGroupMembers = SharedService.ListenMembers(
                SelectedGroup.Id,
                members => RunOnMainThread(() =>
                {
                    HasLoadedGroupMembers = true;
                    SelectedGroupMembers = members ?? new List<GroupMember>();
                    OnGroupMembersChanged?.Invoke(SelectedGroupMembers);
                }),
                err => RunOnMainThread(() =>
                {
                    HasLoadedGroupMembers = true;
                    Debug.LogWarning("[Maynabunk] Group members listener: " + err);
                    OnGroupMembersChanged?.Invoke(SelectedGroupMembers);
                }));

            _unsubscribeGroupDeposits = SharedService.ListenDeposits(
                SelectedGroup.Id,
                deposits => RunOnMainThread(() =>
                {
                    SelectedGroupDeposits = deposits ?? new List<GroupDeposit>();
                    SelectedGroupPendingDeposits = SelectedGroupDeposits.FindAll(d => d.IsPending);
                    OnGroupDepositsChanged?.Invoke(SelectedGroupPendingDeposits);
                }),
                err => RunOnMainThread(() => Debug.LogWarning("[Maynabunk] Group deposits listener: " + err)));
        }

        public void ClearGroupListeners()
        {
            _unsubscribeGroupMembers?.Invoke();
            _unsubscribeGroupMembers = null;
            _unsubscribeGroupDeposits?.Invoke();
            _unsubscribeGroupDeposits = null;
        }

        public void SignOutAndReset()
        {
            DisposeAllListeners();
            AuthService?.SignOut();
            CurrentUser = null;
            HasLoadedGoals = false;
            HasLoadedGroups = false;
            HasLoadedGoalDeposits = false;
            HasLoadedGroupMembers = false;
            PersonalGoals.Clear();
            MyGroups.Clear();
            SelectedGoal = null;
            SelectedGroup = null;
            SelectedGoalDeposits.Clear();
            SelectedGroupMembers.Clear();
            SelectedGroupDeposits.Clear();
            SelectedGroupPendingDeposits.Clear();
            LoadScene(MaynabunkScenes.Auth);
        }

        private void DisposeAllListeners()
        {
            _unsubscribeGoals?.Invoke();
            _unsubscribeGoals = null;
            _unsubscribeGroups?.Invoke();
            _unsubscribeGroups = null;
            ClearGoalListener();
            ClearGroupListeners();
        }
    }
}
