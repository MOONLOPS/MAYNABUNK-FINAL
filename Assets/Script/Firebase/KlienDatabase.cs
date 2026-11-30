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

public static class KlienDatabase
{
    private const string KarakterKunci = "-0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ_abcdefghijklmnopqrstuvwxyz";

#if UNITY_EDITOR || UNITY_STANDALONE
    private static readonly object KunciPantau = new object();
    private static readonly List<LanggananPantau> DaftarPantau = new List<LanggananPantau>();
    private static readonly object KunciUrut = new object();
    private static readonly System.Random AcakKunci = new System.Random();
    private static readonly object KunciDns = new object();
    private static readonly Dictionary<string, (IPAddress ip, DateTime kedaluwarsaUtc)> CacheDns =
        new Dictionary<string, (IPAddress ip, DateTime kedaluwarsaUtc)>(StringComparer.OrdinalIgnoreCase);

    private static long _waktuKunciTerakhir;
    private static readonly int[] _hurufAcakTerakhir = new int[12];
    private static volatile string _urlDatabaseTersimpan;

    private class LanggananPantau
    {
        public CancellationTokenSource Cts;
        public TaskCompletionSource<bool> SinyalBangun;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        _urlDatabaseTersimpan = null;
        lock (KunciDns)
            CacheDns.Clear();
        TutupSemuaListener();
    }
#endif

    public static object WaktuServer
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

    public static string BuatKunciUnik()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        lock (KunciUrut)
        {
            long sekarang = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            bool waktuSama = sekarang == _waktuKunciTerakhir;
            _waktuKunciTerakhir = sekarang;

            char[] hurufWaktu = new char[8];
            long t = sekarang;
            for (int i = 7; i >= 0; i--)
            {
                hurufWaktu[i] = KarakterKunci[(int)(t % 64)];
                t /= 64;
            }

            if (!waktuSama)
            {
                for (int i = 0; i < 12; i++)
                    _hurufAcakTerakhir[i] = AcakKunci.Next(64);
            }
            else
            {
                int idx;
                for (idx = 11; idx >= 0 && _hurufAcakTerakhir[idx] == 63; idx--)
                    _hurufAcakTerakhir[idx] = 0;
                if (idx >= 0)
                    _hurufAcakTerakhir[idx]++;
            }

            var sb = new StringBuilder(20);
            sb.Append(hurufWaktu);
            for (int i = 0; i < 12; i++)
                sb.Append(KarakterKunci[_hurufAcakTerakhir[i]]);
            return sb.ToString();
        }
#else
        return FirebaseDatabase.DefaultInstance.RootReference.Push().Key;
#endif
    }

    public static void TutupSemuaListener()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        lock (KunciPantau)
        {
            foreach (LanggananPantau sub in DaftarPantau)
            {
                try { sub.Cts?.Cancel(); } catch { }
                try { sub.SinyalBangun?.TrySetResult(true); } catch { }
            }
            DaftarPantau.Clear();
        }
#endif
    }

    public static async Task<object> AmbilAsync(string pathRelatif, bool sertakanAuth = true)
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        string baseUrl = PastikanUrlDatabase();
        string url = await BuatUrlAsync(baseUrl, pathRelatif, sertakanAuth).ConfigureAwait(false);
        (int statusCode, string body) = await KirimHttpsIpv4Async("GET", url, null, CancellationToken.None).ConfigureAwait(false);
        if (statusCode < 200 || statusCode >= 300)
            throw BuatErrorHttp(statusCode, body);

        if (string.IsNullOrWhiteSpace(body) || body.Trim() == "null")
            return null;

        return KonversiJson(JToken.Parse(body));
#else
        DataSnapshot snap = await AmbilRef(pathRelatif).GetValueAsync();
        return snap != null && snap.Exists ? snap.Value : null;
#endif
    }

    public static async Task SimpanAsync(string pathRelatif, object nilai)
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        string baseUrl = PastikanUrlDatabase();
        string url = await BuatUrlAsync(baseUrl, pathRelatif).ConfigureAwait(false);
        string json = JsonConvert.SerializeObject(nilai);
        (int statusCode, string body) = await KirimHttpsIpv4Async("PUT", url, json, CancellationToken.None).ConfigureAwait(false);
        if (statusCode < 200 || statusCode >= 300)
            throw BuatErrorHttp(statusCode, body);
        PicuListenerAktif();
#else
        await AmbilRef(pathRelatif).SetValueAsync(nilai);
#endif
    }

    public static async Task PerbaruiAsync(string pathRelatif, Dictionary<string, object> pembaruan)
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        string baseUrl = PastikanUrlDatabase();
        string url = await BuatUrlAsync(baseUrl, pathRelatif).ConfigureAwait(false);
        string json = JsonConvert.SerializeObject(
            pembaruan,
            new JsonSerializerSettings { NullValueHandling = NullValueHandling.Include });
        (int statusCode, string body) = await KirimHttpsIpv4Async("PATCH", url, json, CancellationToken.None).ConfigureAwait(false);
        if (statusCode < 200 || statusCode >= 300)
            throw BuatErrorHttp(statusCode, body);
        PicuListenerAktif();
#else
        await AmbilRef(pathRelatif).UpdateChildrenAsync(pembaruan);
#endif
    }

    public static Action Pantau(string pathRelatif, Action<object> saatBerubah, Action<string> saatError)
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        string baseUrl = PastikanUrlDatabase();
        var cts = new CancellationTokenSource();
        var sub = new LanggananPantau { Cts = cts };
        lock (KunciPantau)
            DaftarPantau.Add(sub);

        _ = Task.Run(async () =>
        {
            string jsonTerakhir = "__UNINIT__";
            string errorTerakhir = null;

            while (!cts.IsCancellationRequested)
            {
                try
                {
                    string url = await BuatUrlAsync(baseUrl, pathRelatif).ConfigureAwait(false);
                    (int statusCode, string body) = await KirimHttpsIpv4Async("GET", url, null, cts.Token).ConfigureAwait(false);
                    if (statusCode < 200 || statusCode >= 300)
                    {
                        string err = AmbilPesanErrorHttp(body, $"HTTP {statusCode}");
                        if (err != errorTerakhir)
                        {
                            errorTerakhir = err;
                            saatError?.Invoke(err);
                        }
                    }
                    else
                    {
                        errorTerakhir = null;
                        string norm = string.IsNullOrWhiteSpace(body) ? "null" : body.Trim();
                        if (norm != jsonTerakhir)
                        {
                            jsonTerakhir = norm;
                            object parsed = norm == "null" ? null : KonversiJson(JToken.Parse(norm));
                            saatBerubah?.Invoke(parsed);
                        }
                    }
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    if (!cts.IsCancellationRequested && ex.Message != errorTerakhir)
                    {
                        errorTerakhir = ex.Message;
                        saatError?.Invoke(ex.Message);
                    }
                }

                if (cts.IsCancellationRequested) break;

                var wake = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                lock (KunciPantau)
                    sub.SinyalBangun = wake;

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
            lock (KunciPantau)
                DaftarPantau.Remove(sub);
            try { cts.Cancel(); } catch { }
            try { sub.SinyalBangun?.TrySetResult(true); } catch { }
        };
#else
        DatabaseReference targetRef = AmbilRef(pathRelatif);
        EventHandler<ValueChangedEventArgs> handler = (sender, args) =>
        {
            if (args.DatabaseError != null)
            {
                saatError?.Invoke(args.DatabaseError.Message);
                return;
            }
            object val = args.Snapshot != null && args.Snapshot.Exists ? args.Snapshot.Value : null;
            saatBerubah?.Invoke(val);
        };
        targetRef.ValueChanged += handler;
        return () => targetRef.ValueChanged -= handler;
#endif
    }

    public static Dictionary<string, object> KeDict(object obj)
    {
        if (obj == null) return null;
        if (obj is Dictionary<string, object> cocok)
            return cocok;

        if (obj is IDictionary dict)
        {
            var salinan = new Dictionary<string, object>();
            foreach (DictionaryEntry entri in dict)
            {
                if (entri.Key != null)
                    salinan[entri.Key.ToString()] = entri.Value;
            }
            return salinan;
        }

        return null;
    }

    public static string AmbilTeks(IDictionary<string, object> dict, string kunci, string cadangan = "")
    {
        if (dict == null || !dict.TryGetValue(kunci, out object val) || val == null)
            return cadangan;
        return val.ToString();
    }

    public static long AmbilAngka(IDictionary<string, object> dict, string kunci)
    {
        if (dict == null || !dict.TryGetValue(kunci, out object val) || val == null)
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

    public static DateTime AmbilTanggal(IDictionary<string, object> dict, string kunci, DateTime cadangan)
    {
        return AmbilTanggalOpsional(dict, kunci) ?? cadangan;
    }

    public static DateTime? AmbilTanggalOpsional(IDictionary<string, object> dict, string kunci)
    {
        if (dict == null || !dict.TryGetValue(kunci, out object val) || val == null)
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
    private static async Task<IPAddress> CariIpv4Async(string host)
    {
        lock (KunciDns)
        {
            if (CacheDns.TryGetValue(host, out var cached) && cached.kedaluwarsaUtc > DateTime.UtcNow)
                return cached.ip;
        }

        IPAddress[] daftarIp = await Dns.GetHostAddressesAsync(host).ConfigureAwait(false);
        if (daftarIp == null || daftarIp.Length == 0)
            throw new InvalidOperationException($"DNS tidak menemukan alamat untuk {host}.");

        IPAddress terpilih = null;
        foreach (IPAddress addr in daftarIp)
        {
            if (addr.AddressFamily == AddressFamily.InterNetwork)
            {
                terpilih = addr;
                break;
            }
        }
        if (terpilih == null)
            terpilih = daftarIp[0];

        lock (KunciDns)
            CacheDns[host] = (terpilih, DateTime.UtcNow.AddMinutes(5));

        return terpilih;
    }

    private static async Task<(int statusCode, string body)> KirimHttpsIpv4Async(
        string method,
        string fullUrl,
        string jsonBody,
        CancellationToken ct)
    {
        var uri = new Uri(fullUrl);
        int port = uri.Port > 0 ? uri.Port : 443;
        IPAddress ip = await CariIpv4Async(uri.Host).ConfigureAwait(false);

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
                        int headerEnd = CariAkhirHeader(raw);
                        if (headerEnd < 0)
                            throw new IOException("Respons HTTP dari Realtime Database tidak lengkap.");

                        string headers = Encoding.ASCII.GetString(raw, 0, headerEnd);
                        int statusCode = BacaStatusCode(headers);

                        int bodyOffset = headerEnd + 4;
                        int bodyLen = raw.Length - bodyOffset;
                        byte[] respBodyBytes = new byte[Math.Max(0, bodyLen)];
                        if (bodyLen > 0)
                            Buffer.BlockCopy(raw, bodyOffset, respBodyBytes, 0, bodyLen);

                        if (headers.IndexOf("Transfer-Encoding: chunked", StringComparison.OrdinalIgnoreCase) >= 0)
                            respBodyBytes = DekodeChunked(respBodyBytes);

                        string text = Encoding.UTF8.GetString(respBodyBytes);
                        return (statusCode, text);
                    }
                }
            }
        }
    }

    private static int CariAkhirHeader(byte[] raw)
    {
        for (int i = 0; i <= raw.Length - 4; i++)
        {
            if (raw[i] == 13 && raw[i + 1] == 10 && raw[i + 2] == 13 && raw[i + 3] == 10)
                return i;
        }
        return -1;
    }

    private static int BacaStatusCode(string headers)
    {
        int lineEnd = headers.IndexOf("\r\n", StringComparison.Ordinal);
        string firstLine = lineEnd >= 0 ? headers.Substring(0, lineEnd) : headers;
        string[] parts = firstLine.Split(' ');
        if (parts.Length >= 2 && int.TryParse(parts[1], out int code))
            return code;
        return 0;
    }

    private static byte[] DekodeChunked(byte[] input)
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

    private static void PicuListenerAktif()
    {
        lock (KunciPantau)
        {
            foreach (LanggananPantau sub in DaftarPantau)
            {
                try { sub.SinyalBangun?.TrySetResult(true); } catch { }
            }
        }
    }

    private static string PastikanUrlDatabase()
    {
        string cached = _urlDatabaseTersimpan;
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
        _urlDatabaseTersimpan = normalized;
        return normalized;
    }

    private static async Task<string> BuatUrlAsync(string baseUrl, string pathRelatif, bool sertakanAuth = true)
    {
        string clean = (pathRelatif ?? string.Empty).Trim('/');
        string pathUrl = string.IsNullOrEmpty(clean) ? $"{baseUrl}/.json" : $"{baseUrl}/{clean}.json";

        if (!sertakanAuth)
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

    private static Exception BuatErrorHttp(int statusCode, string body)
    {
        string err = AmbilPesanErrorHttp(body, $"HTTP {statusCode}");
        Debug.LogError($"[Maynabunk] RTDB HTTP {statusCode}: {err}");
        return new Exception($"Realtime Database error ({statusCode}): {err}");
    }

    private static string AmbilPesanErrorHttp(string body, string fallback)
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

    private static object KonversiJson(JToken token)
    {
        if (token == null || token.Type == JTokenType.Null || token.Type == JTokenType.Undefined)
            return null;

        if (token is JObject obj)
        {
            var dict = new Dictionary<string, object>();
            foreach (JProperty prop in obj.Properties())
                dict[prop.Name] = KonversiJson(prop.Value);
            return dict;
        }

        if (token is JArray arr)
        {
            var list = new List<object>(arr.Count);
            foreach (JToken item in arr)
                list.Add(KonversiJson(item));
            return list;
        }

        if (token is JValue val)
            return val.Value;

        return token.ToString();
    }
#else
    private static DatabaseReference AmbilRef(string pathRelatif)
    {
        DatabaseReference root = FirebaseDatabase.DefaultInstance.RootReference;
        string clean = (pathRelatif ?? string.Empty).Trim('/');
        return string.IsNullOrEmpty(clean) ? root : root.Child(clean);
    }
#endif
}

