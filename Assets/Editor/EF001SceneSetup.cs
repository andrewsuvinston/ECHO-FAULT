using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using EchoFault.CameraSystem;
using EchoFault.Player;
using EchoFault.Systems;

namespace EchoFault.Editor
{
    [InitializeOnLoad]
    public static class EF001SceneSetup
    {
        private const string MovementTestScenePath = "Assets/Scenes/TestLevels/MovementTest.unity";
        private const string MobileControlsPrefabPath = "Assets/UI/MobileControlsCanvas.prefab";

        static EF001SceneSetup()
        {
            EditorApplication.delayCall += EnsureV4Synced;
        }

        private static void EnsureV4Synced()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return;
            }

            string rightArrowGuid = AssetDatabase.AssetPathToGUID("Assets/Sprites/UI/ArrowRightBase.png");
            bool prefabMissingOrOld =
                !File.Exists(MobileControlsPrefabPath) ||
                string.IsNullOrEmpty(rightArrowGuid) ||
                !File.ReadAllText(MobileControlsPrefabPath).Contains(rightArrowGuid) ||
                !File.ReadAllText(MobileControlsPrefabPath).Contains("mainMenuButton");

            bool sceneMissingOrOld =
                !File.Exists(MovementTestScenePath) ||
                !File.ReadAllText(MovementTestScenePath).Contains("MobileControlsCanvas");

            if (!File.Exists("Assets/Prefabs/Player/Wanderer.prefab"))
            {
                BuildAll();
            }
            else if (prefabMissingOrOld || sceneMissingOrOld)
            {
                ForceRebuildMobileControlsV4();
            }
        }

        [MenuItem("ECHO-FAULT/Force Rebuild Mobile Controls V4")]
        public static void ForceRebuildMobileControlsV4()
        {
            ConfigureV4UISprites();
            AssetDatabase.Refresh();

            GameObject mobileControlsPrefab = CreateMobileControlsPrefab();
            UpdateMovementTestMobileControls(mobileControlsPrefab);
            ConfigureBuildSettings();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[EF-001] Force Rebuild Mobile Controls V4 completed: prefab and MovementTest.unity updated.");
        }

        [MenuItem("ECHO-FAULT/Setup EF-001 Scenes and Prefabs")]
        public static void BuildAll()
        {
            ConfigurePixelSprite("Assets/Sprites/WandererPlaceholder.png");
            ConfigurePixelSprite("Assets/Sprites/PlatformTile.png");
            ConfigureV4UISprites();
            AssetDatabase.Refresh();

            GameObject wandererPrefab = CreateWandererPrefab();
            GameObject platformPrefab = CreatePlatformPrefab();
            GameObject mobileControlsPrefab = CreateMobileControlsPrefab();

            CreateMovementTestScene(wandererPrefab, platformPrefab, mobileControlsPrefab);
            CreateMainScene();
            ConfigureBuildSettings();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[EF-001] Scene, V4 arrow UI prefab, and MovementTest integration completed.");
        }

        private static void ConfigureV4UISprites()
        {
            ConfigureUISprite("Assets/Sprites/UI/ArrowRightBase.png", Vector4.zero);
            ConfigureUISprite("Assets/Sprites/UI/ArrowRightBorder.png", Vector4.zero);
            ConfigureUISprite("Assets/Sprites/UI/ArrowRightGlow.png", Vector4.zero);
            ConfigureUISprite("Assets/Sprites/UI/ArrowLeftBase.png", Vector4.zero);
            ConfigureUISprite("Assets/Sprites/UI/ArrowLeftBorder.png", Vector4.zero);
            ConfigureUISprite("Assets/Sprites/UI/ArrowLeftGlow.png", Vector4.zero);
            ConfigureUISprite("Assets/Sprites/UI/ArrowUpBase.png", Vector4.zero);
            ConfigureUISprite("Assets/Sprites/UI/ArrowUpBorder.png", Vector4.zero);
            ConfigureUISprite("Assets/Sprites/UI/ArrowUpGlow.png", Vector4.zero);

            ConfigureUISprite("Assets/Sprites/UI/GlassRectBase.png", new Vector4(24f, 24f, 24f, 24f));
            ConfigureUISprite("Assets/Sprites/UI/GlassRectBorder.png", new Vector4(24f, 24f, 24f, 24f));
            ConfigureUISprite("Assets/Sprites/UI/GlassRectGlow.png", new Vector4(28f, 28f, 28f, 28f));
            ConfigureUISprite("Assets/Sprites/UI/GlassPanelRounded.png", new Vector4(36f, 36f, 36f, 36f));
        }

        internal static void ConfigurePixelSprite(string assetPath)
        {
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
            {
                Debug.LogError($"[EF-001] Could not find TextureImporter for {assetPath}");
                return;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 1f;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }

        private static void ConfigureUISprite(string assetPath, Vector4 border)
        {
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
            {
                Debug.LogWarning($"[EF-001] UI sprite not found at {assetPath}");
                return;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100f;
            importer.filterMode = FilterMode.Bilinear;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.spriteBorder = border;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }

        private static GameObject CreateWandererPrefab()
        {
            const string prefabPath = "Assets/Prefabs/Player/Wanderer.prefab";
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/WandererPlaceholder.png");

            GameObject go = new GameObject("Wanderer");
            go.tag = "Player";
            int playerLayer = LayerMask.NameToLayer("Player");
            if (playerLayer >= 0)
            {
                go.layer = playerLayer;
            }

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 10;

            Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.gravityScale = 0f;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            CapsuleCollider2D col = go.AddComponent<CapsuleCollider2D>();
            col.direction = CapsuleDirection2D.Vertical;
            col.size = new Vector2(12f, 24f);
            col.offset = Vector2.zero;

            PlayerController2D controller = go.AddComponent<PlayerController2D>();
            go.AddComponent<PlayerAudioFeedback>();
            SerializedObject so = new SerializedObject(controller);
            int groundLayer = LayerMask.NameToLayer("Ground");
            if (groundLayer >= 0)
            {
                so.FindProperty("groundLayer").intValue = 1 << groundLayer;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
            Object.DestroyImmediate(go);
            return prefab;
        }

        private static GameObject CreatePlatformPrefab()
        {
            const string prefabPath = "Assets/Prefabs/Environment/Platform.prefab";
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/PlatformTile.png");

            GameObject go = new GameObject("Platform");
            int groundLayer = LayerMask.NameToLayer("Ground");
            if (groundLayer >= 0)
            {
                go.layer = groundLayer;
            }

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 0;

            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(16f, 16f);

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
            Object.DestroyImmediate(go);
            return prefab;
        }

        private static GameObject CreateMobileControlsPrefab()
        {
            Sprite rightBase = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/ArrowRightBase.png");
            Sprite rightBorder = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/ArrowRightBorder.png");
            Sprite rightGlow = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/ArrowRightGlow.png");

            Sprite leftBase = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/ArrowLeftBase.png");
            Sprite leftBorder = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/ArrowLeftBorder.png");
            Sprite leftGlow = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/ArrowLeftGlow.png");

            Sprite upBase = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/ArrowUpBase.png");
            Sprite upBorder = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/ArrowUpBorder.png");
            Sprite upGlow = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/ArrowUpGlow.png");

            Sprite rectBase = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/GlassRectBase.png");
            Sprite rectBorder = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/GlassRectBorder.png");
            Sprite rectGlow = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/GlassRectGlow.png");
            Sprite panelRounded = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/GlassPanelRounded.png");

            GameObject canvasGo = new GameObject("MobileControlsCanvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            GraphicRaycaster raycaster = canvasGo.AddComponent<GraphicRaycaster>();
            raycaster.blockingObjects = GraphicRaycaster.BlockingObjects.None;

            MobileControlsUI controlsUI = canvasGo.AddComponent<MobileControlsUI>();

            // Safe area container (no Graphic so empty space never blocks touches)
            GameObject safeAreaGo = new GameObject("SafeAreaPanel");
            safeAreaGo.transform.SetParent(canvasGo.transform, false);
            RectTransform safeRect = safeAreaGo.AddComponent<RectTransform>();
            safeRect.anchorMin = Vector2.zero;
            safeRect.anchorMax = Vector2.one;
            safeRect.offsetMin = Vector2.zero;
            safeRect.offsetMax = Vector2.zero;
            safeAreaGo.AddComponent<SafeAreaFitter>();

            // Bottom-left movement arrows (200x170 each, 50px gap, 56px side / 52px bottom margins)
            HoldTouchButton leftBtn = CreateArrowGlassButton<HoldTouchButton>(
                "LeftButton", safeAreaGo.transform,
                new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(56f, 52f), new Vector2(200f, 170f), new Vector2(200f, 170f),
                leftBase, leftBorder, leftGlow);

            HoldTouchButton rightBtn = CreateArrowGlassButton<HoldTouchButton>(
                "RightButton", safeAreaGo.transform,
                new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(306f, 52f), new Vector2(200f, 170f), new Vector2(200f, 170f),
                rightBase, rightBorder, rightGlow);

            // Bottom-right upward jump arrow (195x195 visual inside 215x215 touch hit area)
            PressTouchButton jumpBtn = CreateArrowGlassButton<PressTouchButton>(
                "JumpButton", safeAreaGo.transform,
                new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-46f, 42f), new Vector2(215f, 215f), new Vector2(195f, 195f),
                upBase, upBorder, upGlow);

            // Top-right pause button (small rounded rectangle, 76x60)
            PressTouchButton pauseBtn = CreateMinimalGlassButton<PressTouchButton>(
                "PauseButton", safeAreaGo.transform,
                new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-56f, -42f), new Vector2(76f, 60f),
                "\u2161", 28, rectBase, rectBorder, rectGlow);

            // Functional Liquid Glass Pause Menu (shared across Android & Windows)
            GameObject pauseMenuPanel = CreatePauseMenuPanel(
                canvasGo.transform, panelRounded,
                out PressTouchButton resumeBtn, out PressTouchButton restartBtn, out PressTouchButton mainMenuBtn);

            SerializedObject so = new SerializedObject(controlsUI);
            so.FindProperty("controlsRoot").objectReferenceValue = safeAreaGo;
            so.FindProperty("pauseMenuPanel").objectReferenceValue = pauseMenuPanel;
            so.FindProperty("leftButton").objectReferenceValue = leftBtn;
            so.FindProperty("rightButton").objectReferenceValue = rightBtn;
            so.FindProperty("jumpButton").objectReferenceValue = jumpBtn;
            so.FindProperty("pauseButton").objectReferenceValue = pauseBtn;
            so.FindProperty("resumeButton").objectReferenceValue = resumeBtn;
            so.FindProperty("restartButton").objectReferenceValue = restartBtn;
            so.FindProperty("mainMenuButton").objectReferenceValue = mainMenuBtn;
            so.ApplyModifiedPropertiesWithoutUndo();

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(canvasGo, MobileControlsPrefabPath);
            Object.DestroyImmediate(canvasGo);
            return prefab;
        }

        private static T CreateArrowGlassButton<T>(
            string name,
            Transform parent,
            Vector2 anchor,
            Vector2 pivot,
            Vector2 anchoredPos,
            Vector2 hitSize,
            Vector2 visualSize,
            Sprite baseSprite,
            Sprite borderSprite,
            Sprite glowSprite) where T : Component
        {
            GameObject btnGo = new GameObject(name);
            btnGo.transform.SetParent(parent, false);

            RectTransform rect = btnGo.AddComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = hitSize;

            // Invisible hit-area graphic when hitSize > visualSize, or direct arrow graphic when equal.
            bool separateHitArea = hitSize != visualSize;
            Image baseImg;
            Transform visualParent = btnGo.transform;

            if (separateHitArea)
            {
                Image hitImg = btnGo.AddComponent<Image>();
                hitImg.color = new Color(0f, 0f, 0f, 0f);
                hitImg.raycastTarget = true;

                GameObject visualGo = new GameObject("Base");
                visualGo.transform.SetParent(btnGo.transform, false);
                RectTransform visRect = visualGo.AddComponent<RectTransform>();
                visRect.anchorMin = new Vector2(0.5f, 0.5f);
                visRect.anchorMax = new Vector2(0.5f, 0.5f);
                visRect.pivot = new Vector2(0.5f, 0.5f);
                visRect.anchoredPosition = Vector2.zero;
                visRect.sizeDelta = visualSize;

                baseImg = visualGo.AddComponent<Image>();
                baseImg.sprite = baseSprite;
                baseImg.preserveAspect = true;
                baseImg.color = new Color(0.08f, 0.16f, 0.24f, 0.62f);
                baseImg.raycastTarget = false;
                visualParent = visualGo.transform;
            }
            else
            {
                baseImg = btnGo.AddComponent<Image>();
                baseImg.sprite = baseSprite;
                baseImg.preserveAspect = true;
                baseImg.color = new Color(0.08f, 0.16f, 0.24f, 0.62f);
                baseImg.raycastTarget = true;
            }

            // Subtle outer glow around the arrow silhouette
            GameObject glowGo = new GameObject("Glow");
            glowGo.transform.SetParent(visualParent, false);
            RectTransform glowRect = glowGo.AddComponent<RectTransform>();
            glowRect.anchorMin = Vector2.zero;
            glowRect.anchorMax = Vector2.one;
            glowRect.offsetMin = Vector2.zero;
            glowRect.offsetMax = Vector2.zero;
            Image glowImg = glowGo.AddComponent<Image>();
            glowImg.sprite = glowSprite;
            glowImg.preserveAspect = true;
            glowImg.color = new Color(0.35f, 0.88f, 1f, 0.08f);
            glowImg.raycastTarget = false;

            // Minimal soft edge highlight
            GameObject borderGo = new GameObject("Border");
            borderGo.transform.SetParent(visualParent, false);
            RectTransform borderRect = borderGo.AddComponent<RectTransform>();
            borderRect.anchorMin = Vector2.zero;
            borderRect.anchorMax = Vector2.one;
            borderRect.offsetMin = Vector2.zero;
            borderRect.offsetMax = Vector2.zero;
            Image borderImg = borderGo.AddComponent<Image>();
            borderImg.sprite = borderSprite;
            borderImg.preserveAspect = true;
            borderImg.color = new Color(0.55f, 0.90f, 1f, 0.34f);
            borderImg.raycastTarget = false;

            T touchComponent = btnGo.AddComponent<T>();
            SerializedObject compSo = new SerializedObject(touchComponent);
            compSo.FindProperty("targetGraphic").objectReferenceValue = baseImg;
            compSo.FindProperty("borderGraphic").objectReferenceValue = borderImg;
            compSo.FindProperty("glowGraphic").objectReferenceValue = glowImg;
            compSo.FindProperty("normalSurfaceColor").colorValue = new Color(0.08f, 0.16f, 0.24f, 0.62f);
            compSo.FindProperty("pressedSurfaceColor").colorValue = new Color(0.18f, 0.42f, 0.58f, 0.88f);
            compSo.FindProperty("normalBorderColor").colorValue = new Color(0.55f, 0.90f, 1f, 0.34f);
            compSo.FindProperty("pressedBorderColor").colorValue = new Color(0.65f, 0.96f, 1f, 0.92f);
            compSo.FindProperty("normalGlowColor").colorValue = new Color(0.35f, 0.88f, 1f, 0.08f);
            compSo.FindProperty("pressedGlowColor").colorValue = new Color(0.42f, 0.94f, 1f, 0.48f);
            compSo.FindProperty("pressedScale").floatValue = 0.91f;
            compSo.ApplyModifiedPropertiesWithoutUndo();

            return touchComponent;
        }

        private static T CreateMinimalGlassButton<T>(
            string name,
            Transform parent,
            Vector2 anchor,
            Vector2 pivot,
            Vector2 anchoredPos,
            Vector2 size,
            string label,
            int fontSize,
            Sprite baseSprite,
            Sprite borderSprite,
            Sprite glowSprite) where T : Component
        {
            GameObject btnGo = new GameObject(name);
            btnGo.transform.SetParent(parent, false);

            RectTransform rect = btnGo.AddComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = size;

            Image baseImg = btnGo.AddComponent<Image>();
            baseImg.sprite = baseSprite;
            baseImg.type = Image.Type.Sliced;
            baseImg.color = new Color(0.06f, 0.09f, 0.14f, 0.46f);
            baseImg.raycastTarget = true;

            // Very light outer glow (invisible when idle, subtle cyan on press)
            GameObject glowGo = new GameObject("Glow");
            glowGo.transform.SetParent(btnGo.transform, false);
            RectTransform glowRect = glowGo.AddComponent<RectTransform>();
            glowRect.anchorMin = Vector2.zero;
            glowRect.anchorMax = Vector2.one;
            glowRect.offsetMin = new Vector2(-12f, -12f);
            glowRect.offsetMax = new Vector2(12f, 12f);
            Image glowImg = glowGo.AddComponent<Image>();
            glowImg.sprite = glowSprite;
            glowImg.type = Image.Type.Sliced;
            glowImg.color = new Color(0.40f, 0.90f, 1f, 0f);
            glowImg.raycastTarget = false;

            // Very thin 1px-equivalent soft border
            GameObject borderGo = new GameObject("Border");
            borderGo.transform.SetParent(btnGo.transform, false);
            RectTransform borderRect = borderGo.AddComponent<RectTransform>();
            borderRect.anchorMin = Vector2.zero;
            borderRect.anchorMax = Vector2.one;
            borderRect.offsetMin = Vector2.zero;
            borderRect.offsetMax = Vector2.zero;
            Image borderImg = borderGo.AddComponent<Image>();
            borderImg.sprite = borderSprite;
            borderImg.type = Image.Type.Sliced;
            borderImg.color = new Color(0.60f, 0.90f, 1f, 0.22f);
            borderImg.raycastTarget = false;

            // Minimal centered symbol
            GameObject textGo = new GameObject("Label");
            textGo.transform.SetParent(btnGo.transform, false);
            RectTransform textRect = textGo.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            Text text = textGo.AddComponent<Text>();
            text.text = label;
            text.fontSize = fontSize;
            text.fontStyle = FontStyle.Normal;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = new Color(0.85f, 0.95f, 1f, 0.78f);
            text.raycastTarget = false;
            AssignBuiltinFont(text);

            T touchComponent = btnGo.AddComponent<T>();
            SerializedObject compSo = new SerializedObject(touchComponent);
            compSo.FindProperty("targetGraphic").objectReferenceValue = baseImg;
            compSo.FindProperty("borderGraphic").objectReferenceValue = borderImg;
            compSo.FindProperty("glowGraphic").objectReferenceValue = glowImg;
            compSo.FindProperty("symbolGraphic").objectReferenceValue = text;
            compSo.ApplyModifiedPropertiesWithoutUndo();

            return touchComponent;
        }

        private static GameObject CreatePauseMenuPanel(
            Transform parent,
            Sprite panelSprite,
            out PressTouchButton resumeButton,
            out PressTouchButton restartButton,
            out PressTouchButton mainMenuButton)
        {
            GameObject backdrop = new GameObject("PauseMenuPanel");
            backdrop.transform.SetParent(parent, false);
            RectTransform backdropRect = backdrop.AddComponent<RectTransform>();
            backdropRect.anchorMin = Vector2.zero;
            backdropRect.anchorMax = Vector2.one;
            backdropRect.offsetMin = Vector2.zero;
            backdropRect.offsetMax = Vector2.zero;

            Image backdropImg = backdrop.AddComponent<Image>();
            backdropImg.color = new Color(0.02f, 0.04f, 0.07f, 0.62f);
            backdropImg.raycastTarget = true;

            // Centered glass card
            GameObject card = new GameObject("MenuCard");
            card.transform.SetParent(backdrop.transform, false);
            RectTransform cardRect = card.AddComponent<RectTransform>();
            cardRect.anchorMin = new Vector2(0.5f, 0.5f);
            cardRect.anchorMax = new Vector2(0.5f, 0.5f);
            cardRect.pivot = new Vector2(0.5f, 0.5f);
            cardRect.anchoredPosition = Vector2.zero;
            cardRect.sizeDelta = new Vector2(520f, 430f);

            Image cardImg = card.AddComponent<Image>();
            cardImg.sprite = panelSprite;
            cardImg.type = Image.Type.Sliced;
            cardImg.color = Color.white;
            cardImg.raycastTarget = true;

            // Title
            GameObject titleGo = new GameObject("Title");
            titleGo.transform.SetParent(card.transform, false);
            RectTransform titleRect = titleGo.AddComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.5f, 1f);
            titleRect.anchorMax = new Vector2(0.5f, 1f);
            titleRect.pivot = new Vector2(0.5f, 1f);
            titleRect.anchoredPosition = new Vector2(0f, -34f);
            titleRect.sizeDelta = new Vector2(440f, 48f);

            Text titleText = titleGo.AddComponent<Text>();
            titleText.text = "// SYSTEM PAUSED";
            titleText.fontSize = 30;
            titleText.fontStyle = FontStyle.Bold;
            titleText.alignment = TextAnchor.MiddleCenter;
            titleText.color = new Color(0.48f, 0.92f, 1f, 1f);
            titleText.raycastTarget = false;
            AssignBuiltinFont(titleText);

            resumeButton = CreateMenuGlassButton("ResumeButton", card.transform, new Vector2(0f, 58f), "RESUME", panelSprite);
            restartButton = CreateMenuGlassButton("RestartButton", card.transform, new Vector2(0f, -34f), "RESTART", panelSprite);
            mainMenuButton = CreateMenuGlassButton("MainMenuButton", card.transform, new Vector2(0f, -126f), "MAIN MENU", panelSprite);

            backdrop.SetActive(false);
            return backdrop;
        }

        internal static PressTouchButton CreateMenuGlassButton(
            string name,
            Transform parent,
            Vector2 anchoredPos,
            string label,
            Sprite panelSprite)
        {
            GameObject btnGo = new GameObject(name);
            btnGo.transform.SetParent(parent, false);
            RectTransform rect = btnGo.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = new Vector2(360f, 76f);

            Image img = btnGo.AddComponent<Image>();
            img.sprite = panelSprite;
            img.type = Image.Type.Sliced;
            img.color = new Color(0.85f, 0.96f, 1f, 0.92f);
            img.raycastTarget = true;

            GameObject textGo = new GameObject("Label");
            textGo.transform.SetParent(btnGo.transform, false);
            RectTransform textRect = textGo.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            Text text = textGo.AddComponent<Text>();
            text.text = label;
            text.fontSize = 28;
            text.fontStyle = FontStyle.Bold;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = new Color(0.90f, 0.98f, 1f, 1f);
            text.raycastTarget = false;
            AssignBuiltinFont(text);

            PressTouchButton pressBtn = btnGo.AddComponent<PressTouchButton>();
            SerializedObject compSo = new SerializedObject(pressBtn);
            compSo.FindProperty("targetGraphic").objectReferenceValue = img;
            compSo.FindProperty("symbolGraphic").objectReferenceValue = text;
            compSo.FindProperty("normalSurfaceColor").colorValue = new Color(0.85f, 0.96f, 1f, 0.90f);
            compSo.FindProperty("pressedSurfaceColor").colorValue = Color.white;
            compSo.ApplyModifiedPropertiesWithoutUndo();
            return pressBtn;
        }

        internal static void AssignBuiltinFont(Text text)
        {
            Font builtinFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (builtinFont != null)
            {
                text.font = builtinFont;
            }
        }

        private static void UpdateMovementTestMobileControls(GameObject mobileControlsPrefab)
        {
            if (!File.Exists(MovementTestScenePath))
            {
                GameObject wandererPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Player/Wanderer.prefab");
                GameObject platformPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Environment/Platform.prefab");
                if (wandererPrefab != null && platformPrefab != null)
                {
                    CreateMovementTestScene(wandererPrefab, platformPrefab, mobileControlsPrefab);
                }
                return;
            }

            Scene scene = EditorSceneManager.OpenScene(MovementTestScenePath, OpenSceneMode.Single);

            // Remove any existing MobileControlsUI canvases so re-running never creates duplicates.
            MobileControlsUI[] existingCanvases = Object.FindObjectsOfType<MobileControlsUI>(true);
            foreach (MobileControlsUI existing in existingCanvases)
            {
                Object.DestroyImmediate(existing.gameObject);
            }

            // Ensure exactly one EventSystem exists.
            EventSystem[] eventSystems = Object.FindObjectsOfType<EventSystem>(true);
            if (eventSystems.Length == 0)
            {
                GameObject esGo = new GameObject("EventSystem");
                esGo.AddComponent<EventSystem>();
                esGo.AddComponent<StandaloneInputModule>();
            }
            else
            {
                for (int i = 1; i < eventSystems.Length; i++)
                {
                    Object.DestroyImmediate(eventSystems[i].gameObject);
                }
            }

            PlayerController2D player = Object.FindObjectOfType<PlayerController2D>();
            GameManager gameManager = Object.FindObjectOfType<GameManager>();

            GameObject mobileCanvas = (GameObject)PrefabUtility.InstantiatePrefab(mobileControlsPrefab, scene);
            MobileControlsUI mobileUI = mobileCanvas.GetComponent<MobileControlsUI>();
            SerializedObject mobileSo = new SerializedObject(mobileUI);
            mobileSo.FindProperty("playerController").objectReferenceValue = player;
            mobileSo.FindProperty("gameManager").objectReferenceValue = gameManager;
            mobileSo.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, MovementTestScenePath);
        }

        private static void CreateMovementTestScene(
            GameObject wandererPrefab,
            GameObject platformPrefab,
            GameObject mobileControlsPrefab)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Camera
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(-200f, 48f, -10f);
            Camera cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 135f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.05f, 0.06f, 0.08f, 1f);
            camGo.AddComponent<AudioListener>();
            CameraFollow2D camFollow = camGo.AddComponent<CameraFollow2D>();

            // GameManager
            GameObject gmGo = new GameObject("GameManager");
            GameManager gameManager = gmGo.AddComponent<GameManager>();

            // EventSystem (Legacy Input Manager)
            GameObject eventSystemGo = new GameObject("EventSystem");
            eventSystemGo.AddComponent<EventSystem>();
            eventSystemGo.AddComponent<StandaloneInputModule>();

            // Wanderer
            GameObject wanderer = (GameObject)PrefabUtility.InstantiatePrefab(wandererPrefab, scene);
            wanderer.transform.position = new Vector3(-200f, 32f, 0f);
            camFollow.SetTarget(wanderer.transform);
            EditorUtility.SetDirty(camFollow);

            // Mobile Controls Canvas
            GameObject mobileCanvas = (GameObject)PrefabUtility.InstantiatePrefab(mobileControlsPrefab, scene);
            MobileControlsUI mobileUI = mobileCanvas.GetComponent<MobileControlsUI>();
            SerializedObject mobileSo = new SerializedObject(mobileUI);
            mobileSo.FindProperty("playerController").objectReferenceValue = wanderer.GetComponent<PlayerController2D>();
            mobileSo.FindProperty("gameManager").objectReferenceValue = gameManager;
            mobileSo.ApplyModifiedPropertiesWithoutUndo();

            // Level Geometry container
            GameObject envRoot = new GameObject("Environment");
            SpawnPlatform(platformPrefab, envRoot.transform, "StartingPlatform", new Vector2(-200f, 0f), new Vector2(128f, 32f));
            SpawnPlatform(platformPrefab, envRoot.transform, "LongGroundPlatform", new Vector2(80f, -40f), new Vector2(680f, 32f));
            SpawnPlatform(platformPrefab, envRoot.transform, "Platform_Low", new Vector2(-72f, 44f), new Vector2(96f, 16f));
            SpawnPlatform(platformPrefab, envRoot.transform, "Platform_Mid", new Vector2(64f, 88f), new Vector2(96f, 16f));
            SpawnPlatform(platformPrefab, envRoot.transform, "Platform_High", new Vector2(200f, 132f), new Vector2(96f, 16f));
            SpawnPlatform(platformPrefab, envRoot.transform, "Platform_GapStep", new Vector2(328f, 16f), new Vector2(80f, 16f));
            SpawnPlatform(platformPrefab, envRoot.transform, "Wall_Left", new Vector2(-272f, 64f), new Vector2(16f, 240f));
            SpawnPlatform(platformPrefab, envRoot.transform, "Wall_Right", new Vector2(428f, 64f), new Vector2(16f, 240f));

            EditorSceneManager.SaveScene(scene, MovementTestScenePath);
        }

        private static void SpawnPlatform(GameObject prefab, Transform parent, string name, Vector2 pos, Vector2 sizeUnits)
        {
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            instance.name = name;
            instance.transform.position = new Vector3(pos.x, pos.y, 0f);
            instance.transform.localScale = new Vector3(sizeUnits.x / 16f, sizeUnits.y / 16f, 1f);
        }

        private static void CreateMainScene()
        {
            const string scenePath = "Assets/Scenes/Main/Main.unity";
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(0f, 0f, -10f);
            Camera cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.05f, 0.06f, 0.08f, 1f);

            GameObject loaderGo = new GameObject("MainSceneLoader");
            loaderGo.AddComponent<MainSceneLoader>();

            EditorSceneManager.SaveScene(scene, scenePath);
        }

        private static void ConfigureBuildSettings()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/Scenes/Main/Main.unity", true),
                new EditorBuildSettingsScene(MovementTestScenePath, true)
            };
        }
    }
}
