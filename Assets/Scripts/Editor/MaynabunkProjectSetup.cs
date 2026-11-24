using System;
using System.Collections.Generic;
using System.IO;
using Maynabunk.Core;
using Maynabunk.Scenes;
using Maynabunk.UI;
using TMPro;
using Unity.CodeEditor;
using UnityEditor;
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
            public Sprite PillSolid;
            public Sprite PillOutline;
            public Sprite RectOutline;
            public Sprite Circle;
            public Sprite Underline;
            public Sprite DreamPlaceholder;
            public Sprite CheckIcon;
            public Sprite BackArrow;
            public Sprite UserIcon;
            public Sprite LockIcon;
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

            var buildScenes = new List<EditorBuildSettingsScene>();
            buildScenes.Add(BuildScene(MaynabunkScenes.Auth, MintBg, fonts, (safe, canvas) =>
            {
                var view = BuildAuthView(safe, sprites, fonts);
                var forgot = BuildForgotPasswordPopup(canvas, sprites, fonts);
                var popup = BuildPopupPanel(canvas, sprites, fonts);
                var ctrl = CreateController<AuthSceneController>("SceneController");
                ctrl.View = view;
                ctrl.ForgotPopup = forgot;
                ctrl.Popup = popup;
                ctrl.FallbackDreamSprite = sprites.DreamPlaceholder;
            }));

            buildScenes.Add(BuildScene(MaynabunkScenes.HomeHub, MintBg, fonts, (safe, canvas) =>
            {
                var view = BuildHomeHubView(safe, sprites, fonts);
                var popup = BuildPopupPanel(canvas, sprites, fonts);
                var ctrl = CreateController<HomeHubSceneController>("SceneController");
                ctrl.View = view;
                ctrl.Popup = popup;
                ctrl.FallbackDreamSprite = sprites.DreamPlaceholder;
            }));

            buildScenes.Add(BuildScene(MaynabunkScenes.PersonalList, MintBg, fonts, (safe, canvas) =>
            {
                var view = BuildPersonalListView(safe, sprites, fonts);
                var popup = BuildPopupPanel(canvas, sprites, fonts);
                var ctrl = CreateController<PersonalListSceneController>("SceneController");
                ctrl.View = view;
                ctrl.Popup = popup;
                ctrl.FallbackDreamSprite = sprites.DreamPlaceholder;
            }));

            buildScenes.Add(BuildScene(MaynabunkScenes.CreateDream, MintBg, fonts, (safe, canvas) =>
            {
                var view = BuildCreateDreamView(safe, sprites, fonts);
                var popup = BuildPopupPanel(canvas, sprites, fonts);
                var ctrl = CreateController<CreateDreamSceneController>("SceneController");
                ctrl.View = view;
                ctrl.Popup = popup;
                ctrl.FallbackDreamSprite = sprites.DreamPlaceholder;
            }));

            buildScenes.Add(BuildScene(MaynabunkScenes.PersonalDetail, MintBg, fonts, (safe, canvas) =>
            {
                var view = BuildPersonalDetailView(safe, sprites, fonts);
                var popup = BuildPopupPanel(canvas, sprites, fonts);
                var ctrl = CreateController<PersonalDetailSceneController>("SceneController");
                ctrl.View = view;
                ctrl.Popup = popup;
                ctrl.FallbackDreamSprite = sprites.DreamPlaceholder;
            }));

            buildScenes.Add(BuildScene(MaynabunkScenes.RecordPersonalDeposit, MintBg, fonts, (safe, canvas) =>
            {
                var view = BuildRecordPersonalDepositView(safe, sprites, fonts);
                var popup = BuildPopupPanel(canvas, sprites, fonts);
                var ctrl = CreateController<RecordPersonalDepositSceneController>("SceneController");
                ctrl.View = view;
                ctrl.Popup = popup;
                ctrl.FallbackDreamSprite = sprites.DreamPlaceholder;
            }));

            buildScenes.Add(BuildScene(MaynabunkScenes.GoalAchieved, Gold, fonts, (safe, canvas) =>
            {
                var view = BuildGoalAchievedView(safe, sprites, fonts);
                var popup = BuildPopupPanel(canvas, sprites, fonts);
                var ctrl = CreateController<GoalAchievedSceneController>("SceneController");
                ctrl.View = view;
                ctrl.Popup = popup;
                ctrl.FallbackDreamSprite = sprites.DreamPlaceholder;
            }));

            buildScenes.Add(BuildScene(MaynabunkScenes.SharedGroups, MintBg, fonts, (safe, canvas) =>
            {
                var view = BuildSharedGroupsView(safe, sprites, fonts);
                var popup = BuildPopupPanel(canvas, sprites, fonts);
                var ctrl = CreateController<SharedGroupsSceneController>("SceneController");
                ctrl.View = view;
                ctrl.Popup = popup;
                ctrl.FallbackDreamSprite = sprites.DreamPlaceholder;
            }));

            buildScenes.Add(BuildScene(MaynabunkScenes.CreateOrJoinGroup, MintBg, fonts, (safe, canvas) =>
            {
                var view = BuildCreateOrJoinGroupView(safe, sprites, fonts);
                var popup = BuildPopupPanel(canvas, sprites, fonts);
                var ctrl = CreateController<CreateOrJoinGroupSceneController>("SceneController");
                ctrl.View = view;
                ctrl.Popup = popup;
                ctrl.FallbackDreamSprite = sprites.DreamPlaceholder;
            }));

            buildScenes.Add(BuildScene(MaynabunkScenes.GroupDetail, MintBg, fonts, (safe, canvas) =>
            {
                var view = BuildGroupDetailView(safe, sprites, fonts);
                var popup = BuildPopupPanel(canvas, sprites, fonts);
                var ctrl = CreateController<GroupDetailSceneController>("SceneController");
                ctrl.View = view;
                ctrl.Popup = popup;
                ctrl.FallbackDreamSprite = sprites.DreamPlaceholder;
            }));

            buildScenes.Add(BuildScene(MaynabunkScenes.GroupDeposit, MintBg, fonts, (safe, canvas) =>
            {
                var view = BuildGroupDepositView(safe, sprites, fonts);
                var popup = BuildPopupPanel(canvas, sprites, fonts);
                var ctrl = CreateController<GroupDepositSceneController>("SceneController");
                ctrl.View = view;
                ctrl.Popup = popup;
                ctrl.FallbackDreamSprite = sprites.DreamPlaceholder;
            }));

            buildScenes.Add(BuildScene(MaynabunkScenes.ConfirmDeposits, MintBg, fonts, (safe, canvas) =>
            {
                var view = BuildConfirmDepositsView(safe, sprites, fonts);
                var popup = BuildPopupPanel(canvas, sprites, fonts);
                var ctrl = CreateController<ConfirmDepositsSceneController>("SceneController");
                ctrl.View = view;
                ctrl.Popup = popup;
                ctrl.FallbackDreamSprite = sprites.DreamPlaceholder;
            }));

            // Remove legacy single scenes if present
            DeleteSceneIfExists(ScenesDir + "/Main.unity");
            DeleteSceneIfExists(ScenesDir + "/SampleScene.unity");

            EditorBuildSettings.scenes = buildScenes.ToArray();

            // Open the entry scene (01_AuthScene)
            EditorSceneManager.OpenScene(ScenesDir + "/" + MaynabunkScenes.Auth + ".unity", OpenSceneMode.Single);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            SyncVisualStudioSolution();

            return $"Maynabunk 12-Scene Setup completed. BuildScenes={buildScenes.Count}";
        }

        public static void SyncVisualStudioSolution()
        {
            if (CodeEditor.CurrentEditor != null)
                CodeEditor.CurrentEditor.SyncAll();
        }

        private static void DeleteSceneIfExists(string path)
        {
            if (File.Exists(path))
                AssetDatabase.DeleteAsset(path);
        }

        private static EditorBuildSettingsScene BuildScene(
            string sceneName,
            Color bgColor,
            FontSet fonts,
            Action<Transform, Transform> populateScene)
        {
            Directory.CreateDirectory(ScenesDir);
            string fullPath = $"{ScenesDir}/{sceneName}.unity";
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera");
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = bgColor;
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(0f, 0f, -10f);

            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<InputSystemUIInputModule>();

            var canvasGo = new GameObject("Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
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

        // ==================== POP-UP PANELS ====================

        private static PopupPanel BuildPopupPanel(Transform canvasParent, UiSprites sp, FontSet fonts)
        {
            var overlay = CreateChild(canvasParent, "PopupPanel");
            StretchFull(overlay);
            var dim = overlay.AddComponent<Image>();
            dim.color = DimOverlay;

            var popup = overlay.AddComponent<PopupPanel>();
            popup.OverlayRoot = overlay;

            var centerWrap = CreateVerticalGroup(overlay.transform, "CenterWrap", 0f);
            StretchFull(centerWrap, 72f, 0f);
            var wrapLayout = centerWrap.GetComponent<VerticalLayoutGroup>();
            wrapLayout.childAlignment = TextAnchor.MiddleCenter;

            var card = CreateCardBox(centerWrap.transform, "PopupCard", sp.Card, Color.white, 36f, 32f);
            AddLayoutElement(card, -1f, -1f);
            var cv = card.AddComponent<VerticalLayoutGroup>();
            cv.padding = new RectOffset(36, 36, 32, 32);
            cv.spacing = 18f;
            cv.childControlWidth = true;
            cv.childControlHeight = false;
            cv.childForceExpandWidth = true;

            var fitter = card.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            popup.TitleText = AddText(card.transform, "Title", "Informasi", fonts.MontserratBold, 36f, FontStyles.Normal, DarkTeal, TextAlignmentOptions.Center, 48f);
            popup.MessageText = AddText(card.transform, "Message", "Pesan pop-up", fonts.PoppinsRegular, 28f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Center, 96f);

            var btnRow = CreateHorizontalRow(card.transform, "ButtonRow", 16f, TextAnchor.MiddleCenter);
            AddLayoutElement(btnRow, -1f, 92f);
            btnRow.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;

            (popup.CancelButton, popup.CancelButtonText) = CreateOutlinedPillButton(btnRow.transform, "CancelBtn", sp.PillOutline, DarkTeal, "Batal", DarkTeal, fonts.PoppinsBold, 28f, 88f);
            (popup.ConfirmButton, popup.ConfirmButtonText) = CreatePillButton(btnRow.transform, "ConfirmBtn", sp.PillSolid, Gold, "OK", Color.white, fonts.PoppinsBold, 28f, 88f);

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
            StretchFull(centerWrap, 72f, 0f);
            centerWrap.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;

            var card = CreateCardBox(centerWrap.transform, "ForgotCard", sp.Card, Color.white, 36f, 32f);
            AddLayoutElement(card, -1f, -1f);
            var cv = card.AddComponent<VerticalLayoutGroup>();
            cv.padding = new RectOffset(36, 36, 32, 32);
            cv.spacing = 16f;
            cv.childControlWidth = true;
            cv.childControlHeight = false;
            cv.childForceExpandWidth = true;
            var fitter = card.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            AddText(card.transform, "Title", "Reset Kata Sandi", fonts.MontserratBold, 36f, FontStyles.Normal, DarkTeal, TextAlignmentOptions.Center, 48f);
            AddText(card.transform, "Desc", "Masukkan email akunmu untuk menerima tautan pemulihan kata sandi.", fonts.PoppinsRegular, 26f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Center, 72f);
            popup.EmailInput = CreateOutlinedPillInput(card.transform, sp.PillOutline, MedTeal, fonts.PoppinsRegular, "nama@gmail.com", TMP_InputField.ContentType.EmailAddress, 90f);
            popup.ErrorText = AddText(card.transform, "ErrorText", "", fonts.PoppinsRegular, 24f, FontStyles.Normal, new Color(0.75f, 0.18f, 0.18f, 1f), TextAlignmentOptions.Center, 36f);

            var btnRow = CreateHorizontalRow(card.transform, "BtnRow", 16f, TextAnchor.MiddleCenter);
            AddLayoutElement(btnRow, -1f, 92f);
            btnRow.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;
            (popup.CancelButton, _) = CreateOutlinedPillButton(btnRow.transform, "CancelBtn", sp.PillOutline, DarkTeal, "Batal", DarkTeal, fonts.PoppinsBold, 28f, 88f);
            (popup.SendButton, _) = CreatePillButton(btnRow.transform, "SendBtn", sp.PillSolid, Gold, "Kirim", Color.white, fonts.PoppinsBold, 28f, 88f);

            overlay.SetActive(false);
            return popup;
        }

        // ==================== 12 VIEWS ====================

        // 1. AUTH VIEW
        private static AuthView BuildAuthView(Transform parent, UiSprites sp, FontSet fonts)
        {
            GameObject root = CreateScreenRoot(parent, "AuthView", MintBg);
            var view = root.AddComponent<AuthView>();

            Transform col = CreateCenteredColumn(root.transform, 72f, 52f, 20f);
            AddFlexibleSpacer(col, 20f);
            CreateLogoBadge(col, sp, fonts.MontserratExtraBold, 160f);
            AddText(col, "AppTitle", "MAYNABUNK", fonts.MontserratExtraBold, 62f, FontStyles.Normal, Gold, TextAlignmentOptions.Center, 76f);
            AddText(col, "AppTagline", "Menyisihkan Sampai Tercapai", fonts.PoppinsRegular, 28f, FontStyles.Normal, Gold, TextAlignmentOptions.Center, 40f);
            AddSpacer(col, 28f);

            view.HeadingText = AddText(col, "Heading", "Selamat Datang", fonts.MontserratBold, 42f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 54f);
            view.SubheadingText = AddText(col, "Subheading", "Masuk Untuk Lanjut Menabung Barang Impianmu.", fonts.PoppinsRegular, 28f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 76f);
            AddSpacer(col, 8f);

            var nameRow = CreateVerticalGroup(col, "DisplayNameRow", 10f);
            AddText(nameRow.transform, "NameLabel", "Nama Lengkap", fonts.PoppinsSemiBold, 26f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 36f);
            view.DisplayNameInput = CreateIconPillInput(nameRow.transform, sp, fonts.PoppinsRegular, sp.UserIcon, "Nama panggilanmu", false);
            view.DisplayNameRow = nameRow;
            nameRow.SetActive(false);

            AddText(col, "EmailLabel", "Email", fonts.PoppinsSemiBold, 26f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 36f);
            view.EmailInput = CreateIconPillInput(col.transform, sp, fonts.PoppinsRegular, sp.UserIcon, "nama@gmail.com", false);
            view.EmailInput.contentType = TMP_InputField.ContentType.EmailAddress;

            AddText(col, "PassLabel", "Password", fonts.PoppinsSemiBold, 26f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 36f);
            view.PasswordInput = CreateIconPillInput(col.transform, sp, fonts.PoppinsRegular, sp.LockIcon, "Masukkan Kata Sandi", true);

            var forgotRow = CreateHorizontalRow(col, "ForgotRow", 0f, TextAnchor.MiddleRight);
            AddLayoutElement(forgotRow, -1f, 44f);
            view.ForgotPasswordButton = CreateTextButton(forgotRow.transform, "Lupa kata sandi?", fonts.PoppinsSemiBold, 25f, Gold);

            AddSpacer(col, 8f);
            (view.SubmitButton, view.SubmitButtonText) = CreatePillButton(col, "SubmitButton", sp.PillSolid, Gold, "Masuk", Color.white, fonts.MontserratBold, 34f, 108f);

            view.StatusText = AddText(col, "StatusText", "", fonts.PoppinsRegular, 24f, FontStyles.Normal, DarkTeal, TextAlignmentOptions.Center, 54f);
            AddFlexibleSpacer(col, 20f);

            var bottomRow = CreateHorizontalRow(col, "ToggleRow", 8f, TextAnchor.MiddleCenter);
            AddLayoutElement(bottomRow, -1f, 52f);
            view.TogglePromptText = AddText(bottomRow.transform, "Prompt", "Belum punya akun?", fonts.PoppinsRegular, 26f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Right, 44f);
            view.ToggleActionText = AddText(bottomRow.transform, "Action", "Daftar", fonts.PoppinsBold, 26f, FontStyles.Normal, Gold, TextAlignmentOptions.Left, 44f);
            view.ToggleModeButton = bottomRow.AddComponent<Button>();

            return view;
        }

        // 2. HOME HUB VIEW
        private static HomeHubView BuildHomeHubView(Transform parent, UiSprites sp, FontSet fonts)
        {
            GameObject root = CreateScreenRoot(parent, "HomeHubView", MintBg);
            var view = root.AddComponent<HomeHubView>();

            Transform col = CreateCenteredColumn(root.transform, 72f, 56f, 22f);

            var topBar = CreateHorizontalRow(col, "TopBar", 0f, TextAnchor.MiddleRight);
            AddLayoutElement(topBar, -1f, 56f);
            view.LogoutButton = CreateTextButton(topBar.transform, "Keluar", fonts.PoppinsBold, 28f, MedTeal);

            AddSpacer(col, 24f);
            CreateLogoBadge(col, sp, fonts.MontserratExtraBold, 176f);
            AddSpacer(col, 28f);

            view.GreetingText = AddText(col, "Greeting", "Selamat Datang Penabung", fonts.MontserratBold, 44f, FontStyles.Normal, Gold, TextAlignmentOptions.Left, 64f);
            AddText(col, "Prompt", "Mau menabung apa hari ini?", fonts.PoppinsRegular, 28f, FontStyles.Normal, Gold, TextAlignmentOptions.Left, 44f);

            AddSpacer(col, 60f);
            (view.PersonalSavingsButton, _) = CreatePillButton(col, "BtnTabunganku", sp.PillSolid, Gold, "TABUNGANKU", DarkTeal, fonts.MontserratExtraBold, 40f, 208f);
            AddSpacer(col, 24f);
            (view.SharedSavingsButton, _) = CreatePillButton(col, "BtnTabunganBersama", sp.PillSolid, Gold, "TABUNGAN BERSAMA", DarkTeal, fonts.MontserratExtraBold, 40f, 208f);
            AddFlexibleSpacer(col, 32f);

            return view;
        }

        // 3. PERSONAL LIST VIEW
        private static PersonalListView BuildPersonalListView(Transform parent, UiSprites sp, FontSet fonts)
        {
            GameObject root = CreateScreenRoot(parent, "PersonalListView", MintBg);
            var view = root.AddComponent<PersonalListView>();

            Transform col = CreateCenteredColumn(root.transform, 48f, 36f, 22f);
            view.BackButton = CreateHeaderBar(col, sp, fonts.MontserratBold, "Daftar Tabungan", MedTeal);

            var tabBar = CreateCardBox(col, "SegmentedTabs", sp.PillSolid, LightMintTrack, 12f, 8f);
            AddLayoutElement(tabBar, -1f, 96f);
            var tabH = tabBar.AddComponent<HorizontalLayoutGroup>();
            tabH.padding = new RectOffset(10, 10, 8, 8);
            tabH.spacing = 8f;
            tabH.childControlWidth = true;
            tabH.childControlHeight = true;
            tabH.childForceExpandWidth = true;
            tabH.childForceExpandHeight = true;

            (view.TabAllButton, view.TabAllBg, view.TabAllText) = CreateSegmentTab(tabBar.transform, sp.PillSolid, "Semua", fonts.PoppinsSemiBold);
            (view.TabActiveButton, view.TabActiveBg, view.TabActiveText) = CreateSegmentTab(tabBar.transform, sp.PillSolid, "Sedang ditabung", fonts.PoppinsSemiBold);
            (view.TabAchievedButton, view.TabAchievedBg, view.TabAchievedText) = CreateSegmentTab(tabBar.transform, sp.PillSolid, "Tercapai", fonts.PoppinsSemiBold);

            Transform scrollContent = CreateScrollView(col, "ScrollGoals");
            view.ActiveSectionHeader = AddText(scrollContent, "ActiveHeader", "SEDANG DITABUNG", fonts.PoppinsBold, 26f, FontStyles.Normal, Gold, TextAlignmentOptions.Left, 38f);
            var activeListGo = CreateVerticalGroup(scrollContent, "ActiveList", 20f);
            view.ActiveListContainer = activeListGo.transform;

            view.AchievedSectionHeader = AddText(scrollContent, "AchievedHeader", "SUDAH TERCAPAI", fonts.PoppinsBold, 26f, FontStyles.Normal, Gold, TextAlignmentOptions.Left, 38f);
            var achievedListGo = CreateVerticalGroup(scrollContent, "AchievedList", 20f);
            view.AchievedListContainer = achievedListGo.transform;

            var emptyText = AddText(scrollContent, "EmptyState", "Belum ada target tabungan.\nTekan tombol di bawah untuk membuat impian pertamamu!", fonts.PoppinsRegular, 26f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Center, 120f);
            view.EmptyStateObject = emptyText.gameObject;

            view.CardTemplate = BuildPersonalGoalCardTemplate(scrollContent, sp, fonts);
            (view.AddTargetButton, _) = CreatePillButton(col, "AddTargetButton", sp.PillSolid, Gold, "Tambah Target Baru", Color.white, fonts.MontserratBold, 32f, 106f);

            return view;
        }

        private static PersonalGoalCardView BuildPersonalGoalCardTemplate(Transform parent, UiSprites sp, FontSet fonts)
        {
            var cardGo = CreateCardBox(parent, "PersonalGoalCardTemplate", sp.Card, Color.white, 24f, 22f);
            AddLayoutElement(cardGo, -1f, 220f);
            var card = cardGo.AddComponent<PersonalGoalCardView>();
            card.CardButton = cardGo.AddComponent<Button>();

            var h = cardGo.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(24, 24, 20, 20);
            h.spacing = 24f;
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = false;
            h.childForceExpandHeight = false;

            var thumbGo = CreateChild(cardGo.transform, "Thumb");
            AddLayoutElement(thumbGo, 152f, 152f);
            card.ThumbnailImage = thumbGo.AddComponent<Image>();
            card.ThumbnailImage.sprite = sp.DreamPlaceholder;
            card.ThumbnailImage.preserveAspect = true;

            var info = CreateVerticalGroup(cardGo.transform, "Info", 10f);
            AddLayoutElement(info, -1f, -1f, flexibleWidth: 1f);

            card.TitleText = AddText(info.transform, "Title", "[NAMA TABUNGAN]", fonts.MontserratBold, 30f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 42f);

            var (barContainer, barFill) = CreateProgressBar(info.transform, sp, Gold, 24f);
            card.ProgressBarContainer = barContainer;
            card.ProgressFillImage = barFill;

            card.StatsText = AddText(info.transform, "Stats", "Rp 0 / Rp 0 - 0%", fonts.PoppinsSemiBold, 24f, FontStyles.Normal, Gold, TextAlignmentOptions.Left, 36f);
            card.AchievedDateText = AddText(info.transform, "AchievedDate", "Tercapai dalam 1 hari", fonts.PoppinsRegular, 22f, FontStyles.Normal, Gold, TextAlignmentOptions.Left, 34f);

            return card;
        }

        // 4. CREATE DREAM VIEW
        private static CreateDreamView BuildCreateDreamView(Transform parent, UiSprites sp, FontSet fonts)
        {
            GameObject root = CreateScreenRoot(parent, "CreateDreamView", MintBg);
            var view = root.AddComponent<CreateDreamView>();

            Transform col = CreateCenteredColumn(root.transform, 56f, 40f, 20f);
            view.BackButton = CreateHeaderBar(col, sp, fonts.MontserratBold, "Apa Impianmu?", MedTeal);
            AddText(col, "Subtitle", "Foto dan harga akan tampil di halaman utama sebagai pengingat target.", fonts.PoppinsRegular, 26f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 76f);

            var imgCard = CreateCardBox(col, "UploadImageCard", sp.Card, Color.white, 24f, 24f);
            AddLayoutElement(imgCard, -1f, 440f);
            view.UploadImageButton = imgCard.AddComponent<Button>();

            var previewGo = CreateChild(imgCard.transform, "PreviewImage");
            StretchFull(previewGo, 18f);
            view.PreviewImage = previewGo.AddComponent<Image>();
            view.PreviewImage.preserveAspect = true;
            previewGo.SetActive(false);

            var placeholderGo = CreateVerticalGroup(imgCard.transform, "PlaceholderGroup", 16f);
            StretchFull(placeholderGo);
            var phLayout = placeholderGo.GetComponent<VerticalLayoutGroup>();
            phLayout.childAlignment = TextAnchor.MiddleCenter;
            phLayout.childForceExpandWidth = false;

            var iconGo = CreateChild(placeholderGo.transform, "DreamIcon");
            AddLayoutElement(iconGo, 192f, 144f);
            var iconImg = iconGo.AddComponent<Image>();
            iconImg.sprite = sp.DreamPlaceholder;
            iconImg.preserveAspect = true;

            view.ImageStatusText = AddText(placeholderGo.transform, "UploadLabel", "Unggah Gambar", fonts.MontserratBold, 30f, FontStyles.Normal, Gold, TextAlignmentOptions.Center, 44f);
            view.PlaceholderGroup = placeholderGo;

            AddSpacer(col, 8f);
            AddText(col, "LabelTitle", "Impianmu", fonts.PoppinsBold, 28f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 40f);
            view.TitleInput = CreatePillInput(col, sp.PillSolid, Color.white, fonts.PoppinsRegular, "Contoh : Liburan ke Jepang", TMP_InputField.ContentType.Standard);

            AddText(col, "LabelTarget", "Nominal Harga", fonts.PoppinsBold, 28f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 40f);
            view.TargetAmountInput = CreatePillInput(col, sp.PillSolid, Color.white, fonts.PoppinsRegular, "Rp. 5.000.000", TMP_InputField.ContentType.IntegerNumber);

            view.ErrorText = AddText(col, "ErrorText", "", fonts.PoppinsRegular, 24f, FontStyles.Normal, new Color(0.75f, 0.18f, 0.18f, 1f), TextAlignmentOptions.Center, 44f);
            AddSpacer(col, 10f);
            (view.StartSavingButton, _) = CreatePillButton(col, "StartSavingButton", sp.PillSolid, Gold, "Mulai Menabung", Color.white, fonts.MontserratBold, 32f, 108f);
            AddFlexibleSpacer(col, 24f);

            return view;
        }

        // 5. PERSONAL DETAIL VIEW
        private static PersonalDetailView BuildPersonalDetailView(Transform parent, UiSprites sp, FontSet fonts)
        {
            GameObject root = CreateScreenRoot(parent, "PersonalDetailView", MintBg);
            var view = root.AddComponent<PersonalDetailView>();

            Transform col = CreateCenteredColumn(root.transform, 48f, 36f, 18f);

            var topRow = CreateHorizontalRow(col, "TopRow", 12f, TextAnchor.MiddleLeft);
            AddLayoutElement(topRow, -1f, 76f);
            view.BackButton = CreateCircleBackButton(topRow.transform, sp);
            var brand = AddText(topRow.transform, "Brand", "MAYNABUNK", fonts.MontserratExtraBold, 42f, FontStyles.Normal, Gold, TextAlignmentOptions.Left, 64f);
            AddLayoutElement(brand.gameObject, -1f, 64f, flexibleWidth: 1f);
            view.DayCounterText = AddText(topRow.transform, "DayCounter", "Hari Ke-1", fonts.PoppinsSemiBold, 28f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Right, 48f);

            var imgCard = CreateCardBox(col, "DreamCard", sp.Card, Color.white, 16f, 16f);
            AddLayoutElement(imgCard, -1f, 390f);
            var dreamImgGo = CreateChild(imgCard.transform, "DreamImage");
            StretchFull(dreamImgGo, 16f);
            view.DreamImage = dreamImgGo.AddComponent<Image>();
            view.DreamImage.preserveAspect = true;
            dreamImgGo.SetActive(false);

            var ph = CreateVerticalGroup(imgCard.transform, "Placeholder", 12f);
            StretchFull(ph);
            ph.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;
            ph.GetComponent<VerticalLayoutGroup>().childForceExpandWidth = false;
            var phImgGo = CreateChild(ph.transform, "PhIcon");
            AddLayoutElement(phImgGo, 192f, 144f);
            phImgGo.AddComponent<Image>().sprite = sp.DreamPlaceholder;
            AddText(ph.transform, "PhLabel", "Gambar Impian", fonts.MontserratBold, 30f, FontStyles.Normal, Gold, TextAlignmentOptions.Center, 44f);
            view.PlaceholderGroup = ph;

            view.GoalTitleText = AddText(col, "GoalTitle", "[Nama Barang]", fonts.MontserratBold, 44f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 58f);
            view.CollectedSummaryText = AddText(col, "Summary", "Terkumpul Rp 0 dari Rp 0", fonts.PoppinsRegular, 26f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 40f);

            var (_, fill) = CreateProgressBar(col, sp, Gold, 28f);
            view.ProgressFillImage = fill;

            var statRow = CreateHorizontalRow(col, "StatRow", 12f, TextAnchor.MiddleLeft);
            AddLayoutElement(statRow, -1f, 44f);
            view.PercentText = AddText(statRow.transform, "Percent", "0% tercapai", fonts.PoppinsBold, 26f, FontStyles.Normal, Gold, TextAlignmentOptions.Left, 40f);
            AddLayoutElement(view.PercentText.gameObject, -1f, 40f, flexibleWidth: 1f);
            view.RemainingText = AddText(statRow.transform, "Remaining", "Sisa Rp 0", fonts.PoppinsRegular, 26f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Right, 40f);

            (view.RecordTodayButton, _) = CreatePillButton(col, "RecordTodayButton", sp.PillSolid, Gold, "Catat Tabungan Hari ini", Color.white, fonts.MontserratBold, 32f, 108f);

            AddText(col, "HistoryHeader", "Riwayat Tabungan", fonts.MontserratBold, 32f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 46f);

            Transform scrollContent = CreateScrollView(col, "HistoryScroll");
            view.HistoryListContainer = scrollContent;
            var emptyTxt = AddText(scrollContent, "EmptyHistory", "Belum ada riwayat setoran.", fonts.PoppinsRegular, 26f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Center, 64f);
            view.EmptyHistoryObject = emptyTxt.gameObject;

            var rowGo = CreateCardBox(scrollContent, "DepositItemTemplate", sp.PillSolid, Color.white, 28f, 14f);
            AddLayoutElement(rowGo, -1f, 88f);
            var h = rowGo.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(28, 28, 12, 12);
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = true;
            var depItem = rowGo.AddComponent<PersonalDepositItemView>();
            depItem.DateText = AddText(rowGo.transform, "Date", "24 Nov 2026", fonts.PoppinsRegular, 26f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 44f);
            depItem.AmountText = AddText(rowGo.transform, "Amount", "+Rp 50.000", fonts.PoppinsBold, 26f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Right, 44f);
            view.HistoryItemTemplate = depItem;

            return view;
        }

        // 6. RECORD PERSONAL DEPOSIT VIEW
        private static RecordPersonalDepositView BuildRecordPersonalDepositView(Transform parent, UiSprites sp, FontSet fonts)
        {
            GameObject root = CreateScreenRoot(parent, "RecordPersonalDepositView", MintBg);
            var view = root.AddComponent<RecordPersonalDepositView>();

            Transform col = CreateCenteredColumn(root.transform, 52f, 40f, 24f);
            view.BackButton = CreateHeaderBar(col, sp, fonts.MontserratBold, "Catat tabungan hari ini", MedTeal);
            AddText(col, "Sub", "Cukup masukkan uang yang berhasil kamu sisihkan hari ini.", fonts.PoppinsRegular, 26f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 72f);

            var amountCard = CreateCardBox(col, "AmountCard", sp.Card, Color.white, 32f, 28f);
            AddLayoutElement(amountCard, -1f, 410f);
            var cardV = amountCard.AddComponent<VerticalLayoutGroup>();
            cardV.padding = new RectOffset(32, 32, 26, 26);
            cardV.spacing = 18f;
            cardV.childControlWidth = true;
            cardV.childControlHeight = false;
            cardV.childForceExpandWidth = true;

            AddText(amountCard.transform, "Label", "Jumlah ditabung", fonts.PoppinsRegular, 26f, FontStyles.Normal, MutedGray, TextAlignmentOptions.Left, 40f);
            view.AmountInput = CreateBigRupiahInput(amountCard.transform, sp, fonts);

            var chipsRow = CreateHorizontalRow(amountCard.transform, "ChipsRow", 16f, TextAnchor.MiddleCenter);
            AddLayoutElement(chipsRow, -1f, 84f);
            chipsRow.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;

            (view.Chip1Button, view.Chip1Text) = CreatePillButton(chipsRow.transform, "Chip1", sp.PillSolid, LightMintTrack, "Rp 10.000", MedTeal, fonts.PoppinsSemiBold, 24f, 76f);
            (view.Chip2Button, view.Chip2Text) = CreatePillButton(chipsRow.transform, "Chip2", sp.PillSolid, LightMintTrack, "Rp 25.000", MedTeal, fonts.PoppinsSemiBold, 24f, 76f);
            (view.Chip3Button, view.Chip3Text) = CreatePillButton(chipsRow.transform, "Chip3", sp.PillSolid, LightMintTrack, "Rp 50.000", MedTeal, fonts.PoppinsSemiBold, 24f, 76f);

            var dateCard = CreateCardBox(col, "DateRow", sp.PillSolid, Color.white, 32f, 16f);
            AddLayoutElement(dateCard, -1f, 88f);
            var dh = dateCard.AddComponent<HorizontalLayoutGroup>();
            dh.padding = new RectOffset(32, 32, 16, 16);
            dh.childControlWidth = true;
            dh.childControlHeight = true;
            dh.childForceExpandWidth = true;
            AddText(dateCard.transform, "DateLabel", "Tanggal", fonts.PoppinsRegular, 26f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 44f);
            view.DateValueText = AddText(dateCard.transform, "DateVal", "Hari ini", fonts.PoppinsBold, 26f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Right, 44f);

            var previewCard = CreateCardBox(col, "PreviewBox", sp.Card, LightMintTrack, 28f, 22f);
            AddLayoutElement(previewCard, -1f, 130f);
            var pv = previewCard.AddComponent<VerticalLayoutGroup>();
            pv.padding = new RectOffset(28, 28, 20, 20);
            pv.childControlWidth = true;
            pv.childControlHeight = true;
            view.RemainingPreviewText = AddText(previewCard.transform, "PreviewText", "Setelah ini, sisa target menjadi Rp 0.", fonts.PoppinsRegular, 26f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 80f);

            view.ErrorText = AddText(col, "ErrorText", "", fonts.PoppinsRegular, 24f, FontStyles.Normal, new Color(0.75f, 0.18f, 0.18f, 1f), TextAlignmentOptions.Center, 40f);
            AddFlexibleSpacer(col, 24f);
            (view.SaveButton, _) = CreatePillButton(col, "SaveButton", sp.PillSolid, Gold, "Simpan", Color.white, fonts.MontserratBold, 32f, 108f);
            AddSpacer(col, 24f);

            return view;
        }

        // 7. GOAL ACHIEVED VIEW
        private static GoalAchievedView BuildGoalAchievedView(Transform parent, UiSprites sp, FontSet fonts)
        {
            GameObject root = CreateScreenRoot(parent, "GoalAchievedView", Gold);
            var view = root.AddComponent<GoalAchievedView>();

            Transform col = CreateCenteredColumn(root.transform, 56f, 64f, 22f);

            var circleGo = CreateChild(col, "CheckCircle");
            AddLayoutElement(circleGo, 230f, 230f);
            var circleImg = circleGo.AddComponent<Image>();
            circleImg.sprite = sp.Circle;
            circleImg.color = Color.white;
            var checkGo = CreateChild(circleGo.transform, "CheckMark");
            StretchFull(checkGo, 46f);
            var checkImg = checkGo.AddComponent<Image>();
            checkImg.sprite = sp.CheckIcon;
            checkImg.preserveAspect = true;

            AddText(col, "Title", "Target Tercapai", fonts.MontserratExtraBold, 50f, FontStyles.Normal, Color.white, TextAlignmentOptions.Center, 64f);
            AddText(col, "Sub", "Kamu disiplin menabung sampai barang impianmu terbeli. Hebat!", fonts.PoppinsRegular, 26f, FontStyles.Normal, Color.white, TextAlignmentOptions.Center, 76f);

            var card = CreateCardBox(col, "SummaryCard", sp.Card, Color.white, 32f, 28f);
            AddLayoutElement(card, -1f, 620f);
            var cv = card.AddComponent<VerticalLayoutGroup>();
            cv.padding = new RectOffset(32, 32, 28, 28);
            cv.spacing = 14f;
            cv.childControlWidth = true;
            cv.childControlHeight = false;
            cv.childForceExpandWidth = true;

            var imgBox = CreateCardBox(card.transform, "ImageBox", sp.Card, SoftCardMint, 12f, 12f);
            AddLayoutElement(imgBox, -1f, 340f);
            var dreamImgGo = CreateChild(imgBox.transform, "DreamImage");
            StretchFull(dreamImgGo, 12f);
            view.DreamImage = dreamImgGo.AddComponent<Image>();
            view.DreamImage.preserveAspect = true;
            dreamImgGo.SetActive(false);

            view.PlaceholderImageLabel = AddText(imgBox.transform, "PlaceholderLabel", "Gambar Impian", fonts.MontserratBold, 30f, FontStyles.Normal, Gold, TextAlignmentOptions.Center, 310f);
            StretchFull(view.PlaceholderImageLabel.gameObject);

            view.GoalTitleText = AddText(card.transform, "GoalTitle", "[NAMA BARANG]", fonts.MontserratBold, 32f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 48f);

            var row1 = CreateHorizontalRow(card.transform, "TotalRow", 10f, TextAnchor.MiddleLeft);
            AddLayoutElement(row1, -1f, 44f);
            row1.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;
            AddText(row1.transform, "L1", "Total terkumpul", fonts.PoppinsRegular, 25f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 40f);
            view.TotalCollectedText = AddText(row1.transform, "V1", "Rp 0", fonts.PoppinsBold, 26f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Right, 40f);

            var row2 = CreateHorizontalRow(card.transform, "DaysRow", 10f, TextAnchor.MiddleLeft);
            AddLayoutElement(row2, -1f, 44f);
            row2.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;
            AddText(row2.transform, "L2", "Lama Menabung", fonts.PoppinsRegular, 25f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 40f);
            view.DurationDaysText = AddText(row2.transform, "V2", "1 hari", fonts.PoppinsBold, 26f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Right, 40f);

            AddFlexibleSpacer(col, 24f);
            (view.CreateNewTargetButton, _) = CreatePillButton(col, "NewTargetBtn", sp.PillSolid, Color.white, "Buat Target Baru", Gold, fonts.MontserratBold, 32f, 108f);
            view.BackToListButton = CreateTextButton(col, "Lihat Daftar Tabungan", fonts.PoppinsSemiBold, 26f, Color.white);

            return view;
        }

        // 8. SHARED GROUPS VIEW
        private static SharedGroupsView BuildSharedGroupsView(Transform parent, UiSprites sp, FontSet fonts)
        {
            GameObject root = CreateScreenRoot(parent, "SharedGroupsView", MintBg);
            var view = root.AddComponent<SharedGroupsView>();

            Transform col = CreateCenteredColumn(root.transform, 48f, 36f, 22f);
            view.BackButton = CreateHeaderBar(col, sp, fonts.MontserratBold, "Tabungan Bersama", DarkTeal);

            var btnRow = CreateHorizontalRow(col, "ActionRow", 20f, TextAnchor.MiddleCenter);
            AddLayoutElement(btnRow, -1f, 108f);
            btnRow.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;

            (view.CreateGroupButton, _) = CreatePillButton(btnRow.transform, "BtnBuatGrup", sp.PillSolid, Gold, "Buat Grup", Color.white, fonts.MontserratBold, 30f, 102f);
            (view.JoinGroupButton, _) = CreateOutlinedPillButton(btnRow.transform, "BtnGabungGrup", sp.PillOutline, DarkTeal, "Gabung Grup", DarkTeal, fonts.MontserratBold, 30f, 102f);

            Transform scrollContent = CreateScrollView(col, "GroupsScroll");
            view.GroupsContainer = scrollContent;
            var emptyTxt = AddText(scrollContent, "EmptyGroups", "Belum tergabung di grup tabungan.\nBuat grup baru atau masukkan kode undangan!", fonts.PoppinsRegular, 26f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Center, 120f);
            view.EmptyStateObject = emptyTxt.gameObject;

            view.GroupCardTemplate = BuildGroupCardTemplate(scrollContent, sp, fonts);
            return view;
        }

        private static GroupCardView BuildGroupCardTemplate(Transform parent, UiSprites sp, FontSet fonts)
        {
            var cardGo = CreateCardBox(parent, "GroupCardTemplate", sp.Card, Color.white, 28f, 24f);
            AddLayoutElement(cardGo, -1f, 260f);
            var card = cardGo.AddComponent<GroupCardView>();
            card.CardButton = cardGo.AddComponent<Button>();

            var v = cardGo.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(28, 28, 24, 24);
            v.spacing = 12f;
            v.childControlWidth = true;
            v.childControlHeight = false;
            v.childForceExpandWidth = true;

            var top = CreateHorizontalRow(cardGo.transform, "Top", 12f, TextAnchor.MiddleLeft);
            AddLayoutElement(top, -1f, 48f);
            card.GroupNameText = AddText(top.transform, "GroupName", "[NAMA GRUP]", fonts.MontserratBold, 32f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 44f);
            AddLayoutElement(card.GroupNameText.gameObject, -1f, 44f, flexibleWidth: 1f);
            (card.RoleBadgeBg, card.RoleBadgeText) = CreateBadgePill(top.transform, sp.PillSolid, Gold, "Admin", Color.white, fonts.PoppinsSemiBold, 160f, 44f);

            card.MetaText = AddText(cardGo.transform, "Meta", "1 anggota - tenggat -", fonts.PoppinsRegular, 24f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 36f);
            var (_, fill) = CreateProgressBar(cardGo.transform, sp, DarkTeal, 26f);
            card.ProgressFillImage = fill;

            var bot = CreateHorizontalRow(cardGo.transform, "Bottom", 10f, TextAnchor.MiddleLeft);
            AddLayoutElement(bot, -1f, 40f);
            card.ProgressSummaryText = AddText(bot.transform, "Summary", "Rp 0 dari Rp 0", fonts.PoppinsRegular, 24f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 36f);
            AddLayoutElement(card.ProgressSummaryText.gameObject, -1f, 36f, flexibleWidth: 1f);
            card.PercentText = AddText(bot.transform, "Percent", "0%", fonts.PoppinsBold, 26f, FontStyles.Normal, DarkTeal, TextAlignmentOptions.Right, 36f);

            return card;
        }

        // 9. CREATE OR JOIN GROUP VIEW
        private static CreateOrJoinGroupView BuildCreateOrJoinGroupView(Transform parent, UiSprites sp, FontSet fonts)
        {
            GameObject root = CreateScreenRoot(parent, "CreateOrJoinGroupView", MintBg);
            var view = root.AddComponent<CreateOrJoinGroupView>();

            Transform col = CreateCenteredColumn(root.transform, 48f, 36f, 22f);
            view.BackButton = CreateHeaderBar(col, sp, fonts.MontserratBold, "Buat atau Gabung", MedTeal);

            Transform scrollContent = CreateScrollView(col, "ScrollBody");

            var createCard = CreateCardBox(scrollContent, "CreateGroupCard", sp.Card, Color.white, 30f, 26f);
            AddLayoutElement(createCard, -1f, 670f);
            var cv = createCard.AddComponent<VerticalLayoutGroup>();
            cv.padding = new RectOffset(30, 30, 26, 26);
            cv.spacing = 12f;
            cv.childControlWidth = true;
            cv.childControlHeight = false;
            cv.childForceExpandWidth = true;

            AddText(createCard.transform, "H1", "Buat grup baru", fonts.MontserratBold, 32f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 44f);
            AddText(createCard.transform, "L1", "Nama grup", fonts.PoppinsSemiBold, 25f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 36f);
            view.GroupNameInput = CreateOutlinedPillInput(createCard.transform, sp.PillOutline, MedTeal, fonts.PoppinsRegular, "Contoh: Liburan Bali", TMP_InputField.ContentType.Standard);

            AddText(createCard.transform, "L2", "Target jumlah", fonts.PoppinsSemiBold, 25f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 36f);
            view.TargetAmountInput = CreateOutlinedPillInput(createCard.transform, sp.PillOutline, MedTeal, fonts.PoppinsRegular, "Rp 5.000.000", TMP_InputField.ContentType.IntegerNumber);

            AddText(createCard.transform, "L3", "Deadline", fonts.PoppinsSemiBold, 25f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 36f);
            view.DeadlineInput = CreateOutlinedPillInput(createCard.transform, sp.PillOutline, MedTeal, fonts.PoppinsRegular, "31/12/2026", TMP_InputField.ContentType.Standard);

            AddSpacer(createCard.transform, 6f);
            (view.CreateGroupButton, _) = CreatePillButton(createCard.transform, "BtnBuat", sp.PillSolid, Gold, "Buat Grup", Color.white, fonts.MontserratBold, 30f, 100f);

            var joinCard = CreateCardBox(scrollContent, "JoinGroupCard", sp.Card, Color.white, 30f, 26f);
            AddLayoutElement(joinCard, -1f, 360f);
            var jv = joinCard.AddComponent<VerticalLayoutGroup>();
            jv.padding = new RectOffset(30, 30, 26, 26);
            jv.spacing = 12f;
            jv.childControlWidth = true;
            jv.childControlHeight = false;
            jv.childForceExpandWidth = true;

            AddText(joinCard.transform, "H2", "Punya kode undangan?", fonts.MontserratBold, 30f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 44f);
            AddText(joinCard.transform, "L4", "Kode undangan", fonts.PoppinsRegular, 25f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 36f);
            view.InviteCodeInput = CreateOutlinedPillInput(joinCard.transform, sp.PillOutline, MedTeal, fonts.PoppinsRegular, "Masukkan kode...", TMP_InputField.ContentType.Standard);
            (view.JoinGroupButton, _) = CreatePillButton(joinCard.transform, "BtnGabung", sp.PillSolid, Gold, "Gabung", Color.white, fonts.MontserratBold, 30f, 96f);

            view.StatusText = AddText(col, "StatusText", "", fonts.PoppinsRegular, 24f, FontStyles.Normal, DarkTeal, TextAlignmentOptions.Center, 44f);
            return view;
        }

        // 10. GROUP DETAIL VIEW
        private static GroupDetailView BuildGroupDetailView(Transform parent, UiSprites sp, FontSet fonts)
        {
            GameObject root = CreateScreenRoot(parent, "GroupDetailView", MintBg);
            var view = root.AddComponent<GroupDetailView>();

            Transform col = CreateCenteredColumn(root.transform, 48f, 32f, 18f);

            var topRow = CreateHorizontalRow(col, "TopRow", 14f, TextAnchor.MiddleLeft);
            AddLayoutElement(topRow, -1f, 76f);
            view.BackButton = CreateCircleBackButton(topRow.transform, sp);
            view.GroupTitleText = AddText(topRow.transform, "GroupTitle", "[NAMA GRUP]", fonts.MontserratBold, 38f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 56f);
            AddLayoutElement(view.GroupTitleText.gameObject, -1f, 56f, flexibleWidth: 1f);
            (view.RoleBadgeBg, view.RoleBadgeText) = CreateBadgePill(topRow.transform, sp.PillSolid, Gold, "Admin", Color.white, fonts.PoppinsSemiBold, 160f, 48f);

            var progCard = CreateCardBox(col, "ProgressCard", sp.Card, Color.white, 28f, 24f);
            AddLayoutElement(progCard, -1f, 220f);
            var pv = progCard.AddComponent<VerticalLayoutGroup>();
            pv.padding = new RectOffset(28, 28, 24, 24);
            pv.spacing = 14f;
            pv.childControlWidth = true;
            pv.childControlHeight = false;
            pv.childForceExpandWidth = true;

            view.CollectedSummaryText = AddText(progCard.transform, "Summary", "Terkumpul Rp 0 dari Rp 0", fonts.PoppinsRegular, 26f, FontStyles.Normal, DarkTeal, TextAlignmentOptions.Left, 40f);
            var (_, fill) = CreateProgressBar(progCard.transform, sp, DarkTeal, 28f);
            view.ProgressFillImage = fill;
            view.PercentText = AddText(progCard.transform, "Percent", "0% Terkumpul", fonts.PoppinsBold, 26f, FontStyles.Normal, DarkTeal, TextAlignmentOptions.Left, 40f);

            var inviteRow = CreateHorizontalRow(col, "InviteRow", 16f, TextAnchor.MiddleLeft);
            AddLayoutElement(inviteRow, -1f, 92f);
            var inviteInfo = CreateVerticalGroup(inviteRow.transform, "InviteInfo", 2f);
            AddLayoutElement(inviteInfo, -1f, 88f, flexibleWidth: 1f);
            AddText(inviteInfo.transform, "Lbl", "Kode Undangan", fonts.PoppinsRegular, 23f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 32f);
            view.InviteCodeText = AddText(inviteInfo.transform, "Code", "MB1234", fonts.MontserratBold, 34f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 48f);
            (view.CopyCodeButton, view.CopyButtonText) = CreateOutlinedPillButton(inviteRow.transform, "BtnCopy", sp.PillOutline, DarkTeal, "SALIN", MedTeal, fonts.PoppinsBold, 26f, 76f, 260f);

            Transform scrollContent = CreateScrollView(col, "MembersScroll");
            view.MembersContainer = scrollContent;
            view.MemberCardTemplate = BuildGroupMemberCardTemplate(scrollContent, sp, fonts);

            (view.RecordDepositButton, _) = CreatePillButton(col, "BtnCatatSetoran", sp.PillSolid, Gold, "Catat Setoran Saya", Color.white, fonts.MontserratBold, 30f, 102f);
            (view.ConfirmDepositsButton, view.ConfirmDepositsButtonText) = CreateOutlinedPillButton(col, "BtnKonfirmasi", sp.PillOutline, DarkTeal, "Konfirmasi Setoran [0]", DarkTeal, fonts.MontserratBold, 30f, 102f);

            return view;
        }

        private static GroupMemberCardView BuildGroupMemberCardTemplate(Transform parent, UiSprites sp, FontSet fonts)
        {
            var cardGo = CreateCardBox(parent, "GroupMemberCardTemplate", sp.Card, Color.white, 24f, 18f);
            AddLayoutElement(cardGo, -1f, 160f);
            var card = cardGo.AddComponent<GroupMemberCardView>();

            var h = cardGo.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(24, 24, 18, 18);
            h.spacing = 20f;
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childControlWidth = true;
            h.childControlHeight = false;
            h.childForceExpandWidth = false;

            var avatarGo = CreateChild(cardGo.transform, "Avatar");
            AddLayoutElement(avatarGo, 104f, 104f);
            var avImg = avatarGo.AddComponent<Image>();
            avImg.sprite = sp.Circle;
            avImg.color = LightMintTrack;
            card.InitialsText = AddText(avatarGo.transform, "Initials", "MB", fonts.MontserratBold, 28f, FontStyles.Normal, DarkTeal, TextAlignmentOptions.Center, 104f);
            StretchFull(card.InitialsText.gameObject);

            var info = CreateVerticalGroup(cardGo.transform, "Info", 6f);
            AddLayoutElement(info, -1f, 96f, flexibleWidth: 1f);
            card.MemberNameText = AddText(info.transform, "Name", "[NAMA ANGGOTA]", fonts.MontserratBold, 28f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 42f);
            card.TotalText = AddText(info.transform, "Total", "Total Rp 0", fonts.PoppinsRegular, 24f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 36f);

            (card.StatusBadgeBg, card.StatusBadgeText) = CreateBadgePill(cardGo.transform, sp.PillSolid, Gold, "Dikonfirmasi", Color.white, fonts.PoppinsSemiBold, 220f, 52f);
            return card;
        }

        // 11. GROUP DEPOSIT VIEW
        private static GroupDepositView BuildGroupDepositView(Transform parent, UiSprites sp, FontSet fonts)
        {
            GameObject root = CreateScreenRoot(parent, "GroupDepositView", MintBg);
            var view = root.AddComponent<GroupDepositView>();

            Transform col = CreateCenteredColumn(root.transform, 48f, 36f, 22f);

            var topRow = CreateHorizontalRow(col, "TopRow", 14f, TextAnchor.MiddleLeft);
            AddLayoutElement(topRow, -1f, 76f);
            view.BackButton = CreateCircleBackButton(topRow.transform, sp);
            var hdr = AddText(topRow.transform, "Title", "Catat Setoran", fonts.MontserratBold, 38f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 56f);
            AddLayoutElement(hdr.gameObject, -1f, 56f, flexibleWidth: 1f);
            (view.RoleBadgeBg, view.RoleBadgeText) = CreateBadgePill(topRow.transform, sp.PillSolid, Gold, "Anggota", Color.white, fonts.PoppinsSemiBold, 176f, 48f);

            var groupBox = CreateCardBox(col, "GroupNameBox", sp.Card, Color.white, 28f, 22f);
            AddLayoutElement(groupBox, -1f, 120f);
            var gbv = groupBox.AddComponent<VerticalLayoutGroup>();
            gbv.padding = new RectOffset(28, 28, 22, 22);
            gbv.childControlWidth = true;
            gbv.childControlHeight = true;
            view.GroupNameText = AddText(groupBox.transform, "GroupName", "[NAMA GRUP]", fonts.MontserratBold, 38f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 72f);

            var amountCard = CreateCardBox(col, "AmountCard", sp.Card, Color.white, 30f, 24f);
            AddLayoutElement(amountCard, -1f, 270f);
            var av = amountCard.AddComponent<VerticalLayoutGroup>();
            av.padding = new RectOffset(30, 30, 24, 24);
            av.spacing = 14f;
            av.childControlWidth = true;
            av.childControlHeight = false;
            av.childForceExpandWidth = true;
            AddText(amountCard.transform, "Lbl", "Jumlah", fonts.PoppinsRegular, 26f, FontStyles.Normal, MutedGray, TextAlignmentOptions.Left, 38f);
            view.AmountInput = CreateBigRupiahInput(amountCard.transform, sp, fonts);

            var dateCard = CreateCardBox(col, "DateRow", sp.PillSolid, Color.white, 30f, 16f);
            AddLayoutElement(dateCard, -1f, 88f);
            var dh = dateCard.AddComponent<HorizontalLayoutGroup>();
            dh.padding = new RectOffset(30, 30, 16, 16);
            dh.childControlWidth = true;
            dh.childControlHeight = true;
            dh.childForceExpandWidth = true;
            AddText(dateCard.transform, "DateLbl", "Tanggal", fonts.PoppinsRegular, 26f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 44f);
            view.DateValueText = AddText(dateCard.transform, "DateVal", "Hari ini", fonts.PoppinsBold, 26f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Right, 44f);

            AddText(col, "NoteLabel", "Catatan (Opsional)", fonts.PoppinsRegular, 26f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 38f);
            view.NoteInput = CreateOutlinedPillInput(col, sp.RectOutline, MedTeal, fonts.PoppinsRegular, "Contoh : Transfer BCA", TMP_InputField.ContentType.Standard, 136f);

            var banner = CreateCardBox(col, "InfoBanner", sp.Card, WarmCream, 28f, 20f);
            AddLayoutElement(banner, -1f, 130f);
            var bv = banner.AddComponent<VerticalLayoutGroup>();
            bv.padding = new RectOffset(28, 28, 20, 20);
            bv.childControlWidth = true;
            bv.childControlHeight = true;
            view.InfoBannerText = AddText(banner.transform, "BannerText", "Setoran berstatus Menunggu sampai dikonfirmasi admin grup.", fonts.PoppinsRegular, 25f, FontStyles.Normal, Color.black, TextAlignmentOptions.Left, 86f);

            view.ErrorText = AddText(col, "ErrorText", "", fonts.PoppinsRegular, 24f, FontStyles.Normal, new Color(0.75f, 0.18f, 0.18f, 1f), TextAlignmentOptions.Center, 40f);
            AddFlexibleSpacer(col, 16f);
            (view.SubmitButton, _) = CreatePillButton(col, "SubmitBtn", sp.PillSolid, Gold, "Kirim Catatan Setoran", Color.white, fonts.MontserratBold, 30f, 104f);

            return view;
        }

        // 12. CONFIRM DEPOSITS VIEW
        private static ConfirmDepositsView BuildConfirmDepositsView(Transform parent, UiSprites sp, FontSet fonts)
        {
            GameObject root = CreateScreenRoot(parent, "ConfirmDepositsView", MintBg);
            var view = root.AddComponent<ConfirmDepositsView>();

            Transform col = CreateCenteredColumn(root.transform, 48f, 36f, 20f);
            view.BackButton = CreateHeaderBar(col, sp, fonts.MontserratBold, "Konfirmasi Setoran", MedTeal);
            view.GroupNameText = AddText(col, "GroupName", "[Nama Grup]", fonts.PoppinsSemiBold, 32f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 44f);
            view.StatusText = AddText(col, "StatusText", "", fonts.PoppinsRegular, 24f, FontStyles.Normal, DarkTeal, TextAlignmentOptions.Center, 40f);

            Transform scrollContent = CreateScrollView(col, "PendingScroll");
            view.PendingContainer = scrollContent;
            var emptyTxt = AddText(scrollContent, "EmptyPending", "Tidak ada setoran yang menunggu konfirmasi.", fonts.PoppinsRegular, 26f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Center, 120f);
            view.EmptyStateObject = emptyTxt.gameObject;

            view.PendingCardTemplate = BuildPendingDepositCardTemplate(scrollContent, sp, fonts);
            return view;
        }

        private static PendingDepositCardView BuildPendingDepositCardTemplate(Transform parent, UiSprites sp, FontSet fonts)
        {
            var cardGo = CreateCardBox(parent, "PendingCardTemplate", sp.Card, Color.white, 28f, 22f);
            AddLayoutElement(cardGo, -1f, 240f);
            var card = cardGo.AddComponent<PendingDepositCardView>();

            var v = cardGo.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(28, 28, 22, 22);
            v.spacing = 12f;
            v.childControlWidth = true;
            v.childControlHeight = false;
            v.childForceExpandWidth = true;

            card.MemberNameText = AddText(cardGo.transform, "MemberName", "[Nama Anggota]", fonts.MontserratBold, 32f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Left, 44f);
            card.NoteText = AddText(cardGo.transform, "Note", "Catatan", fonts.PoppinsRegular, 23f, FontStyles.Normal, MutedGray, TextAlignmentOptions.Left, 32f);
            card.AmountText = AddText(cardGo.transform, "Amount", "Rp 0", fonts.MontserratBold, 32f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Right, 44f);

            var btnRow = CreateHorizontalRow(cardGo.transform, "BtnRow", 20f, TextAnchor.MiddleCenter);
            AddLayoutElement(btnRow, -1f, 84f);
            btnRow.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;

            (card.RejectButton, _) = CreateOutlinedPillButton(btnRow.transform, "BtnTolak", sp.PillOutline, DarkTeal, "Tolak", MedTeal, fonts.PoppinsBold, 26f, 80f);
            (card.ConfirmButton, _) = CreatePillButton(btnRow.transform, "BtnKonfirmasi", sp.PillSolid, Gold, "Konfirmasi", Color.white, fonts.PoppinsBold, 26f, 80f);

            return card;
        }

        // ==================== SPRITE GENERATORS ====================

        private static UiSprites GenerateAllSprites()
        {
            Directory.CreateDirectory(SpriteDir);

            string cardPath = SpriteDir + "/CardRounded.png";
            string pillSolidPath = SpriteDir + "/PillSolid.png";
            string pillOutlinePath = SpriteDir + "/PillOutline.png";
            string rectOutlinePath = SpriteDir + "/RectOutline.png";
            string circlePath = SpriteDir + "/Circle.png";
            string underlinePath = SpriteDir + "/Underline.png";
            string dreamPath = SpriteDir + "/DreamPlaceholder.png";
            string checkPath = SpriteDir + "/CheckIcon.png";
            string backPath = SpriteDir + "/BackArrow.png";
            string userPath = SpriteDir + "/UserIcon.png";
            string lockPath = SpriteDir + "/LockIcon.png";

            SaveRoundedRectPng(cardPath, 96, 96, 26f, 0f, Color.white);
            SaveRoundedRectPng(pillSolidPath, 96, 96, 46f, 0f, Color.white);
            SaveRoundedRectPng(pillOutlinePath, 96, 96, 46f, 3.5f, Color.white);
            SaveRoundedRectPng(rectOutlinePath, 96, 96, 22f, 3f, Color.white);
            SaveCirclePng(circlePath, 128);
            SaveSolidPng(underlinePath, 8, 8, Color.white);
            SaveDreamIconPng(dreamPath, 192, 144);
            SaveCheckIconPng(checkPath, 128);
            SaveBackArrowPng(backPath, 64);
            SaveUserIconPng(userPath, 64);
            SaveLockIconPng(lockPath, 64);

            AssetDatabase.Refresh();

            return new UiSprites
            {
                Card = ConfigureSpriteImporter(cardPath, new Vector4(28, 28, 28, 28)),
                PillSolid = ConfigureSpriteImporter(pillSolidPath, new Vector4(47, 47, 47, 47)),
                PillOutline = ConfigureSpriteImporter(pillOutlinePath, new Vector4(47, 47, 47, 47)),
                RectOutline = ConfigureSpriteImporter(rectOutlinePath, new Vector4(24, 24, 24, 24)),
                Circle = ConfigureSpriteImporter(circlePath, Vector4.zero),
                Underline = ConfigureSpriteImporter(underlinePath, Vector4.zero),
                DreamPlaceholder = ConfigureSpriteImporter(dreamPath, Vector4.zero),
                CheckIcon = ConfigureSpriteImporter(checkPath, Vector4.zero),
                BackArrow = ConfigureSpriteImporter(backPath, Vector4.zero),
                UserIcon = ConfigureSpriteImporter(userPath, Vector4.zero),
                LockIcon = ConfigureSpriteImporter(lockPath, Vector4.zero)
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
            DrawThickLine(pixels, size, size, new Vector2(39, 16), new Vector2(22, 32), 5.5f, MedTeal);
            DrawThickLine(pixels, size, size, new Vector2(22, 32), new Vector2(39, 48), 5.5f, MedTeal);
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
            v.childControlHeight = false;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            return colGo.transform;
        }

        private static GameObject CreateVerticalGroup(Transform parent, string name, float spacing)
        {
            var go = CreateChild(parent, name);
            var v = go.AddComponent<VerticalLayoutGroup>();
            v.spacing = spacing;
            v.childControlWidth = true;
            v.childControlHeight = false;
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

        private static GameObject CreateCardBox(Transform parent, string name, Sprite bgSprite, Color color, float padX, float padY)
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
            var row = CreateHorizontalRow(parent, "HeaderBar", 18f, TextAnchor.MiddleLeft);
            AddLayoutElement(row, -1f, 80f);
            Button back = CreateCircleBackButton(row.transform, sp);
            TMP_Text txt = AddText(row.transform, "HeaderTitle", title, font, 42f, FontStyles.Normal, titleColor, TextAlignmentOptions.Left, 64f);
            AddLayoutElement(txt.gameObject, -1f, 64f, flexibleWidth: 1f);
            return back;
        }

        private static Button CreateCircleBackButton(Transform parent, UiSprites sp)
        {
            var btnGo = CreateChild(parent, "BackButton");
            AddLayoutElement(btnGo, 72f, 72f);
            var bg = btnGo.AddComponent<Image>();
            bg.sprite = sp.Circle;
            bg.color = Color.white;
            var btn = btnGo.AddComponent<Button>();

            var iconGo = CreateChild(btnGo.transform, "Arrow");
            StretchFull(iconGo, 12f);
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
            img.color = Gold;

            var txt = AddText(circle.transform, "MB", "MB", font, size * 0.46f, FontStyles.Normal, MedTeal, TextAlignmentOptions.Center, size);
            StretchFull(txt.gameObject);
        }

        private static TMP_InputField CreateIconPillInput(Transform parent, UiSprites sp, TMP_FontAsset font, Sprite icon, string placeholder, bool isPassword)
        {
            var row = CreateHorizontalRow(parent, "InputRow", 14f, TextAnchor.MiddleLeft);
            AddLayoutElement(row, -1f, 92f);

            var iconGo = CreateChild(row.transform, "Icon");
            AddLayoutElement(iconGo, 52f, 52f);
            var iconImg = iconGo.AddComponent<Image>();
            iconImg.sprite = icon;
            iconImg.preserveAspect = true;

            TMP_InputField field = CreatePillInput(row.transform, sp.PillSolid, Color.white, font, placeholder,
                isPassword ? TMP_InputField.ContentType.Password : TMP_InputField.ContentType.Standard);
            AddLayoutElement(field.gameObject, -1f, 92f, flexibleWidth: 1f);
            return field;
        }

        private static TMP_InputField CreatePillInput(Transform parent, Sprite bgSprite, Color bgColor, TMP_FontAsset font, string placeholder, TMP_InputField.ContentType contentType, float height = 92f)
        {
            var box = CreateChild(parent, "Input_" + placeholder);
            AddLayoutElement(box, -1f, height);
            var bg = box.AddComponent<Image>();
            bg.sprite = bgSprite;
            bg.type = Image.Type.Sliced;
            bg.color = bgColor;

            return AttachTmpInput(box, font, placeholder, contentType, 26f, InputText);
        }

        private static TMP_InputField CreateOutlinedPillInput(Transform parent, Sprite outlineSprite, Color borderColor, TMP_FontAsset font, string placeholder, TMP_InputField.ContentType contentType, float height = 88f)
        {
            var box = CreateChild(parent, "OutlinedInput");
            AddLayoutElement(box, -1f, height);

            var fillImg = box.AddComponent<Image>();
            fillImg.sprite = outlineSprite;
            fillImg.type = Image.Type.Sliced;
            fillImg.color = borderColor;

            return AttachTmpInput(box, font, placeholder, contentType, 26f, InputText);
        }

        private static TMP_InputField CreateBigRupiahInput(Transform parent, UiSprites sp, FontSet fonts)
        {
            var wrap = CreateVerticalGroup(parent, "RupiahInputWrap", 10f);
            AddLayoutElement(wrap, -1f, 128f);

            var row = CreateHorizontalRow(wrap.transform, "RupiahRow", 16f, TextAnchor.MiddleLeft);
            AddLayoutElement(row, -1f, 108f);

            var rp = AddText(row.transform, "RpPrefix", "Rp", fonts.MontserratBold, 70f, FontStyles.Normal, Gold, TextAlignmentOptions.Left, 96f);
            AddLayoutElement(rp.gameObject, 110f, 96f);

            var box = CreateChild(row.transform, "AmountField");
            AddLayoutElement(box, -1f, 96f, flexibleWidth: 1f);
            var transparent = box.AddComponent<Image>();
            transparent.color = new Color(1f, 1f, 1f, 0f);

            TMP_InputField field = AttachTmpInput(box, fonts.MontserratBold, "0", TMP_InputField.ContentType.IntegerNumber, 70f, MedTeal);

            var line = CreateChild(wrap.transform, "GoldUnderline");
            AddLayoutElement(line, -1f, 5f);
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
            Color textColor)
        {
            var textArea = CreateChild(box.transform, "Text Area");
            StretchFull(textArea, 28f, 12f);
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
            float height)
        {
            var go = CreateChild(parent, name);
            AddLayoutElement(go, -1f, height);
            var img = go.AddComponent<Image>();
            img.sprite = sprite;
            img.type = Image.Type.Sliced;
            img.color = bgColor;
            var btn = go.AddComponent<Button>();

            var txt = AddText(go.transform, "Label", label, font, fontSize, FontStyles.Normal, textColor, TextAlignmentOptions.Center, height);
            StretchFull(txt.gameObject, 18f, 6f);
            return (btn, txt);
        }

        private static (Button, TMP_Text) CreateOutlinedPillButton(
            Transform parent,
            string name,
            Sprite outlineSprite,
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
            var img = go.AddComponent<Image>();
            img.sprite = outlineSprite;
            img.type = Image.Type.Sliced;
            img.color = borderColor;
            var btn = go.AddComponent<Button>();

            var txt = AddText(go.transform, "Label", label, font, fontSize, FontStyles.Normal, textColor, TextAlignmentOptions.Center, height);
            StretchFull(txt.gameObject, 18f, 6f);
            return (btn, txt);
        }

        private static Button CreateTextButton(Transform parent, string label, TMP_FontAsset font, float fontSize, Color color)
        {
            var go = CreateChild(parent, "TextBtn_" + label);
            AddLayoutElement(go, -1f, 44f);
            var txt = go.AddComponent<TextMeshProUGUI>();
            txt.font = font;
            txt.text = label;
            txt.fontSize = fontSize;
            txt.color = color;
            txt.alignment = TextAlignmentOptions.Center;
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

            var txt = AddText(go.transform, "Label", label, font, 23f, FontStyles.Normal, DarkTeal, TextAlignmentOptions.Center, 72f);
            StretchFull(txt.gameObject, 8f, 4f);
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

            var txt = AddText(go.transform, "Text", label, font, 22f, FontStyles.Normal, textCol, TextAlignmentOptions.Center, height);
            StretchFull(txt.gameObject, 8f, 2f);
            return (bg, txt);
        }

        private static (GameObject, Image) CreateProgressBar(Transform parent, UiSprites sp, Color fillColor, float height)
        {
            var track = CreateChild(parent, "ProgressTrack");
            AddLayoutElement(track, -1f, height);
            var trackImg = track.AddComponent<Image>();
            trackImg.sprite = sp.PillSolid;
            trackImg.type = Image.Type.Sliced;
            trackImg.color = LightMintTrack;

            var fillGo = CreateChild(track.transform, "Fill");
            StretchFull(fillGo);
            var fillImg = fillGo.AddComponent<Image>();
            fillImg.sprite = sp.PillSolid;
            fillImg.type = Image.Type.Filled;
            fillImg.fillMethod = Image.FillMethod.Horizontal;
            fillImg.fillOrigin = (int)Image.OriginHorizontal.Left;
            fillImg.fillAmount = 0.4f;
            fillImg.color = fillColor;

            return (track, fillImg);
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
            v.spacing = 20f;
            v.padding = new RectOffset(0, 0, 8, 24);
            v.childControlWidth = true;
            v.childControlHeight = false;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;

            var fitter = content.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scroll.viewport = viewport.GetComponent<RectTransform>();
            scroll.content = rt;
            return content.transform;
        }

        private static TMP_Text AddText(
            Transform parent,
            string name,
            string text,
            TMP_FontAsset font,
            float size,
            FontStyles style,
            Color color,
            TextAlignmentOptions align,
            float height)
        {
            var go = CreateChild(parent, name);
            AddLayoutElement(go, -1f, height);
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.font = font;
            tmp.text = text;
            tmp.fontSize = size;
            tmp.fontStyle = style;
            tmp.color = color;
            tmp.alignment = align;
            tmp.textWrappingMode = TextWrappingModes.Normal;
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
            if (height >= 0f) le.preferredHeight = height;
            if (flexibleWidth >= 0f) le.flexibleWidth = flexibleWidth;
            if (flexibleHeight >= 0f) le.flexibleHeight = flexibleHeight;
        }

        private static Color Hex(string hex)
        {
            return ColorUtility.TryParseHtmlString(hex, out Color c) ? c : Color.white;
        }
    }
}
