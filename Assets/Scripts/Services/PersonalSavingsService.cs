using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Maynabunk.Models;
using Maynabunk.Utils;

namespace Maynabunk.Services
{
    public class PersonalSavingsService
    {
        public Action ListenGoals(
            string uid,
            Action<List<PersonalGoal>> onChanged,
            Action<string> onError)
        {
            return RtdbClient.Listen($"personalGoals/{uid}", raw =>
            {
                var list = new List<PersonalGoal>();
                Dictionary<string, object> map = RtdbClient.AsDict(raw);
                if (map != null)
                {
                    foreach (KeyValuePair<string, object> kv in map)
                    {
                        Dictionary<string, object> item = RtdbClient.AsDict(kv.Value);
                        if (item != null)
                            list.Add(MapGoal(kv.Key, item));
                    }
                }

                list.Sort((a, b) => b.CreatedAtUtc.CompareTo(a.CreatedAtUtc));
                onChanged?.Invoke(list);
            }, onError);
        }

        public Action ListenDeposits(
            string uid,
            string goalId,
            Action<List<PersonalDeposit>> onChanged,
            Action<string> onError)
        {
            return RtdbClient.Listen($"personalDeposits/{uid}/{goalId}", raw =>
            {
                var list = new List<PersonalDeposit>();
                Dictionary<string, object> map = RtdbClient.AsDict(raw);
                if (map != null)
                {
                    foreach (KeyValuePair<string, object> kv in map)
                    {
                        Dictionary<string, object> item = RtdbClient.AsDict(kv.Value);
                        if (item != null)
                            list.Add(MapDeposit(kv.Key, item));
                    }
                }

                list.Sort((a, b) => b.CreatedAtUtc.CompareTo(a.CreatedAtUtc));
                onChanged?.Invoke(list);
            }, onError);
        }

        public async Task<PersonalGoal> CreateGoalAsync(string uid, string title, long targetAmount, string imagePath)
        {
            string goalKey = RtdbClient.GeneratePushKey();

            var data = new Dictionary<string, object>
            {
                { "title", title.Trim() },
                { "targetAmount", targetAmount },
                { "collectedAmount", 0L },
                { "status", "active" },
                { "imagePath", imagePath ?? string.Empty },
                { "createdAt", RtdbClient.ServerTimestamp },
                { "updatedAt", RtdbClient.ServerTimestamp }
            };

            await RtdbClient.SetAsync($"personalGoals/{uid}/{goalKey}", data);
            AnalyticsService.LogPersonalGoalCreated(title, targetAmount);

            return new PersonalGoal
            {
                Id = goalKey,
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
            Dictionary<string, object> goalDict = RtdbClient.AsDict(await RtdbClient.GetAsync($"personalGoals/{uid}/{goalId}"));
            if (goalDict == null)
                throw new Exception("Target tabungan tidak ditemukan.");

            PersonalGoal current = MapGoal(goalId, goalDict);
            bool wasAchieved = current.IsAchieved;
            long newCollected = current.CollectedAmount + amount;
            bool nowAchieved = current.TargetAmount > 0 && newCollected >= current.TargetAmount;
            bool justAchieved = nowAchieved && !wasAchieved;

            string depKey = RtdbClient.GeneratePushKey();
            string dateLabel = CurrencyFormatter.FormatDateId(DateTime.UtcNow);

            var depData = new Dictionary<string, object>
            {
                { "amount", amount },
                { "dateLabel", dateLabel },
                { "createdAt", RtdbClient.ServerTimestamp }
            };

            var updates = new Dictionary<string, object>
            {
                { $"personalDeposits/{uid}/{goalId}/{depKey}", depData },
                { $"personalGoals/{uid}/{goalId}/collectedAmount", newCollected },
                { $"personalGoals/{uid}/{goalId}/status", nowAchieved ? "achieved" : "active" },
                { $"personalGoals/{uid}/{goalId}/updatedAt", RtdbClient.ServerTimestamp }
            };

            if (justAchieved)
                updates[$"personalGoals/{uid}/{goalId}/achievedAt"] = RtdbClient.ServerTimestamp;

            await RtdbClient.UpdateAsync(string.Empty, updates);

            current.CollectedAmount = newCollected;
            current.Status = nowAchieved ? "achieved" : "active";
            if (justAchieved)
                current.AchievedAtUtc = DateTime.UtcNow;

            AnalyticsService.LogPersonalDeposit(amount, justAchieved);
            if (justAchieved)
                AnalyticsService.LogPersonalGoalAchieved(current.Title, current.DaysElapsed);

            return (current, justAchieved);
        }

        private static PersonalGoal MapGoal(string id, IDictionary<string, object> doc)
        {
            return new PersonalGoal
            {
                Id = id,
                Title = RtdbClient.GetString(doc, "title"),
                TargetAmount = RtdbClient.GetLong(doc, "targetAmount"),
                CollectedAmount = RtdbClient.GetLong(doc, "collectedAmount"),
                Status = RtdbClient.GetString(doc, "status", "active"),
                ImagePath = RtdbClient.GetString(doc, "imagePath"),
                CreatedAtUtc = RtdbClient.GetDate(doc, "createdAt", DateTime.UtcNow),
                AchievedAtUtc = RtdbClient.GetNullableDate(doc, "achievedAt")
            };
        }

        private static PersonalDeposit MapDeposit(string id, IDictionary<string, object> doc)
        {
            return new PersonalDeposit
            {
                Id = id,
                Amount = RtdbClient.GetLong(doc, "amount"),
                DateLabel = RtdbClient.GetString(doc, "dateLabel"),
                CreatedAtUtc = RtdbClient.GetDate(doc, "createdAt", DateTime.UtcNow)
            };
        }
    }
}
