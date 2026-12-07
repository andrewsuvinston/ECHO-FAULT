using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using EchoFault.CameraSystem;
using EchoFault.PhysicsSystems;
using EchoFault.Player;
using EchoFault.Systems;

namespace EchoFault.Editor
{
    [InitializeOnLoad]
    public static class EF002LevelBuilder
    {
        private const string Level01ScenePath = "Assets/Scenes/World01/W01_L01_TheFirstSignal.unity";
        private const string MainScenePath = "Assets/Scenes/Main/Main.unity";
        private const string MovementTestScenePath = "Assets/Scenes/TestLevels/MovementTest.unity";

        static EF002LevelBuilder()
        {
            EditorApplication.delayCall += EnsureLevel01Built;
        }

        private static void EnsureLevel01Built()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return;
            }

            if (!File.Exists(Level01ScenePath) ||
                !File.Exists("Assets/Prefabs/Environment/SurgeTrap.prefab"))
            {
                BuildLevel01();
            }
        }

        [MenuItem("ECHO-FAULT/Build EF-002 Level 01 (The First Signal)")]
        public static void BuildLevel01()
        {
            Directory.CreateDirectory("Assets/Scenes/World01");

            // Ensure EF-001/V4 prefabs & sprites are up to date first.
            EF001SceneSetup.ForceRebuildMobileControlsV4();

            ConfigureLevelSprites();
            AssetDatabase.Refresh();

            GameObject wandererPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Player/Wanderer.prefab");
            GameObject mobileControlsPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/UI/MobileControlsCanvas.prefab");

            GameObject indPlatformPrefab = CreateIndustrialPlatformPrefab();
            GameObject unstablePrefab = CreateUnstablePlatformPrefab();
            GameObject movingPrefab = CreateMovingPlatformPrefab();
            GameObject spikesPrefab = CreateHazardSpikesPrefab();
            GameObject surgeTrapPrefab = CreateSurgeTrapPrefab();
            GameObject checkpointPrefab = CreateCheckpointPrefab();
            GameObject secretPrefab = CreateEchoFragmentPrefab();
            GameObject cluePrefab = CreateTerminalCluePrefab();
            GameObject exitPrefab = CreateExitGatewayPrefab();

            BuildWorld01Level01Scene(
                wandererPrefab, mobileControlsPrefab,
                indPlatformPrefab, unstablePrefab, movingPrefab,
                spikesPrefab, surgeTrapPrefab, checkpointPrefab,
                secretPrefab, cluePrefab, exitPrefab);

            BuildMainMenuScene();
            UpdateBuildSettings();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[EF-002] World 01 Level 01 (The First Signal), reusable prefabs, and Main Menu built successfully.");
        }

        private static void ConfigureLevelSprites()
        {
            string[] pixelSprites =
            {
                "Assets/Sprites/Environment/IndustrialTile.png",
                "Assets/Sprites/Environment/IndustrialBgPanel.png",
                "Assets/Sprites/Environment/IndustrialPillar.png",
                "Assets/Sprites/Environment/UnstableTile.png",
                "Assets/Sprites/Props/HazardSpikes.png",
                "Assets/Sprites/Props/SurgeEmitter.png",
                "Assets/Sprites/Props/SurgeBeam.png",
                "Assets/Sprites/Props/CheckpointNode.png",
                "Assets/Sprites/Props/ExitGateway.png",
                "Assets/Sprites/Props/EchoFragment.png",
                "Assets/Sprites/Props/TerminalClue.png"
            };

            foreach (string path in pixelSprites)
            {
                EF001SceneSetup.ConfigurePixelSprite(path);
            }
        }

        private static GameObject CreateIndustrialPlatformPrefab()
        {
            const string path = "Assets/Prefabs/Environment/IndustrialPlatform.prefab";
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Environment/IndustrialTile.png");

            GameObject go = new GameObject("IndustrialPlatform");
            int groundLayer = LayerMask.NameToLayer("Ground");
            if (groundLayer >= 0) go.layer = groundLayer;

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 0;

            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(16f, 16f);

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return prefab;
        }

        private static GameObject CreateUnstablePlatformPrefab()
        {
            const string path = "Assets/Prefabs/Environment/UnstablePlatform.prefab";
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Environment/UnstableTile.png");

            GameObject go = new GameObject("UnstablePlatform");
            int groundLayer = LayerMask.NameToLayer("Ground");
            if (groundLayer >= 0) go.layer = groundLayer;

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 1;

            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(16f, 16f);

            go.AddComponent<CollapsingPlatform>();

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return prefab;
        }

        private static GameObject CreateMovingPlatformPrefab()
        {
            const string path = "Assets/Prefabs/Environment/MovingPlatform.prefab";
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Environment/IndustrialTile.png");

            GameObject go = new GameObject("MovingPlatform");
            int groundLayer = LayerMask.NameToLayer("Ground");
            if (groundLayer >= 0) go.layer = groundLayer;

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = new Color(0.85f, 0.96f, 1f, 1f);
            sr.sortingOrder = 1;

            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(16f, 16f);

            go.AddComponent<MovingPlatform>();

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return prefab;
        }

        private static GameObject CreateHazardSpikesPrefab()
        {
            const string path = "Assets/Prefabs/Environment/HazardSpikes.prefab";
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Props/HazardSpikes.png");

            GameObject go = new GameObject("HazardSpikes");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 2;

            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(12f, 10f);
            col.offset = new Vector2(0f, -2f);

            go.AddComponent<HazardZone>();

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return prefab;
        }

        private static GameObject CreateSurgeTrapPrefab()
        {
            const string path = "Assets/Prefabs/Environment/SurgeTrap.prefab";
            Sprite emitterSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Props/SurgeEmitter.png");
            Sprite beamSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Props/SurgeBeam.png");

            GameObject root = new GameObject("SurgeTrap");
            SpriteRenderer emitterSr = root.AddComponent<SpriteRenderer>();
            emitterSr.sprite = emitterSprite;
            emitterSr.sortingOrder = 3;

            BoxCollider2D triggerCol = root.AddComponent<BoxCollider2D>();
            triggerCol.isTrigger = true;
            triggerCol.size = new Vector2(88f, 64f);
            triggerCol.offset = new Vector2(0f, 24f);

            GameObject beamGo = new GameObject("Beam");
            beamGo.transform.SetParent(root.transform, false);
            beamGo.transform.localPosition = new Vector3(0f, 32f, 0f);
            SpriteRenderer beamSr = beamGo.AddComponent<SpriteRenderer>();
            beamSr.sprite = beamSprite;
            beamSr.sortingOrder = 4;

            BoxCollider2D beamCol = beamGo.AddComponent<BoxCollider2D>();
            beamCol.isTrigger = true;
            beamCol.size = new Vector2(10f, 44f);
            beamGo.AddComponent<HazardZone>();
            beamGo.SetActive(false);

            SurgeTrap trap = root.AddComponent<SurgeTrap>();
            SerializedObject so = new SerializedObject(trap);
            so.FindProperty("emitterRenderer").objectReferenceValue = emitterSr;
            so.FindProperty("beamObject").objectReferenceValue = beamGo;
            so.FindProperty("beamHazardCollider").objectReferenceValue = beamCol;
            so.ApplyModifiedPropertiesWithoutUndo();

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject CreateCheckpointPrefab()
        {
            const string path = "Assets/Prefabs/Environment/Checkpoint.prefab";
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Props/CheckpointNode.png");

            GameObject go = new GameObject("Checkpoint");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 2;

            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(20f, 36f);

            Checkpoint cp = go.AddComponent<Checkpoint>();
            SerializedObject so = new SerializedObject(cp);
            so.FindProperty("indicatorRenderer").objectReferenceValue = sr;
            so.ApplyModifiedPropertiesWithoutUndo();

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return prefab;
        }

        private static GameObject CreateEchoFragmentPrefab()
        {
            const string path = "Assets/Prefabs/Environment/EchoFragment.prefab";
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Props/EchoFragment.png");

            GameObject go = new GameObject("EchoFragment");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 5;

            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 10f;

            go.AddComponent<CollectibleSecret>();

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return prefab;
        }

        private static GameObject CreateTerminalCluePrefab()
        {
            const string path = "Assets/Prefabs/Environment/TerminalClue.prefab";
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Props/TerminalClue.png");

            GameObject go = new GameObject("TerminalClue");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 2;

            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(80f, 48f);

            GameObject textGo = new GameObject("HintText");
            textGo.transform.SetParent(go.transform, false);
            textGo.transform.localPosition = new Vector3(0f, 24f, 0f);
            TextMesh tm = textGo.AddComponent<TextMesh>();
            tm.fontSize = 24;
            tm.characterSize = 2f;
            tm.anchor = TextAnchor.LowerCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = new Color(0.55f, 0.94f, 1f, 0f);
            MeshRenderer mr = textGo.GetComponent<MeshRenderer>();
            if (mr != null) mr.sortingOrder = 15;

            EnvironmentalClue clue = go.AddComponent<EnvironmentalClue>();
            SerializedObject so = new SerializedObject(clue);
            so.FindProperty("worldText").objectReferenceValue = tm;
            so.ApplyModifiedPropertiesWithoutUndo();

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return prefab;
        }

        private static GameObject CreateExitGatewayPrefab()
        {
            const string path = "Assets/Prefabs/Environment/ExitGateway.prefab";
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Props/ExitGateway.png");

            GameObject go = new GameObject("ExitGateway");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 2;

            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(24f, 44f);

            go.AddComponent<LevelExit>();

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return prefab;
        }

        private static void BuildWorld01Level01Scene(
            GameObject wandererPrefab, GameObject mobileControlsPrefab,
            GameObject indPlatformPrefab, GameObject unstablePrefab, GameObject movingPrefab,
            GameObject spikesPrefab, GameObject surgeTrapPrefab, GameObject checkpointPrefab,
            GameObject secretPrefab, GameObject cluePrefab, GameObject exitPrefab)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Camera with level bounds & subtle ambient particles
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(-160f, 48f, -10f);
            Camera cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 135f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.04f, 0.06f, 0.09f, 1f);
            camGo.AddComponent<AudioListener>();

            CameraFollow2D camFollow = camGo.AddComponent<CameraFollow2D>();
            camFollow.SetBounds(new Vector2(-300f, -135f), new Vector2(2160f, 300f));

            AddAmbientParticles(camGo.transform);

            // AudioManager
            AudioManager audioMgr = CreateAudioManager();

            // GameManager + LevelController + EventSystem
            GameObject gmGo = new GameObject("GameManager");
            GameManager gameManager = gmGo.AddComponent<GameManager>();

            GameObject lcGo = new GameObject("LevelController");
            LevelController levelController = lcGo.AddComponent<LevelController>();

            GameObject esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<StandaloneInputModule>();

            // Spawn point & Wanderer
            GameObject spawnGo = new GameObject("SpawnPoint");
            spawnGo.transform.position = new Vector3(-180f, 30f, 0f);

            GameObject wanderer = (GameObject)PrefabUtility.InstantiatePrefab(wandererPrefab, scene);
            wanderer.transform.position = spawnGo.transform.position;
            camFollow.SetTarget(wanderer.transform);
            EditorUtility.SetDirty(camFollow);

            // Mobile Controls + Level Complete UI
            GameObject mobileCanvas = (GameObject)PrefabUtility.InstantiatePrefab(mobileControlsPrefab, scene);
            MobileControlsUI mobileUI = mobileCanvas.GetComponent<MobileControlsUI>();
            SerializedObject mobileSo = new SerializedObject(mobileUI);
            mobileSo.FindProperty("playerController").objectReferenceValue = wanderer.GetComponent<PlayerController2D>();
            mobileSo.FindProperty("gameManager").objectReferenceValue = gameManager;
            mobileSo.ApplyModifiedPropertiesWithoutUndo();

            LevelCompleteUI levelCompleteUI = CreateLevelCompleteUI(mobileCanvas.transform);

            SerializedObject lcSo = new SerializedObject(levelController);
            lcSo.FindProperty("player").objectReferenceValue = wanderer.GetComponent<PlayerController2D>();
            lcSo.FindProperty("initialSpawnPoint").objectReferenceValue = spawnGo.transform;
            lcSo.FindProperty("audioManager").objectReferenceValue = audioMgr;
            lcSo.FindProperty("levelCompleteUI").objectReferenceValue = levelCompleteUI;
            lcSo.ApplyModifiedPropertiesWithoutUndo();

            // Background industrial walls & pillars
            BuildFacilityBackground();

            // Level Geometry (Sections A, B, C, D)
            GameObject levelRoot = new GameObject("LevelGeometry");

            // Pit hazard floor under broken passages
            GameObject pitGo = new GameObject("PitHazard");
            pitGo.transform.SetParent(levelRoot.transform);
            pitGo.transform.position = new Vector3(1050f, -108f, 0f);
            BoxCollider2D pitCol = pitGo.AddComponent<BoxCollider2D>();
            pitCol.isTrigger = true;
            pitCol.size = new Vector2(2200f, 24f);
            pitGo.AddComponent<HazardZone>();

            // Left & right facility walls
            SpawnScaled(indPlatformPrefab, levelRoot.transform, "Wall_Left", new Vector2(-280f, 80f), new Vector2(32f, 360f));
            SpawnScaled(indPlatformPrefab, levelRoot.transform, "Wall_Right", new Vector2(2110f, 120f), new Vector2(32f, 360f));

            // --- SECTION A: AWAKENING ---
            SpawnScaled(indPlatformPrefab, levelRoot.transform, "SecA_StartFloor", new Vector2(-120f, 0f), new Vector2(256f, 32f));
            SpawnClue(cluePrefab, levelRoot.transform, new Vector2(-90f, 28f), "// SYSTEM: MOVE TOWARD THE SIGNAL ->");
            SpawnScaled(indPlatformPrefab, levelRoot.transform, "SecA_Step", new Vector2(90f, 36f), new Vector2(112f, 24f));
            SpawnScaled(indPlatformPrefab, levelRoot.transform, "SecA_Exit", new Vector2(220f, 20f), new Vector2(112f, 32f));

            // --- SECTION B: THE BROKEN PASSAGE ---
            SpawnScaled(indPlatformPrefab, levelRoot.transform, "SecB_Plat1", new Vector2(356f, 48f), new Vector2(96f, 16f));
            SpawnMovingPlatform(movingPrefab, levelRoot.transform, "SecB_Mover", new Vector2(460f, 64f), new Vector2(80f, 16f), new Vector2(96f, 0f), 55f);
            SpawnScaled(indPlatformPrefab, levelRoot.transform, "SecB_SecretShelf", new Vector2(460f, 118f), new Vector2(64f, 16f));
            PrefabUtility.InstantiatePrefab(secretPrefab, levelRoot.transform);
            levelRoot.transform.GetChild(levelRoot.transform.childCount - 1).position = new Vector3(460f, 138f, 0f);

            SpawnScaled(indPlatformPrefab, levelRoot.transform, "SecB_CheckpointPlat", new Vector2(688f, 64f), new Vector2(144f, 32f));
            SpawnCheckpoint(checkpointPrefab, levelRoot.transform, "CP_01_Passage", new Vector2(688f, 96f));

            // --- SECTION C: THE SYSTEM'S FIRST TRICK ---
            SpawnClue(cluePrefab, levelRoot.transform, new Vector2(732f, 92f), "// CAUTION: UNSTABLE NODES & SURGE CONDUITS");
            SpawnScaled(unstablePrefab, levelRoot.transform, "SecC_Unstable1", new Vector2(836f, 72f), new Vector2(64f, 16f));
            SpawnScaled(indPlatformPrefab, levelRoot.transform, "SecC_MidSafe", new Vector2(964f, 72f), new Vector2(112f, 24f));
            SpawnScaled(indPlatformPrefab, levelRoot.transform, "SecC_TrapBridge", new Vector2(1120f, 68f), new Vector2(160f, 24f));
            SpawnSurgeTrap(surgeTrapPrefab, levelRoot.transform, "SecC_Surge_Proximity", new Vector2(1100f, 88f), SurgeTrap.ActivationMode.ProximityTrigger, 0f);

            // Optional secret 2 above Section C trap
            SpawnScaled(indPlatformPrefab, levelRoot.transform, "SecC_SecretStep", new Vector2(1030f, 122f), new Vector2(48f, 16f));
            GameObject sec2 = (GameObject)PrefabUtility.InstantiatePrefab(secretPrefab, levelRoot.transform);
            sec2.transform.position = new Vector3(1100f, 152f, 0f);

            SpawnScaled(indPlatformPrefab, levelRoot.transform, "SecC_EndSafe", new Vector2(1296f, 76f), new Vector2(128f, 32f));
            SpawnCheckpoint(checkpointPrefab, levelRoot.transform, "CP_02_AfterTrap", new Vector2(1296f, 108f));

            // --- SECTION D: THE FINAL PASSAGE ---
            SpawnScaled(indPlatformPrefab, levelRoot.transform, "SecD_Plat1", new Vector2(1452f, 88f), new Vector2(128f, 24f));
            GameObject spikes = (GameObject)PrefabUtility.InstantiatePrefab(spikesPrefab, levelRoot.transform);
            spikes.transform.position = new Vector3(1452f, 108f, 0f);

            SpawnScaled(unstablePrefab, levelRoot.transform, "SecD_Unstable2", new Vector2(1584f, 108f), new Vector2(64f, 16f));
            SpawnScaled(indPlatformPrefab, levelRoot.transform, "SecD_PeriodicBridge", new Vector2(1736f, 108f), new Vector2(176f, 24f));
            SpawnSurgeTrap(surgeTrapPrefab, levelRoot.transform, "SecD_Surge_Periodic", new Vector2(1736f, 128f), SurgeTrap.ActivationMode.PeriodicCycle, 0.4f);

            SpawnScaled(indPlatformPrefab, levelRoot.transform, "SecD_ExitPlat", new Vector2(1948f, 112f), new Vector2(192f, 32f));
            SpawnClue(cluePrefab, levelRoot.transform, new Vector2(1890f, 140f), "// GATEWAY ONLINE — SIGNAL SYNC READY");
            GameObject exit = (GameObject)PrefabUtility.InstantiatePrefab(exitPrefab, levelRoot.transform);
            exit.transform.position = new Vector3(1984f, 152f, 0f);

            EditorSceneManager.SaveScene(scene, Level01ScenePath);
        }

        private static AudioManager CreateAudioManager()
        {
            GameObject go = new GameObject("AudioManager");
            AudioManager mgr = go.AddComponent<AudioManager>();
            SerializedObject so = new SerializedObject(mgr);
            so.FindProperty("ambientClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Ambient_SystemHum.wav");
            so.FindProperty("jumpClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX_Jump.wav");
            so.FindProperty("landClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX_Land.wav");
            so.FindProperty("trapClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX_Trap.wav");
            so.FindProperty("checkpointClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX_Checkpoint.wav");
            so.FindProperty("secretClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX_Secret.wav");
            so.FindProperty("levelCompleteClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX_LevelComplete.wav");
            so.ApplyModifiedPropertiesWithoutUndo();
            return mgr;
        }

        private static void AddAmbientParticles(Transform parent)
        {
            GameObject psGo = new GameObject("AmbientDust");
            psGo.transform.SetParent(parent, false);
            psGo.transform.localPosition = new Vector3(0f, 0f, 5f);

            ParticleSystem ps = psGo.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = ps.main;
            main.startLifetime = 4.5f;
            main.startSpeed = 6f;
            main.startSize = 2.5f;
            main.startColor = new Color(0.35f, 0.88f, 1f, 0.25f);
            main.maxParticles = 60;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 10f;

            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(480f, 270f, 1f);
        }

        private static void BuildFacilityBackground()
        {
            Sprite panelSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Environment/IndustrialBgPanel.png");
            Sprite pillarSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Environment/IndustrialPillar.png");

            GameObject bgRoot = new GameObject("FacilityBackground");
            for (int x = -288; x <= 2144; x += 64)
            {
                for (int y = -64; y <= 256; y += 64)
                {
                    GameObject tile = new GameObject("BgPanel");
                    tile.transform.SetParent(bgRoot.transform);
                    tile.transform.position = new Vector3(x, y, 0f);
                    SpriteRenderer sr = tile.AddComponent<SpriteRenderer>();
                    sr.sprite = panelSprite;
                    sr.sortingOrder = -20;
                }

                if (x % 256 == 0)
                {
                    GameObject pillar = new GameObject("BgPillar");
                    pillar.transform.SetParent(bgRoot.transform);
                    pillar.transform.position = new Vector3(x, 64f, 0f);
                    pillar.transform.localScale = new Vector3(1f, 2.5f, 1f);
                    SpriteRenderer sr = pillar.AddComponent<SpriteRenderer>();
                    sr.sprite = pillarSprite;
                    sr.sortingOrder = -10;
                }
            }
        }

        private static LevelCompleteUI CreateLevelCompleteUI(Transform canvasTransform)
        {
            Sprite panelRounded = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/GlassPanelRounded.png");

            GameObject backdrop = new GameObject("LevelCompletePanel");
            backdrop.transform.SetParent(canvasTransform, false);
            RectTransform backdropRect = backdrop.AddComponent<RectTransform>();
            backdropRect.anchorMin = Vector2.zero;
            backdropRect.anchorMax = Vector2.one;
            backdropRect.offsetMin = Vector2.zero;
            backdropRect.offsetMax = Vector2.zero;
            Image backdropImg = backdrop.AddComponent<Image>();
            backdropImg.color = new Color(0.02f, 0.04f, 0.07f, 0.72f);

            GameObject card = new GameObject("CompleteCard");
            card.transform.SetParent(backdrop.transform, false);
            RectTransform cardRect = card.AddComponent<RectTransform>();
            cardRect.anchorMin = new Vector2(0.5f, 0.5f);
            cardRect.anchorMax = new Vector2(0.5f, 0.5f);
            cardRect.sizeDelta = new Vector2(620f, 520f);
            Image cardImg = card.AddComponent<Image>();
            cardImg.sprite = panelRounded;
            cardImg.type = Image.Type.Sliced;

            Text title = CreateUiText("Title", card.transform, new Vector2(0f, 200f), new Vector2(540f, 48f),
                "// SIGNAL SYNCHRONIZED", 30, FontStyle.Bold, new Color(0.48f, 0.92f, 1f, 1f));
            Text story = CreateUiText("StoryText", card.transform, new Vector2(0f, 126f), new Vector2(520f, 90f),
                "SIGNAL ACKNOWLEDGED.\nTHE SYSTEM REMEMBERS YOUR PATH.", 22, FontStyle.Normal, Color.white);
            Text secrets = CreateUiText("SecretsText", card.transform, new Vector2(0f, 56f), new Vector2(460f, 40f),
                "ECHO FRAGMENTS: 0 / 2", 22, FontStyle.Bold, new Color(0.75f, 0.96f, 1f, 1f));

            PressTouchButton nextBtn = EF001SceneSetup.CreateMenuGlassButton("NextSignalButton", card.transform, new Vector2(0f, -20f), "NEXT SIGNAL", panelRounded);
            PressTouchButton replayBtn = EF001SceneSetup.CreateMenuGlassButton("ReplayButton", card.transform, new Vector2(0f, -110f), "REPLAY", panelRounded);
            PressTouchButton menuBtn = EF001SceneSetup.CreateMenuGlassButton("MainMenuButton", card.transform, new Vector2(0f, -200f), "MAIN MENU", panelRounded);

            LevelCompleteUI ui = canvasTransform.gameObject.AddComponent<LevelCompleteUI>();
            SerializedObject so = new SerializedObject(ui);
            so.FindProperty("panelRoot").objectReferenceValue = backdrop;
            so.FindProperty("storyText").objectReferenceValue = story;
            so.FindProperty("secretsText").objectReferenceValue = secrets;
            so.FindProperty("nextButtonLabel").objectReferenceValue = nextBtn.GetComponentInChildren<Text>();
            so.FindProperty("replayButton").objectReferenceValue = replayBtn;
            so.FindProperty("nextLevelButton").objectReferenceValue = nextBtn;
            so.FindProperty("mainMenuButton").objectReferenceValue = menuBtn;
            so.ApplyModifiedPropertiesWithoutUndo();

            backdrop.SetActive(false);
            return ui;
        }

        private static Text CreateUiText(string name, Transform parent, Vector2 pos, Vector2 size, string content, int fontSize, FontStyle style, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            Text t = go.AddComponent<Text>();
            t.text = content;
            t.fontSize = fontSize;
            t.fontStyle = style;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = color;
            t.raycastTarget = false;
            EF001SceneSetup.AssignBuiltinFont(t);
            return t;
        }

        private static void BuildMainMenuScene()
        {
            Sprite panelRounded = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/GlassPanelRounded.png");
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(0f, 0f, -10f);
            Camera cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.04f, 0.06f, 0.09f, 1f);

            GameObject esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<StandaloneInputModule>();

            GameObject canvasGo = new GameObject("MainMenuCanvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            CreateUiText("Title", canvasGo.transform, new Vector2(0f, 200f), new Vector2(900f, 90f),
                "ECHO//FAULT", 72, FontStyle.Bold, new Color(0.52f, 0.94f, 1f, 1f));
            CreateUiText("Tagline", canvasGo.transform, new Vector2(0f, 128f), new Vector2(800f, 44f),
                "THE WORLD REMEMBERS.", 26, FontStyle.Normal, new Color(0.80f, 0.90f, 0.98f, 0.85f));
            CreateUiText("LevelLabel", canvasGo.transform, new Vector2(0f, 48f), new Vector2(900f, 40f),
                "WORLD 01: THE AWAKENING  —  LEVEL 01: THE FIRST SIGNAL", 22, FontStyle.Bold, new Color(0.65f, 0.85f, 0.95f, 0.9f));

            PressTouchButton playBtn = EF001SceneSetup.CreateMenuGlassButton("PlayLevelButton", canvasGo.transform, new Vector2(0f, -50f), "ENTER SIMULATION", panelRounded);
            PressTouchButton testBtn = EF001SceneSetup.CreateMenuGlassButton("MovementTestButton", canvasGo.transform, new Vector2(0f, -150f), "MOVEMENT TEST", panelRounded);

            MainMenuUI menuUI = canvasGo.AddComponent<MainMenuUI>();
            SerializedObject so = new SerializedObject(menuUI);
            so.FindProperty("playLevelButton").objectReferenceValue = playBtn;
            so.FindProperty("movementTestButton").objectReferenceValue = testBtn;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, MainScenePath);
        }

        private static void UpdateBuildSettings()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(MainScenePath, true),
                new EditorBuildSettingsScene(Level01ScenePath, true),
                new EditorBuildSettingsScene(MovementTestScenePath, true)
            };
        }

        private static void SpawnScaled(GameObject prefab, Transform parent, string name, Vector2 pos, Vector2 sizeUnits)
        {
            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            go.name = name;
            go.transform.position = new Vector3(pos.x, pos.y, 0f);
            go.transform.localScale = new Vector3(sizeUnits.x / 16f, sizeUnits.y / 16f, 1f);
        }

        private static void SpawnMovingPlatform(GameObject prefab, Transform parent, string name, Vector2 pos, Vector2 sizeUnits, Vector2 travelOffset, float speed)
        {
            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            go.name = name;
            go.transform.position = new Vector3(pos.x, pos.y, 0f);
            go.transform.localScale = new Vector3(sizeUnits.x / 16f, sizeUnits.y / 16f, 1f);
            MovingPlatform mp = go.GetComponent<MovingPlatform>();
            SerializedObject so = new SerializedObject(mp);
            so.FindProperty("travelOffset").vector2Value = travelOffset;
            so.FindProperty("speed").floatValue = speed;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SpawnSurgeTrap(GameObject prefab, Transform parent, string name, Vector2 pos, SurgeTrap.ActivationMode mode, float initialDelay)
        {
            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            go.name = name;
            go.transform.position = new Vector3(pos.x, pos.y, 0f);
            SurgeTrap trap = go.GetComponent<SurgeTrap>();
            SerializedObject so = new SerializedObject(trap);
            so.FindProperty("mode").enumValueIndex = (int)mode;
            so.FindProperty("initialDelay").floatValue = initialDelay;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SpawnCheckpoint(GameObject prefab, Transform parent, string name, Vector2 pos)
        {
            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            go.name = name;
            go.transform.position = new Vector3(pos.x, pos.y, 0f);
        }

        private static void SpawnClue(GameObject prefab, Transform parent, Vector2 pos, string message)
        {
            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            go.transform.position = new Vector3(pos.x, pos.y, 0f);
            EnvironmentalClue clue = go.GetComponent<EnvironmentalClue>();
            SerializedObject so = new SerializedObject(clue);
            so.FindProperty("message").stringValue = message;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
