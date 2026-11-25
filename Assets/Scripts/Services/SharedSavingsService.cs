using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Maynabunk.Models;
using Maynabunk.Utils;

namespace Maynabunk.Services
{
    public class SharedSavingsService
    {
        public Action ListenMyGroups(
            string uid,
            Action<List<SavingsGroup>> onChanged,
            Action<string> onError)
        {
            object syncLock = new object();
            bool disposed = false;
            var groupCache = new Dictionary<string, SavingsGroup>();
            var groupListeners = new Dictionary<string, Action>();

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

            Action unsubUserGroups = RtdbClient.Listen($"userGroups/{uid}", raw =>
            {
                var currentIds = new HashSet<string>();
                Dictionary<string, object> userGroupMap = RtdbClient.AsDict(raw);
                if (userGroupMap != null)
                {
                    foreach (string key in userGroupMap.Keys)
                    {
                        if (!string.IsNullOrEmpty(key))
                            currentIds.Add(key);
                    }
                }

                var toUnsubscribe = new List<Action>();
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

                foreach (Action unsub in toUnsubscribe)
                    unsub?.Invoke();

                foreach (string groupId in toSubscribe)
                {
                    Action unsubGroup = RtdbClient.Listen($"groups/{groupId}", gRaw =>
                    {
                        Dictionary<string, object> gDict = RtdbClient.AsDict(gRaw);
                        lock (syncLock)
                        {
                            if (disposed) return;
                            if (gDict != null)
                                groupCache[groupId] = MapGroup(groupId, gDict);
                            else
                                groupCache.Remove(groupId);
                        }

                        EmitSortedGroups();
                    }, onError);

                    bool shouldCancelImmediately = false;
                    lock (syncLock)
                    {
                        if (disposed)
                            shouldCancelImmediately = true;
                        else
                            groupListeners[groupId] = unsubGroup;
                    }

                    if (shouldCancelImmediately)
                        unsubGroup?.Invoke();
                }

                if (currentIds.Count == 0 || toUnsubscribe.Count > 0)
                    EmitSortedGroups();
            }, onError);

            return () =>
            {
                List<Action> active;
                lock (syncLock)
                {
                    disposed = true;
                    active = new List<Action>(groupListeners.Values);
                    groupListeners.Clear();
                    groupCache.Clear();
                }

                unsubUserGroups?.Invoke();
                foreach (Action unsub in active)
                    unsub?.Invoke();
            };
        }

        public Action ListenMembers(
            string groupId,
            Action<List<GroupMember>> onChanged,
            Action<string> onError)
        {
            return RtdbClient.Listen($"groups/{groupId}/members", raw =>
            {
                var list = new List<GroupMember>();
                Dictionary<string, object> map = RtdbClient.AsDict(raw);
                if (map != null)
                {
                    foreach (KeyValuePair<string, object> kv in map)
                    {
                        Dictionary<string, object> item = RtdbClient.AsDict(kv.Value);
                        if (item != null)
                            list.Add(MapMember(kv.Key, item));
                    }
                }

                list.Sort((a, b) => b.TotalConfirmed.CompareTo(a.TotalConfirmed));
                onChanged?.Invoke(list);
            }, onError);
        }

        public Action ListenDeposits(
            string groupId,
            Action<List<GroupDeposit>> onChanged,
            Action<string> onError)
        {
            return RtdbClient.Listen($"groups/{groupId}/deposits", raw =>
            {
                var list = new List<GroupDeposit>();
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

        public async Task<SavingsGroup> CreateGroupAsync(
            string uid,
            string displayName,
            string groupName,
            long targetAmount,
            string deadline)
        {
            string code = await GenerateUniqueInviteCodeAsync();
            string groupKey = RtdbClient.GeneratePushKey();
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
                { "createdAt", RtdbClient.ServerTimestamp },
                { "updatedAt", RtdbClient.ServerTimestamp },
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
                                { "joinedAt", RtdbClient.ServerTimestamp }
                            }
                        }
                    }
                }
            };

            var inviteData = new Dictionary<string, object>
            {
                { "groupId", groupKey },
                { "createdBy", uid },
                { "createdAt", RtdbClient.ServerTimestamp }
            };

            var updates = new Dictionary<string, object>
            {
                { $"groups/{groupKey}", groupData },
                { $"userGroups/{uid}/{groupKey}", true },
                { $"inviteCodes/{code}", inviteData }
            };

            await RtdbClient.UpdateAsync(string.Empty, updates);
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
            Dictionary<string, object> inviteDict = RtdbClient.AsDict(await RtdbClient.GetAsync($"inviteCodes/{cleanCode}"));
            if (inviteDict == null)
                throw new Exception("Kode undangan tidak ditemukan.");

            string groupId = RtdbClient.GetString(inviteDict, "groupId");
            if (string.IsNullOrEmpty(groupId))
                throw new Exception("Kode undangan tidak valid.");

            object existingLink = await RtdbClient.GetAsync($"userGroups/{uid}/{groupId}");
            if (existingLink != null)
            {
                Dictionary<string, object> existingGroupDict = RtdbClient.AsDict(await RtdbClient.GetAsync($"groups/{groupId}"));
                if (existingGroupDict == null)
                    throw new Exception("Grup tabungan tidak ditemukan.");
                return MapGroup(groupId, existingGroupDict);
            }

            string safeName = string.IsNullOrWhiteSpace(displayName) ? "Anggota" : displayName.Trim();
            var memberData = new Dictionary<string, object>
            {
                { "uid", uid },
                { "displayName", safeName },
                { "role", "member" },
                { "totalConfirmed", 0L },
                { "pendingCount", 0 },
                { "joinedAt", RtdbClient.ServerTimestamp }
            };

            var joinUpdates = new Dictionary<string, object>
            {
                { $"groups/{groupId}/memberIds/{uid}", true },
                { $"groups/{groupId}/members/{uid}", memberData },
                { $"userGroups/{uid}/{groupId}", true }
            };
            await RtdbClient.UpdateAsync(string.Empty, joinUpdates);

            Dictionary<string, object> groupDict = RtdbClient.AsDict(await RtdbClient.GetAsync($"groups/{groupId}"));
            if (groupDict == null)
                throw new Exception("Grup tabungan tidak ditemukan.");

            SavingsGroup group = MapGroup(groupId, groupDict);
            group.MemberCount = Math.Max(1, group.MemberIds.Count);

            await RtdbClient.UpdateAsync($"groups/{groupId}", new Dictionary<string, object>
            {
                { "memberCount", group.MemberCount },
                { "updatedAt", RtdbClient.ServerTimestamp }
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
            string groupPath = $"groups/{group.Id}";

            object rawCollected = await RtdbClient.GetAsync($"{groupPath}/collectedAmount");
            Dictionary<string, object> memberDict = RtdbClient.AsDict(await RtdbClient.GetAsync($"{groupPath}/members/{uid}"));
            if (memberDict == null)
                throw new Exception("Data grup atau anggota tidak ditemukan.");

            long groupCollected = rawCollected != null ? Convert.ToInt64(rawCollected) : 0L;
            long memberConfirmed = RtdbClient.GetLong(memberDict, "totalConfirmed");
            int memberPending = (int)RtdbClient.GetLong(memberDict, "pendingCount");

            string depKey = RtdbClient.GeneratePushKey();
            string safeName = string.IsNullOrWhiteSpace(displayName) ? "Anggota" : displayName.Trim();

            var depData = new Dictionary<string, object>
            {
                { "memberId", uid },
                { "memberName", safeName },
                { "amount", amount },
                { "note", note ?? string.Empty },
                { "status", isAdmin ? "confirmed" : "pending" },
                { "createdAt", RtdbClient.ServerTimestamp }
            };

            var updates = new Dictionary<string, object>();
            if (isAdmin)
            {
                depData["reviewedAt"] = RtdbClient.ServerTimestamp;
                depData["reviewedBy"] = uid;

                updates["collectedAmount"] = groupCollected + amount;
                updates["updatedAt"] = RtdbClient.ServerTimestamp;
                updates[$"members/{uid}/totalConfirmed"] = memberConfirmed + amount;
            }
            else
            {
                updates[$"members/{uid}/pendingCount"] = memberPending + 1;
            }

            updates[$"deposits/{depKey}"] = depData;

            await RtdbClient.UpdateAsync(groupPath, updates);
            AnalyticsService.LogGroupDepositSubmitted(amount, isAdmin);
        }

        public async Task ReviewDepositAsync(string groupId, GroupDeposit deposit, string adminUid, bool approve)
        {
            string groupPath = $"groups/{groupId}";
            Dictionary<string, object> depDict = RtdbClient.AsDict(await RtdbClient.GetAsync($"{groupPath}/deposits/{deposit.Id}"));
            if (depDict == null)
                throw new Exception("Catatan setoran tidak ditemukan.");

            string currentStatus = RtdbClient.GetString(depDict, "status");
            if (!string.Equals(currentStatus, "pending", StringComparison.OrdinalIgnoreCase))
                throw new Exception("Setoran ini sudah diproses.");

            object rawCollected = await RtdbClient.GetAsync($"{groupPath}/collectedAmount");
            Dictionary<string, object> memberDict = RtdbClient.AsDict(await RtdbClient.GetAsync($"{groupPath}/members/{deposit.MemberId}"));

            var updates = new Dictionary<string, object>
            {
                { $"deposits/{deposit.Id}/status", approve ? "confirmed" : "rejected" },
                { $"deposits/{deposit.Id}/reviewedAt", RtdbClient.ServerTimestamp },
                { $"deposits/{deposit.Id}/reviewedBy", adminUid }
            };

            if (memberDict != null)
            {
                int currentPending = (int)RtdbClient.GetLong(memberDict, "pendingCount");
                long currentConfirmed = RtdbClient.GetLong(memberDict, "totalConfirmed");
                updates[$"members/{deposit.MemberId}/pendingCount"] = Math.Max(0, currentPending - 1);
                if (approve)
                    updates[$"members/{deposit.MemberId}/totalConfirmed"] = currentConfirmed + deposit.Amount;
            }

            if (approve)
            {
                long groupCollected = rawCollected != null ? Convert.ToInt64(rawCollected) : 0L;
                updates["collectedAmount"] = groupCollected + deposit.Amount;
                updates["updatedAt"] = RtdbClient.ServerTimestamp;
            }

            await RtdbClient.UpdateAsync(groupPath, updates);
            AnalyticsService.LogGroupDepositReviewed(deposit.Amount, approve);
        }

        private async Task<string> GenerateUniqueInviteCodeAsync()
        {
            for (int attempt = 0; attempt < 5; attempt++)
            {
                string candidate = CurrencyFormatter.GenerateInviteCode(6);
                object existing = await RtdbClient.GetAsync($"inviteCodes/{candidate}");
                if (existing == null)
                    return candidate;
            }
            return CurrencyFormatter.GenerateInviteCode(8);
        }

        private static SavingsGroup MapGroup(string id, IDictionary<string, object> doc)
        {
            var memberIds = new List<string>();
            if (doc.TryGetValue("memberIds", out object rawIds))
            {
                Dictionary<string, object> idsDict = RtdbClient.AsDict(rawIds);
                if (idsDict != null)
                {
                    foreach (string key in idsDict.Keys)
                    {
                        if (!string.IsNullOrEmpty(key))
                            memberIds.Add(key);
                    }
                }
            }

            return new SavingsGroup
            {
                Id = id,
                Name = RtdbClient.GetString(doc, "name"),
                InviteCode = RtdbClient.GetString(doc, "inviteCode"),
                AdminId = RtdbClient.GetString(doc, "adminId"),
                TargetAmount = RtdbClient.GetLong(doc, "targetAmount"),
                CollectedAmount = RtdbClient.GetLong(doc, "collectedAmount"),
                Deadline = RtdbClient.GetString(doc, "deadline"),
                MemberIds = memberIds,
                MemberCount = Math.Max(memberIds.Count, (int)RtdbClient.GetLong(doc, "memberCount")),
                CreatedAtUtc = RtdbClient.GetDate(doc, "createdAt", DateTime.UtcNow)
            };
        }

        private static GroupMember MapMember(string id, IDictionary<string, object> doc)
        {
            return new GroupMember
            {
                Uid = RtdbClient.GetString(doc, "uid", id),
                DisplayName = RtdbClient.GetString(doc, "displayName", "Anggota"),
                Role = RtdbClient.GetString(doc, "role", "member"),
                TotalConfirmed = RtdbClient.GetLong(doc, "totalConfirmed"),
                PendingCount = (int)RtdbClient.GetLong(doc, "pendingCount"),
                JoinedAtUtc = RtdbClient.GetDate(doc, "joinedAt", DateTime.UtcNow)
            };
        }

        private static GroupDeposit MapDeposit(string id, IDictionary<string, object> doc)
        {
            return new GroupDeposit
            {
                Id = id,
                MemberId = RtdbClient.GetString(doc, "memberId"),
                MemberName = RtdbClient.GetString(doc, "memberName", "Anggota"),
                Amount = RtdbClient.GetLong(doc, "amount"),
                Note = RtdbClient.GetString(doc, "note"),
                Status = RtdbClient.GetString(doc, "status", "pending"),
                CreatedAtUtc = RtdbClient.GetDate(doc, "createdAt", DateTime.UtcNow)
            };
        }
    }
}
