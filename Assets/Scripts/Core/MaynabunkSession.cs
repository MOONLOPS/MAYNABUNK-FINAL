using System;
using System.Collections.Generic;
using Firebase.Firestore;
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

        public event Action<bool, string> OnFirebaseReady;
        public event Action<List<PersonalGoal>> OnGoalsChanged;
        public event Action<List<PersonalDeposit>> OnGoalDepositsChanged;
        public event Action<List<SavingsGroup>> OnGroupsChanged;
        public event Action<List<GroupMember>> OnGroupMembersChanged;
        public event Action<List<GroupDeposit>> OnGroupDepositsChanged;

        private ListenerRegistration _goalsListener;
        private ListenerRegistration _personalDepositsListener;
        private ListenerRegistration _groupsListener;
        private ListenerRegistration _groupMembersListener;
        private ListenerRegistration _groupDepositsListener;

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

        private void OnDestroy()
        {
            if (Instance == this)
            {
                if (Bootstrap != null)
                    Bootstrap.OnInitialized -= HandleFirebaseReady;
                DisposeAllListeners();
                Instance = null;
            }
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

            _goalsListener = PersonalService.ListenGoals(
                CurrentUser.Uid,
                goals =>
                {
                    PersonalGoals = goals ?? new List<PersonalGoal>();
                    if (SelectedGoal != null)
                    {
                        PersonalGoal refreshed = PersonalGoals.Find(g => g.Id == SelectedGoal.Id);
                        if (refreshed != null) SelectedGoal = refreshed;
                    }
                    OnGoalsChanged?.Invoke(PersonalGoals);
                },
                err => Debug.LogWarning("[Maynabunk] Goals listener: " + err));

            _groupsListener = SharedService.ListenMyGroups(
                CurrentUser.Uid,
                groups =>
                {
                    MyGroups = groups ?? new List<SavingsGroup>();
                    if (SelectedGroup != null)
                    {
                        SavingsGroup refreshed = MyGroups.Find(g => g.Id == SelectedGroup.Id);
                        if (refreshed != null) SelectedGroup = refreshed;
                    }
                    OnGroupsChanged?.Invoke(MyGroups);
                },
                err => Debug.LogWarning("[Maynabunk] Groups listener: " + err));
        }

        public void SelectGoal(PersonalGoal goal)
        {
            SelectedGoal = goal;
            SelectedGoalDeposits = new List<PersonalDeposit>();
            ClearGoalListener();

            if (CurrentUser == null || SelectedGoal == null) return;

            _personalDepositsListener = PersonalService.ListenDeposits(
                CurrentUser.Uid,
                SelectedGoal.Id,
                deposits =>
                {
                    SelectedGoalDeposits = deposits ?? new List<PersonalDeposit>();
                    OnGoalDepositsChanged?.Invoke(SelectedGoalDeposits);
                },
                err => Debug.LogWarning("[Maynabunk] Personal deposits listener: " + err));
        }

        public void UpdateSelectedGoal(PersonalGoal goal)
        {
            if (goal != null)
                SelectedGoal = goal;
        }

        public void ClearGoalListener()
        {
            _personalDepositsListener?.Stop();
            _personalDepositsListener = null;
        }

        public void SelectGroup(SavingsGroup group)
        {
            SelectedGroup = group;
            SelectedGroupMembers = new List<GroupMember>();
            SelectedGroupDeposits = new List<GroupDeposit>();
            SelectedGroupPendingDeposits = new List<GroupDeposit>();
            ClearGroupListeners();

            if (CurrentUser == null || SelectedGroup == null) return;

            _groupMembersListener = SharedService.ListenMembers(
                SelectedGroup.Id,
                members =>
                {
                    SelectedGroupMembers = members ?? new List<GroupMember>();
                    OnGroupMembersChanged?.Invoke(SelectedGroupMembers);
                },
                err => Debug.LogWarning("[Maynabunk] Group members listener: " + err));

            _groupDepositsListener = SharedService.ListenDeposits(
                SelectedGroup.Id,
                deposits =>
                {
                    SelectedGroupDeposits = deposits ?? new List<GroupDeposit>();
                    SelectedGroupPendingDeposits = SelectedGroupDeposits.FindAll(d => d.IsPending);
                    OnGroupDepositsChanged?.Invoke(SelectedGroupPendingDeposits);
                },
                err => Debug.LogWarning("[Maynabunk] Group deposits listener: " + err));
        }

        public void ClearGroupListeners()
        {
            _groupMembersListener?.Stop();
            _groupMembersListener = null;
            _groupDepositsListener?.Stop();
            _groupDepositsListener = null;
        }

        public void SignOutAndReset()
        {
            DisposeAllListeners();
            AuthService?.SignOut();
            CurrentUser = null;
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
            _goalsListener?.Stop();
            _goalsListener = null;
            _groupsListener?.Stop();
            _groupsListener = null;
            ClearGoalListener();
            ClearGroupListeners();
        }
    }
}

