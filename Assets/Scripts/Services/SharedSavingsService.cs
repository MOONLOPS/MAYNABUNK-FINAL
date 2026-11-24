using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase.Firestore;
using Maynabunk.Models;
using Maynabunk.Utils;

namespace Maynabunk.Services
{
    public class SharedSavingsService
    {
        private FirebaseFirestore Db => FirebaseFirestore.DefaultInstance;

        public ListenerRegistration ListenMyGroups(
            string uid,
            Action<List<SavingsGroup>> onChanged,
            Action<string> onError)
        {
            Query query = Db.Collection("groups").WhereArrayContains("memberIds", uid);
            return query.Listen(snapshot =>
            {
                var list = new List<SavingsGroup>();
                foreach (DocumentSnapshot doc in snapshot.Documents)
                {
                    if (doc.Exists)
                        list.Add(MapGroup(doc));
                }

                list.Sort((a, b) => b.CreatedAtUtc.CompareTo(a.CreatedAtUtc));
                onChanged?.Invoke(list);
            });
        }

        public ListenerRegistration ListenMembers(
            string groupId,
            Action<List<GroupMember>> onChanged,
            Action<string> onError)
        {
            CollectionReference col = Db.Collection("groups").Document(groupId).Collection("members");
            return col.Listen(snapshot =>
            {
                var list = new List<GroupMember>();
                foreach (DocumentSnapshot doc in snapshot.Documents)
                {
                    if (doc.Exists)
                        list.Add(MapMember(doc));
                }

                list.Sort((a, b) => b.TotalConfirmed.CompareTo(a.TotalConfirmed));
                onChanged?.Invoke(list);
            });
        }

        public ListenerRegistration ListenDeposits(
            string groupId,
            Action<List<GroupDeposit>> onChanged,
            Action<string> onError)
        {
            CollectionReference col = Db.Collection("groups").Document(groupId).Collection("deposits");
            return col.Listen(snapshot =>
            {
                var list = new List<GroupDeposit>();
                foreach (DocumentSnapshot doc in snapshot.Documents)
                {
                    if (doc.Exists)
                        list.Add(MapDeposit(doc));
                }

                list.Sort((a, b) => b.CreatedAtUtc.CompareTo(a.CreatedAtUtc));
                onChanged?.Invoke(list);
            });
        }

        public async Task<SavingsGroup> CreateGroupAsync(
            string uid,
            string displayName,
            string groupName,
            long targetAmount,
            string deadline)
        {
            string code = await GenerateUniqueInviteCodeAsync();
            DocumentReference groupRef = Db.Collection("groups").Document();
            DocumentReference memberRef = groupRef.Collection("members").Document(uid);
            DocumentReference inviteRef = Db.Collection("inviteCodes").Document(code);

            WriteBatch batch = Db.StartBatch();

            var memberIds = new List<object> { uid };
            batch.Set(groupRef, new Dictionary<string, object>
            {
                { "name", groupName.Trim() },
                { "inviteCode", code },
                { "adminId", uid },
                { "targetAmount", targetAmount },
                { "collectedAmount", 0L },
                { "deadline", deadline.Trim() },
                { "memberIds", memberIds },
                { "memberCount", 1 },
                { "createdAt", FieldValue.ServerTimestamp },
                { "updatedAt", FieldValue.ServerTimestamp }
            });

            string safeName = string.IsNullOrWhiteSpace(displayName) ? "Admin" : displayName.Trim();
            batch.Set(memberRef, new Dictionary<string, object>
            {
                { "uid", uid },
                { "displayName", safeName },
                { "role", "admin" },
                { "totalConfirmed", 0L },
                { "pendingCount", 0 },
                { "joinedAt", FieldValue.ServerTimestamp }
            });

            batch.Set(inviteRef, new Dictionary<string, object>
            {
                { "groupId", groupRef.Id },
                { "createdBy", uid },
                { "createdAt", FieldValue.ServerTimestamp }
            });

            await batch.CommitAsync();
            AnalyticsService.LogGroupCreated(targetAmount);

            return new SavingsGroup
            {
                Id = groupRef.Id,
                Name = groupName.Trim(),
                InviteCode = code,
                AdminId = uid,
                TargetAmount = targetAmount,
                CollectedAmount = 0L,
                Deadline = deadline.Trim(),
                MemberIds = new List<string> { uid },
                MemberCount = 1,
                CreatedAtUtc = DateTime.UtcNow
            };
        }

        public async Task<SavingsGroup> JoinGroupByCodeAsync(string uid, string displayName, string inviteCode)
        {
            string cleanCode = (inviteCode ?? string.Empty).Trim().ToUpperInvariant();
            DocumentReference inviteRef = Db.Collection("inviteCodes").Document(cleanCode);
            DocumentSnapshot inviteSnap = await inviteRef.GetSnapshotAsync();
            if (!inviteSnap.Exists)
                throw new Exception("Kode undangan tidak ditemukan.");

            string groupId = inviteSnap.GetValue<string>("groupId");
            DocumentReference groupRef = Db.Collection("groups").Document(groupId);
            DocumentReference memberRef = groupRef.Collection("members").Document(uid);
            string safeName = string.IsNullOrWhiteSpace(displayName) ? "Anggota" : displayName.Trim();

            SavingsGroup joinedGroup = null;
            await Db.RunTransactionAsync(async transaction =>
            {
                DocumentSnapshot groupSnap = await transaction.GetSnapshotAsync(groupRef);
                if (!groupSnap.Exists)
                    throw new Exception("Grup tabungan tidak ditemukan.");

                SavingsGroup group = MapGroup(groupSnap);
                if (group.MemberIds.Contains(uid))
                {
                    joinedGroup = group;
                    return;
                }

                var updatedMembers = new List<object>();
                for (int i = 0; i < group.MemberIds.Count; i++)
                    updatedMembers.Add(group.MemberIds[i]);
                updatedMembers.Add(uid);

                transaction.Update(groupRef, new Dictionary<string, object>
                {
                    { "memberIds", updatedMembers },
                    { "memberCount", group.MemberCount + 1 },
                    { "updatedAt", FieldValue.ServerTimestamp }
                });

                transaction.Set(memberRef, new Dictionary<string, object>
                {
                    { "uid", uid },
                    { "displayName", safeName },
                    { "role", "member" },
                    { "totalConfirmed", 0L },
                    { "pendingCount", 0 },
                    { "joinedAt", FieldValue.ServerTimestamp }
                });

                group.MemberIds.Add(uid);
                group.MemberCount += 1;
                joinedGroup = group;
            });

            AnalyticsService.LogGroupJoined();
            return joinedGroup;
        }

        public async Task SubmitDepositAsync(
            SavingsGroup group,
            string uid,
            string displayName,
            long amount,
            string note)
        {
            bool isAdmin = group.IsAdmin(uid);
            DocumentReference groupRef = Db.Collection("groups").Document(group.Id);
            DocumentReference memberRef = groupRef.Collection("members").Document(uid);
            DocumentReference depRef = groupRef.Collection("deposits").Document();
            string safeName = string.IsNullOrWhiteSpace(displayName) ? "Anggota" : displayName.Trim();

            await Db.RunTransactionAsync(async transaction =>
            {
                DocumentSnapshot groupSnap = await transaction.GetSnapshotAsync(groupRef);
                DocumentSnapshot memberSnap = await transaction.GetSnapshotAsync(memberRef);

                if (!groupSnap.Exists || !memberSnap.Exists)
                    throw new Exception("Data grup atau anggota tidak ditemukan.");

                long groupCollected = GetLong(groupSnap, "collectedAmount");
                long memberConfirmed = GetLong(memberSnap, "totalConfirmed");
                int memberPending = (int)GetLong(memberSnap, "pendingCount");

                var depData = new Dictionary<string, object>
                {
                    { "memberId", uid },
                    { "memberName", safeName },
                    { "amount", amount },
                    { "note", note ?? string.Empty },
                    { "status", isAdmin ? "confirmed" : "pending" },
                    { "createdAt", FieldValue.ServerTimestamp }
                };

                if (isAdmin)
                {
                    depData["reviewedAt"] = FieldValue.ServerTimestamp;
                    depData["reviewedBy"] = uid;

                    transaction.Update(groupRef, new Dictionary<string, object>
                    {
                        { "collectedAmount", groupCollected + amount },
                        { "updatedAt", FieldValue.ServerTimestamp }
                    });
                    transaction.Update(memberRef, new Dictionary<string, object>
                    {
                        { "totalConfirmed", memberConfirmed + amount }
                    });
                }
                else
                {
                    transaction.Update(memberRef, new Dictionary<string, object>
                    {
                        { "pendingCount", memberPending + 1 }
                    });
                }

                transaction.Set(depRef, depData);
            });

            AnalyticsService.LogGroupDepositSubmitted(amount, isAdmin);
        }

        public async Task ReviewDepositAsync(string groupId, GroupDeposit deposit, string adminUid, bool approve)
        {
            DocumentReference groupRef = Db.Collection("groups").Document(groupId);
            DocumentReference memberRef = groupRef.Collection("members").Document(deposit.MemberId);
            DocumentReference depRef = groupRef.Collection("deposits").Document(deposit.Id);

            await Db.RunTransactionAsync(async transaction =>
            {
                DocumentSnapshot depSnap = await transaction.GetSnapshotAsync(depRef);
                DocumentSnapshot groupSnap = await transaction.GetSnapshotAsync(groupRef);
                DocumentSnapshot memberSnap = await transaction.GetSnapshotAsync(memberRef);

                if (!depSnap.Exists)
                    throw new Exception("Catatan setoran tidak ditemukan.");

                string currentStatus = GetString(depSnap, "status");
                if (!string.Equals(currentStatus, "pending", StringComparison.OrdinalIgnoreCase))
                    throw new Exception("Setoran ini sudah diproses.");

                transaction.Update(depRef, new Dictionary<string, object>
                {
                    { "status", approve ? "confirmed" : "rejected" },
                    { "reviewedAt", FieldValue.ServerTimestamp },
                    { "reviewedBy", adminUid }
                });

                if (memberSnap.Exists)
                {
                    int currentPending = (int)GetLong(memberSnap, "pendingCount");
                    long currentConfirmed = GetLong(memberSnap, "totalConfirmed");

                    var memberUpdate = new Dictionary<string, object>
                    {
                        { "pendingCount", Math.Max(0, currentPending - 1) }
                    };
                    if (approve)
                        memberUpdate["totalConfirmed"] = currentConfirmed + deposit.Amount;

                    transaction.Update(memberRef, memberUpdate);
                }

                if (approve && groupSnap.Exists)
                {
                    long groupCollected = GetLong(groupSnap, "collectedAmount");
                    transaction.Update(groupRef, new Dictionary<string, object>
                    {
                        { "collectedAmount", groupCollected + deposit.Amount },
                        { "updatedAt", FieldValue.ServerTimestamp }
                    });
                }
            });

            AnalyticsService.LogGroupDepositReviewed(deposit.Amount, approve);
        }

        private async Task<string> GenerateUniqueInviteCodeAsync()
        {
            for (int attempt = 0; attempt < 5; attempt++)
            {
                string candidate = CurrencyFormatter.GenerateInviteCode(6);
                DocumentSnapshot snap = await Db.Collection("inviteCodes").Document(candidate).GetSnapshotAsync();
                if (!snap.Exists)
                    return candidate;
            }
            return CurrencyFormatter.GenerateInviteCode(8);
        }

        private static SavingsGroup MapGroup(DocumentSnapshot doc)
        {
            var memberIds = new List<string>();
            if (doc.ContainsField("memberIds"))
            {
                IList<object> rawList = doc.GetValue<IList<object>>("memberIds");
                if (rawList != null)
                {
                    foreach (object item in rawList)
                    {
                        if (item != null) memberIds.Add(item.ToString());
                    }
                }
            }

            return new SavingsGroup
            {
                Id = doc.Id,
                Name = GetString(doc, "name"),
                InviteCode = GetString(doc, "inviteCode"),
                AdminId = GetString(doc, "adminId"),
                TargetAmount = GetLong(doc, "targetAmount"),
                CollectedAmount = GetLong(doc, "collectedAmount"),
                Deadline = GetString(doc, "deadline"),
                MemberIds = memberIds,
                MemberCount = Math.Max(memberIds.Count, (int)GetLong(doc, "memberCount")),
                CreatedAtUtc = GetDate(doc, "createdAt", DateTime.UtcNow)
            };
        }

        private static GroupMember MapMember(DocumentSnapshot doc)
        {
            return new GroupMember
            {
                Uid = GetString(doc, "uid", doc.Id),
                DisplayName = GetString(doc, "displayName", "Anggota"),
                Role = GetString(doc, "role", "member"),
                TotalConfirmed = GetLong(doc, "totalConfirmed"),
                PendingCount = (int)GetLong(doc, "pendingCount"),
                JoinedAtUtc = GetDate(doc, "joinedAt", DateTime.UtcNow)
            };
        }

        private static GroupDeposit MapDeposit(DocumentSnapshot doc)
        {
            return new GroupDeposit
            {
                Id = doc.Id,
                MemberId = GetString(doc, "memberId"),
                MemberName = GetString(doc, "memberName", "Anggota"),
                Amount = GetLong(doc, "amount"),
                Note = GetString(doc, "note"),
                Status = GetString(doc, "status", "pending"),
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
    }
}
