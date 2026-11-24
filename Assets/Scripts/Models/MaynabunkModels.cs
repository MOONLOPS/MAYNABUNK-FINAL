using System;
using System.Collections.Generic;

namespace Maynabunk.Models
{
    [Serializable]
    public class UserProfile
    {
        public string Uid;
        public string Email;
        public string DisplayName;
        public DateTime CreatedAtUtc;
    }

    [Serializable]
    public class PersonalGoal
    {
        public string Id;
        public string Title;
        public long TargetAmount;
        public long CollectedAmount;
        public string Status; // "active" or "achieved"
        public string ImagePath;
        public DateTime CreatedAtUtc;
        public DateTime? AchievedAtUtc;

        public bool IsAchieved =>
            string.Equals(Status, "achieved", StringComparison.OrdinalIgnoreCase) ||
            (TargetAmount > 0 && CollectedAmount >= TargetAmount);

        public float Progress =>
            TargetAmount <= 0 ? 0f : Math.Min(1f, Math.Max(0f, (float)CollectedAmount / TargetAmount));

        public int ProgressPercent => (int)Math.Round(Progress * 100f);

        public long RemainingAmount => Math.Max(0L, TargetAmount - CollectedAmount);

        public int DaysElapsed
        {
            get
            {
                DateTime end = AchievedAtUtc ?? DateTime.UtcNow;
                int days = (int)Math.Floor((end.Date - CreatedAtUtc.Date).TotalDays) + 1;
                return Math.Max(1, days);
            }
        }
    }

    [Serializable]
    public class PersonalDeposit
    {
        public string Id;
        public long Amount;
        public string DateLabel;
        public DateTime CreatedAtUtc;
    }

    [Serializable]
    public class SavingsGroup
    {
        public string Id;
        public string Name;
        public string InviteCode;
        public string AdminId;
        public long TargetAmount;
        public long CollectedAmount;
        public string Deadline;
        public List<string> MemberIds = new List<string>();
        public int MemberCount;
        public DateTime CreatedAtUtc;

        public float Progress =>
            TargetAmount <= 0 ? 0f : Math.Min(1f, Math.Max(0f, (float)CollectedAmount / TargetAmount));

        public int ProgressPercent => (int)Math.Round(Progress * 100f);

        public bool IsAdmin(string uid) =>
            !string.IsNullOrEmpty(uid) && string.Equals(AdminId, uid, StringComparison.Ordinal);
    }

    [Serializable]
    public class GroupMember
    {
        public string Uid;
        public string DisplayName;
        public string Role; // "admin" or "member"
        public long TotalConfirmed;
        public int PendingCount;
        public DateTime JoinedAtUtc;

        public bool IsAdmin => string.Equals(Role, "admin", StringComparison.OrdinalIgnoreCase);
        public bool HasPending => PendingCount > 0;
    }

    [Serializable]
    public class GroupDeposit
    {
        public string Id;
        public string MemberId;
        public string MemberName;
        public long Amount;
        public string Note;
        public string Status; // "pending", "confirmed", "rejected"
        public DateTime CreatedAtUtc;

        public bool IsPending => string.Equals(Status, "pending", StringComparison.OrdinalIgnoreCase);
    }
}
