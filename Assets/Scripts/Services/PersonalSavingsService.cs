using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase.Database;
using Maynabunk.Models;
using Maynabunk.Utils;

namespace Maynabunk.Services
{
    public class PersonalSavingsService
    {
        private DatabaseReference Root => FirebaseDatabase.DefaultInstance.RootReference;

        public Action ListenGoals(
            string uid,
            Action<List<PersonalGoal>> onChanged,
            Action<string> onError)
        {
            DatabaseReference goalsRef = Root.Child("personalGoals").Child(uid);
            EventHandler<ValueChangedEventArgs> handler = (sender, args) =>
            {
                if (args.DatabaseError != null)
                {
                    onError?.Invoke(args.DatabaseError.Message);
                    return;
                }

                var list = new List<PersonalGoal>();
                if (args.Snapshot != null && args.Snapshot.Exists)
                {
                    foreach (DataSnapshot child in args.Snapshot.Children)
                    {
                        if (child.Exists)
                            list.Add(MapGoal(child));
                    }
                }

                list.Sort((a, b) => b.CreatedAtUtc.CompareTo(a.CreatedAtUtc));
                onChanged?.Invoke(list);
            };

            goalsRef.ValueChanged += handler;
            return () => goalsRef.ValueChanged -= handler;
        }

        public Action ListenDeposits(
            string uid,
            string goalId,
            Action<List<PersonalDeposit>> onChanged,
            Action<string> onError)
        {
            DatabaseReference depsRef = Root.Child("personalDeposits").Child(uid).Child(goalId);
            EventHandler<ValueChangedEventArgs> handler = (sender, args) =>
            {
                if (args.DatabaseError != null)
                {
                    onError?.Invoke(args.DatabaseError.Message);
                    return;
                }

                var list = new List<PersonalDeposit>();
                if (args.Snapshot != null && args.Snapshot.Exists)
                {
                    foreach (DataSnapshot child in args.Snapshot.Children)
                    {
                        if (child.Exists)
                            list.Add(MapDeposit(child));
                    }
                }

                list.Sort((a, b) => b.CreatedAtUtc.CompareTo(a.CreatedAtUtc));
                onChanged?.Invoke(list);
            };

            depsRef.ValueChanged += handler;
            return () => depsRef.ValueChanged -= handler;
        }

        public async Task<PersonalGoal> CreateGoalAsync(string uid, string title, long targetAmount, string imagePath)
        {
            DatabaseReference goalRef = Root.Child("personalGoals").Child(uid).Push();

            var data = new Dictionary<string, object>
            {
                { "title", title.Trim() },
                { "targetAmount", targetAmount },
                { "collectedAmount", 0L },
                { "status", "active" },
                { "imagePath", imagePath ?? string.Empty },
                { "createdAt", ServerValue.Timestamp },
                { "updatedAt", ServerValue.Timestamp }
            };

            await goalRef.SetValueAsync(data);
            AnalyticsService.LogPersonalGoalCreated(title, targetAmount);

            return new PersonalGoal
            {
                Id = goalRef.Key,
                Title = title.Trim(),
                TargetAmount = targetAmount,
                CollectedAmount = 0L,
                Status = "active",
                ImagePath = imagePath ?? string.Empty,
                CreatedAtUtc = DateTime.UtcNow,
                AchievedAtUtc = null
            };
        }

        public async Task<(PersonalGoal goal, bool justAchieved)> RecordDepositAsync(
            string uid,
            string goalId,
            long amount)
        {
            DatabaseReference goalRef = Root.Child("personalGoals").Child(uid).Child(goalId);
            DataSnapshot snap = await goalRef.GetValueAsync();
            if (!snap.Exists)
                throw new Exception("Target tabungan tidak ditemukan.");

            PersonalGoal current = MapGoal(snap);
            bool wasAchieved = current.IsAchieved;
            long newCollected = current.CollectedAmount + amount;
            bool nowAchieved = current.TargetAmount > 0 && newCollected >= current.TargetAmount;
            bool justAchieved = nowAchieved && !wasAchieved;

            string depKey = Root.Child("personalDeposits").Child(uid).Child(goalId).Push().Key;
            string dateLabel = CurrencyFormatter.FormatDateId(DateTime.UtcNow);

            var depData = new Dictionary<string, object>
            {
                { "amount", amount },
                { "dateLabel", dateLabel },
                { "createdAt", ServerValue.Timestamp }
            };

            var updates = new Dictionary<string, object>
            {
                { $"personalDeposits/{uid}/{goalId}/{depKey}", depData },
                { $"personalGoals/{uid}/{goalId}/collectedAmount", newCollected },
                { $"personalGoals/{uid}/{goalId}/status", nowAchieved ? "achieved" : "active" },
                { $"personalGoals/{uid}/{goalId}/updatedAt", ServerValue.Timestamp }
            };

            if (justAchieved)
                updates[$"personalGoals/{uid}/{goalId}/achievedAt"] = ServerValue.Timestamp;

            await Root.UpdateChildrenAsync(updates);

            current.CollectedAmount = newCollected;
            current.Status = nowAchieved ? "achieved" : "active";
            if (justAchieved)
                current.AchievedAtUtc = DateTime.UtcNow;

            AnalyticsService.LogPersonalDeposit(amount, justAchieved);
            if (justAchieved)
                AnalyticsService.LogPersonalGoalAchieved(current.Title, current.DaysElapsed);

            return (current, justAchieved);
        }

        private static PersonalGoal MapGoal(DataSnapshot doc)
        {
            return new PersonalGoal
            {
                Id = doc.Key,
                Title = GetString(doc, "title"),
                TargetAmount = GetLong(doc, "targetAmount"),
                CollectedAmount = GetLong(doc, "collectedAmount"),
                Status = GetString(doc, "status", "active"),
                ImagePath = GetString(doc, "imagePath"),
                CreatedAtUtc = GetDate(doc, "createdAt", DateTime.UtcNow),
                AchievedAtUtc = GetNullableDate(doc, "achievedAt")
            };
        }

        private static PersonalDeposit MapDeposit(DataSnapshot doc)
        {
            return new PersonalDeposit
            {
                Id = doc.Key,
                Amount = GetLong(doc, "amount"),
                DateLabel = GetString(doc, "dateLabel"),
                CreatedAtUtc = GetDate(doc, "createdAt", DateTime.UtcNow)
            };
        }

        private static string GetString(DataSnapshot doc, string key, string fallback = "")
        {
            object val = doc.Child(key).Value;
            return val != null ? val.ToString() : fallback;
        }

        private static long GetLong(DataSnapshot doc, string key)
        {
            object val = doc.Child(key).Value;
            if (val == null) return 0L;
            try
            {
                return Convert.ToInt64(val);
            }
            catch
            {
                return 0L;
            }
        }

        private static DateTime GetDate(DataSnapshot doc, string key, DateTime fallback)
        {
            DateTime? parsed = GetNullableDate(doc, key);
            return parsed ?? fallback;
        }

        private static DateTime? GetNullableDate(DataSnapshot doc, string key)
        {
            object val = doc.Child(key).Value;
            if (val == null) return null;
            try
            {
                long ms = Convert.ToInt64(val);
                return ms > 0 ? DateTimeOffset.FromUnixTimeMilliseconds(ms).UtcDateTime : (DateTime?)null;
            }
            catch
            {
                return null;
            }
        }
    }
}
