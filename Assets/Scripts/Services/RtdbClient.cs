using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Firebase;
using Firebase.Auth;
using UnityEngine;
#if UNITY_EDITOR || UNITY_STANDALONE
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
#else
using Firebase.Database;
#endif

namespace Maynabunk.Services
{
    public static class RtdbClient
    {
        private const string PushChars = "-0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ_abcdefghijklmnopqrstuvwxyz";

#if UNITY_EDITOR || UNITY_STANDALONE
        private static readonly object PollLock = new object();
        private static readonly List<PollSubscription> ActivePolls = new List<PollSubscription>();
        private static readonly object PushLock = new object();
        private static readonly System.Random PushRng = new System.Random();
        private static readonly object DnsLock = new object();
        private static readonly Dictionary<string, (IPAddress ip, DateTime expiresUtc)> DnsCache =
            new Dictionary<string, (IPAddress ip, DateTime expiresUtc)>(StringComparer.OrdinalIgnoreCase);

        private static long _lastPushTime;
        private static readonly int[] _lastRandChars = new int[12];
        private static volatile string _cachedDatabaseUrl;

        private class PollSubscription
        {
            public CancellationTokenSource Cts;
            public TaskCompletionSource<bool> WakeSignal;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            _cachedDatabaseUrl = null;
            lock (DnsLock)
                DnsCache.Clear();
            ShutdownAllListeners();
        }
#endif

        public static object ServerTimestamp
        {
            get
            {
#if UNITY_EDITOR || UNITY_STANDALONE
                return new Dictionary<string, object> { { ".sv", "timestamp" } };
#else
                return ServerValue.Timestamp;
#endif
            }
        }

        public static string GeneratePushKey()
        {
#if UNITY_EDITOR || UNITY_STANDALONE
            lock (PushLock)
            {
                long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                bool duplicateTime = now == _lastPushTime;
                _lastPushTime = now;

                char[] timeChars = new char[8];
                long t = now;
                for (int i = 7; i >= 0; i--)
                {
                    timeChars[i] = PushChars[(int)(t % 64)];
                    t /= 64;
                }

                if (!duplicateTime)
                {
                    for (int i = 0; i < 12; i++)
                        _lastRandChars[i] = PushRng.Next(64);
                }
                else
                {
                    int idx;
                    for (idx = 11; idx >= 0 && _lastRandChars[idx] == 63; idx--)
                        _lastRandChars[idx] = 0;
                    if (idx >= 0)
                        _lastRandChars[idx]++;
                }

                var sb = new StringBuilder(20);
                sb.Append(timeChars);
                for (int i = 0; i < 12; i++)
                    sb.Append(PushChars[_lastRandChars[i]]);
                return sb.ToString();
            }
#else
            return FirebaseDatabase.DefaultInstance.RootReference.Push().Key;
#endif
        }

        public static void ShutdownAllListeners()
        {
#if UNITY_EDITOR || UNITY_STANDALONE
            lock (PollLock)
            {
                foreach (PollSubscription sub in ActivePolls)
                {
                    try { sub.Cts?.Cancel(); } catch { }
                    try { sub.WakeSignal?.TrySetResult(true); } catch { }
                }
                ActivePolls.Clear();
            }
#endif
        }

        public static async Task<object> GetAsync(string relativePath, bool includeAuth = true)
        {
#if UNITY_EDITOR || UNITY_STANDALONE
            string baseUrl = EnsureDatabaseBaseUrl();
            string url = await BuildUrlAsync(baseUrl, relativePath, includeAuth).ConfigureAwait(false);
            (int statusCode, string body) = await SendIpv4HttpsAsync("GET", url, null, CancellationToken.None).ConfigureAwait(false);
            if (statusCode < 200 || statusCode >= 300)
                throw BuildHttpException(statusCode, body);

            if (string.IsNullOrWhiteSpace(body) || body.Trim() == "null")
                return null;

            return ConvertJToken(JToken.Parse(body));
#else
            DataSnapshot snap = await GetRef(relativePath).GetValueAsync();
            return snap != null && snap.Exists ? snap.Value : null;
#endif
        }

        public static async Task SetAsync(string relativePath, object value)
        {
#if UNITY_EDITOR || UNITY_STANDALONE
            string baseUrl = EnsureDatabaseBaseUrl();
            string url = await BuildUrlAsync(baseUrl, relativePath).ConfigureAwait(false);
            string json = JsonConvert.SerializeObject(value);
            (int statusCode, string body) = await SendIpv4HttpsAsync("PUT", url, json, CancellationToken.None).ConfigureAwait(false);
            if (statusCode < 200 || statusCode >= 300)
                throw BuildHttpException(statusCode, body);
            TriggerActivePolls();
#else
            await GetRef(relativePath).SetValueAsync(value);
#endif
        }

        public static async Task UpdateAsync(string relativePath, Dictionary<string, object> updates)
        {
#if UNITY_EDITOR || UNITY_STANDALONE
            string baseUrl = EnsureDatabaseBaseUrl();
            string url = await BuildUrlAsync(baseUrl, relativePath).ConfigureAwait(false);
            string json = JsonConvert.SerializeObject(updates);
            (int statusCode, string body) = await SendIpv4HttpsAsync("PATCH", url, json, CancellationToken.None).ConfigureAwait(false);
            if (statusCode < 200 || statusCode >= 300)
                throw BuildHttpException(statusCode, body);
            TriggerActivePolls();
#else
            await GetRef(relativePath).UpdateChildrenAsync(updates);
#endif
        }

        public static Action Listen(string relativePath, Action<object> onValue, Action<string> onError)
        {
#if UNITY_EDITOR || UNITY_STANDALONE
            string baseUrl = EnsureDatabaseBaseUrl();
            var cts = new CancellationTokenSource();
            var sub = new PollSubscription { Cts = cts };
            lock (PollLock)
                ActivePolls.Add(sub);

            _ = Task.Run(async () =>
            {
                string lastRawJson = "__UNINIT__";
                string lastErr = null;

                while (!cts.IsCancellationRequested)
                {
                    try
                    {
                        string url = await BuildUrlAsync(baseUrl, relativePath).ConfigureAwait(false);
                        (int statusCode, string body) = await SendIpv4HttpsAsync("GET", url, null, cts.Token).ConfigureAwait(false);
                        if (statusCode < 200 || statusCode >= 300)
                        {
                            string err = ExtractErrorMessage(body, $"HTTP {statusCode}");
                            if (err != lastErr)
                            {
                                lastErr = err;
                                onError?.Invoke(err);
                            }
                        }
                        else
                        {
                            lastErr = null;
                            string normalized = string.IsNullOrWhiteSpace(body) ? "null" : body.Trim();
                            if (normalized != lastRawJson)
                            {
                                lastRawJson = normalized;
                                object parsed = normalized == "null" ? null : ConvertJToken(JToken.Parse(normalized));
                                onValue?.Invoke(parsed);
                            }
                        }
                    }
                    catch (OperationCanceledException)
                    {
                        break;
                    }
                    catch (Exception ex)
                    {
                        if (!cts.IsCancellationRequested && ex.Message != lastErr)
                        {
                            lastErr = ex.Message;
                            onError?.Invoke(ex.Message);
                        }
                    }

                    if (cts.IsCancellationRequested) break;

                    var wake = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                    lock (PollLock)
                        sub.WakeSignal = wake;

                    try
                    {
                        await Task.WhenAny(wake.Task, Task.Delay(2500, cts.Token)).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException)
                    {
                        break;
                    }
                }
            });

            return () =>
            {
                lock (PollLock)
                    ActivePolls.Remove(sub);
                try { cts.Cancel(); } catch { }
                try { sub.WakeSignal?.TrySetResult(true); } catch { }
            };
#else
            DatabaseReference targetRef = GetRef(relativePath);
            EventHandler<ValueChangedEventArgs> handler = (sender, args) =>
            {
                if (args.DatabaseError != null)
                {
                    onError?.Invoke(args.DatabaseError.Message);
                    return;
                }
                object val = args.Snapshot != null && args.Snapshot.Exists ? args.Snapshot.Value : null;
                onValue?.Invoke(val);
            };
            targetRef.ValueChanged += handler;
            return () => targetRef.ValueChanged -= handler;
#endif
        }

        public static Dictionary<string, object> AsDict(object obj)
        {
            if (obj == null) return null;
            if (obj is Dictionary<string, object> exact)
                return exact;

            if (obj is IDictionary dict)
            {
                var copy = new Dictionary<string, object>();
                foreach (DictionaryEntry entry in dict)
                {
                    if (entry.Key != null)
                        copy[entry.Key.ToString()] = entry.Value;
                }
                return copy;
            }

            return null;
        }

        public static string GetString(IDictionary<string, object> dict, string key, string fallback = "")
        {
            if (dict == null || !dict.TryGetValue(key, out object val) || val == null)
                return fallback;
            return val.ToString();
        }

        public static long GetLong(IDictionary<string, object> dict, string key)
        {
            if (dict == null || !dict.TryGetValue(key, out object val) || val == null)
                return 0L;
            try
            {
                return Convert.ToInt64(val);
            }
            catch
            {
                return 0L;
            }
        }

        public static DateTime GetDate(IDictionary<string, object> dict, string key, DateTime fallback)
        {
            return GetNullableDate(dict, key) ?? fallback;
        }

        public static DateTime? GetNullableDate(IDictionary<string, object> dict, string key)
        {
            if (dict == null || !dict.TryGetValue(key, out object val) || val == null)
                return null;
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

#if UNITY_EDITOR || UNITY_STANDALONE
        private static async Task<IPAddress> ResolveIpv4Async(string host)
        {
            lock (DnsLock)
            {
                if (DnsCache.TryGetValue(host, out var cached) && cached.expiresUtc > DateTime.UtcNow)
                    return cached.ip;
            }

            IPAddress[] addresses = await Dns.GetHostAddressesAsync(host).ConfigureAwait(false);
            if (addresses == null || addresses.Length == 0)
                throw new InvalidOperationException($"DNS tidak menemukan alamat untuk {host}.");

            IPAddress selected = null;
            foreach (IPAddress addr in addresses)
            {
                if (addr.AddressFamily == AddressFamily.InterNetwork)
                {
                    selected = addr;
                    break;
                }
            }
            if (selected == null)
                selected = addresses[0];

            lock (DnsLock)
                DnsCache[host] = (selected, DateTime.UtcNow.AddMinutes(5));

            return selected;
        }

        private static async Task<(int statusCode, string body)> SendIpv4HttpsAsync(
            string method,
            string fullUrl,
            string jsonBody,
            CancellationToken ct)
        {
            var uri = new Uri(fullUrl);
            int port = uri.Port > 0 ? uri.Port : 443;
            IPAddress ip = await ResolveIpv4Async(uri.Host).ConfigureAwait(false);

            using (var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(ct))
            {
                linkedCts.CancelAfter(15000);

                using (var tcp = new TcpClient(ip.AddressFamily))
                using (linkedCts.Token.Register(() => { try { tcp.Close(); } catch { } }))
                {
                    await tcp.ConnectAsync(ip, port).ConfigureAwait(false);

                    using (var ssl = new SslStream(tcp.GetStream(), false))
                    {
                        await ssl.AuthenticateAsClientAsync(uri.Host).ConfigureAwait(false);

                        byte[] bodyBytes = jsonBody != null ? Encoding.UTF8.GetBytes(jsonBody) : null;
                        var sb = new StringBuilder();
                        sb.Append(method).Append(' ').Append(uri.PathAndQuery).Append(" HTTP/1.1\r\n");
                        sb.Append("Host: ").Append(uri.Host).Append("\r\n");
                        sb.Append("Accept: application/json\r\n");
                        sb.Append("Accept-Encoding: identity\r\n");
                        sb.Append("Connection: close\r\n");
                        if (bodyBytes != null)
                        {
                            sb.Append("Content-Type: application/json; charset=utf-8\r\n");
                            sb.Append("Content-Length: ").Append(bodyBytes.Length).Append("\r\n");
                        }
                        sb.Append("\r\n");

                        byte[] headerBytes = Encoding.ASCII.GetBytes(sb.ToString());
                        await ssl.WriteAsync(headerBytes, 0, headerBytes.Length, linkedCts.Token).ConfigureAwait(false);
                        if (bodyBytes != null && bodyBytes.Length > 0)
                            await ssl.WriteAsync(bodyBytes, 0, bodyBytes.Length, linkedCts.Token).ConfigureAwait(false);
                        await ssl.FlushAsync(linkedCts.Token).ConfigureAwait(false);

                        using (var ms = new MemoryStream())
                        {
                            byte[] buffer = new byte[8192];
                            while (true)
                            {
                                int read = await ssl.ReadAsync(buffer, 0, buffer.Length, linkedCts.Token).ConfigureAwait(false);
                                if (read <= 0) break;
                                ms.Write(buffer, 0, read);
                            }

                            byte[] raw = ms.ToArray();
                            int headerEnd = FindHeaderEnd(raw);
                            if (headerEnd < 0)
                                throw new IOException("Respons HTTP dari Realtime Database tidak lengkap.");

                            string headers = Encoding.ASCII.GetString(raw, 0, headerEnd);
                            int statusCode = ParseStatusCode(headers);

                            int bodyOffset = headerEnd + 4;
                            int bodyLen = raw.Length - bodyOffset;
                            byte[] respBodyBytes = new byte[Math.Max(0, bodyLen)];
                            if (bodyLen > 0)
                                Buffer.BlockCopy(raw, bodyOffset, respBodyBytes, 0, bodyLen);

                            if (headers.IndexOf("Transfer-Encoding: chunked", StringComparison.OrdinalIgnoreCase) >= 0)
                                respBodyBytes = DecodeChunked(respBodyBytes);

                            string text = Encoding.UTF8.GetString(respBodyBytes);
                            return (statusCode, text);
                        }
                    }
                }
            }
        }

        private static int FindHeaderEnd(byte[] raw)
        {
            for (int i = 0; i <= raw.Length - 4; i++)
            {
                if (raw[i] == 13 && raw[i + 1] == 10 && raw[i + 2] == 13 && raw[i + 3] == 10)
                    return i;
            }
            return -1;
        }

        private static int ParseStatusCode(string headers)
        {
            int lineEnd = headers.IndexOf("\r\n", StringComparison.Ordinal);
            string firstLine = lineEnd >= 0 ? headers.Substring(0, lineEnd) : headers;
            string[] parts = firstLine.Split(' ');
            if (parts.Length >= 2 && int.TryParse(parts[1], out int code))
                return code;
            return 0;
        }

        private static byte[] DecodeChunked(byte[] input)
        {
            using (var output = new MemoryStream())
            {
                int pos = 0;
                while (pos < input.Length)
                {
                    int lineEnd = -1;
                    for (int i = pos; i <= input.Length - 2; i++)
                    {
                        if (input[i] == 13 && input[i + 1] == 10)
                        {
                            lineEnd = i;
                            break;
                        }
                    }
                    if (lineEnd < 0) break;

                    string hexLen = Encoding.ASCII.GetString(input, pos, lineEnd - pos);
                    int semi = hexLen.IndexOf(';');
                    if (semi >= 0) hexLen = hexLen.Substring(0, semi);

                    if (!int.TryParse(hexLen.Trim(), System.Globalization.NumberStyles.HexNumber, null, out int chunkSize))
                        break;

                    pos = lineEnd + 2;
                    if (chunkSize <= 0) break;

                    int toCopy = Math.Min(chunkSize, input.Length - pos);
                    output.Write(input, pos, toCopy);
                    pos += toCopy + 2;
                }
                return output.ToArray();
            }
        }

        private static void TriggerActivePolls()
        {
            lock (PollLock)
            {
                foreach (PollSubscription sub in ActivePolls)
                {
                    try { sub.WakeSignal?.TrySetResult(true); } catch { }
                }
            }
        }

        private static string EnsureDatabaseBaseUrl()
        {
            string cached = _cachedDatabaseUrl;
            if (!string.IsNullOrWhiteSpace(cached))
                return cached;

            string url = null;
            try { url = FirebaseApp.DefaultInstance?.Options?.DatabaseUrl?.ToString(); } catch { }

            if (string.IsNullOrWhiteSpace(url))
            {
                string[] candidates =
                {
                    Path.Combine(Application.streamingAssetsPath, "google-services-desktop.json"),
                    Path.Combine(Application.dataPath, "google-services.json")
                };

                foreach (string path in candidates)
                {
                    if (!File.Exists(path)) continue;
                    try
                    {
                        JObject json = JObject.Parse(File.ReadAllText(path));
                        string parsed = json["project_info"]?["firebase_url"]?.ToString();
                        if (!string.IsNullOrWhiteSpace(parsed))
                        {
                            url = parsed;
                            break;
                        }
                    }
                    catch { }
                }
            }

            if (string.IsNullOrWhiteSpace(url))
                throw new InvalidOperationException("URL Firebase Realtime Database (firebase_url) tidak ditemukan di google-services.json.");

            string normalized = url.Trim().TrimEnd('/');
            _cachedDatabaseUrl = normalized;
            return normalized;
        }

        private static async Task<string> BuildUrlAsync(string baseUrl, string relativePath, bool includeAuth = true)
        {
            string clean = (relativePath ?? string.Empty).Trim('/');
            string pathUrl = string.IsNullOrEmpty(clean) ? $"{baseUrl}/.json" : $"{baseUrl}/{clean}.json";

            if (!includeAuth)
                return pathUrl;

            FirebaseUser user = null;
            try { user = FirebaseAuth.DefaultInstance?.CurrentUser; } catch { }

            if (user != null)
            {
                Task<string> tokenTask = user.TokenAsync(false);
                Task completed = await Task.WhenAny(tokenTask, Task.Delay(5000)).ConfigureAwait(false);
                if (completed == tokenTask && !tokenTask.IsFaulted && !tokenTask.IsCanceled)
                {
                    string token = tokenTask.Result;
                    if (!string.IsNullOrEmpty(token))
                        pathUrl += "?auth=" + Uri.EscapeDataString(token);
                }
            }

            return pathUrl;
        }

        private static Exception BuildHttpException(int statusCode, string body)
        {
            string err = ExtractErrorMessage(body, $"HTTP {statusCode}");
            Debug.LogError($"[Maynabunk] RTDB HTTP {statusCode}: {err}");
            return new Exception($"Realtime Database error ({statusCode}): {err}");
        }

        private static string ExtractErrorMessage(string body, string fallback)
        {
            if (string.IsNullOrWhiteSpace(body)) return fallback;
            try
            {
                JObject obj = JObject.Parse(body);
                string msg = obj["error"]?.ToString();
                if (!string.IsNullOrWhiteSpace(msg))
                    return msg;
            }
            catch { }
            return body.Length > 200 ? body.Substring(0, 200) : body;
        }

        private static object ConvertJToken(JToken token)
        {
            if (token == null || token.Type == JTokenType.Null || token.Type == JTokenType.Undefined)
                return null;

            if (token is JObject obj)
            {
                var dict = new Dictionary<string, object>();
                foreach (JProperty prop in obj.Properties())
                    dict[prop.Name] = ConvertJToken(prop.Value);
                return dict;
            }

            if (token is JArray arr)
            {
                var list = new List<object>(arr.Count);
                foreach (JToken item in arr)
                    list.Add(ConvertJToken(item));
                return list;
            }

            if (token is JValue val)
                return val.Value;

            return token.ToString();
        }
#else
        private static DatabaseReference GetRef(string relativePath)
        {
            DatabaseReference root = FirebaseDatabase.DefaultInstance.RootReference;
            string clean = (relativePath ?? string.Empty).Trim('/');
            return string.IsNullOrEmpty(clean) ? root : root.Child(clean);
        }
#endif
    }
}
