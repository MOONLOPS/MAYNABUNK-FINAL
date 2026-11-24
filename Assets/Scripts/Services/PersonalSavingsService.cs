using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase.Extensions;
using Firebase.Firestore;
using Maynabunk.Models;
using Maynabunk.Utils;

namespace Maynabunk.Services
{
    public class PersonalSavingsService
    {
        private FirebaseFirestore Db => FirebaseFirestore.DefaultInstance;

        public ListenerRegistration ListenGoals(
            string uid,
            Action<List<PersonalGoal>> onChanged,
            Action<string> onError)
        {
            CollectionReference col = Db.Collection("users").Document(uid).Collection("personalGoals");
            return col.Listen(snapshot =>
            {
                var list = new List<PersonalGoal>();
                foreach (DocumentSnapshot doc in snapshot.Documents)
                {
                    if (doc.Exists)
                        list.Add(MapGoal(doc));
                }

                list.Sort((a, b) => b.CreatedAtUtc.CompareTo(a.CreatedAtUtc));
                onChanged?.Invoke(list);
            });
        }

        public ListenerRegistration ListenDeposits(
            string uid,
            string goalId,
            Action<List<PersonalDeposit>> onChanged,
            Action<string> onError)
        {
            CollectionReference col = Db.Collection("users")
                .Document(uid)
                .Collection("personalGoals")
                .Document(goalId)
                .Collection("deposits");

            return col.Listen(snapshot =>
            {
                var list = new List<PersonalDeposit>();
                foreach (DocumentSnapshot doc in snapshot.Documents)
                {
                    if (doc.Exists)
                        list.Add(MapDeposit(doc));
                }

                list.Sort((a, b) => b.CreatedAtUtc.CompareTo(a.CreatedAtUtc));
                onChanged?.Invoke(list);
            });
        }

        public async Task<PersonalGoal> CreateGoalAsync(string uid, string title, long targetAmount, string imagePath)
        {
            CollectionReference col = Db.Collection("users").Document(uid).Collection("personalGoals");
            DocumentReference docRef = col.Document();

            var data = new Dictionary<string, object>
            {
                { "title", title.Trim() },
                { "targetAmount", targetAmount },
                { "collectedAmount", 0L },
                { "status", "active" },
                { "imagePath", imagePath ?? string.Empty },
                { "createdAt", FieldValue.ServerTimestamp },
                { "updatedAt", FieldValue.ServerTimestamp }
            };

            await docRef.SetAsync(data);
            AnalyticsService.LogPersonalGoalCreated(title, targetAmount);

            return new PersonalGoal
            {
                Id = docRef.Id,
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
            DocumentReference goalRef = Db.Collection("users")
                .Document(uid)
                .Collection("personalGoals")
                .Document(goalId);
            DocumentReference depRef = goalRef.Collection("deposits").Document();

            PersonalGoal updatedGoal = null;
            bool justAchieved = false;
            string dateLabel = CurrencyFormatter.FormatDateId(DateTime.UtcNow);

            await Db.RunTransactionAsync(async transaction =>
            {
                DocumentSnapshot snap = await transaction.GetSnapshotAsync(goalRef);
                if (!snap.Exists)
                    throw new Exception("Target tabungan tidak ditemukan.");

                PersonalGoal current = MapGoal(snap);
                bool wasAchieved = current.IsAchieved;
                long newCollected = current.CollectedAmount + amount;
                bool nowAchieved = current.TargetAmount > 0 && newCollected >= current.TargetAmount;

                var depData = new Dictionary<string, object>
                {
                    { "amount", amount },
                    { "dateLabel", dateLabel },
                    { "createdAt", FieldValue.ServerTimestamp }
                };
                transaction.Set(depRef, depData);

                var goalUpdate = new Dictionary<string, object>
                {
                    { "collectedAmount", newCollected },
                    { "status", nowAchieved ? "achieved" : "active" },
                    { "updatedAt", FieldValue.ServerTimestamp }
                };

                if (nowAchieved && !wasAchieved)
                {
                    goalUpdate["achievedAt"] = FieldValue.ServerTimestamp;
                    justAchieved = true;
                }

                transaction.Update(goalRef, goalUpdate);

                current.CollectedAmount = newCollected;
                current.Status = nowAchieved ? "achieved" : "active";
                if (justAchieved) current.AchievedAtUtc = DateTime.UtcNow;
                updatedGoal = current;
            });

            AnalyticsService.LogPersonalDeposit(amount, justAchieved);
            if (justAchieved && updatedGoal != null)
                AnalyticsService.LogPersonalGoalAchieved(updatedGoal.Title, updatedGoal.DaysElapsed);

            return (updatedGoal, justAchieved);
        }

        private static PersonalGoal MapGoal(DocumentSnapshot doc)
        {
            return new PersonalGoal
            {
                Id = doc.Id,
                Title = GetString(doc, "title"),
                TargetAmount = GetLong(doc, "targetAmount"),
                CollectedAmount = GetLong(doc, "collectedAmount"),
                Status = GetString(doc, "status", "active"),
                ImagePath = GetString(doc, "imagePath"),
                CreatedAtUtc = GetDate(doc, "createdAt", DateTime.UtcNow),
                AchievedAtUtc = GetNullableDate(doc, "achievedAt")
            };
        }

        private static PersonalDeposit MapDeposit(DocumentSnapshot doc)
        {
            return new PersonalDeposit
            {
                Id = doc.Id,
                Amount = GetLong(doc, "amount"),
                DateLabel = GetString(doc, "dateLabel"),
                CreatedAtUtc = GetDate(doc, "createdAt", DateTime.UtcNow)
            };
        }

        private static string GetString(DocumentSnapshot doc, string key, string fallback = "")
        {
            return doc.ContainsField(key) ? (doc.GetValue<string>(key) ?? fallback) : fallback;
        }

        private static long GetLong(DocumentSnapshot doc, string key)
        {
            return doc.ContainsField(key) ? doc.GetValue<long>(key) : 0L;
        }

        private static DateTime GetDate(DocumentSnapshot doc, string key, DateTime fallback)
        {
            if (!doc.ContainsField(key)) return fallback;
            object raw = doc.GetValue<object>(key);
            if (raw is Timestamp ts) return ts.ToDateTime();
            return fallback;
        }

        private static DateTime? GetNullableDate(DocumentSnapshot doc, string key)
        {
            if (!doc.ContainsField(key)) return null;
            object raw = doc.GetValue<object>(key);
            if (raw is Timestamp ts) return ts.ToDateTime();
            return null;
        }
    }
}
