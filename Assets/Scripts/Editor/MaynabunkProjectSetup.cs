using System;
using System.Collections.Generic;
using System.IO;
using Maynabunk.Core;
using Maynabunk.Scenes;
using Maynabunk.UI;
using TMPro;
using Unity.CodeEditor;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

namespace Maynabunk.Editor
{
    public static class MaynabunkProjectSetup
    {
        private const string SpriteDir = "Assets/Sprites/UI";
        private const string TmpFontDir = "Assets/Fonts/TMP";
        private const string ScenesDir = "Assets/Scenes";
        private const string AnimDir = "Assets/Anim";
        private const string Vs2026Path = @"C:\Program Files\Microsoft Visual Studio\18\Community\Common7\IDE\devenv.exe";

        // Exact palette from MAYNABUNK UI mockups
        private static readonly Color MintBg = Hex("#DCFFDA");
        private static readonly Color Gold = Hex("#D6AC2C");
        private static readonly Color DarkTeal = Hex("#216B59");
        private static readonly Color MedTeal = Hex("#4E9180");
        private static readonly Color LightMintTrack = Hex("#BCE6BA");
        private static readonly Color SoftCardMint = Hex("#EAF4E8");
        private static readonly Color WarmCream = Hex("#F5E29F");
        private static readonly Color MutedGray = Hex("#8C9A96");
        private static readonly Color InputText = Hex("#2C4A42");
        private static readonly Color DimOverlay = new Color(0f, 0f, 0f, 0.56f);

        private class UiSprites
        {
            public Sprite Card;
            public Sprite MediumPill;
            public Sprite MediumPillOutline;
            public Sprite BigPill;
            public Sprite SmallPill;
            public Sprite ProgressPill;
            public Sprite RectOutline;
            public Sprite Circle;
            public Sprite Underline;
            public Sprite DreamPlaceholder;
            public Sprite CheckIcon;
            public Sprite BackArrow;
            public Sprite UserIcon;
            public Sprite LockIcon;
            public Sprite ReloadIcon;
            public Sprite HamburgerIcon;
        }

        private class AnimAssets
        {
            public RuntimeAnimatorController LoadingController;
            public RuntimeAnimatorController MenuController;
        }

        private class FontSet
        {
            public TMP_FontAsset MontserratExtraBold;
            public TMP_FontAsset MontserratBold;
            public TMP_FontAsset PoppinsRegular;
            public TMP_FontAsset PoppinsSemiBold;
            public TMP_FontAsset PoppinsBold;
        }

        [MenuItem("Maynabunk/Setup Project & Build 12 Scenes")]
        public static string SetupAll()
        {
            EnsureTmpResources();
            ConfigureVisualStudio2026();
            ConfigureAndroidPlayerSettings();

            UiSprites sprites = GenerateAllSprites();
            FontSet fonts = EnsurePoppinsAndMontserratFonts();
            AnimAssets anims = GenerateAnimations();

            var buildScenes = new List<EditorBuildSettingsScene>
            {
                BuildScene(MaynabunkScenes.Auth, MintBg, (safe, canvas) =>
                {
                    var view = BuildAuthView(safe, sprites, fonts);
                    var forgot = BuildForgotPasswordPopup(canvas, sprites, fonts);
                    var loading = BuildLoadingPanel(canvas, sprites, fonts, anims.LoadingController);
                    var popup = BuildPopupPanel(canvas, sprites, fonts);
                    var ctrl = CreateController<AuthSceneController>("SceneController");
                    ctrl.View = view;
                    ctrl.ForgotPopup = forgot;
                    ctrl.Loading = loading;
                    ctrl.Popup = popup;
                    ctrl.FallbackDreamSprite = sprites.DreamPlaceholder;
                }),
                BuildScene(MaynabunkScenes.HomeHub, MintBg, (safe, canvas) =>
                {
                    var view = BuildHomeHubView(safe, sprites, fonts);
                    var menu = BuildSlideMenuPanel(canvas, sprites, fonts, anims.MenuController);
                    var loading = BuildLoadingPanel(canvas, sprites, fonts, anims.LoadingController);
                    var popup = BuildPopupPanel(canvas, sprites, fonts);
                    var ctrl = CreateController<HomeHubSceneController>("SceneController");
                    ctrl.View = view;
                    ctrl.SlideMenu = menu;
                    ctrl.Loading = loading;
                    ctrl.Popup = popup;
                    ctrl.FallbackDreamSprite = sprites.DreamPlaceholder;
                }),
                BuildScene(MaynabunkScenes.PersonalList, MintBg, (safe, canvas) =>
                {
                    var view = BuildPersonalListView(safe, sprites, fonts);
                    var menu = BuildSlideMenuPanel(canvas, sprites, fonts, anims.MenuController);
                    var loading = BuildLoadingPanel(canvas, sprites, fonts, anims.LoadingController);
                    var popup = BuildPopupPanel(canvas, sprites, fonts);
                    var ctrl = CreateController<PersonalListSceneController>("SceneController");
                    ctrl.View = view;
                    ctrl.SlideMenu = menu;
                    ctrl.Loading = loading;
                    ctrl.Popup = popup;
                    ctrl.FallbackDreamSprite = sprites.DreamPlaceholder;
                }),
                BuildScene(MaynabunkScenes.CreateDream, MintBg, (safe, canvas) =>
                {
                    var view = BuildCreateDreamView(safe, sprites, fonts);
                    var loading = BuildLoadingPanel(canvas, sprites, fonts, anims.LoadingController);
                    var popup = BuildPopupPanel(canvas, sprites, fonts);
                    var ctrl = CreateController<CreateDreamSceneController>("SceneController");
                    ctrl.View = view;
                    ctrl.Loading = loading;
                    ctrl.Popup = popup;
                    ctrl.FallbackDreamSprite = sprites.DreamPlaceholder;
                }),
                BuildScene(MaynabunkScenes.PersonalDetail, MintBg, (safe, canvas) =>
                {
                    var view = BuildPersonalDetailView(safe, sprites, fonts);
                    var loading = BuildLoadingPanel(canvas, sprites, fonts, anims.LoadingController);
                    var popup = BuildPopupPanel(canvas, sprites, fonts);
                    var ctrl = CreateController<PersonalDetailSceneController>("SceneController");
                    ctrl.View = view;
                    ctrl.Loading = loading;
                    ctrl.Popup = popup;
                    ctrl.FallbackDreamSprite = sprites.DreamPlaceholder;
                }),
                BuildScene(MaynabunkScenes.RecordPersonalDeposit, MintBg, (safe, canvas) =>
                {
                    var view = BuildRecordPersonalDepositView(safe, sprites, fonts);
                    var loading = BuildLoadingPanel(canvas, sprites, fonts, anims.LoadingController);
                    var popup = BuildPopupPanel(canvas, sprites, fonts);
                    var ctrl = CreateController<RecordPersonalDepositSceneController>("SceneController");
                    ctrl.View = view;
                    ctrl.Loading = loading;
                    ctrl.Popup = popup;
                    ctrl.FallbackDreamSprite = sprites.DreamPlaceholder;
                }),
                BuildScene(MaynabunkScenes.GoalAchieved, Gold, (safe, canvas) =>
                {
                    var view = BuildGoalAchievedView(safe, sprites, fonts);
                    var loading = BuildLoadingPanel(canvas, sprites, fonts, anims.LoadingController);
                    var popup = BuildPopupPanel(canvas, sprites, fonts);
                    var ctrl = CreateController<GoalAchievedSceneController>("SceneController");
                    ctrl.View = view;
                    ctrl.Loading = loading;
                    ctrl.Popup = popup;
                    ctrl.FallbackDreamSprite = sprites.DreamPlaceholder;
                }),
                BuildScene(MaynabunkScenes.SharedGroups, MintBg, (safe, canvas) =>
                {
                    var view = BuildSharedGroupsView(safe, sprites, fonts);
                    var menu = BuildSlideMenuPanel(canvas, sprites, fonts, anims.MenuController);
                    var loading = BuildLoadingPanel(canvas, sprites, fonts, anims.LoadingController);
                    var popup = BuildPopupPanel(canvas, sprites, fonts);
                    var ctrl = CreateController<SharedGroupsSceneController>("SceneController");
                    ctrl.View = view;
                    ctrl.SlideMenu = menu;
                    ctrl.Loading = loading;
                    ctrl.Popup = popup;
                    ctrl.FallbackDreamSprite = sprites.DreamPlaceholder;
                }),
                BuildScene(MaynabunkScenes.CreateOrJoinGroup, MintBg, (safe, canvas) =>
                {
                    var view = BuildCreateOrJoinGroupView(safe, sprites, fonts);
                    var loading = BuildLoadingPanel(canvas, sprites, fonts, anims.LoadingController);
                    var popup = BuildPopupPanel(canvas, sprites, fonts);
                    var ctrl = CreateController<CreateOrJoinGroupSceneController>("SceneController");
                    ctrl.View = view;
                    ctrl.Loading = loading;
                    ctrl.Popup = popup;
                    ctrl.FallbackDreamSprite = sprites.DreamPlaceholder;
                }),
                BuildScene(MaynabunkScenes.GroupDetail, MintBg, (safe, canvas) =>
                {
                    var view = BuildGroupDetailView(safe, sprites, fonts);
                    var loading = BuildLoadingPanel(canvas, sprites, fonts, anims.LoadingController);
                    var popup = BuildPopupPanel(canvas, sprites, fonts);
                    var ctrl = CreateController<GroupDetailSceneController>("SceneController");
                    ctrl.View = view;
                    ctrl.Loading = loading;
                    ctrl.Popup = popup;
                    ctrl.FallbackDreamSprite = sprites.DreamPlaceholder;
                }),
                BuildScene(MaynabunkScenes.GroupDeposit, MintBg, (safe, canvas) =>
                {
                    var view = BuildGroupDepositView(safe, sprites, fonts);
                    var loading = BuildLoadingPanel(canvas, sprites, fonts, anims.LoadingController);
                    var popup = BuildPopupPanel(canvas, sprites, fonts);
                    var ctrl = CreateController<GroupDepositSceneController>("SceneController");
                    ctrl.View = view;
                    ctrl.Loading = loading;
                    ctrl.Popup = popup;
                    ctrl.FallbackDreamSprite = sprites.DreamPlaceholder;
                }),
                BuildScene(MaynabunkScenes.ConfirmDeposits, MintBg, (safe, canvas) =>
                {
                    var view = BuildConfirmDepositsView(safe, sprites, fonts);
                    var loading = BuildLoadingPanel(canvas, sprites, fonts, anims.LoadingController);
                    var popup = BuildPopupPanel(canvas, sprites, fonts);
                    var ctrl = CreateController<ConfirmDepositsSceneController>("SceneController");
                    ctrl.View = view;
                    ctrl.Loading = loading;
                    ctrl.Popup = popup;
                    ctrl.FallbackDreamSprite = sprites.DreamPlaceholder;
                })
            };

            DeleteSceneIfExists(ScenesDir + "/Main.unity");
            DeleteSceneIfExists(ScenesDir + "/SampleScene.unity");

            EditorBuildSettings.scenes = buildScenes.ToArray();
            EditorSceneManager.OpenScene(ScenesDir + "/" + MaynabunkScenes.Auth + ".unity", OpenSceneMode.Single);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            SyncVisualStudioSolution();

            return $"Maynabunk 12-Scene ScreenSpaceCamera Setup completed. BuildScenes={buildScenes.Count}";
        }

        public static void SyncVisualStudioSolution()
        {
            if (CodeEditor.CurrentEditor != null)
                CodeEditor.CurrentEditor.SyncAll();
        }

        public static void RunBatchSetupAndVerify()
        {
            string res = SetupAll();
            Debug.Log("[MAYNABUNK_VERIFY] " + res);

            string previewDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../.sdk_cache/preview"));
            Directory.CreateDirectory(previewDir);

            var captureSet = new HashSet<string>
            {
                MaynabunkScenes.PersonalList,
                MaynabunkScenes.CreateDream,
                MaynabunkScenes.RecordPersonalDeposit,
                MaynabunkScenes.CreateOrJoinGroup,
                MaynabunkScenes.GroupDeposit
            };

            foreach (EditorBuildSettingsScene buildScene in EditorBuildSettings.scenes)
            {
                EditorSceneManager.OpenScene(buildScene.path, OpenSceneMode.Single);
                string sceneName = Path.GetFileNameWithoutExtension(buildScene.path);
                Canvas canvas = UnityEngine.Object.FindFirstObjectByType<Canvas>();
                Camera cam = Camera.main;

                if (canvas == null || canvas.renderMode != RenderMode.ScreenSpaceCamera || canvas.worldCamera == null || cam == null)
                    throw new Exception($"Scene {sceneName} failed ScreenSpaceCamera check (canvas={canvas != null}, mode={canvas?.renderMode}, worldCam={canvas?.worldCamera != null}, mainCam={cam != null})");

                Debug.Log($"[MAYNABUNK_VERIFY] Scene={sceneName} Mode={canvas.renderMode} Cam={canvas.worldCamera.name}");

                if (captureSet.Contains(sceneName))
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

                    if (sceneName == MaynabunkScenes.PersonalList)
                    {
                        var tabs = GameObject.Find("SegmentedTabs");
                        if (tabs != null)
                            Debug.Log($"[MAYNABUNK_VERIFY] {sceneName} SegmentedTabs.height={tabs.GetComponent<RectTransform>().rect.height:F1}");
                    }
                    else if (sceneName == MaynabunkScenes.RecordPersonalDeposit || sceneName == MaynabunkScenes.GroupDeposit)
                    {
                        var dateRow = GameObject.Find("DateRow");
                        if (dateRow != null)
                            Debug.Log($"[MAYNABUNK_VERIFY] {sceneName} DateRow.height={dateRow.GetComponent<RectTransform>().rect.height:F1}");
                    }

                    cam.Render();
                    RenderTexture.active = rt;
                    var tex = new Texture2D(540, 960, TextureFormat.RGBA32, false);
                    tex.ReadPixels(new Rect(0, 0, 540, 960), 0, 0);
                    tex.Apply();
                    File.WriteAllBytes(Path.Combine(previewDir, sceneName + ".png"), tex.EncodeToPNG());

                    RenderTexture.active = null;
                    cam.targetTexture = null;
                    rt.Release();
                    UnityEngine.Object.DestroyImmediate(rt);
                    UnityEngine.Object.DestroyImmediate(tex);
                }
            }

            EditorSceneManager.OpenScene(ScenesDir + "/" + MaynabunkScenes.Auth + ".unity", OpenSceneMode.Single);

            var guardGo = new GameObject("__VerifyBootstrap");
            try
            {
                var sw = System.Diagnostics.Stopwatch.StartNew();
                try
                {
                    Maynabunk.Services.RtdbClient.GetAsync("users/_probe", includeAuth: false).GetAwaiter().GetResult();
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

                var bootstrap = guardGo.AddComponent<Maynabunk.Services.FirebaseBootstrap>();
                bool callbackFired = false;
                bool cbReady = false;
                string cbMsg = string.Empty;
                bootstrap.OnInitialized += (r, m) =>
                {
                    callbackFired = true;
                    cbReady = r;
                    cbMsg = m;
                };
                bootstrap.Initialize();
                Debug.Log($"[MAYNABUNK_VERIFY] BootstrapGuard Fired={callbackFired} Ready={bootstrap.IsReady} HasError={bootstrap.HasError} Msg={bootstrap.LastError}");

                bool hasGoogleJson = File.Exists(Path.Combine(Application.dataPath, "google-services.json"));
                if (!hasGoogleJson && (!bootstrap.HasError || bootstrap.IsReady || cbReady))
                    throw new Exception("BootstrapGuard did not fail gracefully when google-services.json is missing.");

                Maynabunk.Services.AnalyticsService.LogScreenView("01_AuthScene");
                Debug.Log("[MAYNABUNK_VERIFY] AnalyticsGuard OK");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(guardGo);
            }

            // Verify Animation Clips & Animator Controllers
            var loadingClip = AssetDatabase.LoadAssetAtPath<AnimationClip>(AnimDir + "/LoadingAnim.anim");
            var openClip = AssetDatabase.LoadAssetAtPath<AnimationClip>(AnimDir + "/OpenMenu.anim");
            var closeClip = AssetDatabase.LoadAssetAtPath<AnimationClip>(AnimDir + "/CloseMenu.anim");
            var loadingCtrl = AssetDatabase.LoadAssetAtPath<AnimatorController>(AnimDir + "/LoadingIcon.controller");
            var menuCtrl = AssetDatabase.LoadAssetAtPath<AnimatorController>(AnimDir + "/MenuDrawer.controller");

            if (loadingClip == null || openClip == null || closeClip == null || loadingCtrl == null || menuCtrl == null)
                throw new Exception("One or more animation assets in Assets/Anim/ are missing.");
            if (!AnimationUtility.GetAnimationClipSettings(loadingClip).loopTime)
                throw new Exception("LoadingAnim.anim must have loopTime=true.");
            if (AnimationUtility.GetAnimationClipSettings(openClip).loopTime || AnimationUtility.GetAnimationClipSettings(closeClip).loopTime)
                throw new Exception("OpenMenu.anim and CloseMenu.anim must have loopTime=false.");

            AnimationEvent[] closeEvents = AnimationUtility.GetAnimationEvents(closeClip);
            bool hasHideEvent = false;
            foreach (AnimationEvent ev in closeEvents)
            {
                if (ev.functionName == "HidePanel")
                {
                    hasHideEvent = true;
                    break;
                }
            }
            if (!hasHideEvent)
                throw new Exception("CloseMenu.anim is missing HidePanel AnimationEvent.");

            bool hasOpenBool = false;
            foreach (AnimatorControllerParameter param in menuCtrl.parameters)
            {
                if (param.name == "open" && param.type == AnimatorControllerParameterType.Bool)
                {
                    hasOpenBool = true;
                    break;
                }
            }
            if (!hasOpenBool)
                throw new Exception("MenuDrawer.controller is missing Bool parameter 'open'.");

            Debug.Log("[MAYNABUNK_VERIFY] AnimAssets OK");

            // Render 4 animation preview screenshots (540x960)
            EditorSceneManager.OpenScene(ScenesDir + "/" + MaynabunkScenes.HomeHub + ".unity", OpenSceneMode.Single);
            var homeCtrl = UnityEngine.Object.FindFirstObjectByType<HomeHubSceneController>();
            Camera homeCam = Camera.main;
            if (homeCtrl != null && homeCam != null)
            {
                RenderCameraPreview(homeCam, Path.Combine(previewDir, "anim_02_home_hamburger.png"));

                if (homeCtrl.Loading != null)
                {
                    homeCtrl.Loading.Show("Mohon tunggu, sedang mengambil data...");
                    RenderCameraPreview(homeCam, Path.Combine(previewDir, "anim_01_loading_panel.png"));
                    homeCtrl.Loading.Hide();
                }

                if (homeCtrl.SlideMenu != null && homeCtrl.SlideMenu.PanelMenu != null)
                {
                    homeCtrl.SlideMenu.BindUser("Jeremia", "jeremia@gmail.com");
                    homeCtrl.SlideMenu.PanelMenu.SetActive(true);
                    if (homeCtrl.SlideMenu.Anim != null)
                        homeCtrl.SlideMenu.Anim.GetComponent<RectTransform>().anchoredPosition = new Vector2(-230f, 0f);
                    RenderCameraPreview(homeCam, Path.Combine(previewDir, "anim_03_slide_menu_open.png"));
                    homeCtrl.SlideMenu.CloseImmediate();
                }
            }

            EditorSceneManager.OpenScene(ScenesDir + "/" + MaynabunkScenes.PersonalList + ".unity", OpenSceneMode.Single);
            Camera listCam = Camera.main;
            if (listCam != null)
                RenderCameraPreview(listCam, Path.Combine(previewDir, "anim_04_personal_list_menu.png"));

            EditorSceneManager.OpenScene(ScenesDir + "/" + MaynabunkScenes.Auth + ".unity", OpenSceneMode.Single);
            Debug.Log("[MAYNABUNK_VERIFY] ALL_PASSED");
        }

        private static void RenderCameraPreview(Camera cam, string outputPath)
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

        private static void DeleteSceneIfExists(string path)
        {
            if (File.Exists(path))
                AssetDatabase.DeleteAsset(path);
        }

        private static EditorBuildSettingsScene BuildScene(
            string sceneName,
            Color bgColor,
            Action<Transform, Transform> populateScene)
        {
            Directory.CreateDirectory(ScenesDir);
            string fullPath = $"{ScenesDir}/{sceneName}.unity";
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera");
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 100f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = bgColor;
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(0f, 0f, -10f);

            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<InputSystemUIInputModule>();

            // Screen Space - Camera with Main Camera assigned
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

            var bgGo = CreateChild(canvasGo.transform, "Backdrop");
            StretchFull(bgGo);
            var bgImg = bgGo.AddComponent<Image>();
            bgImg.color = bgColor;

            var safeGo = CreateChild(canvasGo.transform, "SafeAreaRoot");
            StretchFull(safeGo);
            safeGo.AddComponent<SafeAreaHandler>();

            populateScene?.Invoke(safeGo.transform, canvasGo.transform);

            EditorSceneManager.SaveScene(scene, fullPath);
            return new EditorBuildSettingsScene(fullPath, true);
        }

        private static T CreateController<T>(string name) where T : Component
        {
            var go = new GameObject(name);
            return go.AddComponent<T>();
        }

        private static void ConfigureVisualStudio2026()
        {
            if (File.Exists(Vs2026Path))
            {
                EditorPrefs.SetString("kScriptsDefaultApp", Vs2026Path);
                CodeEditor.SetExternalScriptEditor(Vs2026Path);
            }
        }

        private static void ConfigureAndroidPlayerSettings()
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

        private static void EnsureTmpResources()
        {
            if (AssetDatabase.FindAssets("t:TMP_FontAsset").Length > 0)
                return;

            string cacheDir = Path.GetFullPath("Library/PackageCache");
            if (Directory.Exists(cacheDir))
            {
                string[] pkgs = Directory.GetFiles(cacheDir, "TMP Essential Resources.unitypackage", SearchOption.AllDirectories);
                if (pkgs.Length > 0)
                {
                    AssetDatabase.ImportPackage(pkgs[0], false);
                    AssetDatabase.Refresh();
                }
            }
        }

        private static FontSet EnsurePoppinsAndMontserratFonts()
        {
            Directory.CreateDirectory(TmpFontDir);
            AssetDatabase.Refresh();

            var set = new FontSet
            {
                MontserratExtraBold = CreateOrLoadTmpFont("Assets/Fonts/Montserrat/Montserrat-ExtraBold.ttf", TmpFontDir + "/Montserrat-ExtraBold SDF.asset"),
                MontserratBold = CreateOrLoadTmpFont("Assets/Fonts/Montserrat/Montserrat-Bold.ttf", TmpFontDir + "/Montserrat-Bold SDF.asset"),
                PoppinsRegular = CreateOrLoadTmpFont("Assets/Fonts/Poppins/Poppins-Regular.ttf", TmpFontDir + "/Poppins-Regular SDF.asset"),
                PoppinsSemiBold = CreateOrLoadTmpFont("Assets/Fonts/Poppins/Poppins-SemiBold.ttf", TmpFontDir + "/Poppins-SemiBold SDF.asset"),
                PoppinsBold = CreateOrLoadTmpFont("Assets/Fonts/Poppins/Poppins-Bold.ttf", TmpFontDir + "/Poppins-Bold SDF.asset")
            };

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return set;
        }

        private static TMP_FontAsset CreateOrLoadTmpFont(string ttfPath, string assetPath)
        {
            TMP_FontAsset existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
            if (existing != null && existing.material != null && existing.atlasTexture != null)
                return existing;

            if (File.Exists(assetPath))
                AssetDatabase.DeleteAsset(assetPath);

            Font sourceFont = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
            if (sourceFont == null)
                throw new Exception("Source TTF font not found at: " + ttfPath);

            TMP_FontAsset fontAsset = TMP_FontAsset.CreateFontAsset(
                sourceFont,
                90,
                9,
                GlyphRenderMode.SDFAA,
                1024,
                1024,
                AtlasPopulationMode.Dynamic,
                true);

            if (fontAsset == null)
                throw new Exception("Failed to create TMP_FontAsset from: " + ttfPath);

            string baseName = Path.GetFileNameWithoutExtension(assetPath);
            fontAsset.name = baseName;
            AssetDatabase.CreateAsset(fontAsset, assetPath);

            if (fontAsset.atlasTexture != null)
            {
                fontAsset.atlasTexture.name = baseName + " Atlas";
                AssetDatabase.AddObjectToAsset(fontAsset.atlasTexture, fontAsset);
            }

            if (fontAsset.material != null)
            {
                fontAsset.material.name = baseName + " Material";
                AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);
            }

            EditorUtility.SetDirty(fontAsset);
            return fontAsset;
        }

        // ==================== ANIMATIONS ====================

        private static AnimAssets GenerateAnimations()
        {
            Directory.CreateDirectory(AnimDir);

            string loadingClipPath = AnimDir + "/LoadingAnim.anim";
            string loadingCtrlPath = AnimDir + "/LoadingIcon.controller";
            string openClipPath = AnimDir + "/OpenMenu.anim";
            string closeClipPath = AnimDir + "/CloseMenu.anim";
            string menuCtrlPath = AnimDir + "/MenuDrawer.controller";

            DeleteAssetIfExists(loadingClipPath);
            DeleteAssetIfExists(loadingCtrlPath);
            DeleteAssetIfExists(openClipPath);
            DeleteAssetIfExists(closeClipPath);
            DeleteAssetIfExists(menuCtrlPath);

            // 1. Loading rotation clip (60 samples: 0 -> -180 -> -360 on Z, Loop = true)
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
            SetClipLoop(loadingClip, true);
            AssetDatabase.CreateAsset(loadingClip, loadingClipPath);

            AnimatorController loadingCtrl = AnimatorController.CreateAnimatorControllerAtPath(loadingCtrlPath);
            AnimatorState loadState = loadingCtrl.layers[0].stateMachine.AddState("LoadingAnim");
            loadState.motion = loadingClip;
            loadingCtrl.layers[0].stateMachine.defaultState = loadState;

            // 2. OpenMenu slide-in clip (60 samples: x = -850 -> -230, Loop = false)
            var openClip = new AnimationClip { frameRate = 60f };
            var openCurve = AnimationCurve.EaseInOut(0f, -850f, 1.0f, -230f);
            openClip.SetCurve("", typeof(RectTransform), "m_AnchoredPosition.x", openCurve);
            SetClipLoop(openClip, false);
            AssetDatabase.CreateAsset(openClip, openClipPath);

            // 3. CloseMenu slide-out clip (60 samples: x = -230 -> -850, Loop = false + HidePanel event)
            var closeClip = new AnimationClip { frameRate = 60f };
            var closeCurve = AnimationCurve.EaseInOut(0f, -230f, 1.0f, -850f);
            closeClip.SetCurve("", typeof(RectTransform), "m_AnchoredPosition.x", closeCurve);
            SetClipLoop(closeClip, false);
            AnimationUtility.SetAnimationEvents(closeClip, new[]
            {
                new AnimationEvent
                {
                    time = 1.0f,
                    functionName = "HidePanel"
                }
            });
            AssetDatabase.CreateAsset(closeClip, closeClipPath);

            // 4. MenuDrawer Animator Controller (Bool parameter "open", duration = 0)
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

            return new AnimAssets
            {
                LoadingController = loadingCtrl,
                MenuController = menuCtrl
            };
        }

        private static void SetClipLoop(AnimationClip clip, bool loop)
        {
            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
        }

        private static void DeleteAssetIfExists(string assetPath)
        {
            if (File.Exists(assetPath))
                AssetDatabase.DeleteAsset(assetPath);
        }

        // ==================== POP-UP & ANIMATION PANELS ====================

        private static LoadingPanel BuildLoadingPanel(
            Transform canvasParent,
            UiSprites sp,
            FontSet fonts,
            RuntimeAnimatorController loadingController)
        {
            var overlay = CreateChild(canvasParent, "PanelLoading");
            StretchFull(overlay);
            var dim = overlay.AddComponent<Image>();
            dim.color = DimOverlay;
            dim.raycastTarget = true;

            var panel = overlay.AddComponent<LoadingPanel>();
            panel.OverlayRoot = overlay;

            var centerWrap = CreateVerticalGroup(overlay.transform, "CenterWrap", 0f);
            StretchFull(centerWrap, 80f, 0f);
            centerWrap.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;

            var card = CreateCardBox(centerWrap.transform, "LoadingCard", sp.Card, Color.white);
            AddLayoutElement(card, 640f, -1f);
            var cv = card.AddComponent<VerticalLayoutGroup>();
            cv.padding = new RectOffset(44, 44, 48, 48);
            cv.spacing = 28f;
            cv.childAlignment = TextAnchor.MiddleCenter;
            cv.childControlWidth = true;
            cv.childControlHeight = true;
            cv.childForceExpandWidth = false;
            cv.childForceExpandHeight = false;

            var iconGo = CreateChild(card.transform, "LoadingIcon");
            AddLayoutElement(iconGo, 150f, 150f);
            var iconImg = iconGo.AddComponent<Image>();
            iconImg.sprite = sp.ReloadIcon;
            iconImg.preserveAspect = true;
            iconImg.color = Gold;

            var animator = iconGo.AddComponent<Animator>();
            animator.runtimeAnimatorController = loadingController;

            panel.MessageText = AddAutoText(card.transform, "LoadingText", "Mohon tunggu, sedang mengambil data...", fonts.PoppinsSemiBold, 32f, DarkTeal, TextAlignmentOptions.Center);
            AddLayoutElement(panel.MessageText.gameObject, 540f, -1f);

            overlay.SetActive(false);
            return panel;
        }

        private static SlideMenuPanel BuildSlideMenuPanel(
            Transform canvasParent,
            UiSprites sp,
            FontSet fonts,
            RuntimeAnimatorController menuController)
        {
            var overlay = CreateChild(canvasParent, "PanelMenu");
            StretchFull(overlay);
            var dim = overlay.AddComponent<Image>();
            dim.color = DimOverlay;
            dim.raycastTarget = true;

            var backdropBtn = overlay.AddComponent<Button>();
            backdropBtn.transition = Selectable.Transition.None;

            var slideMenu = overlay.AddComponent<SlideMenuPanel>();
            slideMenu.PanelMenu = overlay;
            slideMenu.BackdropCloseButton = backdropBtn;

            var drawer = CreateChild(overlay.transform, "MenuDrawer");
            var drt = drawer.GetComponent<RectTransform>();
            drt.anchorMin = new Vector2(0.5f, 0f);
            drt.anchorMax = new Vector2(0.5f, 1f);
            drt.pivot = new Vector2(0.5f, 0.5f);
            drt.sizeDelta = new Vector2(620f, 0f);
            drt.anchoredPosition = new Vector2(-850f, 0f);

            var drawerBg = drawer.AddComponent<Image>();
            drawerBg.color = Color.white;
            drawerBg.raycastTarget = true;

            var anim = drawer.AddComponent<Animator>();
            anim.runtimeAnimatorController = menuController;
            slideMenu.Anim = anim;

            var kelola = drawer.AddComponent<KelolaAnimImage>();
            kelola.PanelMenu = overlay;

            var dv = drawer.AddComponent<VerticalLayoutGroup>();
            dv.padding = new RectOffset(36, 36, 72, 48);
            dv.spacing = 18f;
            dv.childControlWidth = true;
            dv.childControlHeight = true;
            dv.childForceExpandWidth = true;
            dv.childForceExpandHeight = false;

            var brandRow = CreateHorizontalRow(drawer.transform, "DrawerBrandRow", 16f, TextAnchor.MiddleLeft);
            AddLayoutElement(brandRow, -1f, 88f, flexibleHeight: 0f);

            var logoCircle = CreateChild(brandRow.transform, "LogoCircle");
            AddLayoutElement(logoCircle, 84f, 84f);
            var logoImg = logoCircle.AddComponent<Image>();
            logoImg.sprite = sp.Circle;
            logoImg.preserveAspect = true;
            logoImg.color = Gold;
            var mbTxt = AddAutoText(logoCircle.transform, "MB", "MB", fonts.MontserratExtraBold, 36f, MedTeal, TextAlignmentOptions.Center);
            StretchFull(mbTxt.gameObject);

            var brandTitle = AddAutoText(brandRow.transform, "BrandTitle", "MAYNABUNK", fonts.MontserratExtraBold, 34f, Gold, TextAlignmentOptions.Left);
            AddLayoutElement(brandTitle.gameObject, -1f, 60f, flexibleWidth: 1f);

            var closeGo = CreateChild(brandRow.transform, "CloseDrawerBtn");
            AddLayoutElement(closeGo, 74f, 74f);
            var closeImg = closeGo.AddComponent<Image>();
            closeImg.sprite = sp.Circle;
            closeImg.preserveAspect = true;
            closeImg.color = SoftCardMint;
            slideMenu.CloseDrawerButton = closeGo.AddComponent<Button>();
            var closeLbl = AddAutoText(closeGo.transform, "X", "×", fonts.MontserratBold, 42f, DarkTeal, TextAlignmentOptions.Center);
            StretchFull(closeLbl.gameObject);

            var userCard = CreateCardBox(drawer.transform, "UserProfileCard", sp.Card, SoftCardMint);
            AddLayoutElement(userCard, -1f, -1f);
            var ucv = userCard.AddComponent<VerticalLayoutGroup>();
            ucv.padding = new RectOffset(28, 28, 22, 22);
            ucv.spacing = 6f;
            ucv.childControlWidth = true;
            ucv.childControlHeight = true;
            ucv.childForceExpandWidth = true;
            ucv.childForceExpandHeight = false;

            slideMenu.UserNameText = AddAutoText(userCard.transform, "UserName", "Penabung", fonts.MontserratBold, 32f, DarkTeal, TextAlignmentOptions.Left);
            slideMenu.UserEmailText = AddAutoText(userCard.transform, "UserEmail", "user@email.com", fonts.PoppinsRegular, 24f, MedTeal, TextAlignmentOptions.Left);

            AddSpacer(drawer.transform, 8f);
            AddAutoText(drawer.transform, "NavHeader", "MENU NAVIGASI", fonts.PoppinsBold, 24f, MutedGray, TextAlignmentOptions.Left);

            (slideMenu.HomeButton, _) = CreatePillButton(drawer.transform, "BtnMenuHome", sp.MediumPill, LightMintTrack, "Beranda", DarkTeal, fonts.PoppinsSemiBold, 28f, 88f);
            (slideMenu.PersonalSavingsButton, _) = CreatePillButton(drawer.transform, "BtnMenuPersonal", sp.MediumPill, LightMintTrack, "Tabunganku", DarkTeal, fonts.PoppinsSemiBold, 28f, 88f);
            (slideMenu.SharedSavingsButton, _) = CreatePillButton(drawer.transform, "BtnMenuShared", sp.MediumPill, LightMintTrack, "Tabungan Bersama", DarkTeal, fonts.PoppinsSemiBold, 28f, 88f);
            (slideMenu.CreateDreamButton, _) = CreatePillButton(drawer.transform, "BtnMenuDream", sp.MediumPill, LightMintTrack, "Tambah Target Baru", DarkTeal, fonts.PoppinsSemiBold, 28f, 88f);
            (slideMenu.CreateOrJoinGroupButton, _) = CreatePillButton(drawer.transform, "BtnMenuGroup", sp.MediumPill, LightMintTrack, "Buat / Gabung Grup", DarkTeal, fonts.PoppinsSemiBold, 28f, 88f);

            AddFlexibleSpacer(drawer.transform, 20f);
            (slideMenu.LogoutButton, _) = CreateOutlinedPillButton(drawer.transform, "BtnMenuLogout", sp.MediumPillOutline, sp.MediumPill, DarkTeal, "Keluar Akun", DarkTeal, fonts.MontserratBold, 30f, 92f);

            overlay.SetActive(false);
            return slideMenu;
        }

        private static PopupPanel BuildPopupPanel(Transform canvasParent, UiSprites sp, FontSet fonts)
        {
            var overlay = CreateChild(canvasParent, "PopupPanel");
            StretchFull(overlay);
            var dim = overlay.AddComponent<Image>();
            dim.color = DimOverlay;

            var popup = overlay.AddComponent<PopupPanel>();
            popup.OverlayRoot = overlay;

            var centerWrap = CreateVerticalGroup(overlay.transform, "CenterWrap", 0f);
            StretchFull(centerWrap, 64f, 0f);
            centerWrap.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;

            var card = CreateCardBox(centerWrap.transform, "PopupCard", sp.Card, Color.white);
            AddLayoutElement(card, -1f, -1f);
            var cv = card.AddComponent<VerticalLayoutGroup>();
            cv.padding = new RectOffset(44, 44, 40, 40);
            cv.spacing = 24f;
            cv.childControlWidth = true;
            cv.childControlHeight = true;
            cv.childForceExpandWidth = true;
            cv.childForceExpandHeight = false;

            popup.TitleText = AddAutoText(card.transform, "Title", "Informasi", fonts.MontserratBold, 42f, DarkTeal, TextAlignmentOptions.Center);
            popup.MessageText = AddAutoText(card.transform, "Message", "Pesan pop-up", fonts.PoppinsRegular, 32f, MedTeal, TextAlignmentOptions.Center);

            var btnRow = CreateHorizontalRow(card.transform, "ButtonRow", 20f, TextAnchor.MiddleCenter);
            AddLayoutElement(btnRow, -1f, 108f);
            btnRow.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;

            (popup.CancelButton, popup.CancelButtonText) = CreateOutlinedPillButton(btnRow.transform, "CancelBtn", sp.MediumPillOutline, sp.MediumPill, DarkTeal, "Batal", DarkTeal, fonts.PoppinsBold, 32f, 104f);
            (popup.ConfirmButton, popup.ConfirmButtonText) = CreatePillButton(btnRow.transform, "ConfirmBtn", sp.MediumPill, Gold, "OK", Color.white, fonts.PoppinsBold, 32f, 104f);

            overlay.SetActive(false);
            return popup;
        }

        private static ForgotPasswordPopup BuildForgotPasswordPopup(Transform canvasParent, UiSprites sp, FontSet fonts)
        {
            var overlay = CreateChild(canvasParent, "ForgotPasswordPopup");
            StretchFull(overlay);
            var dim = overlay.AddComponent<Image>();
            dim.color = DimOverlay;

            var popup = overlay.AddComponent<ForgotPasswordPopup>();
            popup.OverlayRoot = overlay;

            var centerWrap = CreateVerticalGroup(overlay.transform, "CenterWrap", 0f);
            StretchFull(centerWrap, 64f, 0f);
            centerWrap.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;

            var card = CreateCardBox(centerWrap.transform, "ForgotCard", sp.Card, Color.white);
            AddLayoutElement(card, -1f, -1f);
            var cv = card.AddComponent<VerticalLayoutGroup>();
            cv.padding = new RectOffset(44, 44, 40, 40);
            cv.spacing = 22f;
            cv.childControlWidth = true;
            cv.childControlHeight = true;
            cv.childForceExpandWidth = true;
            cv.childForceExpandHeight = false;

            AddAutoText(card.transform, "Title", "Reset Kata Sandi", fonts.MontserratBold, 42f, DarkTeal, TextAlignmentOptions.Center);
            AddAutoText(card.transform, "Desc", "Masukkan email akunmu untuk menerima tautan pemulihan kata sandi.", fonts.PoppinsRegular, 30f, MedTeal, TextAlignmentOptions.Center);
            popup.EmailInput = CreateOutlinedPillInput(card.transform, sp.MediumPillOutline, sp.MediumPill, MedTeal, fonts.PoppinsRegular, "nama@gmail.com", TMP_InputField.ContentType.EmailAddress, 108f, 32f);
            popup.ErrorText = AddAutoText(card.transform, "ErrorText", "", fonts.PoppinsRegular, 28f, new Color(0.75f, 0.18f, 0.18f, 1f), TextAlignmentOptions.Center);

            var btnRow = CreateHorizontalRow(card.transform, "BtnRow", 20f, TextAnchor.MiddleCenter);
            AddLayoutElement(btnRow, -1f, 108f);
            btnRow.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;
            (popup.CancelButton, _) = CreateOutlinedPillButton(btnRow.transform, "CancelBtn", sp.MediumPillOutline, sp.MediumPill, DarkTeal, "Batal", DarkTeal, fonts.PoppinsBold, 32f, 104f);
            (popup.SendButton, _) = CreatePillButton(btnRow.transform, "SendBtn", sp.MediumPill, Gold, "Kirim", Color.white, fonts.PoppinsBold, 32f, 104f);

            overlay.SetActive(false);
            return popup;
        }

        // ==================== 12 VIEWS ====================

        // 1. AUTH VIEW
        private static AuthView BuildAuthView(Transform parent, UiSprites sp, FontSet fonts)
        {
            GameObject root = CreateScreenRoot(parent, "AuthView", MintBg);
            var view = root.AddComponent<AuthView>();

            Transform col = CreateCenteredColumn(root.transform, 72f, 56f, 22f);
            AddFlexibleSpacer(col, 32f);
            CreateLogoBadge(col, sp, fonts.MontserratExtraBold, 210f);
            AddSpacer(col, 4f);
            AddAutoText(col, "AppTitle", "MAYNABUNK", fonts.MontserratExtraBold, 78f, Gold, TextAlignmentOptions.Center);
            AddAutoText(col, "AppTagline", "Menyisihkan Sampai Tercapai", fonts.PoppinsRegular, 36f, Gold, TextAlignmentOptions.Center);
            AddSpacer(col, 36f);

            view.HeadingText = AddAutoText(col, "Heading", "Selamat Datang", fonts.MontserratBold, 52f, MedTeal, TextAlignmentOptions.Left);
            view.SubheadingText = AddAutoText(col, "Subheading", "Masuk Untuk Lanjut Menabung Barang Impianmu.", fonts.PoppinsRegular, 34f, MedTeal, TextAlignmentOptions.Left);
            AddSpacer(col, 14f);

            var nameRow = CreateVerticalGroup(col, "DisplayNameRow", 12f);
            AddAutoText(nameRow.transform, "NameLabel", "Nama Lengkap", fonts.PoppinsSemiBold, 32f, MedTeal, TextAlignmentOptions.Left);
            view.DisplayNameInput = CreateIconPillInput(nameRow.transform, sp, fonts.PoppinsRegular, sp.UserIcon, "Nama panggilanmu", false);
            view.DisplayNameRow = nameRow;
            nameRow.SetActive(false);

            AddAutoText(col, "EmailLabel", "Email", fonts.PoppinsSemiBold, 32f, MedTeal, TextAlignmentOptions.Left);
            view.EmailInput = CreateIconPillInput(col.transform, sp, fonts.PoppinsRegular, sp.UserIcon, "nama@gmail.com", false);
            view.EmailInput.contentType = TMP_InputField.ContentType.EmailAddress;

            AddAutoText(col, "PassLabel", "Password", fonts.PoppinsSemiBold, 32f, MedTeal, TextAlignmentOptions.Left);
            view.PasswordInput = CreateIconPillInput(col.transform, sp, fonts.PoppinsRegular, sp.LockIcon, "Masukkan Kata Sandi", true);

            var forgotRow = CreateHorizontalRow(col, "ForgotRow", 0f, TextAnchor.MiddleRight);
            AddLayoutElement(forgotRow, -1f, 50f);
            view.ForgotPasswordButton = CreateAutoWidthTextButton(forgotRow.transform, "Lupa kata sandi?", fonts.PoppinsSemiBold, 30f, Gold);

            AddSpacer(col, 14f);
            var btnWrap = CreateCenteredWrapper(col, "SubmitWrap", 118f);
            (view.SubmitButton, view.SubmitButtonText) = CreatePillButton(btnWrap.transform, "SubmitButton", sp.MediumPill, Gold, "Masuk", Color.white, fonts.MontserratBold, 38f, 118f, 560f);

            view.StatusText = AddAutoText(col, "StatusText", "", fonts.PoppinsRegular, 28f, DarkTeal, TextAlignmentOptions.Center);
            AddFlexibleSpacer(col, 32f);

            var bottomRow = CreateHorizontalRow(col, "ToggleRow", 12f, TextAnchor.MiddleCenter);
            AddLayoutElement(bottomRow, -1f, 56f);
            view.TogglePromptText = AddInlineText(bottomRow.transform, "Prompt", "Belum punya akun?", fonts.PoppinsRegular, 32f, MedTeal);
            view.ToggleActionText = AddInlineText(bottomRow.transform, "Action", "Daftar", fonts.PoppinsBold, 32f, Gold);
            view.ToggleModeButton = bottomRow.AddComponent<Button>();

            return view;
        }

        // 2. HOME HUB VIEW
        private static HomeHubView BuildHomeHubView(Transform parent, UiSprites sp, FontSet fonts)
        {
            GameObject root = CreateScreenRoot(parent, "HomeHubView", MintBg);
            var view = root.AddComponent<HomeHubView>();

            Transform col = CreateCenteredColumn(root.transform, 72f, 56f, 24f);

            var topBar = CreateHorizontalRow(col, "TopBar", 0f, TextAnchor.MiddleLeft);
            AddLayoutElement(topBar, -1f, 92f);
            view.MenuButton = CreateCircleHamburgerButton(topBar.transform, sp);
            var topSpacer = CreateChild(topBar.transform, "TopSpacer");
            AddLayoutElement(topSpacer, -1f, 60f, flexibleWidth: 1f);
            view.LogoutButton = CreateAutoWidthTextButton(topBar.transform, "Keluar", fonts.PoppinsBold, 32f, MedTeal);

            AddSpacer(col, 32f);
            CreateLogoBadge(col, sp, fonts.MontserratExtraBold, 220f);
            AddSpacer(col, 32f);

            view.GreetingText = AddAutoText(col, "Greeting", "Selamat Datang Penabung", fonts.MontserratBold, 54f, Gold, TextAlignmentOptions.Left);
            AddAutoText(col, "Prompt", "Mau menabung apa hari ini?", fonts.PoppinsRegular, 36f, Gold, TextAlignmentOptions.Left);

            AddSpacer(col, 64f);
            (view.PersonalSavingsButton, _) = CreatePillButton(col, "BtnTabunganku", sp.BigPill, Gold, "TABUNGANKU", DarkTeal, fonts.MontserratExtraBold, 48f, 232f);
            AddSpacer(col, 24f);
            (view.SharedSavingsButton, _) = CreatePillButton(col, "BtnTabunganBersama", sp.BigPill, Gold, "TABUNGAN BERSAMA", DarkTeal, fonts.MontserratExtraBold, 46f, 232f);
            AddFlexibleSpacer(col, 32f);

            return view;
        }

        // 3. PERSONAL LIST VIEW
        private static PersonalListView BuildPersonalListView(Transform parent, UiSprites sp, FontSet fonts)
        {
            GameObject root = CreateScreenRoot(parent, "PersonalListView", MintBg);
            var view = root.AddComponent<PersonalListView>();

            Transform col = CreateCenteredColumn(root.transform, 48f, 40f, 24f);
            (view.BackButton, view.MenuButton) = CreateHeaderBarWithMenu(col, sp, fonts.MontserratBold, "Daftar Tabungan", MedTeal);

            var tabBar = CreateCardBox(col, "SegmentedTabs", sp.MediumPill, LightMintTrack);
            AddLayoutElement(tabBar, -1f, 112f, flexibleHeight: 0f);
            var tabH = tabBar.AddComponent<HorizontalLayoutGroup>();
            tabH.padding = new RectOffset(10, 10, 10, 10);
            tabH.spacing = 10f;
            tabH.childControlWidth = true;
            tabH.childControlHeight = true;
            tabH.childForceExpandWidth = true;
            tabH.childForceExpandHeight = true;

            (view.TabAllButton, view.TabAllBg, view.TabAllText) = CreateSegmentTab(tabBar.transform, sp.MediumPill, "Semua", fonts.PoppinsSemiBold);
            (view.TabActiveButton, view.TabActiveBg, view.TabActiveText) = CreateSegmentTab(tabBar.transform, sp.MediumPill, "Sedang ditabung", fonts.PoppinsSemiBold);
            (view.TabAchievedButton, view.TabAchievedBg, view.TabAchievedText) = CreateSegmentTab(tabBar.transform, sp.MediumPill, "Tercapai", fonts.PoppinsSemiBold);

            Transform scrollContent = CreateScrollView(col, "ScrollGoals");
            view.ActiveSectionHeader = AddAutoText(scrollContent, "ActiveHeader", "SEDANG DITABUNG", fonts.PoppinsBold, 32f, Gold, TextAlignmentOptions.Left);
            var activeListGo = CreateVerticalGroup(scrollContent, "ActiveList", 24f);
            view.ActiveListContainer = activeListGo.transform;

            view.AchievedSectionHeader = AddAutoText(scrollContent, "AchievedHeader", "SUDAH TERCAPAI", fonts.PoppinsBold, 32f, Gold, TextAlignmentOptions.Left);
            var achievedListGo = CreateVerticalGroup(scrollContent, "AchievedList", 24f);
            view.AchievedListContainer = achievedListGo.transform;

            var emptyText = AddAutoText(scrollContent, "EmptyState", "Belum ada target tabungan.\nTekan tombol di bawah untuk membuat impian pertamamu!", fonts.PoppinsRegular, 32f, MedTeal, TextAlignmentOptions.Center);
            view.EmptyStateObject = emptyText.gameObject;

            view.CardTemplate = BuildPersonalGoalCardTemplate(scrollContent, sp, fonts);

            var btnWrap = CreateCenteredWrapper(col, "AddTargetWrap", 118f);
            (view.AddTargetButton, _) = CreatePillButton(btnWrap.transform, "AddTargetButton", sp.MediumPill, Gold, "Tambah Target Baru", Color.white, fonts.MontserratBold, 38f, 118f, 760f);

            return view;
        }

        private static PersonalGoalCardView BuildPersonalGoalCardTemplate(Transform parent, UiSprites sp, FontSet fonts)
        {
            var cardGo = CreateCardBox(parent, "PersonalGoalCardTemplate", sp.Card, Color.white);
            AddLayoutElement(cardGo, -1f, -1f);
            var card = cardGo.AddComponent<PersonalGoalCardView>();
            card.CardButton = cardGo.AddComponent<Button>();

            var h = cardGo.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(28, 28, 26, 26);
            h.spacing = 26f;
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = false;
            h.childForceExpandHeight = false;

            var thumbGo = CreateChild(cardGo.transform, "Thumb");
            AddLayoutElement(thumbGo, 168f, 168f);
            card.ThumbnailImage = thumbGo.AddComponent<Image>();
            card.ThumbnailImage.sprite = sp.DreamPlaceholder;
            card.ThumbnailImage.preserveAspect = true;

            var info = CreateVerticalGroup(cardGo.transform, "Info", 14f);
            AddLayoutElement(info, -1f, -1f, flexibleWidth: 1f);

            card.TitleText = AddAutoText(info.transform, "Title", "[NAMA TABUNGAN]", fonts.MontserratBold, 36f, MedTeal, TextAlignmentOptions.Left);

            var (barContainer, barComp, barFill) = CreateRoundedProgressBar(info.transform, sp, Gold, 32f, 0.45f);
            card.ProgressBarContainer = barContainer;
            card.ProgressBar = barComp;
            card.ProgressFillImage = barFill;

            card.StatsText = AddAutoText(info.transform, "Stats", "Rp 0 / Rp 0 - 0%", fonts.PoppinsSemiBold, 28f, Gold, TextAlignmentOptions.Left);
            card.AchievedDateText = AddAutoText(info.transform, "AchievedDate", "Tercapai dalam 1 hari", fonts.PoppinsRegular, 26f, Gold, TextAlignmentOptions.Left);

            return card;
        }

        // 4. CREATE DREAM VIEW
        private static CreateDreamView BuildCreateDreamView(Transform parent, UiSprites sp, FontSet fonts)
        {
            GameObject root = CreateScreenRoot(parent, "CreateDreamView", MintBg);
            var view = root.AddComponent<CreateDreamView>();

            Transform col = CreateCenteredColumn(root.transform, 56f, 44f, 22f);
            view.BackButton = CreateHeaderBar(col, sp, fonts.MontserratBold, "Apa Impianmu?", MedTeal);
            AddAutoText(col, "Subtitle", "Foto dan harga akan tampil di halaman utama sebagai pengingat target.", fonts.PoppinsRegular, 32f, MedTeal, TextAlignmentOptions.Left);
            AddSpacer(col, 6f);

            var imgCard = CreateCardBox(col, "UploadImageCard", sp.Card, Color.white);
            AddLayoutElement(imgCard, -1f, 440f);
            view.UploadImageButton = imgCard.AddComponent<Button>();

            var previewGo = CreateChild(imgCard.transform, "PreviewImage");
            StretchFull(previewGo, 20f);
            view.PreviewImage = previewGo.AddComponent<Image>();
            view.PreviewImage.preserveAspect = true;
            previewGo.SetActive(false);

            var placeholderGo = CreateVerticalGroup(imgCard.transform, "PlaceholderGroup", 18f);
            StretchFull(placeholderGo);
            var phLayout = placeholderGo.GetComponent<VerticalLayoutGroup>();
            phLayout.childAlignment = TextAnchor.MiddleCenter;
            phLayout.childForceExpandWidth = false;

            var iconGo = CreateChild(placeholderGo.transform, "DreamIcon");
            AddLayoutElement(iconGo, 210f, 158f);
            var iconImg = iconGo.AddComponent<Image>();
            iconImg.sprite = sp.DreamPlaceholder;
            iconImg.preserveAspect = true;

            view.ImageStatusText = AddAutoText(placeholderGo.transform, "UploadLabel", "Unggah Gambar", fonts.MontserratBold, 36f, Gold, TextAlignmentOptions.Center);
            view.PlaceholderGroup = placeholderGo;

            AddSpacer(col, 10f);
            AddAutoText(col, "LabelTitle", "Impianmu", fonts.PoppinsBold, 34f, MedTeal, TextAlignmentOptions.Left);
            view.TitleInput = CreatePillInput(col, sp.MediumPill, Color.white, fonts.PoppinsRegular, "Contoh : Liburan ke Jepang", TMP_InputField.ContentType.Standard, 112f, 34f);

            AddAutoText(col, "LabelTarget", "Nominal Harga", fonts.PoppinsBold, 34f, MedTeal, TextAlignmentOptions.Left);
            view.TargetAmountInput = CreatePillInput(col, sp.MediumPill, Color.white, fonts.PoppinsRegular, "Rp. 5.000.000", TMP_InputField.ContentType.IntegerNumber, 112f, 34f);

            view.ErrorText = AddAutoText(col, "ErrorText", "", fonts.PoppinsRegular, 28f, new Color(0.75f, 0.18f, 0.18f, 1f), TextAlignmentOptions.Center);
            AddSpacer(col, 14f);
            var btnWrap = CreateCenteredWrapper(col, "StartBtnWrap", 118f);
            (view.StartSavingButton, _) = CreatePillButton(btnWrap.transform, "StartSavingButton", sp.MediumPill, Gold, "Mulai Menabung", Color.white, fonts.MontserratBold, 38f, 118f, 760f);
            AddFlexibleSpacer(col, 24f);

            return view;
        }

        // 5. PERSONAL DETAIL VIEW
        private static PersonalDetailView BuildPersonalDetailView(Transform parent, UiSprites sp, FontSet fonts)
        {
            GameObject root = CreateScreenRoot(parent, "PersonalDetailView", MintBg);
            var view = root.AddComponent<PersonalDetailView>();

            Transform col = CreateCenteredColumn(root.transform, 48f, 40f, 20f);

            var topRow = CreateHorizontalRow(col, "TopRow", 16f, TextAnchor.MiddleLeft);
            AddLayoutElement(topRow, -1f, 92f);
            view.BackButton = CreateCircleBackButton(topRow.transform, sp);
            var brand = AddAutoText(topRow.transform, "Brand", "MAYNABUNK", fonts.MontserratExtraBold, 50f, Gold, TextAlignmentOptions.Left);
            AddLayoutElement(brand.gameObject, -1f, 68f, flexibleWidth: 1f);
            view.DayCounterText = AddInlineText(topRow.transform, "DayCounter", "Hari Ke-1", fonts.PoppinsSemiBold, 32f, MedTeal);

            var imgCard = CreateCardBox(col, "DreamCard", sp.Card, Color.white);
            AddLayoutElement(imgCard, -1f, 380f);
            var dreamImgGo = CreateChild(imgCard.transform, "DreamImage");
            StretchFull(dreamImgGo, 18f);
            view.DreamImage = dreamImgGo.AddComponent<Image>();
            view.DreamImage.preserveAspect = true;
            dreamImgGo.SetActive(false);

            var ph = CreateVerticalGroup(imgCard.transform, "Placeholder", 14f);
            StretchFull(ph);
            ph.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;
            ph.GetComponent<VerticalLayoutGroup>().childForceExpandWidth = false;
            var phImgGo = CreateChild(ph.transform, "PhIcon");
            AddLayoutElement(phImgGo, 200f, 150f);
            var phImg = phImgGo.AddComponent<Image>();
            phImg.sprite = sp.DreamPlaceholder;
            phImg.preserveAspect = true;
            AddAutoText(ph.transform, "PhLabel", "Gambar Impian", fonts.MontserratBold, 34f, Gold, TextAlignmentOptions.Center);
            view.PlaceholderGroup = ph;

            view.GoalTitleText = AddAutoText(col, "GoalTitle", "[Nama Barang]", fonts.MontserratBold, 50f, MedTeal, TextAlignmentOptions.Left);
            view.CollectedSummaryText = AddAutoText(col, "Summary", "Terkumpul Rp 0 dari Rp 0", fonts.PoppinsRegular, 32f, MedTeal, TextAlignmentOptions.Left);

            var (_, barComp, fill) = CreateRoundedProgressBar(col, sp, Gold, 34f, 0.45f);
            view.ProgressBar = barComp;
            view.ProgressFillImage = fill;

            var statRow = CreateHorizontalRow(col, "StatRow", 12f, TextAnchor.MiddleLeft);
            AddLayoutElement(statRow, -1f, 48f);
            view.PercentText = AddAutoText(statRow.transform, "Percent", "0% tercapai", fonts.PoppinsBold, 32f, Gold, TextAlignmentOptions.Left);
            AddLayoutElement(view.PercentText.gameObject, -1f, 48f, flexibleWidth: 1f);
            view.RemainingText = AddInlineText(statRow.transform, "Remaining", "Sisa Rp 0", fonts.PoppinsRegular, 32f, MedTeal);

            (view.RecordTodayButton, _) = CreatePillButton(col, "RecordTodayButton", sp.MediumPill, Gold, "Catat Tabungan Hari ini", Color.white, fonts.MontserratBold, 38f, 118f);

            AddAutoText(col, "HistoryHeader", "Riwayat Tabungan", fonts.MontserratBold, 38f, MedTeal, TextAlignmentOptions.Left);

            Transform scrollContent = CreateScrollView(col, "HistoryScroll");
            view.HistoryListContainer = scrollContent;
            var emptyTxt = AddAutoText(scrollContent, "EmptyHistory", "Belum ada riwayat setoran.", fonts.PoppinsRegular, 30f, MedTeal, TextAlignmentOptions.Center);
            view.EmptyHistoryObject = emptyTxt.gameObject;

            var rowGo = CreateCardBox(scrollContent, "DepositItemTemplate", sp.MediumPill, Color.white);
            AddLayoutElement(rowGo, -1f, 96f, flexibleHeight: 0f);
            var h = rowGo.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(32, 32, 14, 14);
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = true;
            h.childForceExpandHeight = false;
            var depItem = rowGo.AddComponent<PersonalDepositItemView>();
            depItem.DateText = AddAutoText(rowGo.transform, "Date", "24 Nov 2026", fonts.PoppinsRegular, 30f, MedTeal, TextAlignmentOptions.Left);
            depItem.AmountText = AddAutoText(rowGo.transform, "Amount", "+Rp 50.000", fonts.PoppinsBold, 30f, MedTeal, TextAlignmentOptions.Right);
            view.HistoryItemTemplate = depItem;

            return view;
        }

        // 6. RECORD PERSONAL DEPOSIT VIEW
        private static RecordPersonalDepositView BuildRecordPersonalDepositView(Transform parent, UiSprites sp, FontSet fonts)
        {
            GameObject root = CreateScreenRoot(parent, "RecordPersonalDepositView", MintBg);
            var view = root.AddComponent<RecordPersonalDepositView>();

            Transform col = CreateCenteredColumn(root.transform, 52f, 44f, 26f);
            view.BackButton = CreateHeaderBar(col, sp, fonts.MontserratBold, "Catat tabungan hari ini", MedTeal);
            AddAutoText(col, "Sub", "Cukup masukkan uang yang berhasil kamu sisihkan hari ini.", fonts.PoppinsRegular, 32f, MedTeal, TextAlignmentOptions.Left);

            var amountCard = CreateCardBox(col, "AmountCard", sp.Card, Color.white);
            AddLayoutElement(amountCard, -1f, -1f);
            var cardV = amountCard.AddComponent<VerticalLayoutGroup>();
            cardV.padding = new RectOffset(36, 36, 32, 32);
            cardV.spacing = 24f;
            cardV.childControlWidth = true;
            cardV.childControlHeight = true;
            cardV.childForceExpandWidth = true;
            cardV.childForceExpandHeight = false;

            AddAutoText(amountCard.transform, "Label", "Jumlah ditabung", fonts.PoppinsRegular, 32f, MutedGray, TextAlignmentOptions.Left);
            view.AmountInput = CreateBigRupiahInput(amountCard.transform, sp, fonts);

            var chipsRow = CreateHorizontalRow(amountCard.transform, "ChipsRow", 16f, TextAnchor.MiddleCenter);
            AddLayoutElement(chipsRow, -1f, 92f);
            chipsRow.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;

            (view.Chip1Button, view.Chip1Text) = CreatePillButton(chipsRow.transform, "Chip1", sp.SmallPill, LightMintTrack, "Rp 10.000", MedTeal, fonts.PoppinsSemiBold, 28f, 88f);
            (view.Chip2Button, view.Chip2Text) = CreatePillButton(chipsRow.transform, "Chip2", sp.SmallPill, LightMintTrack, "Rp 25.000", MedTeal, fonts.PoppinsSemiBold, 28f, 88f);
            (view.Chip3Button, view.Chip3Text) = CreatePillButton(chipsRow.transform, "Chip3", sp.SmallPill, LightMintTrack, "Rp 50.000", MedTeal, fonts.PoppinsSemiBold, 28f, 88f);

            var dateCard = CreateCardBox(col, "DateRow", sp.MediumPill, Color.white);
            AddLayoutElement(dateCard, -1f, 96f, flexibleHeight: 0f);
            var dh = dateCard.AddComponent<HorizontalLayoutGroup>();
            dh.padding = new RectOffset(36, 36, 16, 16);
            dh.childAlignment = TextAnchor.MiddleLeft;
            dh.childControlWidth = true;
            dh.childControlHeight = true;
            dh.childForceExpandWidth = true;
            dh.childForceExpandHeight = false;
            AddAutoText(dateCard.transform, "DateLabel", "Tanggal", fonts.PoppinsRegular, 32f, MedTeal, TextAlignmentOptions.Left);
            view.DateValueText = AddAutoText(dateCard.transform, "DateVal", "Hari ini", fonts.PoppinsBold, 32f, MedTeal, TextAlignmentOptions.Right);

            var previewCard = CreateCardBox(col, "PreviewBox", sp.Card, LightMintTrack);
            AddLayoutElement(previewCard, -1f, -1f);
            var pv = previewCard.AddComponent<VerticalLayoutGroup>();
            pv.padding = new RectOffset(32, 32, 26, 26);
            pv.childControlWidth = true;
            pv.childControlHeight = true;
            pv.childForceExpandWidth = true;
            pv.childForceExpandHeight = false;
            view.RemainingPreviewText = AddAutoText(previewCard.transform, "PreviewText", "Setelah ini, sisa target menjadi Rp 0.", fonts.PoppinsRegular, 30f, MedTeal, TextAlignmentOptions.Left);

            view.ErrorText = AddAutoText(col, "ErrorText", "", fonts.PoppinsRegular, 28f, new Color(0.75f, 0.18f, 0.18f, 1f), TextAlignmentOptions.Center);
            AddFlexibleSpacer(col, 24f);
            var btnWrap = CreateCenteredWrapper(col, "SaveWrap", 118f);
            (view.SaveButton, _) = CreatePillButton(btnWrap.transform, "SaveButton", sp.MediumPill, Gold, "Simpan", Color.white, fonts.MontserratBold, 38f, 118f, 640f);
            AddSpacer(col, 24f);

            return view;
        }

        // 7. GOAL ACHIEVED VIEW
        private static GoalAchievedView BuildGoalAchievedView(Transform parent, UiSprites sp, FontSet fonts)
        {
            GameObject root = CreateScreenRoot(parent, "GoalAchievedView", Gold);
            var view = root.AddComponent<GoalAchievedView>();

            Transform col = CreateCenteredColumn(root.transform, 56f, 64f, 24f);
            AddFlexibleSpacer(col, 16f);

            var circleGo = CreateChild(col, "CheckCircle");
            AddLayoutElement(circleGo, 250f, 250f);
            var circleImg = circleGo.AddComponent<Image>();
            circleImg.sprite = sp.Circle;
            circleImg.preserveAspect = true;
            circleImg.color = Color.white;
            var checkGo = CreateChild(circleGo.transform, "CheckMark");
            StretchFull(checkGo, 50f);
            var checkImg = checkGo.AddComponent<Image>();
            checkImg.sprite = sp.CheckIcon;
            checkImg.preserveAspect = true;

            AddAutoText(col, "Title", "Target Tercapai", fonts.MontserratExtraBold, 58f, Color.white, TextAlignmentOptions.Center);
            AddAutoText(col, "Sub", "Kamu disiplin menabung sampai barang impianmu terbeli. Hebat!", fonts.PoppinsRegular, 32f, Color.white, TextAlignmentOptions.Center);

            var card = CreateCardBox(col, "SummaryCard", sp.Card, Color.white);
            AddLayoutElement(card, -1f, -1f);
            var cv = card.AddComponent<VerticalLayoutGroup>();
            cv.padding = new RectOffset(36, 36, 32, 32);
            cv.spacing = 16f;
            cv.childControlWidth = true;
            cv.childControlHeight = true;
            cv.childForceExpandWidth = true;
            cv.childForceExpandHeight = false;

            var imgBox = CreateCardBox(card.transform, "ImageBox", sp.Card, SoftCardMint);
            AddLayoutElement(imgBox, -1f, 340f);
            var dreamImgGo = CreateChild(imgBox.transform, "DreamImage");
            StretchFull(dreamImgGo, 14f);
            view.DreamImage = dreamImgGo.AddComponent<Image>();
            view.DreamImage.preserveAspect = true;
            dreamImgGo.SetActive(false);

            view.PlaceholderImageLabel = AddAutoText(imgBox.transform, "PlaceholderLabel", "Gambar Impian", fonts.MontserratBold, 34f, Gold, TextAlignmentOptions.Center);
            StretchFull(view.PlaceholderImageLabel.gameObject);

            view.GoalTitleText = AddAutoText(card.transform, "GoalTitle", "[NAMA BARANG]", fonts.MontserratBold, 40f, MedTeal, TextAlignmentOptions.Left);

            var row1 = CreateHorizontalRow(card.transform, "TotalRow", 10f, TextAnchor.MiddleLeft);
            AddLayoutElement(row1, -1f, 48f);
            row1.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;
            AddAutoText(row1.transform, "L1", "Total terkumpul", fonts.PoppinsRegular, 30f, MedTeal, TextAlignmentOptions.Left);
            view.TotalCollectedText = AddAutoText(row1.transform, "V1", "Rp 0", fonts.PoppinsBold, 32f, MedTeal, TextAlignmentOptions.Right);

            var row2 = CreateHorizontalRow(card.transform, "DaysRow", 10f, TextAnchor.MiddleLeft);
            AddLayoutElement(row2, -1f, 48f);
            row2.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;
            AddAutoText(row2.transform, "L2", "Lama Menabung", fonts.PoppinsRegular, 30f, MedTeal, TextAlignmentOptions.Left);
            view.DurationDaysText = AddAutoText(row2.transform, "V2", "1 hari", fonts.PoppinsBold, 32f, MedTeal, TextAlignmentOptions.Right);

            AddFlexibleSpacer(col, 24f);
            var btnWrap = CreateCenteredWrapper(col, "NewTargetWrap", 118f);
            (view.CreateNewTargetButton, _) = CreatePillButton(btnWrap.transform, "NewTargetBtn", sp.MediumPill, Color.white, "Buat Target Baru", Gold, fonts.MontserratBold, 38f, 118f, 740f);
            view.BackToListButton = CreateAutoWidthTextButton(col, "Lihat Daftar Tabungan", fonts.PoppinsSemiBold, 32f, Color.white);

            return view;
        }

        // 8. SHARED GROUPS VIEW
        private static SharedGroupsView BuildSharedGroupsView(Transform parent, UiSprites sp, FontSet fonts)
        {
            GameObject root = CreateScreenRoot(parent, "SharedGroupsView", MintBg);
            var view = root.AddComponent<SharedGroupsView>();

            Transform col = CreateCenteredColumn(root.transform, 48f, 40f, 24f);
            (view.BackButton, view.MenuButton) = CreateHeaderBarWithMenu(col, sp, fonts.MontserratBold, "Tabungan Bersama", DarkTeal);

            var btnRow = CreateHorizontalRow(col, "ActionRow", 20f, TextAnchor.MiddleCenter);
            AddLayoutElement(btnRow, -1f, 114f);
            btnRow.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;

            (view.CreateGroupButton, _) = CreatePillButton(btnRow.transform, "BtnBuatGrup", sp.MediumPill, Gold, "Buat Grup", Color.white, fonts.MontserratBold, 34f, 110f);
            (view.JoinGroupButton, _) = CreateOutlinedPillButton(btnRow.transform, "BtnGabungGrup", sp.MediumPillOutline, sp.MediumPill, DarkTeal, "Gabung Grup", DarkTeal, fonts.MontserratBold, 34f, 110f);

            Transform scrollContent = CreateScrollView(col, "GroupsScroll");
            view.GroupsContainer = scrollContent;
            var emptyTxt = AddAutoText(scrollContent, "EmptyGroups", "Belum tergabung di grup tabungan.\nBuat grup baru atau masukkan kode undangan!", fonts.PoppinsRegular, 32f, MedTeal, TextAlignmentOptions.Center);
            view.EmptyStateObject = emptyTxt.gameObject;

            view.GroupCardTemplate = BuildGroupCardTemplate(scrollContent, sp, fonts);
            return view;
        }

        private static GroupCardView BuildGroupCardTemplate(Transform parent, UiSprites sp, FontSet fonts)
        {
            var cardGo = CreateCardBox(parent, "GroupCardTemplate", sp.Card, Color.white);
            AddLayoutElement(cardGo, -1f, -1f);
            var card = cardGo.AddComponent<GroupCardView>();
            card.CardButton = cardGo.AddComponent<Button>();

            var v = cardGo.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(32, 32, 28, 28);
            v.spacing = 16f;
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;

            var top = CreateHorizontalRow(cardGo.transform, "Top", 12f, TextAnchor.MiddleLeft);
            AddLayoutElement(top, -1f, 58f);
            card.GroupNameText = AddAutoText(top.transform, "GroupName", "[NAMA GRUP]", fonts.MontserratBold, 38f, MedTeal, TextAlignmentOptions.Left);
            AddLayoutElement(card.GroupNameText.gameObject, -1f, 54f, flexibleWidth: 1f);
            (card.RoleBadgeBg, card.RoleBadgeText) = CreateBadgePill(top.transform, sp.SmallPill, Gold, "Admin", Color.white, fonts.PoppinsSemiBold, 196f, 54f);

            card.MetaText = AddAutoText(cardGo.transform, "Meta", "1 anggota - tenggat -", fonts.PoppinsRegular, 28f, MedTeal, TextAlignmentOptions.Left);
            var (_, barComp, fill) = CreateRoundedProgressBar(cardGo.transform, sp, DarkTeal, 32f, 0.45f);
            card.ProgressBar = barComp;
            card.ProgressFillImage = fill;

            var bot = CreateHorizontalRow(cardGo.transform, "Bottom", 10f, TextAnchor.MiddleLeft);
            AddLayoutElement(bot, -1f, 44f);
            card.ProgressSummaryText = AddAutoText(bot.transform, "Summary", "Rp 0 dari Rp 0", fonts.PoppinsRegular, 28f, MedTeal, TextAlignmentOptions.Left);
            AddLayoutElement(card.ProgressSummaryText.gameObject, -1f, 44f, flexibleWidth: 1f);
            card.PercentText = AddInlineText(bot.transform, "Percent", "0%", fonts.PoppinsBold, 30f, DarkTeal);

            return card;
        }

        // 9. CREATE OR JOIN GROUP VIEW
        private static CreateOrJoinGroupView BuildCreateOrJoinGroupView(Transform parent, UiSprites sp, FontSet fonts)
        {
            GameObject root = CreateScreenRoot(parent, "CreateOrJoinGroupView", MintBg);
            var view = root.AddComponent<CreateOrJoinGroupView>();

            Transform col = CreateCenteredColumn(root.transform, 48f, 40f, 22f);
            view.BackButton = CreateHeaderBar(col, sp, fonts.MontserratBold, "Buat atau Gabung", MedTeal);

            Transform scrollContent = CreateScrollView(col, "ScrollBody");

            var createCard = CreateCardBox(scrollContent, "CreateGroupCard", sp.Card, Color.white);
            AddLayoutElement(createCard, -1f, -1f);
            var cv = createCard.AddComponent<VerticalLayoutGroup>();
            cv.padding = new RectOffset(36, 36, 32, 32);
            cv.spacing = 14f;
            cv.childControlWidth = true;
            cv.childControlHeight = true;
            cv.childForceExpandWidth = true;
            cv.childForceExpandHeight = false;

            AddAutoText(createCard.transform, "H1", "Buat grup baru", fonts.MontserratBold, 38f, MedTeal, TextAlignmentOptions.Left);
            AddAutoText(createCard.transform, "L1", "Nama grup", fonts.PoppinsSemiBold, 30f, MedTeal, TextAlignmentOptions.Left);
            view.GroupNameInput = CreateOutlinedPillInput(createCard.transform, sp.MediumPillOutline, sp.MediumPill, MedTeal, fonts.PoppinsRegular, "Contoh: Liburan Bali", TMP_InputField.ContentType.Standard, 106f, 32f);

            AddAutoText(createCard.transform, "L2", "Target jumlah", fonts.PoppinsSemiBold, 30f, MedTeal, TextAlignmentOptions.Left);
            view.TargetAmountInput = CreateOutlinedPillInput(createCard.transform, sp.MediumPillOutline, sp.MediumPill, MedTeal, fonts.PoppinsRegular, "Rp 5.000.000", TMP_InputField.ContentType.IntegerNumber, 106f, 32f);

            AddAutoText(createCard.transform, "L3", "Deadline", fonts.PoppinsSemiBold, 30f, MedTeal, TextAlignmentOptions.Left);
            view.DeadlineInput = CreateOutlinedPillInput(createCard.transform, sp.MediumPillOutline, sp.MediumPill, MedTeal, fonts.PoppinsRegular, "31/12/2026", TMP_InputField.ContentType.Standard, 106f, 32f);

            AddSpacer(createCard.transform, 10f);
            (view.CreateGroupButton, _) = CreatePillButton(createCard.transform, "BtnBuat", sp.MediumPill, Gold, "Buat Grup", Color.white, fonts.MontserratBold, 36f, 112f);

            var joinCard = CreateCardBox(scrollContent, "JoinGroupCard", sp.Card, Color.white);
            AddLayoutElement(joinCard, -1f, -1f);
            var jv = joinCard.AddComponent<VerticalLayoutGroup>();
            jv.padding = new RectOffset(36, 36, 32, 32);
            jv.spacing = 14f;
            jv.childControlWidth = true;
            jv.childControlHeight = true;
            jv.childForceExpandWidth = true;
            jv.childForceExpandHeight = false;

            AddAutoText(joinCard.transform, "H2", "Punya kode undangan?", fonts.MontserratBold, 36f, MedTeal, TextAlignmentOptions.Left);
            AddAutoText(joinCard.transform, "L4", "Kode undangan", fonts.PoppinsRegular, 30f, MedTeal, TextAlignmentOptions.Left);
            view.InviteCodeInput = CreateOutlinedPillInput(joinCard.transform, sp.MediumPillOutline, sp.MediumPill, MedTeal, fonts.PoppinsRegular, "Masukkan kode...", TMP_InputField.ContentType.Standard, 106f, 32f);
            AddSpacer(joinCard.transform, 6f);
            (view.JoinGroupButton, _) = CreatePillButton(joinCard.transform, "BtnGabung", sp.MediumPill, Gold, "Gabung", Color.white, fonts.MontserratBold, 36f, 110f);

            view.StatusText = AddAutoText(col, "StatusText", "", fonts.PoppinsRegular, 28f, DarkTeal, TextAlignmentOptions.Center);
            return view;
        }

        // 10. GROUP DETAIL VIEW
        private static GroupDetailView BuildGroupDetailView(Transform parent, UiSprites sp, FontSet fonts)
        {
            GameObject root = CreateScreenRoot(parent, "GroupDetailView", MintBg);
            var view = root.AddComponent<GroupDetailView>();

            Transform col = CreateCenteredColumn(root.transform, 48f, 36f, 20f);

            var topRow = CreateHorizontalRow(col, "TopRow", 16f, TextAnchor.MiddleLeft);
            AddLayoutElement(topRow, -1f, 90f);
            view.BackButton = CreateCircleBackButton(topRow.transform, sp);
            view.GroupTitleText = AddAutoText(topRow.transform, "GroupTitle", "[NAMA GRUP]", fonts.MontserratBold, 44f, MedTeal, TextAlignmentOptions.Left);
            AddLayoutElement(view.GroupTitleText.gameObject, -1f, 64f, flexibleWidth: 1f);
            (view.RoleBadgeBg, view.RoleBadgeText) = CreateBadgePill(topRow.transform, sp.SmallPill, Gold, "Admin", Color.white, fonts.PoppinsSemiBold, 196f, 56f);

            var progCard = CreateCardBox(col, "ProgressCard", sp.Card, Color.white);
            AddLayoutElement(progCard, -1f, -1f);
            var pv = progCard.AddComponent<VerticalLayoutGroup>();
            pv.padding = new RectOffset(32, 32, 28, 28);
            pv.spacing = 18f;
            pv.childControlWidth = true;
            pv.childControlHeight = true;
            pv.childForceExpandWidth = true;
            pv.childForceExpandHeight = false;

            view.CollectedSummaryText = AddAutoText(progCard.transform, "Summary", "Terkumpul Rp 0 dari Rp 0", fonts.PoppinsRegular, 30f, DarkTeal, TextAlignmentOptions.Left);
            var (_, barComp, fill) = CreateRoundedProgressBar(progCard.transform, sp, DarkTeal, 34f, 0.45f);
            view.ProgressBar = barComp;
            view.ProgressFillImage = fill;
            view.PercentText = AddAutoText(progCard.transform, "Percent", "0% Terkumpul", fonts.PoppinsBold, 30f, DarkTeal, TextAlignmentOptions.Left);

            var inviteRow = CreateHorizontalRow(col, "InviteRow", 16f, TextAnchor.MiddleLeft);
            AddLayoutElement(inviteRow, -1f, 102f);
            var inviteInfo = CreateVerticalGroup(inviteRow.transform, "InviteInfo", 4f);
            AddLayoutElement(inviteInfo, -1f, 96f, flexibleWidth: 1f);
            AddAutoText(inviteInfo.transform, "Lbl", "Kode Undangan", fonts.PoppinsRegular, 28f, MedTeal, TextAlignmentOptions.Left);
            view.InviteCodeText = AddAutoText(inviteInfo.transform, "Code", "MB1234", fonts.MontserratBold, 42f, MedTeal, TextAlignmentOptions.Left);
            (view.CopyCodeButton, view.CopyButtonText) = CreateOutlinedPillButton(inviteRow.transform, "BtnCopy", sp.MediumPillOutline, sp.MediumPill, DarkTeal, "SALIN", MedTeal, fonts.PoppinsBold, 30f, 88f, 270f);

            Transform scrollContent = CreateScrollView(col, "MembersScroll");
            view.MembersContainer = scrollContent;
            view.MemberCardTemplate = BuildGroupMemberCardTemplate(scrollContent, sp, fonts);

            (view.RecordDepositButton, _) = CreatePillButton(col, "BtnCatatSetoran", sp.MediumPill, Gold, "Catat Setoran Saya", Color.white, fonts.MontserratBold, 36f, 114f);
            (view.ConfirmDepositsButton, view.ConfirmDepositsButtonText) = CreateOutlinedPillButton(col, "BtnKonfirmasi", sp.MediumPillOutline, sp.MediumPill, DarkTeal, "Konfirmasi Setoran [0]", DarkTeal, fonts.MontserratBold, 36f, 114f);

            return view;
        }

        private static GroupMemberCardView BuildGroupMemberCardTemplate(Transform parent, UiSprites sp, FontSet fonts)
        {
            var cardGo = CreateCardBox(parent, "GroupMemberCardTemplate", sp.Card, Color.white);
            AddLayoutElement(cardGo, -1f, -1f);
            var card = cardGo.AddComponent<GroupMemberCardView>();

            var h = cardGo.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(28, 28, 22, 22);
            h.spacing = 22f;
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = false;
            h.childForceExpandHeight = false;

            var avatarGo = CreateChild(cardGo.transform, "Avatar");
            AddLayoutElement(avatarGo, 116f, 116f);
            var avImg = avatarGo.AddComponent<Image>();
            avImg.sprite = sp.Circle;
            avImg.preserveAspect = true;
            avImg.color = LightMintTrack;
            card.InitialsText = AddAutoText(avatarGo.transform, "Initials", "MB", fonts.MontserratBold, 34f, DarkTeal, TextAlignmentOptions.Center);
            StretchFull(card.InitialsText.gameObject);

            var info = CreateVerticalGroup(cardGo.transform, "Info", 6f);
            AddLayoutElement(info, -1f, -1f, flexibleWidth: 1f);
            card.MemberNameText = AddAutoText(info.transform, "Name", "[NAMA ANGGOTA]", fonts.MontserratBold, 34f, MedTeal, TextAlignmentOptions.Left);
            card.TotalText = AddAutoText(info.transform, "Total", "Total Rp 0", fonts.PoppinsRegular, 28f, MedTeal, TextAlignmentOptions.Left);

            (card.StatusBadgeBg, card.StatusBadgeText) = CreateBadgePill(cardGo.transform, sp.SmallPill, Gold, "Dikonfirmasi", Color.white, fonts.PoppinsSemiBold, 250f, 58f);
            return card;
        }

        // 11. GROUP DEPOSIT VIEW
        private static GroupDepositView BuildGroupDepositView(Transform parent, UiSprites sp, FontSet fonts)
        {
            GameObject root = CreateScreenRoot(parent, "GroupDepositView", MintBg);
            var view = root.AddComponent<GroupDepositView>();

            Transform col = CreateCenteredColumn(root.transform, 48f, 40f, 22f);

            var topRow = CreateHorizontalRow(col, "TopRow", 16f, TextAnchor.MiddleLeft);
            AddLayoutElement(topRow, -1f, 90f);
            view.BackButton = CreateCircleBackButton(topRow.transform, sp);
            var hdr = AddAutoText(topRow.transform, "Title", "Catat Setoran", fonts.MontserratBold, 46f, MedTeal, TextAlignmentOptions.Left);
            AddLayoutElement(hdr.gameObject, -1f, 64f, flexibleWidth: 1f);
            (view.RoleBadgeBg, view.RoleBadgeText) = CreateBadgePill(topRow.transform, sp.SmallPill, Gold, "Anggota", Color.white, fonts.PoppinsSemiBold, 204f, 56f);

            var groupBox = CreateCardBox(col, "GroupNameBox", sp.Card, Color.white);
            AddLayoutElement(groupBox, -1f, -1f);
            var gbv = groupBox.AddComponent<VerticalLayoutGroup>();
            gbv.padding = new RectOffset(32, 32, 26, 26);
            gbv.childControlWidth = true;
            gbv.childControlHeight = true;
            gbv.childForceExpandWidth = true;
            gbv.childForceExpandHeight = false;
            view.GroupNameText = AddAutoText(groupBox.transform, "GroupName", "[NAMA GRUP]", fonts.MontserratBold, 44f, MedTeal, TextAlignmentOptions.Left);

            var amountCard = CreateCardBox(col, "AmountCard", sp.Card, Color.white);
            AddLayoutElement(amountCard, -1f, -1f);
            var av = amountCard.AddComponent<VerticalLayoutGroup>();
            av.padding = new RectOffset(36, 36, 30, 30);
            av.spacing = 18f;
            av.childControlWidth = true;
            av.childControlHeight = true;
            av.childForceExpandWidth = true;
            av.childForceExpandHeight = false;
            AddAutoText(amountCard.transform, "Lbl", "Jumlah", fonts.PoppinsRegular, 32f, MutedGray, TextAlignmentOptions.Left);
            view.AmountInput = CreateBigRupiahInput(amountCard.transform, sp, fonts);

            var dateCard = CreateCardBox(col, "DateRow", sp.MediumPill, Color.white);
            AddLayoutElement(dateCard, -1f, 96f, flexibleHeight: 0f);
            var dh = dateCard.AddComponent<HorizontalLayoutGroup>();
            dh.padding = new RectOffset(36, 36, 16, 16);
            dh.childAlignment = TextAnchor.MiddleLeft;
            dh.childControlWidth = true;
            dh.childControlHeight = true;
            dh.childForceExpandWidth = true;
            dh.childForceExpandHeight = false;
            AddAutoText(dateCard.transform, "DateLbl", "Tanggal", fonts.PoppinsRegular, 32f, MedTeal, TextAlignmentOptions.Left);
            view.DateValueText = AddAutoText(dateCard.transform, "DateVal", "Hari ini", fonts.PoppinsBold, 32f, MedTeal, TextAlignmentOptions.Right);

            AddAutoText(col, "NoteLabel", "Catatan (Opsional)", fonts.PoppinsRegular, 32f, MedTeal, TextAlignmentOptions.Left);
            view.NoteInput = CreateOutlinedPillInput(col, sp.RectOutline, sp.Card, MedTeal, fonts.PoppinsRegular, "Contoh : Transfer BCA", TMP_InputField.ContentType.Standard, 156f, 32f);

            var banner = CreateCardBox(col, "InfoBanner", sp.Card, WarmCream);
            AddLayoutElement(banner, -1f, -1f);
            var bv = banner.AddComponent<VerticalLayoutGroup>();
            bv.padding = new RectOffset(32, 32, 24, 24);
            bv.childControlWidth = true;
            bv.childControlHeight = true;
            bv.childForceExpandWidth = true;
            bv.childForceExpandHeight = false;
            view.InfoBannerText = AddAutoText(banner.transform, "BannerText", "Setoran berstatus Menunggu sampai dikonfirmasi admin grup.", fonts.PoppinsRegular, 30f, Color.black, TextAlignmentOptions.Left);

            view.ErrorText = AddAutoText(col, "ErrorText", "", fonts.PoppinsRegular, 28f, new Color(0.75f, 0.18f, 0.18f, 1f), TextAlignmentOptions.Center);
            AddFlexibleSpacer(col, 16f);
            var btnWrap = CreateCenteredWrapper(col, "SubmitWrap", 118f);
            (view.SubmitButton, _) = CreatePillButton(btnWrap.transform, "SubmitBtn", sp.MediumPill, Gold, "Kirim Catatan Setoran", Color.white, fonts.MontserratBold, 36f, 118f, 760f);

            return view;
        }

        // 12. CONFIRM DEPOSITS VIEW
        private static ConfirmDepositsView BuildConfirmDepositsView(Transform parent, UiSprites sp, FontSet fonts)
        {
            GameObject root = CreateScreenRoot(parent, "ConfirmDepositsView", MintBg);
            var view = root.AddComponent<ConfirmDepositsView>();

            Transform col = CreateCenteredColumn(root.transform, 48f, 40f, 22f);
            view.BackButton = CreateHeaderBar(col, sp, fonts.MontserratBold, "Konfirmasi Setoran", MedTeal);
            view.GroupNameText = AddAutoText(col, "GroupName", "[Nama Grup]", fonts.PoppinsSemiBold, 36f, MedTeal, TextAlignmentOptions.Left);
            view.StatusText = AddAutoText(col, "StatusText", "", fonts.PoppinsRegular, 28f, DarkTeal, TextAlignmentOptions.Center);

            Transform scrollContent = CreateScrollView(col, "PendingScroll");
            view.PendingContainer = scrollContent;
            var emptyTxt = AddAutoText(scrollContent, "EmptyPending", "Tidak ada setoran yang menunggu konfirmasi.", fonts.PoppinsRegular, 32f, MedTeal, TextAlignmentOptions.Center);
            view.EmptyStateObject = emptyTxt.gameObject;

            view.PendingCardTemplate = BuildPendingDepositCardTemplate(scrollContent, sp, fonts);
            return view;
        }

        private static PendingDepositCardView BuildPendingDepositCardTemplate(Transform parent, UiSprites sp, FontSet fonts)
        {
            var cardGo = CreateCardBox(parent, "PendingCardTemplate", sp.Card, Color.white);
            AddLayoutElement(cardGo, -1f, -1f);
            var card = cardGo.AddComponent<PendingDepositCardView>();

            var v = cardGo.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(32, 32, 28, 28);
            v.spacing = 14f;
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;

            card.MemberNameText = AddAutoText(cardGo.transform, "MemberName", "[Nama Anggota]", fonts.MontserratBold, 38f, MedTeal, TextAlignmentOptions.Left);
            card.NoteText = AddAutoText(cardGo.transform, "Note", "Catatan", fonts.PoppinsRegular, 28f, MutedGray, TextAlignmentOptions.Left);
            card.AmountText = AddAutoText(cardGo.transform, "Amount", "Rp 0", fonts.MontserratBold, 40f, MedTeal, TextAlignmentOptions.Right);

            var btnRow = CreateHorizontalRow(cardGo.transform, "BtnRow", 20f, TextAnchor.MiddleCenter);
            AddLayoutElement(btnRow, -1f, 96f);
            btnRow.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;

            (card.RejectButton, _) = CreateOutlinedPillButton(btnRow.transform, "BtnTolak", sp.MediumPillOutline, sp.MediumPill, DarkTeal, "Tolak", MedTeal, fonts.PoppinsBold, 32f, 94f);
            (card.ConfirmButton, _) = CreatePillButton(btnRow.transform, "BtnKonfirmasi", sp.MediumPill, Gold, "Konfirmasi", Color.white, fonts.PoppinsBold, 32f, 94f);

            return card;
        }

        // ==================== SPRITE GENERATORS ====================

        private static UiSprites GenerateAllSprites()
        {
            Directory.CreateDirectory(SpriteDir);

            string cardPath = SpriteDir + "/CardRounded.png";
            string medPillPath = SpriteDir + "/MediumPill.png";
            string medOutlinePath = SpriteDir + "/MediumPillOutline.png";
            string bigPillPath = SpriteDir + "/BigPill.png";
            string smallPillPath = SpriteDir + "/SmallPill.png";
            string progressPillPath = SpriteDir + "/ProgressPill.png";
            string rectOutlinePath = SpriteDir + "/RectOutline.png";
            string circlePath = SpriteDir + "/Circle.png";
            string underlinePath = SpriteDir + "/Underline.png";
            string dreamPath = SpriteDir + "/DreamPlaceholder.png";
            string checkPath = SpriteDir + "/CheckIcon.png";
            string backPath = SpriteDir + "/BackArrow.png";
            string userPath = SpriteDir + "/UserIcon.png";
            string lockPath = SpriteDir + "/LockIcon.png";
            string reloadPath = SpriteDir + "/ReloadIcon.png";
            string hamburgerPath = SpriteDir + "/HamburgerIcon.png";

            SaveRoundedRectPng(cardPath, 128, 128, 34f, 0f, Color.white);
            SaveRoundedRectPng(medPillPath, 160, 108, 52f, 0f, Color.white);
            SaveRoundedRectPng(medOutlinePath, 160, 108, 52f, 4.5f, Color.white);
            SaveRoundedRectPng(bigPillPath, 240, 220, 104f, 0f, Color.white);
            SaveRoundedRectPng(smallPillPath, 128, 56, 26f, 0f, Color.white);
            SaveRoundedRectPng(progressPillPath, 128, 34, 16f, 0f, Color.white);
            SaveRoundedRectPng(rectOutlinePath, 128, 128, 26f, 4f, Color.white);
            SaveCirclePng(circlePath, 192);
            SaveSolidPng(underlinePath, 8, 8, Color.white);
            SaveDreamIconPng(dreamPath, 192, 144);
            SaveCheckIconPng(checkPath, 128);
            SaveBackArrowPng(backPath, 64);
            SaveUserIconPng(userPath, 64);
            SaveLockIconPng(lockPath, 64);
            SaveReloadIconPng(reloadPath, 192);
            SaveHamburgerIconPng(hamburgerPath, 128);

            AssetDatabase.Refresh();

            return new UiSprites
            {
                Card = ConfigureSpriteImporter(cardPath, new Vector4(36, 36, 36, 36)),
                MediumPill = ConfigureSpriteImporter(medPillPath, new Vector4(54, 52, 54, 52)),
                MediumPillOutline = ConfigureSpriteImporter(medOutlinePath, new Vector4(54, 52, 54, 52)),
                BigPill = ConfigureSpriteImporter(bigPillPath, new Vector4(106, 104, 106, 104)),
                SmallPill = ConfigureSpriteImporter(smallPillPath, new Vector4(28, 26, 28, 26)),
                ProgressPill = ConfigureSpriteImporter(progressPillPath, new Vector4(17, 16, 17, 16)),
                RectOutline = ConfigureSpriteImporter(rectOutlinePath, new Vector4(28, 28, 28, 28)),
                Circle = ConfigureSpriteImporter(circlePath, Vector4.zero),
                Underline = ConfigureSpriteImporter(underlinePath, Vector4.zero),
                DreamPlaceholder = ConfigureSpriteImporter(dreamPath, Vector4.zero),
                CheckIcon = ConfigureSpriteImporter(checkPath, Vector4.zero),
                BackArrow = ConfigureSpriteImporter(backPath, Vector4.zero),
                UserIcon = ConfigureSpriteImporter(userPath, Vector4.zero),
                LockIcon = ConfigureSpriteImporter(lockPath, Vector4.zero),
                ReloadIcon = ConfigureSpriteImporter(reloadPath, Vector4.zero),
                HamburgerIcon = ConfigureSpriteImporter(hamburgerPath, Vector4.zero)
            };
        }

        private static Sprite ConfigureSpriteImporter(string assetPath, Vector4 border)
        {
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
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
            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        private static void SaveRoundedRectPng(string path, int w, int h, float radius, float strokeWidth, Color col)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var pixels = new Color[w * h];
            float halfW = w * 0.5f - 1f;
            float halfH = h * 0.5f - 1f;
            float r = Mathf.Min(radius, Mathf.Min(halfW, halfH));

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float px = (x + 0.5f) - w * 0.5f;
                    float py = (y + 0.5f) - h * 0.5f;
                    float qx = Mathf.Abs(px) - (halfW - r);
                    float qy = Mathf.Abs(py) - (halfH - r);
                    float dist = Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f))
                                 + Mathf.Min(Mathf.Max(qx, qy), 0f) - r;

                    float alpha;
                    if (strokeWidth <= 0f)
                    {
                        alpha = Mathf.Clamp01(0.5f - dist);
                    }
                    else
                    {
                        float outer = Mathf.Clamp01(0.5f - dist);
                        float inner = Mathf.Clamp01(0.5f - (dist + strokeWidth));
                        alpha = Mathf.Clamp01(outer - inner);
                    }

                    pixels[y * w + x] = new Color(col.r, col.g, col.b, alpha);
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static void SaveCirclePng(string path, int size)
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
                    float alpha = Mathf.Clamp01(0.5f - dist);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static void SaveSolidPng(string path, int w, int h, Color col)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var pixels = new Color[w * h];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = col;
            tex.SetPixels(pixels);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static void SaveDreamIconPng(string path, int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var pixels = new Color[w * h];
            DrawRoundedBoxStroke(pixels, w, h, 16, 16, w - 16, h - 16, 16f, 7f, Gold);
            DrawThickLine(pixels, w, h, new Vector2(30, 36), new Vector2(72, 92), 7f, Gold);
            DrawThickLine(pixels, w, h, new Vector2(72, 92), new Vector2(106, 56), 7f, Gold);
            DrawThickLine(pixels, w, h, new Vector2(106, 56), new Vector2(136, 82), 7f, Gold);
            DrawThickLine(pixels, w, h, new Vector2(136, 82), new Vector2(162, 36), 7f, Gold);
            DrawFilledDisc(pixels, w, h, new Vector2(136, 102), 11f, Gold);
            tex.SetPixels(pixels);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static void SaveCheckIconPng(string path, int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];
            DrawThickLine(pixels, size, size, new Vector2(30, 62), new Vector2(54, 38), 10f, Gold);
            DrawThickLine(pixels, size, size, new Vector2(54, 38), new Vector2(98, 86), 10f, Gold);
            tex.SetPixels(pixels);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static void SaveBackArrowPng(string path, int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];
            DrawThickLine(pixels, size, size, new Vector2(39, 16), new Vector2(22, 32), 6f, MedTeal);
            DrawThickLine(pixels, size, size, new Vector2(22, 32), new Vector2(39, 48), 6f, MedTeal);
            tex.SetPixels(pixels);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static void SaveUserIconPng(string path, int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];
            DrawFilledDisc(pixels, size, size, new Vector2(32, 43), 11f, Color.white);
            DrawFilledDisc(pixels, size, size, new Vector2(32, 14), 18f, Color.white);
            tex.SetPixels(pixels);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static void SaveLockIconPng(string path, int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];
            DrawRoundedBoxStroke(pixels, size, size, 21, 28, 43, 52, 10f, 5f, Color.white);
            for (int y = 12; y <= 34; y++)
            {
                for (int x = 15; x <= 49; x++)
                    pixels[y * size + x] = Color.white;
            }
            tex.SetPixels(pixels);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static void SaveReloadIconPng(string path, int size)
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
                    float dist = d.magnitude;
                    float ringDist = Mathf.Abs(dist - ringR);
                    float ang = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
                    if (ang < 0f) ang += 360f;

                    // Open gap between 325 deg and 35 deg; arrowhead sits at 35..65 deg
                    if (ang >= 50f && ang <= 335f)
                    {
                        float alpha = Mathf.Clamp01(0.5f + halfThick - ringDist);
                        if (alpha > 0.01f)
                            pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Max(pixels[y * size + x].a, alpha));
                    }
                }
            }

            // Triangular arrowhead pointing clockwise at ~32..55 deg
            float tipAng = 30f * Mathf.Deg2Rad;
            float baseAng = 68f * Mathf.Deg2Rad;
            Vector2 tip = center + new Vector2(Mathf.Cos(tipAng), Mathf.Sin(tipAng)) * ringR;
            Vector2 bOuter = center + new Vector2(Mathf.Cos(baseAng), Mathf.Sin(baseAng)) * (ringR + halfThick * 2.2f);
            Vector2 bInner = center + new Vector2(Mathf.Cos(baseAng), Mathf.Sin(baseAng)) * (ringR - halfThick * 2.2f);
            FillTriangle(pixels, size, size, tip, bOuter, bInner, Color.white);

            tex.SetPixels(pixels);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static void SaveHamburgerIconPng(string path, int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];
            float x0 = size * 0.18f;
            float x1 = size * 0.82f;
            float thick = size * 0.095f;
            DrawThickLine(pixels, size, size, new Vector2(x0, size * 0.28f), new Vector2(x1, size * 0.28f), thick, Color.white);
            DrawThickLine(pixels, size, size, new Vector2(x0, size * 0.50f), new Vector2(x1, size * 0.50f), thick, Color.white);
            DrawThickLine(pixels, size, size, new Vector2(x0, size * 0.72f), new Vector2(x1, size * 0.72f), thick, Color.white);
            tex.SetPixels(pixels);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static void FillTriangle(Color[] pixels, int w, int h, Vector2 a, Vector2 b, Vector2 c, Color col)
        {
            float Cross(Vector2 p1, Vector2 p2, Vector2 p3) => (p1.x - p3.x) * (p2.y - p3.y) - (p2.x - p3.x) * (p1.y - p3.y);
            int minX = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, Mathf.Min(b.x, c.x))) - 2);
            int maxX = Mathf.Min(w - 1, Mathf.CeilToInt(Mathf.Max(a.x, Mathf.Max(b.x, c.x))) + 2);
            int minY = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.y, Mathf.Min(b.y, c.y))) - 2);
            int maxY = Mathf.Min(h - 1, Mathf.CeilToInt(Mathf.Max(a.y, Mathf.Max(b.y, c.y))) + 2);

            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    Vector2 p = new Vector2(x + 0.5f, y + 0.5f);
                    float d1 = Cross(p, a, b);
                    float d2 = Cross(p, b, c);
                    float d3 = Cross(p, c, a);
                    bool hasNeg = (d1 < 0f) || (d2 < 0f) || (d3 < 0f);
                    bool hasPos = (d1 > 0f) || (d2 > 0f) || (d3 > 0f);
                    if (!(hasNeg && hasPos))
                        pixels[y * w + x] = col;
                }
            }
        }

        private static void DrawRoundedBoxStroke(Color[] pixels, int w, int h, int x0, int y0, int x1, int y1, float r, float stroke, Color col)
        {
            float cx = (x0 + x1) * 0.5f;
            float cy = (y0 + y1) * 0.5f;
            float hw = (x1 - x0) * 0.5f;
            float hh = (y1 - y0) * 0.5f;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float qx = Mathf.Abs(x + 0.5f - cx) - (hw - r);
                    float qy = Mathf.Abs(y + 0.5f - cy) - (hh - r);
                    float dist = Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f))
                                 + Mathf.Min(Mathf.Max(qx, qy), 0f) - r;
                    float alpha = Mathf.Clamp01(0.5f - Mathf.Abs(dist) + stroke * 0.5f);
                    if (alpha > 0.01f)
                        pixels[y * w + x] = new Color(col.r, col.g, col.b, Mathf.Max(pixels[y * w + x].a, alpha));
                }
            }
        }

        private static void DrawThickLine(Color[] pixels, int w, int h, Vector2 a, Vector2 b, float thickness, Color col)
        {
            float half = thickness * 0.5f;
            Vector2 ab = b - a;
            float lenSq = ab.sqrMagnitude;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    Vector2 p = new Vector2(x + 0.5f, y + 0.5f);
                    float t = lenSq > 0.0001f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / lenSq) : 0f;
                    float d = Vector2.Distance(p, a + t * ab);
                    float alpha = Mathf.Clamp01(0.5f + half - d);
                    if (alpha > 0.01f)
                        pixels[y * w + x] = new Color(col.r, col.g, col.b, Mathf.Max(pixels[y * w + x].a, alpha));
                }
            }
        }

        private static void DrawFilledDisc(Color[] pixels, int w, int h, Vector2 center, float radius, Color col)
        {
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), center);
                    float alpha = Mathf.Clamp01(0.5f + radius - d);
                    if (alpha > 0.01f)
                        pixels[y * w + x] = new Color(col.r, col.g, col.b, Mathf.Max(pixels[y * w + x].a, alpha));
                }
            }
        }

        // ==================== UI BUILDER HELPERS ====================

        private static GameObject CreateScreenRoot(Transform parent, string name, Color bg)
        {
            var go = CreateChild(parent, name);
            StretchFull(go);
            var img = go.AddComponent<Image>();
            img.color = bg;
            return go;
        }

        private static Transform CreateCenteredColumn(Transform parent, float padX, float padY, float spacing)
        {
            var colGo = CreateChild(parent, "Column");
            StretchFull(colGo);
            var v = colGo.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset((int)padX, (int)padX, (int)padY, (int)padY);
            v.spacing = spacing;
            v.childAlignment = TextAnchor.UpperCenter;
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            return colGo.transform;
        }

        private static GameObject CreateCenteredWrapper(Transform parent, string name, float height)
        {
            var row = CreateHorizontalRow(parent, name, 0f, TextAnchor.MiddleCenter);
            AddLayoutElement(row, -1f, height);
            return row;
        }

        private static GameObject CreateVerticalGroup(Transform parent, string name, float spacing)
        {
            var go = CreateChild(parent, name);
            var v = go.AddComponent<VerticalLayoutGroup>();
            v.spacing = spacing;
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            return go;
        }

        private static GameObject CreateHorizontalRow(Transform parent, string name, float spacing, TextAnchor align)
        {
            var go = CreateChild(parent, name);
            var h = go.AddComponent<HorizontalLayoutGroup>();
            h.spacing = spacing;
            h.childAlignment = align;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = false;
            h.childForceExpandHeight = false;
            return go;
        }

        private static GameObject CreateCardBox(Transform parent, string name, Sprite bgSprite, Color color)
        {
            var go = CreateChild(parent, name);
            var img = go.AddComponent<Image>();
            img.sprite = bgSprite;
            img.type = Image.Type.Sliced;
            img.color = color;
            return go;
        }

        private static Button CreateHeaderBar(Transform parent, UiSprites sp, TMP_FontAsset font, string title, Color titleColor)
        {
            return CreateHeaderBarInternal(parent, sp, font, title, titleColor, false, out _);
        }

        private static (Button back, Button menu) CreateHeaderBarWithMenu(Transform parent, UiSprites sp, TMP_FontAsset font, string title, Color titleColor)
        {
            Button back = CreateHeaderBarInternal(parent, sp, font, title, titleColor, true, out Button menu);
            return (back, menu);
        }

        private static Button CreateHeaderBarInternal(Transform parent, UiSprites sp, TMP_FontAsset font, string title, Color titleColor, bool includeMenu, out Button menuButton)
        {
            var row = CreateHorizontalRow(parent, "HeaderBar", 20f, TextAnchor.MiddleLeft);
            AddLayoutElement(row, -1f, 96f);
            Button back = CreateCircleBackButton(row.transform, sp);
            TMP_Text txt = AddAutoText(row.transform, "HeaderTitle", title, font, 50f, titleColor, TextAlignmentOptions.Left);
            AddLayoutElement(txt.gameObject, -1f, 70f, flexibleWidth: 1f);
            menuButton = includeMenu ? CreateCircleHamburgerButton(row.transform, sp) : null;
            return back;
        }

        private static Button CreateCircleHamburgerButton(Transform parent, UiSprites sp)
        {
            var btnGo = CreateChild(parent, "ButtonMenu");
            AddLayoutElement(btnGo, 86f, 86f);
            var bg = btnGo.AddComponent<Image>();
            bg.sprite = sp.Circle;
            bg.preserveAspect = true;
            bg.color = Color.white;
            var btn = btnGo.AddComponent<Button>();

            var iconGo = CreateChild(btnGo.transform, "Hamburger");
            StretchFull(iconGo, 18f);
            var iconImg = iconGo.AddComponent<Image>();
            iconImg.sprite = sp.HamburgerIcon;
            iconImg.preserveAspect = true;
            iconImg.color = DarkTeal;
            return btn;
        }

        private static Button CreateCircleBackButton(Transform parent, UiSprites sp)
        {
            var btnGo = CreateChild(parent, "BackButton");
            AddLayoutElement(btnGo, 86f, 86f);
            var bg = btnGo.AddComponent<Image>();
            bg.sprite = sp.Circle;
            bg.preserveAspect = true;
            bg.color = Color.white;
            var btn = btnGo.AddComponent<Button>();

            var iconGo = CreateChild(btnGo.transform, "Arrow");
            StretchFull(iconGo, 16f);
            var iconImg = iconGo.AddComponent<Image>();
            iconImg.sprite = sp.BackArrow;
            iconImg.preserveAspect = true;
            return btn;
        }

        private static void CreateLogoBadge(Transform parent, UiSprites sp, TMP_FontAsset font, float size)
        {
            var row = CreateHorizontalRow(parent, "LogoRow", 0f, TextAnchor.MiddleCenter);
            AddLayoutElement(row, -1f, size);

            var circle = CreateChild(row.transform, "LogoCircle");
            AddLayoutElement(circle, size, size);
            var img = circle.AddComponent<Image>();
            img.sprite = sp.Circle;
            img.preserveAspect = true;
            img.color = Gold;

            var txt = AddAutoText(circle.transform, "MB", "MB", font, size * 0.46f, MedTeal, TextAlignmentOptions.Center);
            StretchFull(txt.gameObject);
        }

        private static TMP_InputField CreateIconPillInput(Transform parent, UiSprites sp, TMP_FontAsset font, Sprite icon, string placeholder, bool isPassword)
        {
            var row = CreateHorizontalRow(parent, "InputRow", 16f, TextAnchor.MiddleLeft);
            AddLayoutElement(row, -1f, 108f);

            var iconGo = CreateChild(row.transform, "Icon");
            AddLayoutElement(iconGo, 56f, 56f);
            var iconImg = iconGo.AddComponent<Image>();
            iconImg.sprite = icon;
            iconImg.preserveAspect = true;

            TMP_InputField field = CreatePillInput(row.transform, sp.MediumPill, Color.white, font, placeholder,
                isPassword ? TMP_InputField.ContentType.Password : TMP_InputField.ContentType.Standard, 108f, 32f);
            AddLayoutElement(field.gameObject, -1f, 108f, flexibleWidth: 1f);
            return field;
        }

        private static TMP_InputField CreatePillInput(
            Transform parent,
            Sprite bgSprite,
            Color bgColor,
            TMP_FontAsset font,
            string placeholder,
            TMP_InputField.ContentType contentType,
            float height = 108f,
            float fontSize = 32f)
        {
            var box = CreateChild(parent, "Input_" + placeholder);
            AddLayoutElement(box, -1f, height);
            var bg = box.AddComponent<Image>();
            bg.sprite = bgSprite;
            bg.type = Image.Type.Sliced;
            bg.color = bgColor;

            return AttachTmpInput(box, font, placeholder, contentType, fontSize, InputText);
        }

        private static TMP_InputField CreateOutlinedPillInput(
            Transform parent,
            Sprite outlineSprite,
            Sprite fillSprite,
            Color borderColor,
            TMP_FontAsset font,
            string placeholder,
            TMP_InputField.ContentType contentType,
            float height = 106f,
            float fontSize = 32f)
        {
            var box = CreateChild(parent, "OutlinedInput");
            AddLayoutElement(box, -1f, height);

            var fillImg = box.AddComponent<Image>();
            fillImg.sprite = fillSprite;
            fillImg.type = Image.Type.Sliced;
            fillImg.color = Color.white;

            var borderGo = CreateChild(box.transform, "Border");
            StretchFull(borderGo);
            var borderImg = borderGo.AddComponent<Image>();
            borderImg.sprite = outlineSprite;
            borderImg.type = Image.Type.Sliced;
            borderImg.color = borderColor;
            borderImg.raycastTarget = false;

            return AttachTmpInput(box, font, placeholder, contentType, fontSize, InputText);
        }

        private static TMP_InputField CreateBigRupiahInput(Transform parent, UiSprites sp, FontSet fonts)
        {
            var wrap = CreateVerticalGroup(parent, "RupiahInputWrap", 12f);
            AddLayoutElement(wrap, -1f, 146f);

            var row = CreateHorizontalRow(wrap.transform, "RupiahRow", 18f, TextAnchor.MiddleLeft);
            AddLayoutElement(row, -1f, 124f);

            var rp = AddInlineText(row.transform, "RpPrefix", "Rp", fonts.MontserratBold, 84f, Gold);

            var box = CreateChild(row.transform, "AmountField");
            AddLayoutElement(box, -1f, 114f, flexibleWidth: 1f);
            var transparent = box.AddComponent<Image>();
            transparent.color = new Color(1f, 1f, 1f, 0f);

            TMP_InputField field = AttachTmpInput(box, fonts.MontserratBold, "0", TMP_InputField.ContentType.IntegerNumber, 84f, MedTeal, 4f);

            var line = CreateChild(wrap.transform, "GoldUnderline");
            AddLayoutElement(line, -1f, 6f);
            var lineImg = line.AddComponent<Image>();
            lineImg.sprite = sp.Underline;
            lineImg.color = Gold;

            return field;
        }

        private static TMP_InputField AttachTmpInput(
            GameObject box,
            TMP_FontAsset font,
            string placeholder,
            TMP_InputField.ContentType contentType,
            float fontSize,
            Color textColor,
            float padX = 36f)
        {
            var textArea = CreateChild(box.transform, "Text Area");
            StretchFull(textArea, padX, 14f);
            textArea.AddComponent<RectMask2D>();

            var phGo = CreateChild(textArea.transform, "Placeholder");
            StretchFull(phGo);
            var phTmp = phGo.AddComponent<TextMeshProUGUI>();
            phTmp.font = font;
            phTmp.text = placeholder;
            phTmp.fontSize = fontSize;
            phTmp.color = MutedGray;
            phTmp.alignment = TextAlignmentOptions.MidlineLeft;

            var txtGo = CreateChild(textArea.transform, "Text");
            StretchFull(txtGo);
            var txtTmp = txtGo.AddComponent<TextMeshProUGUI>();
            txtTmp.font = font;
            txtTmp.fontSize = fontSize;
            txtTmp.color = textColor;
            txtTmp.alignment = TextAlignmentOptions.MidlineLeft;

            var input = box.AddComponent<TMP_InputField>();
            input.textViewport = textArea.GetComponent<RectTransform>();
            input.textComponent = txtTmp;
            input.placeholder = phTmp;
            input.contentType = contentType;
            input.pointSize = fontSize;
            return input;
        }

        private static (Button, TMP_Text) CreatePillButton(
            Transform parent,
            string name,
            Sprite sprite,
            Color bgColor,
            string label,
            Color textColor,
            TMP_FontAsset font,
            float fontSize,
            float height,
            float fixedWidth = -1f)
        {
            var go = CreateChild(parent, name);
            AddLayoutElement(go, fixedWidth, height);
            var img = go.AddComponent<Image>();
            img.sprite = sprite;
            img.type = Image.Type.Sliced;
            img.color = bgColor;
            var btn = go.AddComponent<Button>();

            var txt = AddAutoText(go.transform, "Label", label, font, fontSize, textColor, TextAlignmentOptions.Center);
            StretchFull(txt.gameObject, 24f, 8f);
            return (btn, txt);
        }

        private static (Button, TMP_Text) CreateOutlinedPillButton(
            Transform parent,
            string name,
            Sprite outlineSprite,
            Sprite fillSprite,
            Color borderColor,
            string label,
            Color textColor,
            TMP_FontAsset font,
            float fontSize,
            float height,
            float fixedWidth = -1f)
        {
            var go = CreateChild(parent, name);
            AddLayoutElement(go, fixedWidth, height);
            var bg = go.AddComponent<Image>();
            bg.sprite = fillSprite;
            bg.type = Image.Type.Sliced;
            bg.color = Color.white;
            var btn = go.AddComponent<Button>();

            var borderGo = CreateChild(go.transform, "Border");
            StretchFull(borderGo);
            var borderImg = borderGo.AddComponent<Image>();
            borderImg.sprite = outlineSprite;
            borderImg.type = Image.Type.Sliced;
            borderImg.color = borderColor;
            borderImg.raycastTarget = false;

            var txt = AddAutoText(go.transform, "Label", label, font, fontSize, textColor, TextAlignmentOptions.Center);
            StretchFull(txt.gameObject, 24f, 8f);
            return (btn, txt);
        }

        private static Button CreateAutoWidthTextButton(Transform parent, string label, TMP_FontAsset font, float fontSize, Color color)
        {
            var go = CreateChild(parent, "TextBtn_" + label);
            var txt = go.AddComponent<TextMeshProUGUI>();
            txt.font = font;
            txt.text = label;
            txt.fontSize = fontSize;
            txt.color = color;
            txt.alignment = TextAlignmentOptions.Center;
            txt.textWrappingMode = TextWrappingModes.NoWrap;
            var fitter = go.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            return go.AddComponent<Button>();
        }

        private static (Button, Image, TMP_Text) CreateSegmentTab(Transform parent, Sprite pillSprite, string label, TMP_FontAsset font)
        {
            var go = CreateChild(parent, "Tab_" + label);
            var bg = go.AddComponent<Image>();
            bg.sprite = pillSprite;
            bg.type = Image.Type.Sliced;
            bg.color = Color.white;
            var btn = go.AddComponent<Button>();

            var txt = AddAutoText(go.transform, "Label", label, font, 28f, DarkTeal, TextAlignmentOptions.Center);
            StretchFull(txt.gameObject, 10f, 6f);
            return (btn, bg, txt);
        }

        private static (Image, TMP_Text) CreateBadgePill(Transform parent, Sprite pillSprite, Color bgCol, string label, Color textCol, TMP_FontAsset font, float width, float height)
        {
            var go = CreateChild(parent, "Badge");
            AddLayoutElement(go, width, height);
            var bg = go.AddComponent<Image>();
            bg.sprite = pillSprite;
            bg.type = Image.Type.Sliced;
            bg.color = bgCol;

            var txt = AddAutoText(go.transform, "Text", label, font, 26f, textCol, TextAlignmentOptions.Center);
            StretchFull(txt.gameObject, 10f, 4f);
            return (bg, txt);
        }

        private static (GameObject, RoundedProgressBar, Image) CreateRoundedProgressBar(
            Transform parent,
            UiSprites sp,
            Color fillColor,
            float height,
            float previewValue)
        {
            var track = CreateChild(parent, "ProgressTrack");
            AddLayoutElement(track, -1f, height);

            var trackImg = track.AddComponent<Image>();
            trackImg.sprite = sp.ProgressPill;
            trackImg.type = Image.Type.Sliced;
            trackImg.color = LightMintTrack;

            var mask = track.AddComponent<Mask>();
            mask.showMaskGraphic = true;

            var fillGo = CreateChild(track.transform, "Fill");
            StretchFull(fillGo);
            var fillImg = fillGo.AddComponent<Image>();
            fillImg.sprite = sp.ProgressPill;
            fillImg.type = Image.Type.Sliced;
            fillImg.color = fillColor;

            var bar = track.AddComponent<RoundedProgressBar>();
            bar.FillRect = fillGo.GetComponent<RectTransform>();
            bar.FillImage = fillImg;
            bar.SetProgress(previewValue);

            return (track, bar, fillImg);
        }

        private static Transform CreateScrollView(Transform parent, string name)
        {
            var scrollGo = CreateChild(parent, name);
            AddLayoutElement(scrollGo, -1f, -1f, flexibleHeight: 1f);
            var scroll = scrollGo.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Elastic;

            var viewport = CreateChild(scrollGo.transform, "Viewport");
            StretchFull(viewport);
            viewport.AddComponent<RectMask2D>();
            var vpImg = viewport.AddComponent<Image>();
            vpImg.color = new Color(1f, 1f, 1f, 0f);

            var content = CreateChild(viewport.transform, "Content");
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

        private static TMP_Text AddAutoText(
            Transform parent,
            string name,
            string text,
            TMP_FontAsset font,
            float size,
            Color color,
            TextAlignmentOptions align)
        {
            var go = CreateChild(parent, name);
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.font = font;
            tmp.text = text;
            tmp.fontSize = size;
            tmp.color = color;
            tmp.alignment = align;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            return tmp;
        }

        private static TMP_Text AddInlineText(
            Transform parent,
            string name,
            string text,
            TMP_FontAsset font,
            float size,
            Color color)
        {
            var go = CreateChild(parent, name);
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.font = font;
            tmp.text = text;
            tmp.fontSize = size;
            tmp.color = color;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            return tmp;
        }

        private static void AddSpacer(Transform parent, float height)
        {
            var go = CreateChild(parent, "Spacer");
            AddLayoutElement(go, -1f, height);
        }

        private static void AddFlexibleSpacer(Transform parent, float minHeight)
        {
            var go = CreateChild(parent, "FlexSpacer");
            AddLayoutElement(go, -1f, minHeight, flexibleHeight: 1f);
        }

        private static GameObject CreateChild(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go;
        }

        private static void StretchFull(GameObject go, float padX = 0f, float padY = 0f)
        {
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(padX, padY);
            rt.offsetMax = new Vector2(-padX, -padY);
        }

        private static void StretchFull(GameObject go, float pad) => StretchFull(go, pad, pad);

        private static void AddLayoutElement(GameObject go, float width, float height, float flexibleWidth = -1f, float flexibleHeight = -1f)
        {
            var le = go.GetComponent<LayoutElement>() ?? go.AddComponent<LayoutElement>();
            if (width >= 0f) le.preferredWidth = width;
            if (height >= 0f)
            {
                le.preferredHeight = height;
                if (flexibleHeight < 0f) le.flexibleHeight = 0f;
            }
            if (flexibleWidth >= 0f) le.flexibleWidth = flexibleWidth;
            if (flexibleHeight >= 0f) le.flexibleHeight = flexibleHeight;
        }

        private static Color Hex(string hex)
        {
            return ColorUtility.TryParseHtmlString(hex, out Color c) ? c : Color.white;
        }
    }
}
