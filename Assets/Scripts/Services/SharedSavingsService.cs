using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase.Database;
using Maynabunk.Models;
using Maynabunk.Utils;

namespace Maynabunk.Services
{
    public class SharedSavingsService
    {
        private DatabaseReference Root => FirebaseDatabase.DefaultInstance.RootReference;

        public Action ListenMyGroups(
            string uid,
            Action<List<SavingsGroup>> onChanged,
            Action<string> onError)
        {
            object syncLock = new object();
            bool disposed = false;
            var groupCache = new Dictionary<string, SavingsGroup>();
            var groupListeners = new Dictionary<string, (DatabaseReference reference, EventHandler<ValueChangedEventArgs> handler)>();

            void EmitSortedGroups()
            {
                List<SavingsGroup> list;
                lock (syncLock)
                {
                    if (disposed) return;
                    list = new List<SavingsGroup>(groupCache.Values);
                }
                list.Sort((a, b) => b.CreatedAtUtc.CompareTo(a.CreatedAtUtc));
                onChanged?.Invoke(list);
            }

            DatabaseReference userGroupsRef = Root.Child("userGroups").Child(uid);
            EventHandler<ValueChangedEventArgs> userGroupsHandler = (sender, args) =>
            {
                if (args.DatabaseError != null)
                {
                    onError?.Invoke(args.DatabaseError.Message);
                    return;
                }

                var currentIds = new HashSet<string>();
                if (args.Snapshot != null && args.Snapshot.Exists)
                {
                    foreach (DataSnapshot child in args.Snapshot.Children)
                    {
                        if (!string.IsNullOrEmpty(child.Key))
                            currentIds.Add(child.Key);
                    }
                }

                var toUnsubscribe = new List<(DatabaseReference reference, EventHandler<ValueChangedEventArgs> handler)>();
                var toSubscribe = new List<string>();

                lock (syncLock)
                {
                    if (disposed) return;

                    var removedIds = new List<string>();
                    foreach (string existingId in groupListeners.Keys)
                    {
                        if (!currentIds.Contains(existingId))
                            removedIds.Add(existingId);
                    }

                    foreach (string id in removedIds)
                    {
                        toUnsubscribe.Add(groupListeners[id]);
                        groupListeners.Remove(id);
                        groupCache.Remove(id);
                    }

                    foreach (string id in currentIds)
                    {
                        if (!groupListeners.ContainsKey(id))
                            toSubscribe.Add(id);
                    }
                }

                foreach (var item in toUnsubscribe)
                    item.reference.ValueChanged -= item.handler;

                foreach (string groupId in toSubscribe)
                {
                    DatabaseReference gRef = Root.Child("groups").Child(groupId);
                    EventHandler<ValueChangedEventArgs> gHandler = (gSender, gArgs) =>
                    {
                        if (gArgs.DatabaseError != null)
                        {
                            onError?.Invoke(gArgs.DatabaseError.Message);
                            return;
                        }

                        lock (syncLock)
                        {
                            if (disposed) return;
                            if (gArgs.Snapshot != null && gArgs.Snapshot.Exists)
                                groupCache[groupId] = MapGroup(gArgs.Snapshot);
                            else
                                groupCache.Remove(groupId);
                        }

                        EmitSortedGroups();
                    };

                    lock (syncLock)
                    {
                        if (disposed) return;
                        groupListeners[groupId] = (gRef, gHandler);
                    }
                    gRef.ValueChanged += gHandler;
                }

                if (currentIds.Count == 0 || toUnsubscribe.Count > 0)
                    EmitSortedGroups();
            };

            userGroupsRef.ValueChanged += userGroupsHandler;

            return () =>
            {
                List<(DatabaseReference reference, EventHandler<ValueChangedEventArgs> handler)> active;
                lock (syncLock)
                {
                    disposed = true;
                    active = new List<(DatabaseReference reference, EventHandler<ValueChangedEventArgs> handler)>(groupListeners.Values);
                    groupListeners.Clear();
                    groupCache.Clear();
                }

                userGroupsRef.ValueChanged -= userGroupsHandler;
                foreach (var item in active)
                    item.reference.ValueChanged -= item.handler;
            };
        }

        public Action ListenMembers(
            string groupId,
            Action<List<GroupMember>> onChanged,
            Action<string> onError)
        {
            DatabaseReference membersRef = Root.Child("groups").Child(groupId).Child("members");
            EventHandler<ValueChangedEventArgs> handler = (sender, args) =>
            {
                if (args.DatabaseError != null)
                {
                    onError?.Invoke(args.DatabaseError.Message);
                    return;
                }

                var list = new List<GroupMember>();
                if (args.Snapshot != null && args.Snapshot.Exists)
                {
                    foreach (DataSnapshot child in args.Snapshot.Children)
                    {
                        if (child.Exists)
                            list.Add(MapMember(child));
                    }
                }

                list.Sort((a, b) => b.TotalConfirmed.CompareTo(a.TotalConfirmed));
                onChanged?.Invoke(list);
            };

            membersRef.ValueChanged += handler;
            return () => membersRef.ValueChanged -= handler;
        }

        public Action ListenDeposits(
            string groupId,
            Action<List<GroupDeposit>> onChanged,
            Action<string> onError)
        {
            DatabaseReference depositsRef = Root.Child("groups").Child(groupId).Child("deposits");
            EventHandler<ValueChangedEventArgs> handler = (sender, args) =>
            {
                if (args.DatabaseError != null)
                {
                    onError?.Invoke(args.DatabaseError.Message);
                    return;
                }

                var list = new List<GroupDeposit>();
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

            depositsRef.ValueChanged += handler;
            return () => depositsRef.ValueChanged -= handler;
        }

        public async Task<SavingsGroup> CreateGroupAsync(
            string uid,
            string displayName,
            string groupName,
            long targetAmount,
            string deadline)
        {
            string code = await GenerateUniqueInviteCodeAsync();
            string groupKey = Root.Child("groups").Push().Key;
            string safeName = string.IsNullOrWhiteSpace(displayName) ? "Admin" : displayName.Trim();

            var groupData = new Dictionary<string, object>
            {
                { "name", groupName.Trim() },
                { "inviteCode", code },
                { "adminId", uid },
                { "targetAmount", targetAmount },
                { "collectedAmount", 0L },
                { "deadline", deadline.Trim() },
                { "memberCount", 1 },
                { "createdAt", ServerValue.Timestamp },
                { "updatedAt", ServerValue.Timestamp },
                { "memberIds", new Dictionary<string, object> { { uid, true } } },
                {
                    "members", new Dictionary<string, object>
                    {
                        {
                            uid, new Dictionary<string, object>
                            {
                                { "uid", uid },
                                { "displayName", safeName },
                                { "role", "admin" },
                                { "totalConfirmed", 0L },
                                { "pendingCount", 0 },
                                { "joinedAt", ServerValue.Timestamp }
                            }
                        }
                    }
                }
            };

            var inviteData = new Dictionary<string, object>
            {
                { "groupId", groupKey },
                { "createdBy", uid },
                { "createdAt", ServerValue.Timestamp }
            };

            var updates = new Dictionary<string, object>
            {
                { $"groups/{groupKey}", groupData },
                { $"userGroups/{uid}/{groupKey}", true },
                { $"inviteCodes/{code}", inviteData }
            };

            await Root.UpdateChildrenAsync(updates);
            AnalyticsService.LogGroupCreated(targetAmount);

            return new SavingsGroup
            {
                Id = groupKey,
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
            DataSnapshot inviteSnap = await Root.Child("inviteCodes").Child(cleanCode).GetValueAsync();
            if (!inviteSnap.Exists)
                throw new Exception("Kode undangan tidak ditemukan.");

            string groupId = inviteSnap.Child("groupId").Value?.ToString() ?? string.Empty;
            if (string.IsNullOrEmpty(groupId))
                throw new Exception("Kode undangan tidak valid.");

            DataSnapshot existingLink = await Root.Child("userGroups").Child(uid).Child(groupId).GetValueAsync();
            if (existingLink.Exists)
            {
                DataSnapshot existingGroupSnap = await Root.Child("groups").Child(groupId).GetValueAsync();
                if (!existingGroupSnap.Exists)
                    throw new Exception("Grup tabungan tidak ditemukan.");
                return MapGroup(existingGroupSnap);
            }

            string safeName = string.IsNullOrWhiteSpace(displayName) ? "Anggota" : displayName.Trim();
            var memberData = new Dictionary<string, object>
            {
                { "uid", uid },
                { "displayName", safeName },
                { "role", "member" },
                { "totalConfirmed", 0L },
                { "pendingCount", 0 },
                { "joinedAt", ServerValue.Timestamp }
            };

            var joinUpdates = new Dictionary<string, object>
            {
                { $"groups/{groupId}/memberIds/{uid}", true },
                { $"groups/{groupId}/members/{uid}", memberData },
                { $"userGroups/{uid}/{groupId}", true }
            };
            await Root.UpdateChildrenAsync(joinUpdates);

            DataSnapshot groupSnap = await Root.Child("groups").Child(groupId).GetValueAsync();
            if (!groupSnap.Exists)
                throw new Exception("Grup tabungan tidak ditemukan.");

            SavingsGroup group = MapGroup(groupSnap);
            group.MemberCount = Math.Max(1, group.MemberIds.Count);

            await Root.Child("groups").Child(groupId).UpdateChildrenAsync(new Dictionary<string, object>
            {
                { "memberCount", group.MemberCount },
                { "updatedAt", ServerValue.Timestamp }
            });

            AnalyticsService.LogGroupJoined();
            return group;
        }

        public async Task SubmitDepositAsync(
            SavingsGroup group,
            string uid,
            string displayName,
            long amount,
            string note)
        {
            bool isAdmin = group.IsAdmin(uid);
            DatabaseReference groupRef = Root.Child("groups").Child(group.Id);

            DataSnapshot collectedSnap = await groupRef.Child("collectedAmount").GetValueAsync();
            DataSnapshot memberSnap = await groupRef.Child("members").Child(uid).GetValueAsync();
            if (!memberSnap.Exists)
                throw new Exception("Data grup atau anggota tidak ditemukan.");

            long groupCollected = collectedSnap.Value != null ? Convert.ToInt64(collectedSnap.Value) : 0L;
            long memberConfirmed = GetLong(memberSnap, "totalConfirmed");
            int memberPending = (int)GetLong(memberSnap, "pendingCount");

            string depKey = groupRef.Child("deposits").Push().Key;
            string safeName = string.IsNullOrWhiteSpace(displayName) ? "Anggota" : displayName.Trim();

            var depData = new Dictionary<string, object>
            {
                { "memberId", uid },
                { "memberName", safeName },
                { "amount", amount },
                { "note", note ?? string.Empty },
                { "status", isAdmin ? "confirmed" : "pending" },
                { "createdAt", ServerValue.Timestamp }
            };

            var updates = new Dictionary<string, object>();
            if (isAdmin)
            {
                depData["reviewedAt"] = ServerValue.Timestamp;
                depData["reviewedBy"] = uid;

                updates["collectedAmount"] = groupCollected + amount;
                updates["updatedAt"] = ServerValue.Timestamp;
                updates[$"members/{uid}/totalConfirmed"] = memberConfirmed + amount;
            }
            else
            {
                updates[$"members/{uid}/pendingCount"] = memberPending + 1;
            }

            updates[$"deposits/{depKey}"] = depData;

            await groupRef.UpdateChildrenAsync(updates);
            AnalyticsService.LogGroupDepositSubmitted(amount, isAdmin);
        }

        public async Task ReviewDepositAsync(string groupId, GroupDeposit deposit, string adminUid, bool approve)
        {
            DatabaseReference groupRef = Root.Child("groups").Child(groupId);
            DataSnapshot depSnap = await groupRef.Child("deposits").Child(deposit.Id).GetValueAsync();
            if (!depSnap.Exists)
                throw new Exception("Catatan setoran tidak ditemukan.");

            string currentStatus = GetString(depSnap, "status");
            if (!string.Equals(currentStatus, "pending", StringComparison.OrdinalIgnoreCase))
                throw new Exception("Setoran ini sudah diproses.");

            DataSnapshot collectedSnap = await groupRef.Child("collectedAmount").GetValueAsync();
            DataSnapshot memberSnap = await groupRef.Child("members").Child(deposit.MemberId).GetValueAsync();

            var updates = new Dictionary<string, object>
            {
                { $"deposits/{deposit.Id}/status", approve ? "confirmed" : "rejected" },
                { $"deposits/{deposit.Id}/reviewedAt", ServerValue.Timestamp },
                { $"deposits/{deposit.Id}/reviewedBy", adminUid }
            };

            if (memberSnap.Exists)
            {
                int currentPending = (int)GetLong(memberSnap, "pendingCount");
                long currentConfirmed = GetLong(memberSnap, "totalConfirmed");
                updates[$"members/{deposit.MemberId}/pendingCount"] = Math.Max(0, currentPending - 1);
                if (approve)
                    updates[$"members/{deposit.MemberId}/totalConfirmed"] = currentConfirmed + deposit.Amount;
            }

            if (approve)
            {
                long groupCollected = collectedSnap.Value != null ? Convert.ToInt64(collectedSnap.Value) : 0L;
                updates["collectedAmount"] = groupCollected + deposit.Amount;
                updates["updatedAt"] = ServerValue.Timestamp;
            }

            await groupRef.UpdateChildrenAsync(updates);
            AnalyticsService.LogGroupDepositReviewed(deposit.Amount, approve);
        }

        private async Task<string> GenerateUniqueInviteCodeAsync()
        {
            for (int attempt = 0; attempt < 5; attempt++)
            {
                string candidate = CurrencyFormatter.GenerateInviteCode(6);
                DataSnapshot snap = await Root.Child("inviteCodes").Child(candidate).GetValueAsync();
                if (!snap.Exists)
                    return candidate;
            }
            return CurrencyFormatter.GenerateInviteCode(8);
        }

        private static SavingsGroup MapGroup(DataSnapshot doc)
        {
            var memberIds = new List<string>();
            DataSnapshot idsSnap = doc.Child("memberIds");
            if (idsSnap.Exists)
            {
                foreach (DataSnapshot item in idsSnap.Children)
                {
                    if (!string.IsNullOrEmpty(item.Key))
                        memberIds.Add(item.Key);
                }
            }

            return new SavingsGroup
            {
                Id = doc.Key,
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

        private static GroupMember MapMember(DataSnapshot doc)
        {
            return new GroupMember
            {
                Uid = GetString(doc, "uid", doc.Key),
                DisplayName = GetString(doc, "displayName", "Anggota"),
                Role = GetString(doc, "role", "member"),
                TotalConfirmed = GetLong(doc, "totalConfirmed"),
                PendingCount = (int)GetLong(doc, "pendingCount"),
                JoinedAtUtc = GetDate(doc, "joinedAt", DateTime.UtcNow)
            };
        }

        private static GroupDeposit MapDeposit(DataSnapshot doc)
        {
            return new GroupDeposit
            {
                Id = doc.Key,
                MemberId = GetString(doc, "memberId"),
                MemberName = GetString(doc, "memberName", "Anggota"),
                Amount = GetLong(doc, "amount"),
                Note = GetString(doc, "note"),
                Status = GetString(doc, "status", "pending"),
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
            object val = doc.Child(key).Value;
            if (val == null) return fallback;
            try
            {
                long ms = Convert.ToInt64(val);
                return ms > 0 ? DateTimeOffset.FromUnixTimeMilliseconds(ms).UtcDateTime : fallback;
            }
            catch
            {
                return fallback;
            }
        }
    }
}
