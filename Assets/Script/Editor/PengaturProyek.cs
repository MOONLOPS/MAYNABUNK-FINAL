using System;
using System.Collections.Generic;
using System.IO;
using Unity.CodeEditor;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class PengaturProyek
{
    private const string DirGambar = "Assets/Gambar";
    private const string DirScene = "Assets/Scene";
    private const string DirAnimasi = "Assets/Animasi";
    private const string Vs2026Path = @"C:\Program Files\Microsoft Visual Studio\18\Community\Common7\IDE\devenv.exe";

    private static readonly Color LatarMint = WarnaHex("#DCFFDA");
    private static readonly Color Emas = WarnaHex("#D6AC2C");
    private static readonly Color TealGelap = WarnaHex("#216B59");
    private static readonly Color TealSedang = WarnaHex("#4E9180");
    private static readonly Color HijauTrack = WarnaHex("#BCE6BA");
    private static readonly Color MintLembut = WarnaHex("#EAF4E8");
    private static readonly Color KremHangat = WarnaHex("#F5E29F");
    private static readonly Color AbuRedup = WarnaHex("#8C9A96");
    private static readonly Color TeksInput = WarnaHex("#2C4A42");
    private static readonly Color MerahHapus = WarnaHex("#D94B4B");
    private static readonly Color LatarGelap = new Color(0f, 0f, 0f, 0.56f);

    private class SetGambar
    {
        public Sprite Kartu;
        public Sprite PilSedang;
        public Sprite PilGarisTeal;
        public Sprite PilBesar;
        public Sprite PilKecil;
        public Sprite PilProgress;
        public Sprite KotakGarisTeal;
        public Sprite Lingkaran;
        public Sprite GarisBawah;
        public Sprite GambarImpian;
        public Sprite IkonCentang;
        public Sprite PanahKembali;
        public Sprite IkonUser;
        public Sprite IkonGembok;
        public Sprite IkonReload;
        public Sprite IkonMenu;
    }

    private class SetAnimasi
    {
        public RuntimeAnimatorController KontrolerLoading;
        public RuntimeAnimatorController KontrolerMenu;
    }

    private class SetFont
    {
        public Font MontserratExtraBold;
        public Font MontserratBold;
        public Font PoppinsRegular;
        public Font PoppinsSemiBold;
        public Font PoppinsBold;
    }

    [MenuItem("Maynabunk/Setup Project & Bangun 12 Scene (Legacy UI)")]
    public static string SetupSemua()
    {
        AturVisualStudio();
        AturAndroidPlayer();

        SetGambar gambar = BuatSemuaGambar();
        SetFont font = MuatSemuaFont();
        SetAnimasi anim = BuatSemuaAnimasi();

        var daftarBuild = new List<EditorBuildSettingsScene>
        {
            BangunScene(NamaScene.Login, LatarMint, (konten, canvas) =>
            {
                HalamanLogin h = BuatPengelola<HalamanLogin>();
                IsiHalamanLogin(h, konten, gambar, font);
                h.LupaSandi = BuatPanelLupaSandi(canvas, gambar, font);
                h.Loading = BuatPanelLoading(canvas, gambar, font, anim.KontrolerLoading);
                h.Popup = BuatPanelPopup(canvas, gambar, font);
                h.GambarDefault = gambar.GambarImpian;
            }),
            BangunScene(NamaScene.Beranda, LatarMint, (konten, canvas) =>
            {
                HalamanBeranda h = BuatPengelola<HalamanBeranda>();
                IsiHalamanBeranda(h, konten, gambar, font);
                h.Menu = BuatPanelMenu(canvas, gambar, font, anim.KontrolerMenu);
                h.Loading = BuatPanelLoading(canvas, gambar, font, anim.KontrolerLoading);
                h.Popup = BuatPanelPopup(canvas, gambar, font);
                h.GambarDefault = gambar.GambarImpian;
            }),
            BangunScene(NamaScene.Tabunganku, LatarMint, (konten, canvas) =>
            {
                HalamanTabunganku h = BuatPengelola<HalamanTabunganku>();
                IsiHalamanTabunganku(h, konten, gambar, font);
                h.Menu = BuatPanelMenu(canvas, gambar, font, anim.KontrolerMenu);
                h.Loading = BuatPanelLoading(canvas, gambar, font, anim.KontrolerLoading);
                h.Popup = BuatPanelPopup(canvas, gambar, font);
                h.GambarDefault = gambar.GambarImpian;
            }),
            BangunScene(NamaScene.TambahImpian, LatarMint, (konten, canvas) =>
            {
                HalamanTambahImpian h = BuatPengelola<HalamanTambahImpian>();
                IsiHalamanTambahImpian(h, konten, gambar, font);
                h.Loading = BuatPanelLoading(canvas, gambar, font, anim.KontrolerLoading);
                h.Popup = BuatPanelPopup(canvas, gambar, font);
                h.GambarDefault = gambar.GambarImpian;
            }),
            BangunScene(NamaScene.DetailTabungan, LatarMint, (konten, canvas) =>
            {
                HalamanDetailTabungan h = BuatPengelola<HalamanDetailTabungan>();
                IsiHalamanDetailTabungan(h, konten, gambar, font);
                h.Loading = BuatPanelLoading(canvas, gambar, font, anim.KontrolerLoading);
                h.Popup = BuatPanelPopup(canvas, gambar, font);
                h.GambarDefault = gambar.GambarImpian;
            }),
            BangunScene(NamaScene.CatatTabungan, LatarMint, (konten, canvas) =>
            {
                HalamanCatatTabungan h = BuatPengelola<HalamanCatatTabungan>();
                IsiHalamanCatatTabungan(h, konten, gambar, font);
                h.Loading = BuatPanelLoading(canvas, gambar, font, anim.KontrolerLoading);
                h.Popup = BuatPanelPopup(canvas, gambar, font);
                h.GambarDefault = gambar.GambarImpian;
            }),
            BangunScene(NamaScene.TargetTercapai, Emas, (konten, canvas) =>
            {
                HalamanTargetTercapai h = BuatPengelola<HalamanTargetTercapai>();
                IsiHalamanTargetTercapai(h, konten, gambar, font);
                h.Loading = BuatPanelLoading(canvas, gambar, font, anim.KontrolerLoading);
                h.Popup = BuatPanelPopup(canvas, gambar, font);
                h.GambarDefault = gambar.GambarImpian;
            }),
            BangunScene(NamaScene.TabunganBersama, LatarMint, (konten, canvas) =>
            {
                HalamanTabunganBersama h = BuatPengelola<HalamanTabunganBersama>();
                IsiHalamanTabunganBersama(h, konten, gambar, font);
                h.Menu = BuatPanelMenu(canvas, gambar, font, anim.KontrolerMenu);
                h.Loading = BuatPanelLoading(canvas, gambar, font, anim.KontrolerLoading);
                h.Popup = BuatPanelPopup(canvas, gambar, font);
                h.GambarDefault = gambar.GambarImpian;
            }),
            BangunScene(NamaScene.BuatGabungGrup, LatarMint, (konten, canvas) =>
            {
                HalamanBuatGabungGrup h = BuatPengelola<HalamanBuatGabungGrup>();
                IsiHalamanBuatGabungGrup(h, konten, gambar, font);
                h.Loading = BuatPanelLoading(canvas, gambar, font, anim.KontrolerLoading);
                h.Popup = BuatPanelPopup(canvas, gambar, font);
                h.GambarDefault = gambar.GambarImpian;
            }),
            BangunScene(NamaScene.DetailGrup, LatarMint, (konten, canvas) =>
            {
                HalamanDetailGrup h = BuatPengelola<HalamanDetailGrup>();
                IsiHalamanDetailGrup(h, konten, gambar, font);
                h.Loading = BuatPanelLoading(canvas, gambar, font, anim.KontrolerLoading);
                h.Popup = BuatPanelPopup(canvas, gambar, font);
                h.GambarDefault = gambar.GambarImpian;
            }),
            BangunScene(NamaScene.SetoranGrup, LatarMint, (konten, canvas) =>
            {
                HalamanSetoranGrup h = BuatPengelola<HalamanSetoranGrup>();
                IsiHalamanSetoranGrup(h, konten, gambar, font);
                h.Loading = BuatPanelLoading(canvas, gambar, font, anim.KontrolerLoading);
                h.Popup = BuatPanelPopup(canvas, gambar, font);
                h.GambarDefault = gambar.GambarImpian;
            }),
            BangunScene(NamaScene.KonfirmasiSetoran, LatarMint, (konten, canvas) =>
            {
                HalamanKonfirmasiSetoran h = BuatPengelola<HalamanKonfirmasiSetoran>();
                IsiHalamanKonfirmasiSetoran(h, konten, gambar, font);
                h.Loading = BuatPanelLoading(canvas, gambar, font, anim.KontrolerLoading);
                h.Popup = BuatPanelPopup(canvas, gambar, font);
                h.GambarDefault = gambar.GambarImpian;
            })
        };

        EditorBuildSettings.scenes = daftarBuild.ToArray();
        EditorSceneManager.OpenScene($"{DirScene}/{NamaScene.Login}.unity", OpenSceneMode.Single);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        if (CodeEditor.CurrentEditor != null)
            CodeEditor.CurrentEditor.SyncAll();

        return $"Maynabunk 12-Scene Legacy UI Setup completed. BuildScenes={daftarBuild.Count}";
    }

    public static void JalankanVerifikasiBatch()
    {
        string res = SetupSemua();
        Debug.Log("[MAYNABUNK_VERIFY] " + res);

        string previewDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../.sdk_cache/preview_legacy"));
        Directory.CreateDirectory(previewDir);

        var captureSet = new HashSet<string>
        {
            NamaScene.Login,
            NamaScene.Beranda,
            NamaScene.Tabunganku,
            NamaScene.TambahImpian,
            NamaScene.DetailTabungan,
            NamaScene.CatatTabungan,
            NamaScene.TabunganBersama,
            NamaScene.BuatGabungGrup,
            NamaScene.DetailGrup,
            NamaScene.KonfirmasiSetoran
        };

        foreach (EditorBuildSettingsScene buildScene in EditorBuildSettings.scenes)
        {
            EditorSceneManager.OpenScene(buildScene.path, OpenSceneMode.Single);
            string sceneName = Path.GetFileNameWithoutExtension(buildScene.path);
            Canvas canvas = UnityEngine.Object.FindFirstObjectByType<Canvas>();
            Camera cam = Camera.main;

            if (canvas == null || canvas.renderMode != RenderMode.ScreenSpaceCamera || canvas.worldCamera == null || cam == null)
                throw new Exception($"Scene {sceneName} gagal ScreenSpaceCamera.");

            int tmpCount = 0;
            foreach (Component comp in UnityEngine.Object.FindObjectsByType<Component>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (comp != null && comp.GetType().Namespace == "TMPro")
                    tmpCount++;
            }
            if (tmpCount > 0)
                throw new Exception($"Scene {sceneName} masih memiliki {tmpCount} komponen TMPro!");

            int textCount = UnityEngine.Object.FindObjectsByType<Text>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
            int maxDepth = HitungKedalamanMaks();
            Debug.Log($"[MAYNABUNK_VERIFY] Scene={sceneName} LegacyText={textCount} MaxDepth={maxDepth} ZeroTMP=True Mode={canvas.renderMode} Cam={canvas.worldCamera.name}");

            if (captureSet.Contains(sceneName))
                RenderPreview(cam, Path.Combine(previewDir, sceneName + ".png"));
        }

        // Probe live RTDB, bootstrap guard, dan analitik
        EditorSceneManager.OpenScene($"{DirScene}/{NamaScene.Login}.unity", OpenSceneMode.Single);
        var guardGo = new GameObject("__VerifyBootstrap");
        try
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                KlienDatabase.AmbilAsync("users/_probe", sertakanAuth: false).GetAwaiter().GetResult();
                Debug.Log($"[MAYNABUNK_VERIFY] RtdbClientLiveCheck OK (200) ElapsedMs={sw.ElapsedMilliseconds}");
            }
            catch (Exception rtdbEx)
            {
                string msg = rtdbEx.GetBaseException().Message;
                if (sw.ElapsedMilliseconds < 10000 && (msg.Contains("401") || msg.Contains("Permission denied")))
                    Debug.Log($"[MAYNABUNK_VERIFY] RtdbClientLiveCheck OK ({msg}) ElapsedMs={sw.ElapsedMilliseconds}");
                else
                    throw new Exception($"RtdbClientLiveCheck failed (ElapsedMs={sw.ElapsedMilliseconds}): {msg}");
            }

            var koneksi = guardGo.AddComponent<KoneksiFirebase>();
            koneksi.Inisialisasi();
            LayananAnalitik.CatatHalaman(NamaScene.Login);
            Debug.Log("[MAYNABUNK_VERIFY] AnalyticsGuard OK");
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(guardGo);
        }

        // Verifikasi aset animasi
        var loadingClip = AssetDatabase.LoadAssetAtPath<AnimationClip>(DirAnimasi + "/LoadingAnim.anim");
        var openClip = AssetDatabase.LoadAssetAtPath<AnimationClip>(DirAnimasi + "/OpenMenu.anim");
        var closeClip = AssetDatabase.LoadAssetAtPath<AnimationClip>(DirAnimasi + "/CloseMenu.anim");
        var loadingCtrl = AssetDatabase.LoadAssetAtPath<AnimatorController>(DirAnimasi + "/LoadingIcon.controller");
        var menuCtrl = AssetDatabase.LoadAssetAtPath<AnimatorController>(DirAnimasi + "/MenuSamping.controller");

        if (loadingClip == null || openClip == null || closeClip == null || loadingCtrl == null || menuCtrl == null)
            throw new Exception("Aset animasi di Assets/Animasi/ tidak lengkap.");
        if (!AnimationUtility.GetAnimationClipSettings(loadingClip).loopTime)
            throw new Exception("LoadingAnim.anim harus loopTime=true.");
        if (AnimationUtility.GetAnimationClipSettings(openClip).loopTime || AnimationUtility.GetAnimationClipSettings(closeClip).loopTime)
            throw new Exception("OpenMenu.anim dan CloseMenu.anim harus loopTime=false.");

        bool adaHideEvent = false;
        foreach (AnimationEvent ev in AnimationUtility.GetAnimationEvents(closeClip))
        {
            if (ev.functionName == "HidePanel")
            {
                adaHideEvent = true;
                break;
            }
        }
        if (!adaHideEvent)
            throw new Exception("CloseMenu.anim belum memiliki AnimationEvent HidePanel.");

        bool adaOpenBool = false;
        foreach (AnimatorControllerParameter param in menuCtrl.parameters)
        {
            if (param.name == "open" && param.type == AnimatorControllerParameterType.Bool)
            {
                adaOpenBool = true;
                break;
            }
        }
        if (!adaOpenBool)
            throw new Exception("MenuSamping.controller belum memiliki parameter Bool 'open'.");

        Debug.Log("[MAYNABUNK_VERIFY] AnimAssets OK");

        // Render preview animasi pada 02_Beranda
        EditorSceneManager.OpenScene($"{DirScene}/{NamaScene.Beranda}.unity", OpenSceneMode.Single);
        var beranda = UnityEngine.Object.FindFirstObjectByType<HalamanBeranda>();
        Camera camBeranda = Camera.main;
        if (beranda != null && camBeranda != null)
        {
            if (beranda.Loading != null)
            {
                beranda.Loading.Tampilkan("Mohon tunggu, sedang mengambil data...");
                RenderPreview(camBeranda, Path.Combine(previewDir, "anim_loading.png"));
                beranda.Loading.Sembunyikan();
            }

            if (beranda.Menu != null && beranda.Menu.Panel != null)
            {
                beranda.Menu.AturProfil("Jeremia", "jeremia@gmail.com");
                beranda.Menu.Panel.SetActive(true);
                if (beranda.Menu.AnimatorMenu != null)
                    beranda.Menu.AnimatorMenu.GetComponent<RectTransform>().anchoredPosition = new Vector2(-230f, 0f);
                RenderPreview(camBeranda, Path.Combine(previewDir, "anim_menu_open.png"));
                beranda.Menu.TutupLangsung();
            }
        }

        // Verifikasi tombol Keluar & Hapus pada KartuGrup (08_TabunganBersama)
        EditorSceneManager.OpenScene($"{DirScene}/{NamaScene.TabunganBersama}.unity", OpenSceneMode.Single);
        var tabBersama = UnityEngine.Object.FindFirstObjectByType<HalamanTabunganBersama>();
        if (tabBersama == null || tabBersama.TemplateKartu == null ||
            tabBersama.TemplateKartu.TombolKeluar == null || tabBersama.TemplateKartu.TombolHapus == null)
        {
            throw new Exception("KartuGrup pada 08_TabunganBersama belum memiliki TombolKeluar dan TombolHapus.");
        }
        Debug.Log("[MAYNABUNK_VERIFY] GroupCardButtons OK");

        // Verifikasi PanelPopup aktif dengan benar saat pertama kali dibuka dari kondisi nonaktif (12_KonfirmasiSetoran)
        EditorSceneManager.OpenScene($"{DirScene}/{NamaScene.KonfirmasiSetoran}.unity", OpenSceneMode.Single);
        var konf = UnityEngine.Object.FindFirstObjectByType<HalamanKonfirmasiSetoran>();
        Camera camKonf = Camera.main;
        if (konf == null || konf.Popup == null)
            throw new Exception("HalamanKonfirmasiSetoran atau Popup tidak ditemukan.");
        if (konf.Popup.Panel.activeSelf)
            throw new Exception("PanelPopup harus dimulai dalam keadaan nonaktif.");

        konf.Popup.TampilKonfirmasi(
            "Konfirmasi Setoran?",
            "Konfirmasi setoran sebesar Rp 10.000 dari Jeremia?",
            "Konfirmasi",
            "Batal",
            null);

        if (!konf.Popup.Panel.activeSelf)
            throw new Exception("PanelPopup langsung menutup sendiri saat pertama kali dibuka!");
        if (camKonf != null)
            RenderPreview(camKonf, Path.Combine(previewDir, "anim_popup_confirm.png"));
        konf.Popup.Sembunyikan();
        Debug.Log("[MAYNABUNK_VERIFY] PopupAwakeGuard OK");

        EditorSceneManager.OpenScene($"{DirScene}/{NamaScene.Login}.unity", OpenSceneMode.Single);
        Debug.Log("[MAYNABUNK_VERIFY] ALL_PASSED");
    }

    private static int HitungKedalamanMaks()
    {
        int maks = 0;
        foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
            maks = Math.Max(maks, HitungKedalaman(root.transform, 1));
        return maks;
    }

    private static int HitungKedalaman(Transform t, int level)
    {
        int maks = level;
        for (int i = 0; i < t.childCount; i++)
            maks = Math.Max(maks, HitungKedalaman(t.GetChild(i), level + 1));
        return maks;
    }

    private static void RenderPreview(Camera cam, string outputPath)
    {
        var rt = new RenderTexture(540, 960, 24, RenderTextureFormat.ARGB32);
        rt.Create();
        cam.targetTexture = rt;
        cam.aspect = 540f / 960f;

        for (int pass = 0; pass < 2; pass++)
        {
            Canvas.ForceUpdateCanvases();
            LayoutGroup[] groups = UnityEngine.Object.FindObjectsByType<LayoutGroup>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            for (int i = groups.Length - 1; i >= 0; i--)
                LayoutRebuilder.ForceRebuildLayoutImmediate(groups[i].GetComponent<RectTransform>());
            Canvas.ForceUpdateCanvases();
        }

        cam.Render();
        RenderTexture.active = rt;
        var tex = new Texture2D(540, 960, TextureFormat.RGBA32, false);
        tex.ReadPixels(new Rect(0, 0, 540, 960), 0, 0);
        tex.Apply();
        File.WriteAllBytes(outputPath, tex.EncodeToPNG());

        RenderTexture.active = null;
        cam.targetTexture = null;
        rt.Release();
        UnityEngine.Object.DestroyImmediate(rt);
        UnityEngine.Object.DestroyImmediate(tex);
    }

    private static EditorBuildSettingsScene BangunScene(
        string namaScene,
        Color warnaLatar,
        Action<Transform, Transform> isiScene)
    {
        Directory.CreateDirectory(DirScene);
        string fullPath = $"{DirScene}/{namaScene}.unity";
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var camGo = new GameObject("Main Camera");
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 100f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = warnaLatar;
        camGo.tag = "MainCamera";
        camGo.transform.position = new Vector3(0f, 0f, -10f);

        var esGo = new GameObject("EventSystem");
        esGo.AddComponent<EventSystem>();
        esGo.AddComponent<InputSystemUIInputModule>();

        var canvasGo = new GameObject("Canvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = cam;
        canvas.planeDistance = 10f;
        canvas.sortingOrder = 0;

        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>();

        var kontenGo = BuatAnak(canvasGo.transform, "Konten");
        RegangPenuh(kontenGo);
        kontenGo.AddComponent<AreaAman>();
        var v = kontenGo.AddComponent<VerticalLayoutGroup>();
        v.padding = new RectOffset(52, 52, 44, 44);
        v.spacing = 22f;
        v.childAlignment = TextAnchor.UpperCenter;
        v.childControlWidth = true;
        v.childControlHeight = true;
        v.childForceExpandWidth = false;
        v.childForceExpandHeight = false;

        isiScene?.Invoke(kontenGo.transform, canvasGo.transform);

        EditorSceneManager.SaveScene(scene, fullPath);
        return new EditorBuildSettingsScene(fullPath, true);
    }

    private static T BuatPengelola<T>() where T : Component
    {
        var go = new GameObject("Pengelola");
        return go.AddComponent<T>();
    }

    private static void AturVisualStudio()
    {
        if (File.Exists(Vs2026Path))
        {
            EditorPrefs.SetString("kScriptsDefaultApp", Vs2026Path);
            CodeEditor.SetExternalScriptEditor(Vs2026Path);
        }
    }

    private static void AturAndroidPlayer()
    {
        PlayerSettings.companyName = "Maynabunk";
        PlayerSettings.productName = "Maynabunk";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.maynabunk.tabungan");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.allowedAutorotateToPortrait = true;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = false;
        PlayerSettings.allowedAutorotateToLandscapeRight = false;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.runInBackground = true;
    }

    private static SetFont MuatSemuaFont()
    {
        return new SetFont
        {
            MontserratExtraBold = MuatFont("Assets/Font/Montserrat/Montserrat-ExtraBold.ttf"),
            MontserratBold = MuatFont("Assets/Font/Montserrat/Montserrat-Bold.ttf"),
            PoppinsRegular = MuatFont("Assets/Font/Poppins/Poppins-Regular.ttf"),
            PoppinsSemiBold = MuatFont("Assets/Font/Poppins/Poppins-SemiBold.ttf"),
            PoppinsBold = MuatFont("Assets/Font/Poppins/Poppins-Bold.ttf")
        };
    }

    private static Font MuatFont(string path)
    {
        Font f = AssetDatabase.LoadAssetAtPath<Font>(path);
        if (f == null)
            throw new Exception("Font TTF tidak ditemukan di: " + path);
        return f;
    }

    // ==================== ANIMASI ====================

    private static SetAnimasi BuatSemuaAnimasi()
    {
        Directory.CreateDirectory(DirAnimasi);

        string loadingClipPath = DirAnimasi + "/LoadingAnim.anim";
        string loadingCtrlPath = DirAnimasi + "/LoadingIcon.controller";
        string openClipPath = DirAnimasi + "/OpenMenu.anim";
        string closeClipPath = DirAnimasi + "/CloseMenu.anim";
        string menuCtrlPath = DirAnimasi + "/MenuSamping.controller";

        HapusJikaAda(loadingClipPath);
        HapusJikaAda(loadingCtrlPath);
        HapusJikaAda(openClipPath);
        HapusJikaAda(closeClipPath);
        HapusJikaAda(menuCtrlPath);

        var loadingClip = new AnimationClip { frameRate = 60f };
        var zRotCurve = new AnimationCurve(
            new Keyframe(0f, 0f),
            new Keyframe(0.5f, -180f),
            new Keyframe(1.0f, -360f));
        for (int i = 0; i < zRotCurve.keys.Length; i++)
        {
            AnimationUtility.SetKeyLeftTangentMode(zRotCurve, i, AnimationUtility.TangentMode.Linear);
            AnimationUtility.SetKeyRightTangentMode(zRotCurve, i, AnimationUtility.TangentMode.Linear);
        }
        loadingClip.SetCurve("", typeof(Transform), "localEulerAnglesRaw.z", zRotCurve);
        AturLoopClip(loadingClip, true);
        AssetDatabase.CreateAsset(loadingClip, loadingClipPath);

        AnimatorController loadingCtrl = AnimatorController.CreateAnimatorControllerAtPath(loadingCtrlPath);
        AnimatorState loadState = loadingCtrl.layers[0].stateMachine.AddState("LoadingAnim");
        loadState.motion = loadingClip;
        loadingCtrl.layers[0].stateMachine.defaultState = loadState;

        var openClip = new AnimationClip { frameRate = 60f };
        openClip.SetCurve("", typeof(RectTransform), "m_AnchoredPosition.x", AnimationCurve.EaseInOut(0f, -850f, 1.0f, -230f));
        AturLoopClip(openClip, false);
        AssetDatabase.CreateAsset(openClip, openClipPath);

        var closeClip = new AnimationClip { frameRate = 60f };
        closeClip.SetCurve("", typeof(RectTransform), "m_AnchoredPosition.x", AnimationCurve.EaseInOut(0f, -230f, 1.0f, -850f));
        AturLoopClip(closeClip, false);
        AnimationUtility.SetAnimationEvents(closeClip, new[]
        {
            new AnimationEvent { time = 1.0f, functionName = "HidePanel" }
        });
        AssetDatabase.CreateAsset(closeClip, closeClipPath);

        AnimatorController menuCtrl = AnimatorController.CreateAnimatorControllerAtPath(menuCtrlPath);
        menuCtrl.AddParameter("open", AnimatorControllerParameterType.Bool);
        AnimatorControllerParameter[] parameters = menuCtrl.parameters;
        if (parameters.Length > 0)
        {
            parameters[0].defaultBool = true;
            menuCtrl.parameters = parameters;
        }

        AnimatorStateMachine sm = menuCtrl.layers[0].stateMachine;
        AnimatorState openState = sm.AddState("OpenMenu");
        openState.motion = openClip;
        openState.speed = 2.0f;

        AnimatorState closeState = sm.AddState("CloseMenu");
        closeState.motion = closeClip;
        closeState.speed = 2.0f;

        sm.defaultState = openState;

        AnimatorStateTransition toClose = openState.AddTransition(closeState);
        toClose.hasExitTime = false;
        toClose.duration = 0f;
        toClose.AddCondition(AnimatorConditionMode.IfNot, 0f, "open");

        AnimatorStateTransition toOpen = closeState.AddTransition(openState);
        toOpen.hasExitTime = false;
        toOpen.duration = 0f;
        toOpen.AddCondition(AnimatorConditionMode.If, 0f, "open");

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        return new SetAnimasi
        {
            KontrolerLoading = loadingCtrl,
            KontrolerMenu = menuCtrl
        };
    }

    private static void AturLoopClip(AnimationClip clip, bool loop)
    {
        AnimationClipSettings s = AnimationUtility.GetAnimationClipSettings(clip);
        s.loopTime = loop;
        AnimationUtility.SetAnimationClipSettings(clip, s);
    }

    private static void HapusJikaAda(string path)
    {
        if (File.Exists(path))
            AssetDatabase.DeleteAsset(path);
    }

    // ==================== OVERLAY PANELS (SEDERHANA) ====================

    private static PanelLoading BuatPanelLoading(Transform canvas, SetGambar sp, SetFont font, RuntimeAnimatorController ctrl)
    {
        var overlay = BuatAnak(canvas, "PanelLoading");
        RegangPenuh(overlay);
        var dim = overlay.AddComponent<Image>();
        dim.color = LatarGelap;
        dim.raycastTarget = true;

        var panel = overlay.AddComponent<PanelLoading>();
        panel.Panel = overlay;

        var kartu = BuatKartu(overlay.transform, "KartuLoading", sp.Kartu, Color.white);
        TengahkanKartu(kartu, 640f);
        var cv = kartu.AddComponent<VerticalLayoutGroup>();
        cv.padding = new RectOffset(44, 44, 48, 48);
        cv.spacing = 28f;
        cv.childAlignment = TextAnchor.MiddleCenter;
        cv.childControlWidth = true;
        cv.childControlHeight = true;
        cv.childForceExpandWidth = false;
        cv.childForceExpandHeight = false;

        var ikonGo = BuatAnak(kartu.transform, "IkonLoading");
        AturUkuran(ikonGo, 150f, 150f);
        var ikonImg = ikonGo.AddComponent<Image>();
        ikonImg.sprite = sp.IkonReload;
        ikonImg.preserveAspect = true;
        ikonImg.color = Emas;

        var anim = ikonGo.AddComponent<Animator>();
        anim.runtimeAnimatorController = ctrl;

        panel.TeksPesan = BuatTeks(kartu.transform, "TeksLoading", "Mohon tunggu, sedang mengambil data...", font.PoppinsSemiBold, 32, TealGelap, TextAnchor.MiddleCenter);
        AturUkuran(panel.TeksPesan.gameObject, 540f, -1f);

        overlay.SetActive(false);
        return panel;
    }

    private static PanelMenu BuatPanelMenu(Transform canvas, SetGambar sp, SetFont font, RuntimeAnimatorController ctrl)
    {
        var overlay = BuatAnak(canvas, "PanelMenu");
        RegangPenuh(overlay);
        var dim = overlay.AddComponent<Image>();
        dim.color = LatarGelap;
        dim.raycastTarget = true;

        var tombolLatar = overlay.AddComponent<Button>();
        tombolLatar.transition = Selectable.Transition.None;

        var menu = overlay.AddComponent<PanelMenu>();
        menu.Panel = overlay;
        menu.TombolLatar = tombolLatar;

        var drawer = BuatAnak(overlay.transform, "MenuSamping");
        var drt = drawer.GetComponent<RectTransform>();
        drt.anchorMin = new Vector2(0.5f, 0f);
        drt.anchorMax = new Vector2(0.5f, 1f);
        drt.pivot = new Vector2(0.5f, 0.5f);
        drt.sizeDelta = new Vector2(620f, 0f);
        drt.anchoredPosition = new Vector2(-850f, 0f);

        var bg = drawer.AddComponent<Image>();
        bg.color = Color.white;
        bg.raycastTarget = true;

        var anim = drawer.AddComponent<Animator>();
        anim.runtimeAnimatorController = ctrl;
        menu.AnimatorMenu = anim;

        var kelola = drawer.AddComponent<KelolaAnimImage>();
        kelola.PanelMenu = overlay;

        var dv = drawer.AddComponent<VerticalLayoutGroup>();
        dv.padding = new RectOffset(36, 36, 72, 48);
        dv.spacing = 18f;
        dv.childControlWidth = true;
        dv.childControlHeight = true;
        dv.childForceExpandWidth = true;
        dv.childForceExpandHeight = false;

        var barisBrand = BuatBaris(drawer.transform, "HeaderMenu", 16f, TextAnchor.MiddleLeft);
        AturUkuran(barisBrand, -1f, 88f);

        var logo = BuatAnak(barisBrand.transform, "Logo");
        AturUkuran(logo, 84f, 84f);
        var logoImg = logo.AddComponent<Image>();
        logoImg.sprite = sp.Lingkaran;
        logoImg.preserveAspect = true;
        logoImg.color = Emas;
        var mb = BuatTeks(logo.transform, "TeksMB", "MB", font.MontserratExtraBold, 34, TealSedang, TextAnchor.MiddleCenter, false);
        RegangPenuh(mb.gameObject);

        var namaApp = BuatTeks(barisBrand.transform, "JudulApp", "MAYNABUNK", font.MontserratExtraBold, 32, Emas, TextAnchor.MiddleLeft, false);
        AturUkuran(namaApp.gameObject, -1f, 60f, flexW: 1f);

        var tutupGo = BuatAnak(barisBrand.transform, "TombolTutup");
        AturUkuran(tutupGo, 74f, 74f);
        var tutupImg = tutupGo.AddComponent<Image>();
        tutupImg.sprite = sp.Lingkaran;
        tutupImg.preserveAspect = true;
        tutupImg.color = MintLembut;
        menu.TombolTutup = tutupGo.AddComponent<Button>();
        var xLbl = BuatTeks(tutupGo.transform, "TeksX", "×", font.MontserratBold, 40, TealGelap, TextAnchor.MiddleCenter, false);
        RegangPenuh(xLbl.gameObject);

        var kartuProfil = BuatKartu(drawer.transform, "KartuProfil", sp.Kartu, MintLembut);
        AturUkuran(kartuProfil, -1f, -1f);
        var uv = kartuProfil.AddComponent<VerticalLayoutGroup>();
        uv.padding = new RectOffset(28, 28, 22, 22);
        uv.spacing = 6f;
        uv.childControlWidth = true;
        uv.childControlHeight = true;
        uv.childForceExpandWidth = true;
        uv.childForceExpandHeight = false;

        menu.TeksNama = BuatTeks(kartuProfil.transform, "TeksNama", "Penabung", font.MontserratBold, 32, TealGelap, TextAnchor.MiddleLeft);
        menu.TeksEmail = BuatTeks(kartuProfil.transform, "TeksEmail", "user@email.com", font.PoppinsRegular, 24, TealSedang, TextAnchor.MiddleLeft);

        var hdrNav = BuatTeks(drawer.transform, "JudulNavigasi", "MENU NAVIGASI", font.PoppinsBold, 24, AbuRedup, TextAnchor.MiddleLeft);
        AturUkuran(hdrNav.gameObject, -1f, 44f);

        (menu.TombolBeranda, _) = BuatTombolPil(drawer.transform, "TombolBeranda", sp.PilSedang, HijauTrack, "Beranda", TealGelap, font.PoppinsSemiBold, 28, 86f);
        (menu.TombolTabunganku, _) = BuatTombolPil(drawer.transform, "TombolTabunganku", sp.PilSedang, HijauTrack, "Tabunganku", TealGelap, font.PoppinsSemiBold, 28, 86f);
        (menu.TombolTabunganBersama, _) = BuatTombolPil(drawer.transform, "TombolTabunganBersama", sp.PilSedang, HijauTrack, "Tabungan Bersama", TealGelap, font.PoppinsSemiBold, 28, 86f);
        (menu.TombolTambahImpian, _) = BuatTombolPil(drawer.transform, "TombolTambahImpian", sp.PilSedang, HijauTrack, "Tambah Target Baru", TealGelap, font.PoppinsSemiBold, 28, 86f);
        (menu.TombolBuatGabungGrup, _) = BuatTombolPil(drawer.transform, "TombolBuatGabungGrup", sp.PilSedang, HijauTrack, "Buat / Gabung Grup", TealGelap, font.PoppinsSemiBold, 28, 86f);

        var pendorong = BuatAnak(drawer.transform, "Ruang");
        AturUkuran(pendorong, -1f, 20f, flexH: 1f);

        (menu.TombolKeluar, _) = BuatTombolPil(drawer.transform, "TombolKeluar", sp.PilGarisTeal, Color.white, "Keluar Akun", TealGelap, font.MontserratBold, 30, 92f);

        overlay.SetActive(false);
        return menu;
    }

    private static PanelPopup BuatPanelPopup(Transform canvas, SetGambar sp, SetFont font)
    {
        var overlay = BuatAnak(canvas, "PanelPopup");
        RegangPenuh(overlay);
        var dim = overlay.AddComponent<Image>();
        dim.color = LatarGelap;

        var popup = overlay.AddComponent<PanelPopup>();
        popup.Panel = overlay;

        var kartu = BuatKartu(overlay.transform, "KartuPopup", sp.Kartu, Color.white);
        TengahkanKartu(kartu, 940f);
        var cv = kartu.AddComponent<VerticalLayoutGroup>();
        cv.padding = new RectOffset(44, 44, 40, 40);
        cv.spacing = 24f;
        cv.childControlWidth = true;
        cv.childControlHeight = true;
        cv.childForceExpandWidth = true;
        cv.childForceExpandHeight = false;

        popup.TeksJudul = BuatTeks(kartu.transform, "Judul", "Informasi", font.MontserratBold, 42, TealGelap, TextAnchor.MiddleCenter);
        popup.TeksPesan = BuatTeks(kartu.transform, "Pesan", "Pesan pop-up", font.PoppinsRegular, 32, TealSedang, TextAnchor.MiddleCenter);

        var barisTombol = BuatBaris(kartu.transform, "BarisTombol", 20f, TextAnchor.MiddleCenter);
        AturUkuran(barisTombol, -1f, 104f);
        barisTombol.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;

        (popup.TombolBatal, popup.TeksTombolBatal) = BuatTombolPil(barisTombol.transform, "TombolBatal", sp.PilGarisTeal, Color.white, "Batal", TealGelap, font.PoppinsBold, 32, 104f);
        (popup.TombolOke, popup.TeksTombolOke) = BuatTombolPil(barisTombol.transform, "TombolOke", sp.PilSedang, Emas, "OK", Color.white, font.PoppinsBold, 32, 104f);

        overlay.SetActive(false);
        return popup;
    }

    private static PanelLupaSandi BuatPanelLupaSandi(Transform canvas, SetGambar sp, SetFont font)
    {
        var overlay = BuatAnak(canvas, "PanelLupaSandi");
        RegangPenuh(overlay);
        var dim = overlay.AddComponent<Image>();
        dim.color = LatarGelap;

        var popup = overlay.AddComponent<PanelLupaSandi>();
        popup.Panel = overlay;

        var kartu = BuatKartu(overlay.transform, "KartuLupaSandi", sp.Kartu, Color.white);
        TengahkanKartu(kartu, 940f);
        var cv = kartu.AddComponent<VerticalLayoutGroup>();
        cv.padding = new RectOffset(44, 44, 40, 40);
        cv.spacing = 22f;
        cv.childControlWidth = true;
        cv.childControlHeight = true;
        cv.childForceExpandWidth = true;
        cv.childForceExpandHeight = false;

        BuatTeks(kartu.transform, "Judul", "Reset Kata Sandi", font.MontserratBold, 42, TealGelap, TextAnchor.MiddleCenter);
        BuatTeks(kartu.transform, "Deskripsi", "Masukkan email akunmu untuk menerima tautan pemulihan kata sandi.", font.PoppinsRegular, 30, TealSedang, TextAnchor.MiddleCenter);
        popup.InputEmail = BuatInput(kartu.transform, "InputEmail", sp.PilGarisTeal, Color.white, font.PoppinsRegular, "nama@gmail.com", InputField.ContentType.EmailAddress, 108f, 32);
        popup.TeksError = BuatTeks(kartu.transform, "TeksError", "", font.PoppinsRegular, 28, new Color(0.75f, 0.18f, 0.18f, 1f), TextAnchor.MiddleCenter);

        var barisTombol = BuatBaris(kartu.transform, "BarisTombol", 20f, TextAnchor.MiddleCenter);
        AturUkuran(barisTombol, -1f, 104f);
        barisTombol.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;

        (popup.TombolBatal, _) = BuatTombolPil(barisTombol.transform, "TombolBatal", sp.PilGarisTeal, Color.white, "Batal", TealGelap, font.PoppinsBold, 32, 104f);
        (popup.TombolKirim, _) = BuatTombolPil(barisTombol.transform, "TombolKirim", sp.PilSedang, Emas, "Kirim", Color.white, font.PoppinsBold, 32, 104f);

        overlay.SetActive(false);
        return popup;
    }

    // ==================== 12 HALAMAN (SUSUNAN DATAR & SEDERHANA) ====================

    // 1. LOGIN
    private static void IsiHalamanLogin(HalamanLogin h, Transform konten, SetGambar sp, SetFont font)
    {
        var k = konten.GetComponent<VerticalLayoutGroup>();
        k.padding = new RectOffset(72, 72, 72, 64);
        k.spacing = 20f;

        BuatLogo(konten, sp, font.MontserratExtraBold, 200f);
        AturLebarPenuh(BuatTeks(konten, "JudulApp", "MAYNABUNK", font.MontserratExtraBold, 74, Emas, TextAnchor.MiddleCenter, false).gameObject, 88f);
        AturLebarPenuh(BuatTeks(konten, "Tagline", "Menyisihkan Sampai Tercapai", font.PoppinsRegular, 34, Emas, TextAnchor.MiddleCenter).gameObject);

        h.TeksJudul = BuatTeks(konten, "Judul", "Selamat Datang", font.MontserratBold, 52, TealSedang, TextAnchor.MiddleLeft);
        AturUkuran(h.TeksJudul.gameObject, -1f, -1f, flexW: 1f);
        h.TeksSubJudul = BuatTeks(konten, "SubJudul", "Masuk Untuk Lanjut Menabung Barang Impianmu.", font.PoppinsRegular, 34, TealSedang, TextAnchor.MiddleLeft);
        AturUkuran(h.TeksSubJudul.gameObject, -1f, -1f, flexW: 1f);

        var bagianNama = BuatGrupVertikal(konten, "BagianNama", 10f);
        AturUkuran(bagianNama, -1f, -1f, flexW: 1f);
        BuatTeks(bagianNama.transform, "LabelNama", "Nama Lengkap", font.PoppinsSemiBold, 32, TealSedang, TextAnchor.MiddleLeft);
        h.InputNama = BuatInputIkon(bagianNama.transform, "InputNama", sp, font.PoppinsRegular, sp.IkonUser, "Nama panggilanmu", false);
        h.BagianNama = bagianNama;
        bagianNama.SetActive(false);

        AturLebarPenuh(BuatTeks(konten, "LabelEmail", "Email", font.PoppinsSemiBold, 32, TealSedang, TextAnchor.MiddleLeft).gameObject);
        h.InputEmail = BuatInputIkon(konten, "InputEmail", sp, font.PoppinsRegular, sp.IkonUser, "nama@gmail.com", false);
        h.InputEmail.contentType = InputField.ContentType.EmailAddress;

        AturLebarPenuh(BuatTeks(konten, "LabelPassword", "Password", font.PoppinsSemiBold, 32, TealSedang, TextAnchor.MiddleLeft).gameObject);
        h.InputPassword = BuatInputIkon(konten, "InputPassword", sp, font.PoppinsRegular, sp.IkonGembok, "Masukkan Kata Sandi", true);

        h.TombolLupaSandi = BuatTombolTeks(konten, "TombolLupaSandi", "Lupa kata sandi?", font.PoppinsSemiBold, 30, Emas, TextAnchor.MiddleRight);
        AturUkuran(h.TombolLupaSandi.gameObject, -1f, 52f, flexW: 1f);

        (h.TombolMasuk, h.TeksTombolMasuk) = BuatTombolPil(konten, "TombolMasuk", sp.PilSedang, Emas, "Masuk", Color.white, font.MontserratBold, 38, 118f, 560f);

        h.TeksStatus = BuatTeks(konten, "TeksStatus", "", font.PoppinsRegular, 28, TealGelap, TextAnchor.MiddleCenter);
        AturUkuran(h.TeksStatus.gameObject, -1f, -1f, flexW: 1f);

        var pendorong = BuatAnak(konten, "Ruang");
        AturUkuran(pendorong, -1f, 20f, flexW: 1f, flexH: 1f);

        h.TombolGantiMode = BuatTombolTeks(konten, "TombolGantiMode", "Belum punya akun? <color=#D6AC2C><b>Daftar</b></color>", font.PoppinsRegular, 32, TealSedang, TextAnchor.MiddleCenter);
        h.TeksGantiMode = h.TombolGantiMode.GetComponent<Text>();
        h.TeksGantiMode.supportRichText = true;
        AturUkuran(h.TombolGantiMode.gameObject, -1f, 58f, flexW: 1f);
    }

    // 2. BERANDA
    private static void IsiHalamanBeranda(HalamanBeranda h, Transform konten, SetGambar sp, SetFont font)
    {
        var k = konten.GetComponent<VerticalLayoutGroup>();
        k.padding = new RectOffset(68, 68, 56, 56);
        k.spacing = 28f;

        var barAtas = BuatBaris(konten, "BarAtas", 16f, TextAnchor.MiddleLeft);
        AturUkuran(barAtas, -1f, 92f, flexW: 1f);
        h.TombolMenu = BuatTombolIkon(barAtas.transform, "TombolMenu", sp.Lingkaran, sp.IkonMenu, Color.white, TealGelap, 86f, 18f);
        var ruang = BuatAnak(barAtas.transform, "Ruang");
        AturUkuran(ruang, -1f, 40f, flexW: 1f);
        h.TombolKeluar = BuatTombolTeks(barAtas.transform, "TombolKeluar", "Keluar", font.PoppinsBold, 32, TealSedang, TextAnchor.MiddleRight);

        BuatLogo(konten, sp, font.MontserratExtraBold, 220f);

        h.TeksSapaan = BuatTeks(konten, "Sapaan", "Selamat Datang Penabung", font.MontserratBold, 54, Emas, TextAnchor.MiddleLeft);
        AturUkuran(h.TeksSapaan.gameObject, -1f, -1f, flexW: 1f);
        AturLebarPenuh(BuatTeks(konten, "Pertanyaan", "Mau menabung apa hari ini?", font.PoppinsRegular, 36, Emas, TextAnchor.MiddleLeft).gameObject);

        (h.TombolTabunganku, _) = BuatTombolPil(konten, "TombolTabunganku", sp.PilBesar, Emas, "TABUNGANKU", TealGelap, font.MontserratExtraBold, 48, 232f, -1f, true);
        (h.TombolTabunganBersama, _) = BuatTombolPil(konten, "TombolTabunganBersama", sp.PilBesar, Emas, "TABUNGAN BERSAMA", TealGelap, font.MontserratExtraBold, 46, 232f, -1f, true);
    }

    // 3. TABUNGANKU
    private static void IsiHalamanTabunganku(HalamanTabunganku h, Transform konten, SetGambar sp, SetFont font)
    {
        (h.TombolKembali, h.TombolMenu) = BuatHeaderDenganMenu(konten, sp, font.MontserratBold, "Daftar Tabungan", TealSedang);

        var tabBar = BuatKartu(konten, "DaftarTab", sp.PilSedang, HijauTrack);
        AturUkuran(tabBar, -1f, 112f, flexW: 1f);
        var th = tabBar.AddComponent<HorizontalLayoutGroup>();
        th.padding = new RectOffset(10, 10, 10, 10);
        th.spacing = 10f;
        th.childControlWidth = true;
        th.childControlHeight = true;
        th.childForceExpandWidth = true;
        th.childForceExpandHeight = true;

        (h.TabSemua, h.LatarTabSemua, h.TeksTabSemua) = BuatTabFilter(tabBar.transform, "TabSemua", sp.PilSedang, "Semua", font.PoppinsSemiBold);
        (h.TabAktif, h.LatarTabAktif, h.TeksTabAktif) = BuatTabFilter(tabBar.transform, "TabAktif", sp.PilSedang, "Sedang ditabung", font.PoppinsSemiBold);
        (h.TabTercapai, h.LatarTabTercapai, h.TeksTabTercapai) = BuatTabFilter(tabBar.transform, "TabTercapai", sp.PilSedang, "Tercapai", font.PoppinsSemiBold);

        Transform isiScroll = BuatScrollView(konten, "DaftarScroll");
        h.HeaderAktif = BuatTeks(isiScroll, "HeaderAktif", "SEDANG DITABUNG", font.PoppinsBold, 32, Emas, TextAnchor.MiddleLeft);
        h.DaftarAktif = BuatGrupVertikal(isiScroll, "DaftarAktif", 24f).transform;

        h.HeaderTercapai = BuatTeks(isiScroll, "HeaderTercapai", "SUDAH TERCAPAI", font.PoppinsBold, 32, Emas, TextAnchor.MiddleLeft);
        h.DaftarTercapai = BuatGrupVertikal(isiScroll, "DaftarTercapai", 24f).transform;

        h.TeksKosong = BuatTeks(isiScroll, "TeksKosong", "Belum ada target tabungan.\nTekan tombol di bawah untuk membuat impian pertamamu!", font.PoppinsRegular, 32, TealSedang, TextAnchor.MiddleCenter).gameObject;
        h.TemplateKartu = BuatTemplateKartuTabungan(isiScroll, sp, font);

        (h.TombolTambah, _) = BuatTombolPil(konten, "TombolTambah", sp.PilSedang, Emas, "Tambah Target Baru", Color.white, font.MontserratBold, 38, 118f, 760f);
    }

    private static KartuTabungan BuatTemplateKartuTabungan(Transform parent, SetGambar sp, SetFont font)
    {
        var kartuGo = BuatKartu(parent, "TemplateKartu", sp.Kartu, Color.white);
        AturUkuran(kartuGo, -1f, -1f);
        var kartu = kartuGo.AddComponent<KartuTabungan>();
        kartu.TombolKartu = kartuGo.AddComponent<Button>();

        var h = kartuGo.AddComponent<HorizontalLayoutGroup>();
        h.padding = new RectOffset(28, 28, 26, 26);
        h.spacing = 26f;
        h.childAlignment = TextAnchor.MiddleLeft;
        h.childControlWidth = true;
        h.childControlHeight = true;
        h.childForceExpandWidth = false;
        h.childForceExpandHeight = false;

        var gambarGo = BuatAnak(kartuGo.transform, "Gambar");
        AturUkuran(gambarGo, 168f, 168f);
        kartu.Gambar = gambarGo.AddComponent<Image>();
        kartu.Gambar.sprite = sp.GambarImpian;
        kartu.Gambar.preserveAspect = true;

        var info = BuatGrupVertikal(kartuGo.transform, "Info", 14f);
        AturUkuran(info, -1f, -1f, flexW: 1f);

        kartu.TeksJudul = BuatTeks(info.transform, "Judul", "[NAMA TABUNGAN]", font.MontserratBold, 36, TealSedang, TextAnchor.MiddleLeft);
        (kartu.WadahProgress, kartu.ProgressBar) = BuatProgressBar(info.transform, sp, Emas, 32f, 0.45f);
        kartu.TeksInfo = BuatTeks(info.transform, "TeksInfo", "Rp 0 / Rp 0 - 0%", font.PoppinsSemiBold, 28, Emas, TextAnchor.MiddleLeft);
        kartu.TeksTanggalTercapai = BuatTeks(info.transform, "TeksTanggal", "Tercapai dalam 1 hari", font.PoppinsRegular, 26, Emas, TextAnchor.MiddleLeft);

        return kartu;
    }

    // 4. TAMBAH IMPIAN
    private static void IsiHalamanTambahImpian(HalamanTambahImpian h, Transform konten, SetGambar sp, SetFont font)
    {
        h.TombolKembali = BuatHeader(konten, sp, font.MontserratBold, "Apa Impianmu?", TealSedang);
        AturLebarPenuh(BuatTeks(konten, "SubJudul", "Foto dan harga akan tampil di halaman utama sebagai pengingat target.", font.PoppinsRegular, 32, TealSedang, TextAnchor.MiddleLeft).gameObject);

        var kartuGambar = BuatKartu(konten, "KartuGambar", sp.Kartu, Color.white);
        AturUkuran(kartuGambar, -1f, 440f, flexW: 1f);
        h.TombolPilihGambar = kartuGambar.AddComponent<Button>();

        var previewGo = BuatAnak(kartuGambar.transform, "GambarPreview");
        RegangPenuh(previewGo, 20f);
        h.GambarPreview = previewGo.AddComponent<Image>();
        h.GambarPreview.preserveAspect = true;
        previewGo.SetActive(false);

        var placeholder = BuatGrupVertikal(kartuGambar.transform, "WadahPlaceholder", 18f);
        RegangPenuh(placeholder);
        var phLayout = placeholder.GetComponent<VerticalLayoutGroup>();
        phLayout.childAlignment = TextAnchor.MiddleCenter;
        phLayout.childForceExpandWidth = false;

        var ikonGo = BuatAnak(placeholder.transform, "Ikon");
        AturUkuran(ikonGo, 210f, 158f);
        var ikonImg = ikonGo.AddComponent<Image>();
        ikonImg.sprite = sp.GambarImpian;
        ikonImg.preserveAspect = true;

        h.TeksStatusGambar = BuatTeks(placeholder.transform, "TeksUnggah", "Unggah Gambar", font.MontserratBold, 36, Emas, TextAnchor.MiddleCenter);
        h.WadahPlaceholder = placeholder;

        AturLebarPenuh(BuatTeks(konten, "LabelJudul", "Impianmu", font.PoppinsBold, 34, TealSedang, TextAnchor.MiddleLeft).gameObject);
        h.InputJudul = BuatInput(konten, "InputJudul", sp.PilSedang, Color.white, font.PoppinsRegular, "Contoh : Liburan ke Jepang", InputField.ContentType.Standard, 112f, 34);

        AturLebarPenuh(BuatTeks(konten, "LabelTarget", "Nominal Harga", font.PoppinsBold, 34, TealSedang, TextAnchor.MiddleLeft).gameObject);
        h.InputTarget = BuatInput(konten, "InputTarget", sp.PilSedang, Color.white, font.PoppinsRegular, "Rp. 5.000.000", InputField.ContentType.IntegerNumber, 112f, 34);

        h.TeksError = BuatTeks(konten, "TeksError", "", font.PoppinsRegular, 28, new Color(0.75f, 0.18f, 0.18f, 1f), TextAnchor.MiddleCenter);
        AturUkuran(h.TeksError.gameObject, -1f, -1f, flexW: 1f);

        (h.TombolSimpan, _) = BuatTombolPil(konten, "TombolSimpan", sp.PilSedang, Emas, "Mulai Menabung", Color.white, font.MontserratBold, 38, 118f, 760f);
    }

    // 5. DETAIL TABUNGAN
    private static void IsiHalamanDetailTabungan(HalamanDetailTabungan h, Transform konten, SetGambar sp, SetFont font)
    {
        var barAtas = BuatBaris(konten, "Header", 16f, TextAnchor.MiddleLeft);
        AturUkuran(barAtas, -1f, 92f, flexW: 1f);
        h.TombolKembali = BuatTombolIkon(barAtas.transform, "TombolKembali", sp.Lingkaran, sp.PanahKembali, Color.white, Color.white, 86f, 16f);
        var brand = BuatTeks(barAtas.transform, "JudulApp", "MAYNABUNK", font.MontserratExtraBold, 48, Emas, TextAnchor.MiddleLeft, false);
        AturUkuran(brand.gameObject, -1f, 68f, flexW: 1f);
        h.TeksHari = BuatTeks(barAtas.transform, "TeksHari", "Hari Ke-1", font.PoppinsSemiBold, 32, TealSedang, TextAnchor.MiddleRight, false);

        var kartuGambar = BuatKartu(konten, "KartuGambar", sp.Kartu, Color.white);
        AturUkuran(kartuGambar, -1f, 380f, flexW: 1f);
        var dreamGo = BuatAnak(kartuGambar.transform, "GambarImpian");
        RegangPenuh(dreamGo, 18f);
        h.GambarImpian = dreamGo.AddComponent<Image>();
        h.GambarImpian.preserveAspect = true;
        dreamGo.SetActive(false);

        var ph = BuatGrupVertikal(kartuGambar.transform, "WadahPlaceholder", 14f);
        RegangPenuh(ph);
        ph.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;
        ph.GetComponent<VerticalLayoutGroup>().childForceExpandWidth = false;
        var phIconGo = BuatAnak(ph.transform, "Ikon");
        AturUkuran(phIconGo, 200f, 150f);
        var phImg = phIconGo.AddComponent<Image>();
        phImg.sprite = sp.GambarImpian;
        phImg.preserveAspect = true;
        BuatTeks(ph.transform, "Label", "Gambar Impian", font.MontserratBold, 34, Emas, TextAnchor.MiddleCenter);
        h.WadahPlaceholder = ph;

        h.TeksJudul = BuatTeks(konten, "JudulTarget", "[Nama Barang]", font.MontserratBold, 50, TealSedang, TextAnchor.MiddleLeft);
        AturUkuran(h.TeksJudul.gameObject, -1f, -1f, flexW: 1f);
        h.TeksRingkasan = BuatTeks(konten, "Ringkasan", "Terkumpul Rp 0 dari Rp 0", font.PoppinsRegular, 32, TealSedang, TextAnchor.MiddleLeft);
        AturUkuran(h.TeksRingkasan.gameObject, -1f, -1f, flexW: 1f);

        GameObject progGo;
        (progGo, h.ProgressBar) = BuatProgressBar(konten, sp, Emas, 34f, 0.45f);
        AturUkuran(progGo, -1f, 34f, flexW: 1f);

        var barisStat = BuatBaris(konten, "BarisStat", 12f, TextAnchor.MiddleLeft);
        AturUkuran(barisStat, -1f, 48f, flexW: 1f);
        h.TeksPersen = BuatTeks(barisStat.transform, "Persen", "0% tercapai", font.PoppinsBold, 32, Emas, TextAnchor.MiddleLeft, false);
        AturUkuran(h.TeksPersen.gameObject, -1f, 48f, flexW: 1f);
        h.TeksSisa = BuatTeks(barisStat.transform, "Sisa", "Sisa Rp 0", font.PoppinsRegular, 32, TealSedang, TextAnchor.MiddleRight, false);

        (h.TombolCatat, _) = BuatTombolPil(konten, "TombolCatat", sp.PilSedang, Emas, "Catat Tabungan Hari ini", Color.white, font.MontserratBold, 38, 118f, -1f, true);

        AturLebarPenuh(BuatTeks(konten, "JudulRiwayat", "Riwayat Tabungan", font.MontserratBold, 38, TealSedang, TextAnchor.MiddleLeft).gameObject);

        Transform isiScroll = BuatScrollView(konten, "DaftarRiwayat");
        h.DaftarRiwayat = isiScroll;
        h.TeksKosong = BuatTeks(isiScroll, "TeksKosong", "Belum ada riwayat setoran.", font.PoppinsRegular, 30, TealSedang, TextAnchor.MiddleCenter).gameObject;

        var baris = BuatKartu(isiScroll, "TemplateRiwayat", sp.PilSedang, Color.white);
        AturUkuran(baris, -1f, 96f);
        var bh = baris.AddComponent<HorizontalLayoutGroup>();
        bh.padding = new RectOffset(32, 32, 14, 14);
        bh.childAlignment = TextAnchor.MiddleLeft;
        bh.childControlWidth = true;
        bh.childControlHeight = true;
        bh.childForceExpandWidth = true;
        bh.childForceExpandHeight = false;
        var item = baris.AddComponent<ItemRiwayat>();
        item.TeksTanggal = BuatTeks(baris.transform, "Tanggal", "24 Nov 2026", font.PoppinsRegular, 30, TealSedang, TextAnchor.MiddleLeft, false);
        item.TeksNominal = BuatTeks(baris.transform, "Nominal", "+Rp 50.000", font.PoppinsBold, 30, TealSedang, TextAnchor.MiddleRight, false);
        h.TemplateRiwayat = item;
    }

    // 6. CATAT TABUNGAN
    private static void IsiHalamanCatatTabungan(HalamanCatatTabungan h, Transform konten, SetGambar sp, SetFont font)
    {
        h.TombolKembali = BuatHeader(konten, sp, font.MontserratBold, "Catat tabungan hari ini", TealSedang);
        AturLebarPenuh(BuatTeks(konten, "SubJudul", "Cukup masukkan uang yang berhasil kamu sisihkan hari ini.", font.PoppinsRegular, 32, TealSedang, TextAnchor.MiddleLeft).gameObject);

        var kartuNominal = BuatKartu(konten, "KartuNominal", sp.Kartu, Color.white);
        AturUkuran(kartuNominal, -1f, -1f, flexW: 1f);
        var kv = kartuNominal.AddComponent<VerticalLayoutGroup>();
        kv.padding = new RectOffset(36, 36, 32, 32);
        kv.spacing = 24f;
        kv.childControlWidth = true;
        kv.childControlHeight = true;
        kv.childForceExpandWidth = true;
        kv.childForceExpandHeight = false;

        BuatTeks(kartuNominal.transform, "Label", "Jumlah ditabung", font.PoppinsRegular, 32, AbuRedup, TextAnchor.MiddleLeft);
        h.InputNominal = BuatInputRupiahBesar(kartuNominal.transform, sp, font);

        var barisNominalCepat = BuatBaris(kartuNominal.transform, "NominalCepat", 16f, TextAnchor.MiddleCenter);
        AturUkuran(barisNominalCepat, -1f, 92f);
        barisNominalCepat.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;

        (h.TombolNominal1, h.TeksNominal1) = BuatTombolPil(barisNominalCepat.transform, "Nominal1", sp.PilKecil, HijauTrack, "Rp 10.000", TealSedang, font.PoppinsSemiBold, 28, 88f);
        (h.TombolNominal2, h.TeksNominal2) = BuatTombolPil(barisNominalCepat.transform, "Nominal2", sp.PilKecil, HijauTrack, "Rp 25.000", TealSedang, font.PoppinsSemiBold, 28, 88f);
        (h.TombolNominal3, h.TeksNominal3) = BuatTombolPil(barisNominalCepat.transform, "Nominal3", sp.PilKecil, HijauTrack, "Rp 50.000", TealSedang, font.PoppinsSemiBold, 28, 88f);

        var barisTanggal = BuatKartu(konten, "BarisTanggal", sp.PilSedang, Color.white);
        AturUkuran(barisTanggal, -1f, 96f, flexW: 1f);
        var dh = barisTanggal.AddComponent<HorizontalLayoutGroup>();
        dh.padding = new RectOffset(36, 36, 16, 16);
        dh.childAlignment = TextAnchor.MiddleLeft;
        dh.childControlWidth = true;
        dh.childControlHeight = true;
        dh.childForceExpandWidth = true;
        dh.childForceExpandHeight = false;
        BuatTeks(barisTanggal.transform, "LabelTanggal", "Tanggal", font.PoppinsRegular, 32, TealSedang, TextAnchor.MiddleLeft, false);
        h.TeksTanggal = BuatTeks(barisTanggal.transform, "NilaiTanggal", "Hari ini", font.PoppinsBold, 32, TealSedang, TextAnchor.MiddleRight, false);

        var kotakSisa = BuatKartu(konten, "KotakSisa", sp.Kartu, HijauTrack);
        AturUkuran(kotakSisa, -1f, -1f, flexW: 1f);
        var pv = kotakSisa.AddComponent<VerticalLayoutGroup>();
        pv.padding = new RectOffset(32, 32, 26, 26);
        pv.childControlWidth = true;
        pv.childControlHeight = true;
        pv.childForceExpandWidth = true;
        pv.childForceExpandHeight = false;
        h.TeksSisaPreview = BuatTeks(kotakSisa.transform, "TeksSisa", "Setelah ini, sisa target menjadi Rp 0.", font.PoppinsRegular, 30, TealSedang, TextAnchor.MiddleLeft);
        h.TeksSisaPreview.supportRichText = true;

        h.TeksError = BuatTeks(konten, "TeksError", "", font.PoppinsRegular, 28, new Color(0.75f, 0.18f, 0.18f, 1f), TextAnchor.MiddleCenter);
        AturUkuran(h.TeksError.gameObject, -1f, -1f, flexW: 1f);

        var pendorong = BuatAnak(konten, "Ruang");
        AturUkuran(pendorong, -1f, 20f, flexW: 1f, flexH: 1f);

        (h.TombolSimpan, _) = BuatTombolPil(konten, "TombolSimpan", sp.PilSedang, Emas, "Simpan", Color.white, font.MontserratBold, 38, 118f, 640f);
    }

    // 7. TARGET TERCAPAI
    private static void IsiHalamanTargetTercapai(HalamanTargetTercapai h, Transform konten, SetGambar sp, SetFont font)
    {
        var k = konten.GetComponent<VerticalLayoutGroup>();
        k.padding = new RectOffset(56, 56, 72, 64);
        k.spacing = 24f;

        var lingkaran = BuatAnak(konten, "LingkaranCentang");
        AturUkuran(lingkaran, 250f, 250f);
        var lImg = lingkaran.AddComponent<Image>();
        lImg.sprite = sp.Lingkaran;
        lImg.preserveAspect = true;
        lImg.color = Color.white;
        var centang = BuatAnak(lingkaran.transform, "IkonCentang");
        RegangPenuh(centang, 50f);
        var cImg = centang.AddComponent<Image>();
        cImg.sprite = sp.IkonCentang;
        cImg.preserveAspect = true;

        AturLebarPenuh(BuatTeks(konten, "Judul", "Target Tercapai", font.MontserratExtraBold, 58, Color.white, TextAnchor.MiddleCenter).gameObject);
        AturLebarPenuh(BuatTeks(konten, "SubJudul", "Kamu disiplin menabung sampai barang impianmu terbeli. Hebat!", font.PoppinsRegular, 32, Color.white, TextAnchor.MiddleCenter).gameObject);

        var kartu = BuatKartu(konten, "KartuRingkasan", sp.Kartu, Color.white);
        AturUkuran(kartu, -1f, -1f, flexW: 1f);
        var cv = kartu.AddComponent<VerticalLayoutGroup>();
        cv.padding = new RectOffset(36, 36, 32, 32);
        cv.spacing = 16f;
        cv.childControlWidth = true;
        cv.childControlHeight = true;
        cv.childForceExpandWidth = true;
        cv.childForceExpandHeight = false;

        var kotakImg = BuatKartu(kartu.transform, "KotakGambar", sp.Kartu, MintLembut);
        AturUkuran(kotakImg, -1f, 340f);
        var gGo = BuatAnak(kotakImg.transform, "GambarImpian");
        RegangPenuh(gGo, 14f);
        h.GambarImpian = gGo.AddComponent<Image>();
        h.GambarImpian.preserveAspect = true;
        gGo.SetActive(false);

        h.TeksPlaceholder = BuatTeks(kotakImg.transform, "LabelGambar", "Gambar Impian", font.MontserratBold, 34, Emas, TextAnchor.MiddleCenter);
        RegangPenuh(h.TeksPlaceholder.gameObject);

        h.TeksJudul = BuatTeks(kartu.transform, "JudulBarang", "[NAMA BARANG]", font.MontserratBold, 40, TealSedang, TextAnchor.MiddleLeft);

        var baris1 = BuatBaris(kartu.transform, "BarisTotal", 10f, TextAnchor.MiddleLeft);
        AturUkuran(baris1, -1f, 48f);
        baris1.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;
        BuatTeks(baris1.transform, "LabelTotal", "Total terkumpul", font.PoppinsRegular, 30, TealSedang, TextAnchor.MiddleLeft, false);
        h.TeksTotal = BuatTeks(baris1.transform, "NilaiTotal", "Rp 0", font.PoppinsBold, 32, TealSedang, TextAnchor.MiddleRight, false);

        var baris2 = BuatBaris(kartu.transform, "BarisLama", 10f, TextAnchor.MiddleLeft);
        AturUkuran(baris2, -1f, 48f);
        baris2.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;
        BuatTeks(baris2.transform, "LabelLama", "Lama Menabung", font.PoppinsRegular, 30, TealSedang, TextAnchor.MiddleLeft, false);
        h.TeksLama = BuatTeks(baris2.transform, "NilaiLama", "1 hari", font.PoppinsBold, 32, TealSedang, TextAnchor.MiddleRight, false);

        var pendorong = BuatAnak(konten, "Ruang");
        AturUkuran(pendorong, -1f, 20f, flexW: 1f, flexH: 1f);

        (h.TombolBuatBaru, _) = BuatTombolPil(konten, "TombolBuatBaru", sp.PilSedang, Color.white, "Buat Target Baru", Emas, font.MontserratBold, 38, 118f, 740f);
        h.TombolKeDaftar = BuatTombolTeks(konten, "TombolKeDaftar", "Lihat Daftar Tabungan", font.PoppinsSemiBold, 32, Color.white, TextAnchor.MiddleCenter);
        AturUkuran(h.TombolKeDaftar.gameObject, -1f, 54f, flexW: 1f);
    }

    // 8. TABUNGAN BERSAMA
    private static void IsiHalamanTabunganBersama(HalamanTabunganBersama h, Transform konten, SetGambar sp, SetFont font)
    {
        (h.TombolKembali, h.TombolMenu) = BuatHeaderDenganMenu(konten, sp, font.MontserratBold, "Tabungan Bersama", TealGelap);

        var barisAksi = BuatBaris(konten, "BarisTombol", 20f, TextAnchor.MiddleCenter);
        AturUkuran(barisAksi, -1f, 114f, flexW: 1f);
        barisAksi.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;

        (h.TombolBuatGrup, _) = BuatTombolPil(barisAksi.transform, "TombolBuatGrup", sp.PilSedang, Emas, "Buat Grup", Color.white, font.MontserratBold, 34, 110f);
        (h.TombolGabungGrup, _) = BuatTombolPil(barisAksi.transform, "TombolGabungGrup", sp.PilGarisTeal, Color.white, "Gabung Grup", TealGelap, font.MontserratBold, 34, 110f);

        Transform isiScroll = BuatScrollView(konten, "DaftarScroll");
        h.DaftarGrup = isiScroll;
        h.TeksKosong = BuatTeks(isiScroll, "TeksKosong", "Belum tergabung di grup tabungan.\nBuat grup baru atau masukkan kode undangan!", font.PoppinsRegular, 32, TealSedang, TextAnchor.MiddleCenter).gameObject;
        h.TemplateKartu = BuatTemplateKartuGrup(isiScroll, sp, font);
    }

    private static KartuGrup BuatTemplateKartuGrup(Transform parent, SetGambar sp, SetFont font)
    {
        var kartuGo = BuatKartu(parent, "TemplateKartuGrup", sp.Kartu, Color.white);
        AturUkuran(kartuGo, -1f, -1f);
        var kartu = kartuGo.AddComponent<KartuGrup>();
        kartu.TombolKartu = kartuGo.AddComponent<Button>();

        var v = kartuGo.AddComponent<VerticalLayoutGroup>();
        v.padding = new RectOffset(32, 32, 28, 28);
        v.spacing = 16f;
        v.childControlWidth = true;
        v.childControlHeight = true;
        v.childForceExpandWidth = true;
        v.childForceExpandHeight = false;

        var atas = BuatBaris(kartuGo.transform, "Atas", 12f, TextAnchor.MiddleLeft);
        AturUkuran(atas, -1f, 58f);
        kartu.TeksNamaGrup = BuatTeks(atas.transform, "NamaGrup", "[NAMA GRUP]", font.MontserratBold, 38, TealSedang, TextAnchor.MiddleLeft);
        AturUkuran(kartu.TeksNamaGrup.gameObject, -1f, 54f, flexW: 1f);
        (kartu.LatarPeran, kartu.TeksPeran) = BuatLencana(atas.transform, "LencanaPeran", sp.PilKecil, Emas, "Admin", Color.white, font.PoppinsSemiBold, 196f, 54f);

        kartu.TeksInfo = BuatTeks(kartuGo.transform, "TeksInfo", "1 anggota - tenggat -", font.PoppinsRegular, 28, TealSedang, TextAnchor.MiddleLeft);
        (_, kartu.ProgressBar) = BuatProgressBar(kartuGo.transform, sp, TealGelap, 32f, 0.45f);

        var bawah = BuatBaris(kartuGo.transform, "Bawah", 10f, TextAnchor.MiddleLeft);
        AturUkuran(bawah, -1f, 44f);
        kartu.TeksRingkasan = BuatTeks(bawah.transform, "Ringkasan", "Rp 0 dari Rp 0", font.PoppinsRegular, 28, TealSedang, TextAnchor.MiddleLeft, false);
        AturUkuran(kartu.TeksRingkasan.gameObject, -1f, 44f, flexW: 1f);
        kartu.TeksPersen = BuatTeks(bawah.transform, "Persen", "0%", font.PoppinsBold, 30, TealGelap, TextAnchor.MiddleRight, false);

        var barisAksi = BuatBaris(kartuGo.transform, "BarisAksi", 16f, TextAnchor.MiddleCenter);
        AturUkuran(barisAksi, -1f, 78f);
        barisAksi.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;

        (kartu.TombolKeluar, _) = BuatTombolPil(barisAksi.transform, "TombolKeluar", sp.PilGarisTeal, Color.white, "Keluar", TealGelap, font.PoppinsBold, 28, 76f);
        (kartu.TombolHapus, _) = BuatTombolPil(barisAksi.transform, "TombolHapus", sp.PilSedang, MerahHapus, "Hapus", Color.white, font.PoppinsBold, 28, 76f);

        return kartu;
    }

    // 9. BUAT / GABUNG GRUP
    private static void IsiHalamanBuatGabungGrup(HalamanBuatGabungGrup h, Transform konten, SetGambar sp, SetFont font)
    {
        h.TombolKembali = BuatHeader(konten, sp, font.MontserratBold, "Buat atau Gabung", TealSedang);

        Transform isiScroll = BuatScrollView(konten, "DaftarScroll");

        var kartuBuat = BuatKartu(isiScroll, "KartuBuatGrup", sp.Kartu, Color.white);
        AturUkuran(kartuBuat, -1f, -1f);
        var cv = kartuBuat.AddComponent<VerticalLayoutGroup>();
        cv.padding = new RectOffset(36, 36, 32, 32);
        cv.spacing = 14f;
        cv.childControlWidth = true;
        cv.childControlHeight = true;
        cv.childForceExpandWidth = true;
        cv.childForceExpandHeight = false;

        BuatTeks(kartuBuat.transform, "JudulBuat", "Buat grup baru", font.MontserratBold, 38, TealSedang, TextAnchor.MiddleLeft);
        BuatTeks(kartuBuat.transform, "LabelNama", "Nama grup", font.PoppinsSemiBold, 30, TealSedang, TextAnchor.MiddleLeft);
        h.InputNamaGrup = BuatInput(kartuBuat.transform, "InputNamaGrup", sp.PilGarisTeal, Color.white, font.PoppinsRegular, "Contoh: Liburan Bali", InputField.ContentType.Standard, 106f, 32);

        BuatTeks(kartuBuat.transform, "LabelTarget", "Target jumlah", font.PoppinsSemiBold, 30, TealSedang, TextAnchor.MiddleLeft);
        h.InputTarget = BuatInput(kartuBuat.transform, "InputTarget", sp.PilGarisTeal, Color.white, font.PoppinsRegular, "Rp 5.000.000", InputField.ContentType.IntegerNumber, 106f, 32);

        BuatTeks(kartuBuat.transform, "LabelTenggat", "Deadline", font.PoppinsSemiBold, 30, TealSedang, TextAnchor.MiddleLeft);
        h.InputTenggat = BuatInput(kartuBuat.transform, "InputTenggat", sp.PilGarisTeal, Color.white, font.PoppinsRegular, "31/12/2026", InputField.ContentType.Standard, 106f, 32);

        (h.TombolBuat, _) = BuatTombolPil(kartuBuat.transform, "TombolBuat", sp.PilSedang, Emas, "Buat Grup", Color.white, font.MontserratBold, 36, 112f);

        var kartuGabung = BuatKartu(isiScroll, "KartuGabungGrup", sp.Kartu, Color.white);
        AturUkuran(kartuGabung, -1f, -1f);
        var jv = kartuGabung.AddComponent<VerticalLayoutGroup>();
        jv.padding = new RectOffset(36, 36, 32, 32);
        jv.spacing = 14f;
        jv.childControlWidth = true;
        jv.childControlHeight = true;
        jv.childForceExpandWidth = true;
        jv.childForceExpandHeight = false;

        BuatTeks(kartuGabung.transform, "JudulGabung", "Punya kode undangan?", font.MontserratBold, 36, TealSedang, TextAnchor.MiddleLeft);
        BuatTeks(kartuGabung.transform, "LabelKode", "Kode undangan", font.PoppinsRegular, 30, TealSedang, TextAnchor.MiddleLeft);
        h.InputKode = BuatInput(kartuGabung.transform, "InputKode", sp.PilGarisTeal, Color.white, font.PoppinsRegular, "Masukkan kode...", InputField.ContentType.Standard, 106f, 32);
        (h.TombolGabung, _) = BuatTombolPil(kartuGabung.transform, "TombolGabung", sp.PilSedang, Emas, "Gabung", Color.white, font.MontserratBold, 36, 110f);

        h.TeksStatus = BuatTeks(konten, "TeksStatus", "", font.PoppinsRegular, 28, TealGelap, TextAnchor.MiddleCenter);
        AturUkuran(h.TeksStatus.gameObject, -1f, -1f, flexW: 1f);
    }

    // 10. DETAIL GRUP
    private static void IsiHalamanDetailGrup(HalamanDetailGrup h, Transform konten, SetGambar sp, SetFont font)
    {
        var barAtas = BuatBaris(konten, "Header", 16f, TextAnchor.MiddleLeft);
        AturUkuran(barAtas, -1f, 90f, flexW: 1f);
        h.TombolKembali = BuatTombolIkon(barAtas.transform, "TombolKembali", sp.Lingkaran, sp.PanahKembali, Color.white, Color.white, 86f, 16f);
        h.TeksNamaGrup = BuatTeks(barAtas.transform, "NamaGrup", "[NAMA GRUP]", font.MontserratBold, 44, TealSedang, TextAnchor.MiddleLeft, false);
        AturUkuran(h.TeksNamaGrup.gameObject, -1f, 64f, flexW: 1f);
        (h.LatarPeran, h.TeksPeran) = BuatLencana(barAtas.transform, "LencanaPeran", sp.PilKecil, Emas, "Admin", Color.white, font.PoppinsSemiBold, 196f, 56f);

        var kartuProgress = BuatKartu(konten, "KartuProgress", sp.Kartu, Color.white);
        AturUkuran(kartuProgress, -1f, -1f, flexW: 1f);
        var pv = kartuProgress.AddComponent<VerticalLayoutGroup>();
        pv.padding = new RectOffset(32, 32, 28, 28);
        pv.spacing = 18f;
        pv.childControlWidth = true;
        pv.childControlHeight = true;
        pv.childForceExpandWidth = true;
        pv.childForceExpandHeight = false;

        h.TeksRingkasan = BuatTeks(kartuProgress.transform, "Ringkasan", "Terkumpul Rp 0 dari Rp 0", font.PoppinsRegular, 30, TealGelap, TextAnchor.MiddleLeft);
        (_, h.ProgressBar) = BuatProgressBar(kartuProgress.transform, sp, TealGelap, 34f, 0.45f);
        h.TeksPersen = BuatTeks(kartuProgress.transform, "Persen", "0% Terkumpul", font.PoppinsBold, 30, TealGelap, TextAnchor.MiddleLeft);

        var barisKode = BuatBaris(konten, "BarisKode", 16f, TextAnchor.MiddleLeft);
        AturUkuran(barisKode, -1f, 102f, flexW: 1f);
        var infoKode = BuatGrupVertikal(barisKode.transform, "InfoKode", 4f);
        AturUkuran(infoKode, -1f, 96f, flexW: 1f);
        BuatTeks(infoKode.transform, "Label", "Kode Undangan", font.PoppinsRegular, 28, TealSedang, TextAnchor.MiddleLeft, false);
        h.TeksKodeUndangan = BuatTeks(infoKode.transform, "Kode", "MB1234", font.MontserratBold, 42, TealSedang, TextAnchor.MiddleLeft, false);
        (h.TombolSalin, h.TeksTombolSalin) = BuatTombolPil(barisKode.transform, "TombolSalin", sp.PilGarisTeal, Color.white, "SALIN", TealSedang, font.PoppinsBold, 30, 88f, 270f);

        Transform isiScroll = BuatScrollView(konten, "DaftarScroll");
        h.DaftarAnggota = isiScroll;
        h.TemplateAnggota = BuatTemplateKartuAnggota(isiScroll, sp, font);

        (h.TombolCatatSetoran, _) = BuatTombolPil(konten, "TombolCatatSetoran", sp.PilSedang, Emas, "Catat Setoran Saya", Color.white, font.MontserratBold, 36, 114f, -1f, true);
        (h.TombolKonfirmasi, h.TeksTombolKonfirmasi) = BuatTombolPil(konten, "TombolKonfirmasi", sp.PilGarisTeal, Color.white, "Konfirmasi Setoran [0]", TealGelap, font.MontserratBold, 36, 114f, -1f, true);
    }

    private static KartuAnggota BuatTemplateKartuAnggota(Transform parent, SetGambar sp, SetFont font)
    {
        var kartuGo = BuatKartu(parent, "TemplateKartuAnggota", sp.Kartu, Color.white);
        AturUkuran(kartuGo, -1f, -1f);
        var kartu = kartuGo.AddComponent<KartuAnggota>();

        var h = kartuGo.AddComponent<HorizontalLayoutGroup>();
        h.padding = new RectOffset(28, 28, 22, 22);
        h.spacing = 22f;
        h.childAlignment = TextAnchor.MiddleLeft;
        h.childControlWidth = true;
        h.childControlHeight = true;
        h.childForceExpandWidth = false;
        h.childForceExpandHeight = false;

        var avatar = BuatAnak(kartuGo.transform, "Avatar");
        AturUkuran(avatar, 116f, 116f);
        var avImg = avatar.AddComponent<Image>();
        avImg.sprite = sp.Lingkaran;
        avImg.preserveAspect = true;
        avImg.color = HijauTrack;
        kartu.TeksInisial = BuatTeks(avatar.transform, "Inisial", "MB", font.MontserratBold, 34, TealGelap, TextAnchor.MiddleCenter, false);
        RegangPenuh(kartu.TeksInisial.gameObject);

        var info = BuatGrupVertikal(kartuGo.transform, "Info", 6f);
        AturUkuran(info, -1f, -1f, flexW: 1f);
        kartu.TeksNama = BuatTeks(info.transform, "Nama", "[NAMA ANGGOTA]", font.MontserratBold, 34, TealSedang, TextAnchor.MiddleLeft);
        kartu.TeksTotal = BuatTeks(info.transform, "Total", "Total Rp 0", font.PoppinsRegular, 28, TealSedang, TextAnchor.MiddleLeft);

        (kartu.LatarStatus, kartu.TeksStatus) = BuatLencana(kartuGo.transform, "LencanaStatus", sp.PilKecil, Emas, "Dikonfirmasi", Color.white, font.PoppinsSemiBold, 250f, 58f);
        return kartu;
    }

    // 11. SETORAN GRUP
    private static void IsiHalamanSetoranGrup(HalamanSetoranGrup h, Transform konten, SetGambar sp, SetFont font)
    {
        var barAtas = BuatBaris(konten, "Header", 16f, TextAnchor.MiddleLeft);
        AturUkuran(barAtas, -1f, 90f, flexW: 1f);
        h.TombolKembali = BuatTombolIkon(barAtas.transform, "TombolKembali", sp.Lingkaran, sp.PanahKembali, Color.white, Color.white, 86f, 16f);
        var hdr = BuatTeks(barAtas.transform, "Judul", "Catat Setoran", font.MontserratBold, 46, TealSedang, TextAnchor.MiddleLeft, false);
        AturUkuran(hdr.gameObject, -1f, 64f, flexW: 1f);
        (h.LatarPeran, h.TeksPeran) = BuatLencana(barAtas.transform, "LencanaPeran", sp.PilKecil, Emas, "Anggota", Color.white, font.PoppinsSemiBold, 204f, 56f);

        var kotakGrup = BuatKartu(konten, "KartuNamaGrup", sp.Kartu, Color.white);
        AturUkuran(kotakGrup, -1f, -1f, flexW: 1f);
        var gv = kotakGrup.AddComponent<VerticalLayoutGroup>();
        gv.padding = new RectOffset(32, 32, 26, 26);
        gv.childControlWidth = true;
        gv.childControlHeight = true;
        gv.childForceExpandWidth = true;
        gv.childForceExpandHeight = false;
        h.TeksNamaGrup = BuatTeks(kotakGrup.transform, "NamaGrup", "[NAMA GRUP]", font.MontserratBold, 44, TealSedang, TextAnchor.MiddleLeft);

        var kartuNominal = BuatKartu(konten, "KartuNominal", sp.Kartu, Color.white);
        AturUkuran(kartuNominal, -1f, -1f, flexW: 1f);
        var nv = kartuNominal.AddComponent<VerticalLayoutGroup>();
        nv.padding = new RectOffset(36, 36, 30, 30);
        nv.spacing = 18f;
        nv.childControlWidth = true;
        nv.childControlHeight = true;
        nv.childForceExpandWidth = true;
        nv.childForceExpandHeight = false;
        BuatTeks(kartuNominal.transform, "Label", "Jumlah", font.PoppinsRegular, 32, AbuRedup, TextAnchor.MiddleLeft);
        h.InputNominal = BuatInputRupiahBesar(kartuNominal.transform, sp, font);

        var barisTanggal = BuatKartu(konten, "BarisTanggal", sp.PilSedang, Color.white);
        AturUkuran(barisTanggal, -1f, 96f, flexW: 1f);
        var dh = barisTanggal.AddComponent<HorizontalLayoutGroup>();
        dh.padding = new RectOffset(36, 36, 16, 16);
        dh.childAlignment = TextAnchor.MiddleLeft;
        dh.childControlWidth = true;
        dh.childControlHeight = true;
        dh.childForceExpandWidth = true;
        dh.childForceExpandHeight = false;
        BuatTeks(barisTanggal.transform, "LabelTanggal", "Tanggal", font.PoppinsRegular, 32, TealSedang, TextAnchor.MiddleLeft, false);
        h.TeksTanggal = BuatTeks(barisTanggal.transform, "NilaiTanggal", "Hari ini", font.PoppinsBold, 32, TealSedang, TextAnchor.MiddleRight, false);

        AturLebarPenuh(BuatTeks(konten, "LabelCatatan", "Catatan (Opsional)", font.PoppinsRegular, 32, TealSedang, TextAnchor.MiddleLeft).gameObject);
        h.InputCatatan = BuatInput(konten, "InputCatatan", sp.KotakGarisTeal, Color.white, font.PoppinsRegular, "Contoh : Transfer BCA", InputField.ContentType.Standard, 156f, 32, multiBaris: true);

        var infoBanner = BuatKartu(konten, "KotakInfo", sp.Kartu, KremHangat);
        AturUkuran(infoBanner, -1f, -1f, flexW: 1f);
        var bv = infoBanner.AddComponent<VerticalLayoutGroup>();
        bv.padding = new RectOffset(32, 32, 24, 24);
        bv.childControlWidth = true;
        bv.childControlHeight = true;
        bv.childForceExpandWidth = true;
        bv.childForceExpandHeight = false;
        h.TeksInfo = BuatTeks(infoBanner.transform, "TeksInfo", "Setoran berstatus Menunggu sampai dikonfirmasi admin grup.", font.PoppinsRegular, 30, Color.black, TextAnchor.MiddleLeft);

        h.TeksError = BuatTeks(konten, "TeksError", "", font.PoppinsRegular, 28, new Color(0.75f, 0.18f, 0.18f, 1f), TextAnchor.MiddleCenter);
        AturUkuran(h.TeksError.gameObject, -1f, -1f, flexW: 1f);

        var pendorong = BuatAnak(konten, "Ruang");
        AturUkuran(pendorong, -1f, 16f, flexW: 1f, flexH: 1f);

        (h.TombolKirim, _) = BuatTombolPil(konten, "TombolKirim", sp.PilSedang, Emas, "Kirim Catatan Setoran", Color.white, font.MontserratBold, 36, 118f, 760f);
    }

    // 12. KONFIRMASI SETORAN
    private static void IsiHalamanKonfirmasiSetoran(HalamanKonfirmasiSetoran h, Transform konten, SetGambar sp, SetFont font)
    {
        h.TombolKembali = BuatHeader(konten, sp, font.MontserratBold, "Konfirmasi Setoran", TealSedang);
        h.TeksNamaGrup = BuatTeks(konten, "NamaGrup", "[Nama Grup]", font.PoppinsSemiBold, 36, TealSedang, TextAnchor.MiddleLeft);
        AturUkuran(h.TeksNamaGrup.gameObject, -1f, -1f, flexW: 1f);
        h.TeksStatus = BuatTeks(konten, "TeksStatus", "", font.PoppinsRegular, 28, TealGelap, TextAnchor.MiddleCenter);
        AturUkuran(h.TeksStatus.gameObject, -1f, -1f, flexW: 1f);

        Transform isiScroll = BuatScrollView(konten, "DaftarScroll");
        h.DaftarMenunggu = isiScroll;
        h.TeksKosong = BuatTeks(isiScroll, "TeksKosong", "Tidak ada setoran yang menunggu konfirmasi.", font.PoppinsRegular, 32, TealSedang, TextAnchor.MiddleCenter).gameObject;
        h.TemplateKartu = BuatTemplateKartuKonfirmasi(isiScroll, sp, font);
    }

    private static KartuKonfirmasi BuatTemplateKartuKonfirmasi(Transform parent, SetGambar sp, SetFont font)
    {
        var kartuGo = BuatKartu(parent, "TemplateKartuKonfirmasi", sp.Kartu, Color.white);
        AturUkuran(kartuGo, -1f, -1f);
        var kartu = kartuGo.AddComponent<KartuKonfirmasi>();

        var v = kartuGo.AddComponent<VerticalLayoutGroup>();
        v.padding = new RectOffset(32, 32, 28, 28);
        v.spacing = 14f;
        v.childControlWidth = true;
        v.childControlHeight = true;
        v.childForceExpandWidth = true;
        v.childForceExpandHeight = false;

        kartu.TeksNamaAnggota = BuatTeks(kartuGo.transform, "NamaAnggota", "[Nama Anggota]", font.MontserratBold, 38, TealSedang, TextAnchor.MiddleLeft);
        kartu.TeksCatatan = BuatTeks(kartuGo.transform, "Catatan", "Catatan", font.PoppinsRegular, 28, AbuRedup, TextAnchor.MiddleLeft);
        kartu.TeksNominal = BuatTeks(kartuGo.transform, "Nominal", "Rp 0", font.MontserratBold, 40, TealSedang, TextAnchor.MiddleRight);

        var barisTombol = BuatBaris(kartuGo.transform, "BarisTombol", 20f, TextAnchor.MiddleCenter);
        AturUkuran(barisTombol, -1f, 96f);
        barisTombol.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;

        (kartu.TombolTolak, _) = BuatTombolPil(barisTombol.transform, "TombolTolak", sp.PilGarisTeal, Color.white, "Tolak", TealSedang, font.PoppinsBold, 32, 94f);
        (kartu.TombolTerima, _) = BuatTombolPil(barisTombol.transform, "TombolTerima", sp.PilSedang, Emas, "Konfirmasi", Color.white, font.PoppinsBold, 32, 94f);

        return kartu;
    }

    // ==================== GENERATOR SPRITE ====================

    private static SetGambar BuatSemuaGambar()
    {
        Directory.CreateDirectory(DirGambar);

        string pKartu = DirGambar + "/Kartu.png";
        string pPilSedang = DirGambar + "/PilSedang.png";
        string pPilGaris = DirGambar + "/PilGarisTeal.png";
        string pPilBesar = DirGambar + "/PilBesar.png";
        string pPilKecil = DirGambar + "/PilKecil.png";
        string pPilProg = DirGambar + "/PilProgress.png";
        string pKotakGaris = DirGambar + "/KotakGarisTeal.png";
        string pLingkaran = DirGambar + "/Lingkaran.png";
        string pGarisBawah = DirGambar + "/GarisBawah.png";
        string pImpian = DirGambar + "/GambarImpian.png";
        string pCentang = DirGambar + "/IkonCentang.png";
        string pPanah = DirGambar + "/PanahKembali.png";
        string pUser = DirGambar + "/IkonUser.png";
        string pGembok = DirGambar + "/IkonGembok.png";
        string pReload = DirGambar + "/IkonReload.png";
        string pMenu = DirGambar + "/IkonMenu.png";

        SimpanKotakBulatPng(pKartu, 128, 128, 34f, Color.white);
        SimpanKotakBulatPng(pPilSedang, 160, 108, 52f, Color.white);
        SimpanKotakIsiGarisPng(pPilGaris, 160, 108, 52f, 4.5f, Color.white, TealGelap);
        SimpanKotakBulatPng(pPilBesar, 240, 220, 104f, Color.white);
        SimpanKotakBulatPng(pPilKecil, 128, 56, 26f, Color.white);
        SimpanKotakBulatPng(pPilProg, 128, 34, 16f, Color.white);
        SimpanKotakIsiGarisPng(pKotakGaris, 128, 128, 26f, 4f, Color.white, TealGelap);
        SimpanLingkaranPng(pLingkaran, 192);
        SimpanKotakPolosPng(pGarisBawah, 8, 8, Color.white);
        SimpanIkonImpianPng(pImpian, 192, 144);
        SimpanIkonCentangPng(pCentang, 128);
        SimpanPanahKembaliPng(pPanah, 64);
        SimpanIkonUserPng(pUser, 64);
        SimpanIkonGembokPng(pGembok, 64);
        SimpanIkonReloadPng(pReload, 192);
        SimpanIkonMenuPng(pMenu, 128);

        AssetDatabase.Refresh();

        return new SetGambar
        {
            Kartu = ImporSprite(pKartu, new Vector4(36, 36, 36, 36)),
            PilSedang = ImporSprite(pPilSedang, new Vector4(54, 52, 54, 52)),
            PilGarisTeal = ImporSprite(pPilGaris, new Vector4(54, 52, 54, 52)),
            PilBesar = ImporSprite(pPilBesar, new Vector4(106, 104, 106, 104)),
            PilKecil = ImporSprite(pPilKecil, new Vector4(28, 26, 28, 26)),
            PilProgress = ImporSprite(pPilProg, new Vector4(17, 16, 17, 16)),
            KotakGarisTeal = ImporSprite(pKotakGaris, new Vector4(28, 28, 28, 28)),
            Lingkaran = ImporSprite(pLingkaran, Vector4.zero),
            GarisBawah = ImporSprite(pGarisBawah, Vector4.zero),
            GambarImpian = ImporSprite(pImpian, Vector4.zero),
            IkonCentang = ImporSprite(pCentang, Vector4.zero),
            PanahKembali = ImporSprite(pPanah, Vector4.zero),
            IkonUser = ImporSprite(pUser, Vector4.zero),
            IkonGembok = ImporSprite(pGembok, Vector4.zero),
            IkonReload = ImporSprite(pReload, Vector4.zero),
            IkonMenu = ImporSprite(pMenu, Vector4.zero)
        };
    }

    private static Sprite ImporSprite(string path, Vector4 border)
    {
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spriteBorder = border;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.filterMode = FilterMode.Bilinear;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static void SimpanKotakBulatPng(string path, int w, int h, float radius, Color col)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        var pixels = new Color[w * h];
        float hw = w * 0.5f - 1f;
        float hh = h * 0.5f - 1f;
        float r = Mathf.Min(radius, Mathf.Min(hw, hh));

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float px = (x + 0.5f) - w * 0.5f;
                float py = (y + 0.5f) - h * 0.5f;
                float qx = Mathf.Abs(px) - (hw - r);
                float qy = Mathf.Abs(py) - (hh - r);
                float dist = Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f))
                             + Mathf.Min(Mathf.Max(qx, qy), 0f) - r;
                pixels[y * w + x] = new Color(col.r, col.g, col.b, Mathf.Clamp01(0.5f - dist));
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);
    }

    private static void SimpanKotakIsiGarisPng(string path, int w, int h, float radius, float tebalGaris, Color warnaIsi, Color warnaGaris)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        var pixels = new Color[w * h];
        float hw = w * 0.5f - 1f;
        float hh = h * 0.5f - 1f;
        float r = Mathf.Min(radius, Mathf.Min(hw, hh));

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float px = (x + 0.5f) - w * 0.5f;
                float py = (y + 0.5f) - h * 0.5f;
                float qx = Mathf.Abs(px) - (hw - r);
                float qy = Mathf.Abs(py) - (hh - r);
                float dist = Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f))
                             + Mathf.Min(Mathf.Max(qx, qy), 0f) - r;

                float outerA = Mathf.Clamp01(0.5f - dist);
                float innerA = Mathf.Clamp01(0.5f - (dist + tebalGaris));
                Color c = Color.Lerp(warnaGaris, warnaIsi, innerA);
                c.a = outerA;
                pixels[y * w + x] = c;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);
    }

    private static void SimpanLingkaranPng(string path, int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        var pixels = new Color[size * size];
        float r = size * 0.5f - 1.5f;
        float c = size * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f) - c;
                float dy = (y + 0.5f) - c;
                float dist = Mathf.Sqrt(dx * dx + dy * dy) - r;
                pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(0.5f - dist));
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);
    }

    private static void SimpanKotakPolosPng(string path, int w, int h, Color col)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        var pixels = new Color[w * h];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = col;
        tex.SetPixels(pixels);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);
    }

    private static void SimpanIkonImpianPng(string path, int w, int h)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        var pixels = new Color[w * h];
        GambarKotakStroke(pixels, w, h, 16, 16, w - 16, h - 16, 16f, 7f, Emas);
        GambarGaris(pixels, w, h, new Vector2(30, 36), new Vector2(72, 92), 7f, Emas);
        GambarGaris(pixels, w, h, new Vector2(72, 92), new Vector2(106, 56), 7f, Emas);
        GambarGaris(pixels, w, h, new Vector2(106, 56), new Vector2(136, 82), 7f, Emas);
        GambarGaris(pixels, w, h, new Vector2(136, 82), new Vector2(162, 36), 7f, Emas);
        GambarLingkaranIsi(pixels, w, h, new Vector2(136, 102), 11f, Emas);
        tex.SetPixels(pixels);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);
    }

    private static void SimpanIkonCentangPng(string path, int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        var pixels = new Color[size * size];
        GambarGaris(pixels, size, size, new Vector2(30, 62), new Vector2(54, 38), 10f, Emas);
        GambarGaris(pixels, size, size, new Vector2(54, 38), new Vector2(98, 86), 10f, Emas);
        tex.SetPixels(pixels);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);
    }

    private static void SimpanPanahKembaliPng(string path, int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        var pixels = new Color[size * size];
        GambarGaris(pixels, size, size, new Vector2(39, 16), new Vector2(22, 32), 6f, TealSedang);
        GambarGaris(pixels, size, size, new Vector2(22, 32), new Vector2(39, 48), 6f, TealSedang);
        tex.SetPixels(pixels);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);
    }

    private static void SimpanIkonUserPng(string path, int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        var pixels = new Color[size * size];
        GambarLingkaranIsi(pixels, size, size, new Vector2(32, 43), 11f, Color.white);
        GambarLingkaranIsi(pixels, size, size, new Vector2(32, 14), 18f, Color.white);
        tex.SetPixels(pixels);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);
    }

    private static void SimpanIkonGembokPng(string path, int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        var pixels = new Color[size * size];
        GambarKotakStroke(pixels, size, size, 21, 28, 43, 52, 10f, 5f, Color.white);
        for (int y = 12; y <= 34; y++)
            for (int x = 15; x <= 49; x++)
                pixels[y * size + x] = Color.white;
        tex.SetPixels(pixels);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);
    }

    private static void SimpanIkonReloadPng(string path, int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        var pixels = new Color[size * size];
        Vector2 center = new Vector2(size * 0.5f, size * 0.5f);
        float ringR = size * 0.31f;
        float halfThick = size * 0.045f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Vector2 p = new Vector2(x + 0.5f, y + 0.5f);
                Vector2 d = p - center;
                float ringDist = Mathf.Abs(d.magnitude - ringR);
                float ang = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
                if (ang < 0f) ang += 360f;
                if (ang >= 50f && ang <= 335f)
                {
                    float alpha = Mathf.Clamp01(0.5f + halfThick - ringDist);
                    if (alpha > 0.01f)
                        pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Max(pixels[y * size + x].a, alpha));
                }
            }
        }

        float tipAng = 30f * Mathf.Deg2Rad;
        float baseAng = 68f * Mathf.Deg2Rad;
        Vector2 tip = center + new Vector2(Mathf.Cos(tipAng), Mathf.Sin(tipAng)) * ringR;
        Vector2 bOuter = center + new Vector2(Mathf.Cos(baseAng), Mathf.Sin(baseAng)) * (ringR + halfThick * 2.2f);
        Vector2 bInner = center + new Vector2(Mathf.Cos(baseAng), Mathf.Sin(baseAng)) * (ringR - halfThick * 2.2f);
        IsiSegitiga(pixels, size, size, tip, bOuter, bInner, Color.white);

        tex.SetPixels(pixels);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);
    }

    private static void SimpanIkonMenuPng(string path, int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        var pixels = new Color[size * size];
        float x0 = size * 0.18f;
        float x1 = size * 0.82f;
        float thick = size * 0.095f;
        GambarGaris(pixels, size, size, new Vector2(x0, size * 0.28f), new Vector2(x1, size * 0.28f), thick, Color.white);
        GambarGaris(pixels, size, size, new Vector2(x0, size * 0.50f), new Vector2(x1, size * 0.50f), thick, Color.white);
        GambarGaris(pixels, size, size, new Vector2(x0, size * 0.72f), new Vector2(x1, size * 0.72f), thick, Color.white);
        tex.SetPixels(pixels);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);
    }

    private static void IsiSegitiga(Color[] pixels, int w, int h, Vector2 a, Vector2 b, Vector2 c, Color col)
    {
        float Cross(Vector2 p1, Vector2 p2, Vector2 p3) => (p1.x - p3.x) * (p2.y - p3.y) - (p2.x - p3.x) * (p1.y - p3.y);
        int minX = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, Mathf.Min(b.x, c.x))) - 2);
        int maxX = Mathf.Min(w - 1, Mathf.CeilToInt(Mathf.Max(a.x, Mathf.Max(b.x, c.x))) + 2);
        int minY = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.y, Mathf.Min(b.y, c.y))) - 2);
        int maxY = Mathf.Min(h - 1, Mathf.CeilToInt(Mathf.Max(a.y, Mathf.Max(b.y, c.y))) + 2);

        for (int y = minY; y <= maxY; y++)
            for (int x = minX; x <= maxX; x++)
            {
                Vector2 p = new Vector2(x + 0.5f, y + 0.5f);
                float d1 = Cross(p, a, b), d2 = Cross(p, b, c), d3 = Cross(p, c, a);
                if (!((d1 < 0f || d2 < 0f || d3 < 0f) && (d1 > 0f || d2 > 0f || d3 > 0f)))
                    pixels[y * w + x] = col;
            }
    }

    private static void GambarKotakStroke(Color[] pixels, int w, int h, int x0, int y0, int x1, int y1, float r, float stroke, Color col)
    {
        float cx = (x0 + x1) * 0.5f, cy = (y0 + y1) * 0.5f, hw = (x1 - x0) * 0.5f, hh = (y1 - y0) * 0.5f;
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float qx = Mathf.Abs(x + 0.5f - cx) - (hw - r), qy = Mathf.Abs(y + 0.5f - cy) - (hh - r);
                float dist = Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f)) + Mathf.Min(Mathf.Max(qx, qy), 0f) - r;
                float alpha = Mathf.Clamp01(0.5f - Mathf.Abs(dist) + stroke * 0.5f);
                if (alpha > 0.01f)
                    pixels[y * w + x] = new Color(col.r, col.g, col.b, Mathf.Max(pixels[y * w + x].a, alpha));
            }
    }

    private static void GambarGaris(Color[] pixels, int w, int h, Vector2 a, Vector2 b, float thickness, Color col)
    {
        float half = thickness * 0.5f;
        Vector2 ab = b - a;
        float lenSq = ab.sqrMagnitude;
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Vector2 p = new Vector2(x + 0.5f, y + 0.5f);
                float t = lenSq > 0.0001f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / lenSq) : 0f;
                float alpha = Mathf.Clamp01(0.5f + half - Vector2.Distance(p, a + t * ab));
                if (alpha > 0.01f)
                    pixels[y * w + x] = new Color(col.r, col.g, col.b, Mathf.Max(pixels[y * w + x].a, alpha));
            }
    }

    private static void GambarLingkaranIsi(Color[] pixels, int w, int h, Vector2 center, float radius, Color col)
    {
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float alpha = Mathf.Clamp01(0.5f + radius - Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), center));
                if (alpha > 0.01f)
                    pixels[y * w + x] = new Color(col.r, col.g, col.b, Mathf.Max(pixels[y * w + x].a, alpha));
            }
    }

    // ==================== HELPER UI LEGACY (SEDERHANA & DATAR) ====================

    private static GameObject BuatGrupVertikal(Transform parent, string nama, float spasi)
    {
        var go = BuatAnak(parent, nama);
        var v = go.AddComponent<VerticalLayoutGroup>();
        v.spacing = spasi;
        v.childControlWidth = true;
        v.childControlHeight = true;
        v.childForceExpandWidth = true;
        v.childForceExpandHeight = false;
        return go;
    }

    private static GameObject BuatBaris(Transform parent, string nama, float spasi, TextAnchor align)
    {
        var go = BuatAnak(parent, nama);
        var h = go.AddComponent<HorizontalLayoutGroup>();
        h.spacing = spasi;
        h.childAlignment = align;
        h.childControlWidth = true;
        h.childControlHeight = true;
        h.childForceExpandWidth = false;
        h.childForceExpandHeight = false;
        return go;
    }

    private static GameObject BuatKartu(Transform parent, string nama, Sprite sprite, Color warna)
    {
        var go = BuatAnak(parent, nama);
        var img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.type = Image.Type.Sliced;
        img.color = warna;
        return go;
    }

    private static void TengahkanKartu(GameObject kartu, float lebar)
    {
        var rt = kartu.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(lebar, 200f);
        var csf = kartu.AddComponent<ContentSizeFitter>();
        csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
    }

    private static Button BuatHeader(Transform konten, SetGambar sp, Font font, string judul, Color warnaJudul)
    {
        return BuatHeaderInternal(konten, sp, font, judul, warnaJudul, false, out _);
    }

    private static (Button kembali, Button menu) BuatHeaderDenganMenu(Transform konten, SetGambar sp, Font font, string judul, Color warnaJudul)
    {
        Button kembali = BuatHeaderInternal(konten, sp, font, judul, warnaJudul, true, out Button menu);
        return (kembali, menu);
    }

    private static Button BuatHeaderInternal(Transform konten, SetGambar sp, Font font, string judul, Color warnaJudul, bool pakaiMenu, out Button tombolMenu)
    {
        var baris = BuatBaris(konten, "Header", 20f, TextAnchor.MiddleLeft);
        AturUkuran(baris, -1f, 96f, flexW: 1f);
        Button kembali = BuatTombolIkon(baris.transform, "TombolKembali", sp.Lingkaran, sp.PanahKembali, Color.white, Color.white, 86f, 16f);
        Text txt = BuatTeks(baris.transform, "JudulHeader", judul, font, 48, warnaJudul, TextAnchor.MiddleLeft, false);
        AturUkuran(txt.gameObject, -1f, 70f, flexW: 1f);
        tombolMenu = pakaiMenu ? BuatTombolIkon(baris.transform, "TombolMenu", sp.Lingkaran, sp.IkonMenu, Color.white, TealGelap, 86f, 18f) : null;
        return kembali;
    }

    private static Button BuatTombolIkon(Transform parent, string nama, Sprite bgSprite, Sprite ikonSprite, Color bgWarna, Color ikonWarna, float ukuran, float pad)
    {
        var go = BuatAnak(parent, nama);
        AturUkuran(go, ukuran, ukuran);
        var bg = go.AddComponent<Image>();
        bg.sprite = bgSprite;
        bg.preserveAspect = true;
        bg.color = bgWarna;
        var btn = go.AddComponent<Button>();

        var ikonGo = BuatAnak(go.transform, "Ikon");
        RegangPenuh(ikonGo, pad);
        var ikonImg = ikonGo.AddComponent<Image>();
        ikonImg.sprite = ikonSprite;
        ikonImg.preserveAspect = true;
        ikonImg.color = ikonWarna;
        return btn;
    }

    private static void BuatLogo(Transform konten, SetGambar sp, Font font, float ukuran)
    {
        var lingkaran = BuatAnak(konten, "Logo");
        AturUkuran(lingkaran, ukuran, ukuran);
        var img = lingkaran.AddComponent<Image>();
        img.sprite = sp.Lingkaran;
        img.preserveAspect = true;
        img.color = Emas;

        var mb = BuatTeks(lingkaran.transform, "TeksMB", "MB", font, Mathf.RoundToInt(ukuran * 0.44f), TealSedang, TextAnchor.MiddleCenter, false);
        RegangPenuh(mb.gameObject);
    }

    private static InputField BuatInputIkon(Transform parent, string nama, SetGambar sp, Font font, Sprite ikonSprite, string placeholder, bool password)
    {
        InputField field = BuatInput(
            parent,
            nama,
            sp.PilSedang,
            Color.white,
            font,
            placeholder,
            password ? InputField.ContentType.Password : InputField.ContentType.Standard,
            108f,
            32,
            padKiri: 96f);

        var ikonGo = BuatAnak(field.transform, "Ikon");
        var rt = ikonGo.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 0.5f);
        rt.anchorMax = new Vector2(0f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(48f, 0f);
        rt.sizeDelta = new Vector2(44f, 44f);
        var img = ikonGo.AddComponent<Image>();
        img.sprite = ikonSprite;
        img.preserveAspect = true;
        img.color = TealSedang;
        img.raycastTarget = false;

        return field;
    }

    private static InputField BuatInput(
        Transform parent,
        string nama,
        Sprite bgSprite,
        Color bgWarna,
        Font font,
        string placeholder,
        InputField.ContentType contentType,
        float tinggi = 108f,
        int ukuranFont = 32,
        float padKiri = 36f,
        bool multiBaris = false)
    {
        var kotak = BuatAnak(parent, nama);
        AturUkuran(kotak, -1f, tinggi, flexW: 1f);
        var bg = kotak.AddComponent<Image>();
        bg.sprite = bgSprite;
        bg.type = Image.Type.Sliced;
        bg.color = bgWarna;

        float padAtasBawah = multiBaris ? 22f : 14f;
        TextAnchor align = multiBaris ? TextAnchor.UpperLeft : TextAnchor.MiddleLeft;

        var phGo = BuatAnak(kotak.transform, "Placeholder");
        var phRt = phGo.GetComponent<RectTransform>();
        phRt.anchorMin = Vector2.zero;
        phRt.anchorMax = Vector2.one;
        phRt.offsetMin = new Vector2(padKiri, padAtasBawah);
        phRt.offsetMax = new Vector2(-32f, -padAtasBawah);
        var phText = phGo.AddComponent<Text>();
        phText.font = font;
        phText.text = placeholder;
        phText.fontSize = ukuranFont;
        phText.color = AbuRedup;
        phText.alignment = align;
        phText.horizontalOverflow = multiBaris ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow;
        phText.verticalOverflow = VerticalWrapMode.Truncate;
        phText.raycastTarget = false;

        var txtGo = BuatAnak(kotak.transform, "Teks");
        var txtRt = txtGo.GetComponent<RectTransform>();
        txtRt.anchorMin = Vector2.zero;
        txtRt.anchorMax = Vector2.one;
        txtRt.offsetMin = new Vector2(padKiri, padAtasBawah);
        txtRt.offsetMax = new Vector2(-32f, -padAtasBawah);
        var txt = txtGo.AddComponent<Text>();
        txt.font = font;
        txt.fontSize = ukuranFont;
        txt.color = TeksInput;
        txt.alignment = align;
        txt.supportRichText = false;
        txt.horizontalOverflow = multiBaris ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow;
        txt.verticalOverflow = VerticalWrapMode.Truncate;
        txt.raycastTarget = false;

        var input = kotak.AddComponent<InputField>();
        input.textComponent = txt;
        input.placeholder = phText;
        input.contentType = contentType;
        input.lineType = multiBaris ? InputField.LineType.MultiLineNewline : InputField.LineType.SingleLine;
        return input;
    }

    private static InputField BuatInputRupiahBesar(Transform parent, SetGambar sp, SetFont font)
    {
        var wadah = BuatGrupVertikal(parent, "InputRupiah", 12f);
        AturUkuran(wadah, -1f, 146f);

        var baris = BuatBaris(wadah.transform, "Baris", 18f, TextAnchor.MiddleLeft);
        AturUkuran(baris, -1f, 124f);
        BuatTeks(baris.transform, "PrefixRp", "Rp", font.MontserratBold, 84, Emas, TextAnchor.MiddleLeft, false);

        var kotak = BuatAnak(baris.transform, "InputNominal");
        AturUkuran(kotak, -1f, 114f, flexW: 1f);
        var bg = kotak.AddComponent<Image>();
        bg.color = new Color(1f, 1f, 1f, 0f);

        var phGo = BuatAnak(kotak.transform, "Placeholder");
        RegangPenuh(phGo, 4f, 6f);
        var phText = phGo.AddComponent<Text>();
        phText.font = font.MontserratBold;
        phText.text = "0";
        phText.fontSize = 84;
        phText.color = AbuRedup;
        phText.alignment = TextAnchor.MiddleLeft;
        phText.horizontalOverflow = HorizontalWrapMode.Overflow;
        phText.verticalOverflow = VerticalWrapMode.Truncate;

        var txtGo = BuatAnak(kotak.transform, "Teks");
        RegangPenuh(txtGo, 4f, 6f);
        var txt = txtGo.AddComponent<Text>();
        txt.font = font.MontserratBold;
        txt.fontSize = 84;
        txt.color = TealSedang;
        txt.alignment = TextAnchor.MiddleLeft;
        txt.supportRichText = false;
        txt.horizontalOverflow = HorizontalWrapMode.Overflow;
        txt.verticalOverflow = VerticalWrapMode.Truncate;

        var input = kotak.AddComponent<InputField>();
        input.textComponent = txt;
        input.placeholder = phText;
        input.contentType = InputField.ContentType.IntegerNumber;

        var garis = BuatAnak(wadah.transform, "GarisEmas");
        AturUkuran(garis, -1f, 6f);
        var garisImg = garis.AddComponent<Image>();
        garisImg.sprite = sp.GarisBawah;
        garisImg.color = Emas;

        return input;
    }

    private static (Button, Text) BuatTombolPil(
        Transform parent,
        string nama,
        Sprite sprite,
        Color warnaBg,
        string label,
        Color warnaTeks,
        Font font,
        int ukuranFont,
        float tinggi,
        float lebarTetap = -1f,
        bool lebarPenuh = false)
    {
        var go = BuatAnak(parent, nama);
        AturUkuran(go, lebarTetap, tinggi, flexW: lebarPenuh ? 1f : -1f);
        var img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.type = Image.Type.Sliced;
        img.color = warnaBg;
        var btn = go.AddComponent<Button>();

        var txt = BuatTeks(go.transform, "Label", label, font, ukuranFont, warnaTeks, TextAnchor.MiddleCenter, false);
        RegangPenuh(txt.gameObject, 20f, 8f);
        return (btn, txt);
    }

    private static Button BuatTombolTeks(Transform parent, string nama, string label, Font font, int ukuranFont, Color warna, TextAnchor align)
    {
        var go = BuatAnak(parent, nama);
        var txt = go.AddComponent<Text>();
        txt.font = font;
        txt.text = label;
        txt.fontSize = ukuranFont;
        txt.color = warna;
        txt.alignment = align;
        txt.horizontalOverflow = HorizontalWrapMode.Overflow;
        txt.verticalOverflow = VerticalWrapMode.Overflow;
        return go.AddComponent<Button>();
    }

    private static (Button, Image, Text) BuatTabFilter(Transform parent, string nama, Sprite pilSprite, string label, Font font)
    {
        var go = BuatAnak(parent, nama);
        var bg = go.AddComponent<Image>();
        bg.sprite = pilSprite;
        bg.type = Image.Type.Sliced;
        bg.color = Color.white;
        var btn = go.AddComponent<Button>();

        var txt = BuatTeks(go.transform, "Label", label, font, 28, TealGelap, TextAnchor.MiddleCenter, false);
        RegangPenuh(txt.gameObject, 10f, 6f);
        return (btn, bg, txt);
    }

    private static (Image, Text) BuatLencana(Transform parent, string nama, Sprite pilSprite, Color warnaBg, string label, Color warnaTeks, Font font, float lebar, float tinggi)
    {
        var go = BuatAnak(parent, nama);
        AturUkuran(go, lebar, tinggi);
        var bg = go.AddComponent<Image>();
        bg.sprite = pilSprite;
        bg.type = Image.Type.Sliced;
        bg.color = warnaBg;

        var txt = BuatTeks(go.transform, "Teks", label, font, 26, warnaTeks, TextAnchor.MiddleCenter, false);
        RegangPenuh(txt.gameObject, 10f, 4f);
        return (bg, txt);
    }

    private static (GameObject, ProgressBarBulat) BuatProgressBar(Transform parent, SetGambar sp, Color warnaIsi, float tinggi, float contohNilai)
    {
        var track = BuatAnak(parent, "ProgressBar");
        AturUkuran(track, -1f, tinggi);

        var trackImg = track.AddComponent<Image>();
        trackImg.sprite = sp.PilProgress;
        trackImg.type = Image.Type.Sliced;
        trackImg.color = HijauTrack;

        var mask = track.AddComponent<Mask>();
        mask.showMaskGraphic = true;

        var isiGo = BuatAnak(track.transform, "Isi");
        RegangPenuh(isiGo);
        var isiImg = isiGo.AddComponent<Image>();
        isiImg.sprite = sp.PilProgress;
        isiImg.type = Image.Type.Sliced;
        isiImg.color = warnaIsi;

        var bar = track.AddComponent<ProgressBarBulat>();
        bar.RectIsi = isiGo.GetComponent<RectTransform>();
        bar.GambarIsi = isiImg;
        bar.AturProgress(contohNilai);

        return (track, bar);
    }

    private static Transform BuatScrollView(Transform parent, string nama)
    {
        var scrollGo = BuatAnak(parent, nama);
        AturUkuran(scrollGo, -1f, -1f, flexW: 1f, flexH: 1f);
        var scroll = scrollGo.AddComponent<ScrollRect>();
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Elastic;

        var viewport = BuatAnak(scrollGo.transform, "Viewport");
        RegangPenuh(viewport);
        viewport.AddComponent<RectMask2D>();
        var vpImg = viewport.AddComponent<Image>();
        vpImg.color = new Color(1f, 1f, 1f, 0f);

        var content = BuatAnak(viewport.transform, "Isi");
        var rt = content.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        var v = content.AddComponent<VerticalLayoutGroup>();
        v.spacing = 24f;
        v.padding = new RectOffset(0, 0, 8, 28);
        v.childControlWidth = true;
        v.childControlHeight = true;
        v.childForceExpandWidth = true;
        v.childForceExpandHeight = false;

        var fitter = content.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        scroll.viewport = viewport.GetComponent<RectTransform>();
        scroll.content = rt;
        return content.transform;
    }

    private static Text BuatTeks(
        Transform parent,
        string nama,
        string isi,
        Font font,
        int ukuran,
        Color warna,
        TextAnchor align,
        bool wrap = true)
    {
        var go = BuatAnak(parent, nama);
        var txt = go.AddComponent<Text>();
        txt.font = font;
        txt.text = isi;
        txt.fontSize = ukuran;
        txt.color = warna;
        txt.alignment = align;
        txt.horizontalOverflow = wrap ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow;
        txt.verticalOverflow = VerticalWrapMode.Overflow;
        txt.raycastTarget = false;
        return txt;
    }

    private static void AturLebarPenuh(GameObject go, float tinggi = -1f)
    {
        AturUkuran(go, -1f, tinggi, flexW: 1f);
    }

    private static GameObject BuatAnak(Transform parent, string nama)
    {
        var go = new GameObject(nama, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    private static void RegangPenuh(GameObject go, float padX = 0f, float padY = 0f)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(padX, padY);
        rt.offsetMax = new Vector2(-padX, -padY);
    }

    private static void RegangPenuh(GameObject go, float pad) => RegangPenuh(go, pad, pad);

    private static void AturUkuran(GameObject go, float lebar, float tinggi, float flexW = -1f, float flexH = -1f)
    {
        var le = go.GetComponent<LayoutElement>() ?? go.AddComponent<LayoutElement>();
        if (lebar >= 0f) le.preferredWidth = lebar;
        if (tinggi >= 0f)
        {
            le.preferredHeight = tinggi;
            if (flexH < 0f) le.flexibleHeight = 0f;
        }
        if (flexW >= 0f) le.flexibleWidth = flexW;
        if (flexH >= 0f) le.flexibleHeight = flexH;
    }

    private static Color WarnaHex(string hex)
    {
        return ColorUtility.TryParseHtmlString(hex, out Color c) ? c : Color.white;
    }
}
