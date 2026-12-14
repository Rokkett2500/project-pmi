#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace StarfallRush.Editor
{
    /// <summary>
    /// Membangun seluruh asset import setting, 7 prefab, 4 scene (MainMenu, Level1, Level2, Level3),
    /// UI lengkap dengan palet natural, serta mendaftarkan Build Settings.
    /// </summary>
    [InitializeOnLoad]
    public static class ProjectBuilder
    {
        private const string RootDir = "Assets/Games/StarfallRush";
        private const string SpritesDir = RootDir + "/Sprites";
        private const string FontsDir = RootDir + "/Fonts";
        private const string PrefabsDir = RootDir + "/Prefabs";
        private const string ScenesDir = RootDir + "/Scenes";
        private const string MainScenePath = RootDir + "/StarfallRush.unity";

        private struct LevelConfig
        {
            public int Number;
            public string Name;
            public string Description;
            public Color BackgroundColor;
            public Color PlanetColor;
            public Vector3 PlanetPos;
            public int TargetScore;
            public float TimeLimit;
            public float MeteorIntervalStart;
            public float MeteorIntervalMin;
            public float MeteorSpeedMin;
            public float MeteorSpeedMax;
            public float ChaserChance;
            public int ChaserFromWave;
            public bool EnableLasers;
            public int LaserFromWave;
            public float LaserIntervalStart;
            public float LaserIntervalMin;
            public float StarInterval;
            public float NovaChance;
        }

        static ProjectBuilder()
        {
            EditorApplication.delayCall += () =>
            {
                if (!EditorApplication.isPlayingOrWillChangePlaymode &&
                    !File.Exists(MainScenePath) &&
                    Directory.Exists(SpritesDir))
                {
                    BuildAll();
                }
            };
        }

        public static void BuildFromCLI()
        {
            BuildAll();
        }

        [MenuItem("Starfall Rush/Build Complete Project (4 Scenes & Prefabs)")]
        public static void BuildAll()
        {
            EnsureFolder(RootDir);
            EnsureFolder(PrefabsDir);
            EnsureFolder(ScenesDir);

            ConfigureSprites();

            Sprite rocketSprite = LoadSprite("player_ship.png");
            Sprite goldStarSprite = LoadSprite("star_gold.png");
            Sprite novaStarSprite = LoadSprite("star_nova.png");
            Sprite rockSprite = LoadSprite("meteor_rock.png");
            Sprite chaserSprite = LoadSprite("meteor_chaser.png");
            Sprite shieldSprite = LoadSprite("powerup_shield.png");
            Sprite magnetSprite = LoadSprite("powerup_magnet.png");
            Sprite healSprite = LoadSprite("powerup_heal.png");
            Sprite shieldBubbleSprite = LoadSprite("shield_bubble.png");
            Sprite softCircleSprite = LoadSprite("circle_soft.png");
            Sprite solidCircleSprite = LoadSprite("circle_solid.png");
            Sprite pixelSprite = LoadSprite("pixel.png");
            Sprite planetSprite = LoadSprite("planet.png");
            Sprite uiRoundSprite = LoadSprite("ui_round.png");
            Sprite bubbleFillSprite = LoadSprite("bubble_fill.png");
            Sprite bubbleRingSprite = LoadSprite("bubble_ring.png");
            Sprite bubblePillSprite = LoadSprite("bubble_pill.png");
            Sprite lockSprite = LoadSprite("lock_icon.png");
            Sprite laserIconSprite = LoadSprite("laser_icon.png");
            Sprite dashIconSprite = LoadSprite("dash_icon.png");

            GameObject goldStarPrefab = BuildStarPrefab("GoldStar", goldStarSprite, false, 10, 0.72f);
            GameObject novaStarPrefab = BuildStarPrefab("NovaStar", novaStarSprite, true, 30, 0.84f);
            GameObject rockPrefab = BuildMeteorPrefab("RockMeteor", rockSprite, false);
            GameObject chaserPrefab = BuildMeteorPrefab("ChaserMeteor", chaserSprite, true);
            GameObject shieldPrefab = BuildPowerUpPrefab("ShieldPowerUp", shieldSprite, PowerUpType.Shield);
            GameObject magnetPrefab = BuildPowerUpPrefab("MagnetPowerUp", magnetSprite, PowerUpType.Magnet);
            GameObject healPrefab = BuildPowerUpPrefab("HealPowerUp", healSprite, PowerUpType.Heal);
            GameObject laserPrefab = BuildLaserPrefab("LaserBeam", pixelSprite);

            List<string> scenePaths = new List<string>();
            scenePaths.Add(BuildMainMenuScene(
                rocketSprite, goldStarSprite, novaStarSprite, rockSprite, chaserSprite,
                shieldSprite, magnetSprite, healSprite, lockSprite, laserIconSprite, dashIconSprite,
                softCircleSprite, solidCircleSprite, planetSprite, uiRoundSprite,
                bubbleFillSprite, bubbleRingSprite, bubblePillSprite));

            LevelConfig[] levels = GetLevelConfigs();
            for (int i = 0; i < levels.Length; i++)
            {
                scenePaths.Add(BuildLevelScene(
                    levels[i],
                    rocketSprite,
                    goldStarSprite,
                    novaStarSprite,
                    rockSprite,
                    chaserSprite,
                    laserIconSprite,
                    shieldBubbleSprite,
                    solidCircleSprite,
                    softCircleSprite,
                    planetSprite,
                    pixelSprite,
                    uiRoundSprite,
                    bubbleFillSprite,
                    bubbleRingSprite,
                    bubblePillSprite,
                    goldStarPrefab,
                    novaStarPrefab,
                    rockPrefab,
                    chaserPrefab,
                    shieldPrefab,
                    magnetPrefab,
                    healPrefab,
                    laserPrefab));
            }

            List<EditorBuildSettingsScene> merged = new List<EditorBuildSettingsScene>();
            HashSet<string> existing = new HashSet<string>();
            if (EditorBuildSettings.scenes != null)
            {
                foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes)
                {
                    if (s == null || string.IsNullOrEmpty(s.path)) continue;
                    if (!merged.Exists(x => x.path == s.path))
                    {
                        merged.Add(s);
                        existing.Add(s.path);
                    }
                }
            }
            for (int i = 0; i < scenePaths.Count; i++)
            {
                if (!existing.Contains(scenePaths[i]))
                {
                    merged.Add(new EditorBuildSettingsScene(scenePaths[i], true));
                    existing.Add(scenePaths[i]);
                }
            }
            EditorBuildSettings.scenes = merged.ToArray();

            EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[StarfallRush] Selesai membangun StarfallRush.unity, 3 level scene, dan 8 prefab di " + RootDir);
        }

        private static LevelConfig[] GetLevelConfigs()
        {
            return new[]
            {
                new LevelConfig
                {
                    Number = 1,
                    Name = "Orbit Senja",
                    Description = "Pemanasan di orbit tenang. Kumpulkan Gold & Nova Star, bangun kombo x5, dan hindari hujan meteor.",
                    BackgroundColor = Palette.Level1Background,
                    PlanetColor = new Color(0.76f, 0.92f, 0.98f, 0.26f),
                    PlanetPos = new Vector3(5.6f, 2.2f, 4f),
                    TargetScore = 400,
                    TimeLimit = 75f,
                    MeteorIntervalStart = 0.95f,
                    MeteorIntervalMin = 0.55f,
                    MeteorSpeedMin = 2.4f,
                    MeteorSpeedMax = 3.3f,
                    ChaserChance = 0f,
                    ChaserFromWave = 99,
                    EnableLasers = false,
                    LaserFromWave = 99,
                    LaserIntervalStart = 7f,
                    LaserIntervalMin = 5f,
                    StarInterval = 0.72f,
                    NovaChance = 0.16f
                },
                new LevelConfig
                {
                    Number = 2,
                    Name = "Sabuk Asteroid",
                    Description = "Meteor berbatu semakin rapat dan Chaser Meteor mulai mengejar posisimu. Manfaatkan Shield & Magnet!",
                    BackgroundColor = Palette.Level2Background,
                    PlanetColor = new Color(0.78f, 0.86f, 1.00f, 0.26f),
                    PlanetPos = new Vector3(-5.8f, 2.1f, 4f),
                    TargetScore = 750,
                    TimeLimit = 85f,
                    MeteorIntervalStart = 0.80f,
                    MeteorIntervalMin = 0.44f,
                    MeteorSpeedMin = 2.8f,
                    MeteorSpeedMax = 3.9f,
                    ChaserChance = 0.25f,
                    ChaserFromWave = 1,
                    EnableLasers = false,
                    LaserFromWave = 99,
                    LaserIntervalStart = 6f,
                    LaserIntervalMin = 4f,
                    StarInterval = 0.66f,
                    NovaChance = 0.22f
                },
                new LevelConfig
                {
                    Number = 3,
                    Name = "Badai Kosmik",
                    Description = "Misi puncak! Hadapi kombinasi meteor cepat, Chaser Meteor, dan Laser Lane dengan garis peringatan.",
                    BackgroundColor = Palette.Level3Background,
                    PlanetColor = new Color(0.88f, 0.80f, 0.98f, 0.26f),
                    PlanetPos = new Vector3(5.2f, -1.6f, 4f),
                    TargetScore = 1200,
                    TimeLimit = 95f,
                    MeteorIntervalStart = 0.70f,
                    MeteorIntervalMin = 0.36f,
                    MeteorSpeedMin = 3.1f,
                    MeteorSpeedMax = 4.3f,
                    ChaserChance = 0.32f,
                    ChaserFromWave = 1,
                    EnableLasers = true,
                    LaserFromWave = 1,
                    LaserIntervalStart = 5.4f,
                    LaserIntervalMin = 3.2f,
                    StarInterval = 0.60f,
                    NovaChance = 0.28f
                }
            };
        }

        // ------------------------------------------------------------------
        // Sprite import & Prefabs
        // ------------------------------------------------------------------

        private static void ConfigureSprites()
        {
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { SpritesDir });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;

                string file = Path.GetFileName(path);
                bool isPixel = file == "pixel.png";
                bool isUiRound = file == "ui_round.png";
                bool isPill = file == "bubble_pill.png";
                float targetPpu = isPixel ? 8f : 64f;

                bool dirty = false;
                if (importer.textureType != TextureImporterType.Sprite)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    dirty = true;
                }
                if (importer.spriteImportMode != SpriteImportMode.Single)
                {
                    importer.spriteImportMode = SpriteImportMode.Single;
                    dirty = true;
                }
                if (!Mathf.Approximately(importer.spritePixelsPerUnit, targetPpu))
                {
                    importer.spritePixelsPerUnit = targetPpu;
                    dirty = true;
                }
                if (isUiRound && importer.spriteBorder != new Vector4(22f, 22f, 22f, 22f))
                {
                    importer.spriteBorder = new Vector4(22f, 22f, 22f, 22f);
                    dirty = true;
                }
                if (isPill && importer.spriteBorder != new Vector4(31f, 31f, 31f, 31f))
                {
                    importer.spriteBorder = new Vector4(31f, 31f, 31f, 31f);
                    dirty = true;
                }
                if (dirty) importer.SaveAndReimport();
            }
        }

        private static Sprite LoadSprite(string fileName)
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>(SpritesDir + "/" + fileName);
        }

        private static GameObject BuildStarPrefab(string name, Sprite sprite, bool isNova, int points, float baseScale)
        {
            GameObject go = new GameObject(name);
            go.transform.localScale = Vector3.one * baseScale;
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 2;

            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.45f;

            StarCollectible sc = go.AddComponent<StarCollectible>();
            SetField(sc, "isNova", isNova);
            SetField(sc, "basePoints", points);
            SetField(sc, "baseScale", baseScale);

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, PrefabsDir + "/" + name + ".prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }

        private static GameObject BuildMeteorPrefab(string name, Sprite sprite, bool isChaser)
        {
            GameObject go = new GameObject(name);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 3;

            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.52f;

            MeteorObstacle mo = go.AddComponent<MeteorObstacle>();
            SetField(mo, "isChaser", isChaser);

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, PrefabsDir + "/" + name + ".prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }

        private static GameObject BuildPowerUpPrefab(string name, Sprite sprite, PowerUpType type)
        {
            GameObject go = new GameObject(name);
            go.transform.localScale = Vector3.one * 0.85f;
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 3;

            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.46f;

            PowerUpItem item = go.AddComponent<PowerUpItem>();
            SetField(item, "type", type);

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, PrefabsDir + "/" + name + ".prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }

        private static GameObject BuildLaserPrefab(string name, Sprite pixelSprite)
        {
            GameObject go = new GameObject(name);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = pixelSprite;
            sr.sortingOrder = 1;
            sr.color = new Color(Palette.Terracotta.r, Palette.Terracotta.g, Palette.Terracotta.b, 0.4f);

            BoxCollider2D box = go.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(0.95f, 1f);

            go.AddComponent<LaserBeam>();

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, PrefabsDir + "/" + name + ".prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }

        // ------------------------------------------------------------------
        // MainMenu Scene
        // ------------------------------------------------------------------

        private static string BuildMainMenuScene(
            Sprite rocketSprite, Sprite goldStarSprite, Sprite novaStarSprite,
            Sprite rockSprite, Sprite chaserSprite, Sprite shieldSprite,
            Sprite magnetSprite, Sprite healSprite, Sprite lockSprite,
            Sprite laserIconSprite, Sprite dashIconSprite,
            Sprite softCircleSprite, Sprite solidCircleSprite, Sprite planetSprite, Sprite uiRoundSprite,
            Sprite bubbleFillSprite, Sprite bubbleRingSprite, Sprite bubblePillSprite)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Font titleFont = GetTitleFont();
            Font font = GetUiFont();
            Font symbolFont = GetBuiltinFont();

            CreateCamera(Palette.MenuBackground, false);

            GameObject bgGo = new GameObject("StarfieldBackdrop");
            StarfieldBackdrop bg = bgGo.AddComponent<StarfieldBackdrop>();
            SetField(bg, "dotSprite", softCircleSprite);
            SetField(bg, "planetSprite", planetSprite);
            SetField(bg, "planetPosition", new Vector3(5.8f, 2.3f, 4f));
            SetField(bg, "planetScale", 1.7f);
            SetField(bg, "planetTint", new Color(0.78f, 0.90f, 1.00f, 0.26f));

            GameObject canvasGo = CreateCanvas("MainMenuCanvas");
            MainMenuUI menuUi = canvasGo.AddComponent<MainMenuUI>();

            // ==================== 1. HOME PANEL (Judul Font Menarik + Ilustrasi + Play / Panduan / Setting / Exit) ====================
            GameObject homePanel = CreatePanel(canvasGo.transform, "HomePanel", Vector2.zero, Vector2.one,
                Vector2.zero, Vector2.zero, Color.clear);

            // Soft center bubble badge behind rocket emblem
            GameObject heroBubble = CreateBubbleDisc(homePanel.transform, "HeroBubble", bubbleFillSprite, bubbleRingSprite,
                new Color(0.18f, 0.30f, 0.44f, 0.86f), Palette.Sage, new Vector2(0.5f, 0.5f), new Vector2(0f, 174f), new Vector2(148f, 148f));
            AddMenuBob(heroBubble, 7f, 1.6f, 0f, 0f);
            CreateUiIcon(heroBubble.transform, "HeroRocket", rocketSprite,
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(96f, 96f), Color.white);

            Image gsImg = CreateUiIcon(homePanel.transform, "HeroGoldStar", goldStarSprite,
                new Vector2(0.5f, 0.5f), new Vector2(-126f, 186f), new Vector2(54f, 54f), Color.white);
            AddMenuBob(gsImg.gameObject, 6f, 2.1f, 1.1f, 18f);

            Image nsImg = CreateUiIcon(homePanel.transform, "HeroNovaStar", novaStarSprite,
                new Vector2(0.5f, 0.5f), new Vector2(126f, 186f), new Vector2(54f, 54f), Color.white);
            AddMenuBob(nsImg.gameObject, 6f, 2.0f, 2.4f, -18f);

            Image rmImg = CreateUiIcon(homePanel.transform, "HeroRock", rockSprite,
                new Vector2(0.5f, 0.5f), new Vector2(-214f, 134f), new Vector2(56f, 56f), new Color(1f, 1f, 1f, 0.85f));
            AddMenuBob(rmImg.gameObject, 5f, 1.4f, 0.5f, 14f);

            Image cmImg = CreateUiIcon(homePanel.transform, "HeroChaser", chaserSprite,
                new Vector2(0.5f, 0.5f), new Vector2(214f, 134f), new Vector2(56f, 56f), new Color(1f, 1f, 1f, 0.85f));
            AddMenuBob(cmImg.gameObject, 5f, 1.5f, 1.8f, -14f);

            // Title dengan Bauhaus 93 + Shadow lembut
            Text titleTxt = CreateText(homePanel.transform, "Title", "STARFALL RUSH", titleFont, 62, FontStyle.Normal,
                TextAnchor.MiddleCenter, Palette.TextMain, new Vector2(0.5f, 0.5f), new Vector2(0f, 44f), new Vector2(780f, 80f));
            Shadow titleShadow = titleTxt.gameObject.AddComponent<Shadow>();
            titleShadow.effectColor = new Color(0.12f, 0.21f, 0.32f, 0.68f);
            titleShadow.effectDistance = new Vector2(3f, -4f);

            Button playMenuBtn = CreateRoundedButton(homePanel.transform, "PlayMenuBtn", "PLAY", bubblePillSprite, font, 21,
                Palette.SageDark, Palette.TextMain, new Vector2(0.5f, 0.5f), new Vector2(0f, -54f), new Vector2(276f, 56f));
            Button howBtn = CreateRoundedButton(homePanel.transform, "HowToPlayBtn", "PANDUAN", bubblePillSprite, font, 17,
                Palette.Slate, Palette.TextMain, new Vector2(0.5f, 0.5f), new Vector2(0f, -120f), new Vector2(276f, 48f));
            Button settingsBtn = CreateRoundedButton(homePanel.transform, "SettingsBtn", "SETTING", bubblePillSprite, font, 17,
                Palette.Slate, Palette.TextMain, new Vector2(0.5f, 0.5f), new Vector2(0f, -178f), new Vector2(276f, 48f));
            Button quitBtn = CreateRoundedButton(homePanel.transform, "QuitBtn", "EXIT", bubblePillSprite, font, 17,
                Palette.Clay, Palette.TextMain, new Vector2(0.5f, 0.5f), new Vector2(0f, -236f), new Vector2(276f, 48f));

            // ==================== 2. LEVEL SELECT PANEL (3 Gelembung Kosmik Melayang) ====================
            GameObject levelSelectPanel = CreatePanel(canvasGo.transform, "LevelSelectPanel", Vector2.zero, Vector2.one,
                Vector2.zero, Vector2.zero, Color.clear);

            Button backLevelsBtn = CreateRoundedButton(levelSelectPanel.transform, "BackBtn", "< KEMBALI", bubblePillSprite, font, 14,
                Palette.Slate, Palette.TextMain, new Vector2(0f, 1f), new Vector2(114f, -52f), new Vector2(148f, 42f));
            CreateText(levelSelectPanel.transform, "LevelsHeader", "PILIH LEVEL", titleFont, 40, FontStyle.Normal,
                TextAnchor.MiddleCenter, Palette.TextMain, new Vector2(0.5f, 1f), new Vector2(0f, -52f), new Vector2(460f, 54f));

            // Titik-titik jalur penghubung antar bubble
            Vector2[] dotPositions =
            {
                new Vector2(-195f, 18f), new Vector2(-168f, 30f), new Vector2(-140f, 36f),
                new Vector2(140f, 36f), new Vector2(168f, 30f), new Vector2(195f, 18f)
            };
            for (int d = 0; d < dotPositions.Length; d++)
            {
                CreateUiIcon(levelSelectPanel.transform, "PathDot_" + d, solidCircleSprite,
                    new Vector2(0.5f, 0.5f), dotPositions[d], new Vector2(10f, 10f), new Color(0.86f, 0.94f, 1.00f, 0.55f));
            }

            LevelConfig[] levels = GetLevelConfigs();
            MainMenuUI.LevelCardRefs[] cardRefs = new MainMenuUI.LevelCardRefs[levels.Length];
            Vector2[] bubblePos = { new Vector2(-345f, -4f), new Vector2(0f, 34f), new Vector2(345f, -4f) };

            for (int i = 0; i < levels.Length; i++)
            {
                LevelConfig cfg = levels[i];
                Color accent = cfg.Number == 1 ? Palette.Sage : (cfg.Number == 2 ? Palette.Ochre : Palette.Terracotta);

                // Container per level node
                GameObject node = new GameObject("LevelNode_" + cfg.Number);
                node.transform.SetParent(levelSelectPanel.transform, false);
                RectTransform nodeRt = node.AddComponent<RectTransform>();
                nodeRt.anchorMin = new Vector2(0.5f, 0.5f);
                nodeRt.anchorMax = new Vector2(0.5f, 0.5f);
                nodeRt.anchoredPosition = bubblePos[i];
                nodeRt.sizeDelta = new Vector2(300f, 410f);

                // Bubble utama (lingkaran)
                GameObject bubble = CreateBubbleDisc(node.transform, "LevelBubble_" + cfg.Number, bubbleFillSprite, bubbleRingSprite,
                    Palette.Panel, accent, new Vector2(0.5f, 0.5f), new Vector2(0f, 42f), new Vector2(266f, 266f));
                AddMenuBob(bubble, 5f, 1.45f, i * 1.3f, 0f);
                Button bubbleBtn = bubble.AddComponent<Button>();
                bubbleBtn.targetGraphic = bubble.GetComponent<Image>();
                ColorBlock bcb = bubbleBtn.colors;
                bcb.normalColor = Color.white;
                bcb.highlightedColor = new Color(1.06f, 1.06f, 1.06f, 1f);
                bcb.pressedColor = new Color(0.92f, 0.92f, 0.92f, 1f);
                bcb.disabledColor = Color.white;
                bubbleBtn.colors = bcb;

                // Pill nomor level di atas bubble
                GameObject lvPill = CreateRoundedPanel(bubble.transform, "LevelPill", bubblePillSprite,
                    new Color(accent.r, accent.g, accent.b, 0.22f), new Vector2(0.5f, 1f), new Vector2(0f, -42f), new Vector2(114f, 28f));
                CreateText(lvPill.transform, "LevelNum", "LEVEL " + cfg.Number, font, 14, FontStyle.Normal,
                    TextAnchor.MiddleCenter, accent, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(106f, 24f));

                // Preview Visual di tengah bubble
                if (cfg.Number == 1)
                {
                    CreateUiIcon(bubble.transform, "IconA", goldStarSprite, new Vector2(0.5f, 0.5f), new Vector2(-38f, 14f), new Vector2(64f, 64f), Color.white);
                    CreateUiIcon(bubble.transform, "IconB", rockSprite, new Vector2(0.5f, 0.5f), new Vector2(38f, 14f), new Vector2(68f, 68f), Color.white);
                }
                else if (cfg.Number == 2)
                {
                    CreateUiIcon(bubble.transform, "IconA", rockSprite, new Vector2(0.5f, 0.5f), new Vector2(-38f, 14f), new Vector2(64f, 64f), Color.white);
                    CreateUiIcon(bubble.transform, "IconB", chaserSprite, new Vector2(0.5f, 0.5f), new Vector2(38f, 14f), new Vector2(68f, 68f), Color.white);
                }
                else
                {
                    CreateUiIcon(bubble.transform, "IconA", chaserSprite, new Vector2(0.5f, 0.5f), new Vector2(-38f, 14f), new Vector2(66f, 66f), Color.white);
                    CreateUiIcon(bubble.transform, "IconB", laserIconSprite, new Vector2(0.5f, 0.5f), new Vector2(38f, 14f), new Vector2(66f, 66f), Color.white);
                }

                CreateText(bubble.transform, "LevelTitle", cfg.Name, titleFont, 24, FontStyle.Normal,
                    TextAnchor.MiddleCenter, Palette.TextMain, new Vector2(0.5f, 0f), new Vector2(0f, 66f), new Vector2(220f, 32f));

                CreateText(bubble.transform, "TargetChip", cfg.TargetScore + " PTS  •  " + (int)cfg.TimeLimit + "s", font, 13,
                    FontStyle.Normal, TextAnchor.MiddleCenter, Palette.TextMuted,
                    new Vector2(0.5f, 0f), new Vector2(0f, 38f), new Vector2(200f, 22f));

                // Lock Overlay bulat di dalam bubble
                GameObject lockOverlay = CreateRoundedPanel(bubble.transform, "LockOverlay", bubbleFillSprite,
                    new Color(0.15f, 0.25f, 0.38f, 0.86f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(246f, 246f));
                Image lockImg = lockOverlay.GetComponent<Image>();
                lockImg.type = Image.Type.Simple;
                lockImg.preserveAspect = true;
                CreateUiIcon(lockOverlay.transform, "LockIcon", lockSprite, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(78f, 78f), Palette.TextMain);
                lockOverlay.SetActive(false);

                // Bagian bawah bubble: Bintang rating, Best Score, dan Pill Button MAIN
                Text starsTxt = CreateText(node.transform, "Stars", "☆ ☆ ☆", symbolFont, 26, FontStyle.Bold,
                    TextAnchor.MiddleCenter, Palette.Slate, new Vector2(0.5f, 0f), new Vector2(0f, 94f), new Vector2(220f, 32f));

                Text statusTxt = CreateText(node.transform, "Status", "TERBUKA", font, 12, FontStyle.Normal,
                    TextAnchor.MiddleLeft, Palette.Sand, new Vector2(0.5f, 0f), new Vector2(-48f, 68f), new Vector2(100f, 20f));
                Text bestTxt = CreateText(node.transform, "Best", "BEST -", font, 12, FontStyle.Normal,
                    TextAnchor.MiddleRight, Palette.TextMuted, new Vector2(0.5f, 0f), new Vector2(48f, 68f), new Vector2(100f, 20f));

                Button playBtn = CreateRoundedButton(node.transform, "PlayButton", "MAIN", bubblePillSprite, font, 16,
                    Palette.SageDark, Palette.TextMain, new Vector2(0.5f, 0f), new Vector2(0f, 26f), new Vector2(200f, 44f));

                cardRefs[i] = new MainMenuUI.LevelCardRefs
                {
                    levelNumber = cfg.Number,
                    statusText = statusTxt,
                    bestScoreText = bestTxt,
                    starsText = starsTxt,
                    bubbleButton = bubbleBtn,
                    playButton = playBtn,
                    playButtonLabel = playBtn.GetComponentInChildren<Text>(),
                    playButtonBg = playBtn.GetComponent<Image>(),
                    lockOverlay = lockOverlay
                };
            }
            levelSelectPanel.SetActive(false);

            // ==================== 3. MODAL PANDUAN VISUAL (Grid Gelembung Ikon) ====================
            GameObject howPanel = CreateFullOverlay(canvasGo.transform, "HowToPlayPanel", Palette.Overlay);
            GameObject howCard = CreateRoundedPanel(howPanel.transform, "Card", uiRoundSprite,
                Palette.Panel, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(700f, 460f));
            CreateText(howCard.transform, "Title", "PANDUAN", titleFont, 32, FontStyle.Normal,
                TextAnchor.MiddleCenter, Palette.Sand, new Vector2(0.5f, 1f), new Vector2(0f, -40f), new Vector2(540f, 42f));

            CreateVisualGuideTile(howCard.transform, bubbleFillSprite, bubbleRingSprite, font, rocketSprite, "WASD / Mouse", new Vector2(-234f, 54f), Palette.Sage);
            CreateVisualGuideTile(howCard.transform, bubbleFillSprite, bubbleRingSprite, font, dashIconSprite, "Shift : Dash", new Vector2(-78f, 54f), Palette.Ochre);
            CreateVisualGuideTile(howCard.transform, bubbleFillSprite, bubbleRingSprite, font, goldStarSprite, "+10 Poin", new Vector2(78f, 54f), Palette.Sand);
            CreateVisualGuideTile(howCard.transform, bubbleFillSprite, bubbleRingSprite, font, novaStarSprite, "+30 Poin", new Vector2(234f, 54f), Palette.Sage);

            CreateVisualGuideTile(howCard.transform, bubbleFillSprite, bubbleRingSprite, font, shieldSprite, "Shield", new Vector2(-234f, -88f), Palette.Sage);
            CreateVisualGuideTile(howCard.transform, bubbleFillSprite, bubbleRingSprite, font, magnetSprite, "Magnet", new Vector2(-78f, -88f), Palette.Ochre);
            CreateVisualGuideTile(howCard.transform, bubbleFillSprite, bubbleRingSprite, font, healSprite, "+1 Nyawa", new Vector2(78f, -88f), Palette.Terracotta);
            CreateVisualGuideTile(howCard.transform, bubbleFillSprite, bubbleRingSprite, font, chaserSprite, "Hindari", new Vector2(234f, -88f), Palette.Clay);

            Button closeHowBtn = CreateRoundedButton(howCard.transform, "CloseBtn", "TUTUP", bubblePillSprite, font, 16,
                Palette.SageDark, Palette.TextMain, new Vector2(0.5f, 0f), new Vector2(0f, 38f), new Vector2(184f, 44f));
            howPanel.SetActive(false);

            // ==================== 4. MODAL SETTING ====================
            GameObject settingsPanel = CreateFullOverlay(canvasGo.transform, "SettingsPanel", Palette.Overlay);
            GameObject setCard = CreateRoundedPanel(settingsPanel.transform, "Card", uiRoundSprite,
                Palette.Panel, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(490f, 390f));
            CreateText(setCard.transform, "Title", "SETTING", titleFont, 32, FontStyle.Normal,
                TextAnchor.MiddleCenter, Palette.Sand, new Vector2(0.5f, 1f), new Vector2(0f, -42f), new Vector2(400f, 42f));

            Button sfxBtn = CreateRoundedButton(setCard.transform, "SfxBtn", "SFX: ON", bubblePillSprite, font, 14,
                Palette.Slate, Palette.TextMain, new Vector2(0.5f, 0.5f), new Vector2(-115f, 70f), new Vector2(126f, 38f));
            Slider sfxSlider = CreateSlider(setCard.transform, "SfxSlider", bubblePillSprite, solidCircleSprite,
                Palette.Dim, Palette.Sage, Palette.TextMain, new Vector2(0.5f, 0.5f), new Vector2(68f, 70f), new Vector2(210f, 22f));

            Button musicBtn = CreateRoundedButton(setCard.transform, "MusicBtn", "Musik: ON", bubblePillSprite, font, 14,
                Palette.Slate, Palette.TextMain, new Vector2(0.5f, 0.5f), new Vector2(-115f, 12f), new Vector2(126f, 38f));
            Slider musicSlider = CreateSlider(setCard.transform, "MusicSlider", bubblePillSprite, solidCircleSprite,
                Palette.Dim, Palette.Ochre, Palette.TextMain, new Vector2(0.5f, 0.5f), new Vector2(68f, 12f), new Vector2(210f, 22f));

            Button resetBtn = CreateRoundedButton(setCard.transform, "ResetBtn", "Reset Progres", bubblePillSprite, font, 14,
                Palette.Clay, Palette.TextMain, new Vector2(0.5f, 0.5f), new Vector2(0f, -56f), new Vector2(230f, 40f));
            Button closeSettingsBtn = CreateRoundedButton(setCard.transform, "CloseSettingsBtn", "TUTUP", bubblePillSprite, font, 16,
                Palette.SageDark, Palette.TextMain, new Vector2(0.5f, 0f), new Vector2(0f, 40f), new Vector2(184f, 44f));
            settingsPanel.SetActive(false);

            SerializedObject so = new SerializedObject(menuUi);
            SerializedProperty cardsProp = so.FindProperty("levelCards");
            cardsProp.arraySize = cardRefs.Length;
            for (int i = 0; i < cardRefs.Length; i++)
            {
                SerializedProperty elem = cardsProp.GetArrayElementAtIndex(i);
                elem.FindPropertyRelative("levelNumber").intValue = cardRefs[i].levelNumber;
                elem.FindPropertyRelative("statusText").objectReferenceValue = cardRefs[i].statusText;
                elem.FindPropertyRelative("bestScoreText").objectReferenceValue = cardRefs[i].bestScoreText;
                elem.FindPropertyRelative("starsText").objectReferenceValue = cardRefs[i].starsText;
                elem.FindPropertyRelative("bubbleButton").objectReferenceValue = cardRefs[i].bubbleButton;
                elem.FindPropertyRelative("playButton").objectReferenceValue = cardRefs[i].playButton;
                elem.FindPropertyRelative("playButtonLabel").objectReferenceValue = cardRefs[i].playButtonLabel;
                elem.FindPropertyRelative("playButtonBg").objectReferenceValue = cardRefs[i].playButtonBg;
                elem.FindPropertyRelative("lockOverlay").objectReferenceValue = cardRefs[i].lockOverlay;
            }
            so.ApplyModifiedPropertiesWithoutUndo();

            SetField(menuUi, "homePanel", homePanel);
            SetField(menuUi, "levelSelectPanel", levelSelectPanel);
            SetField(menuUi, "playMenuButton", playMenuBtn);
            SetField(menuUi, "backFromLevelsButton", backLevelsBtn);

            SetField(menuUi, "howToPlayPanel", howPanel);
            SetField(menuUi, "howToPlayButton", howBtn);
            SetField(menuUi, "closeHowToPlayButton", closeHowBtn);
            SetField(menuUi, "settingsPanel", settingsPanel);
            SetField(menuUi, "settingsButton", settingsBtn);
            SetField(menuUi, "closeSettingsButton", closeSettingsBtn);
            SetField(menuUi, "sfxSlider", sfxSlider);
            SetField(menuUi, "musicSlider", musicSlider);
            SetField(menuUi, "sfxButton", sfxBtn);
            SetField(menuUi, "sfxLabel", sfxBtn.GetComponentInChildren<Text>());
            SetField(menuUi, "musicButton", musicBtn);
            SetField(menuUi, "musicLabel", musicBtn.GetComponentInChildren<Text>());
            SetField(menuUi, "resetButton", resetBtn);
            SetField(menuUi, "quitButton", quitBtn);

            CreateEventSystem();

            string path = MainScenePath;
            EditorSceneManager.SaveScene(scene, path);
            return path;
        }

        // ------------------------------------------------------------------
        // Level Scenes (Level1, Level2, Level3)
        // ------------------------------------------------------------------

        private static string BuildLevelScene(
            LevelConfig cfg,
            Sprite rocketSprite,
            Sprite goldStarSprite,
            Sprite novaStarSprite,
            Sprite rockSprite,
            Sprite chaserSprite,
            Sprite laserIconSprite,
            Sprite shieldBubbleSprite,
            Sprite solidCircleSprite,
            Sprite softCircleSprite,
            Sprite planetSprite,
            Sprite pixelSprite,
            Sprite uiRoundSprite,
            Sprite bubbleFillSprite,
            Sprite bubbleRingSprite,
            Sprite bubblePillSprite,
            GameObject goldStarPrefab,
            GameObject novaStarPrefab,
            GameObject rockPrefab,
            GameObject chaserPrefab,
            GameObject shieldPrefab,
            GameObject magnetPrefab,
            GameObject healPrefab,
            GameObject laserPrefab)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Font font = GetUiFont();
            Font titleFont = GetTitleFont();
            Font symbolFont = GetBuiltinFont();

            CreateCamera(cfg.BackgroundColor, true);

            // Backdrop
            GameObject bgGo = new GameObject("StarfieldBackdrop");
            StarfieldBackdrop bg = bgGo.AddComponent<StarfieldBackdrop>();
            SetField(bg, "dotSprite", softCircleSprite);
            SetField(bg, "planetSprite", planetSprite);
            SetField(bg, "planetPosition", cfg.PlanetPos);
            SetField(bg, "planetScale", 1.65f);
            SetField(bg, "planetTint", cfg.PlanetColor);

            // FxLibrary
            GameObject fxGo = new GameObject("FxLibrary");
            FxLibrary fx = fxGo.AddComponent<FxLibrary>();
            SetField(fx, "particleSprite", softCircleSprite);

            // LevelManager
            GameObject lmGo = new GameObject("LevelManager");
            LevelManager lm = lmGo.AddComponent<LevelManager>();
            SetField(lm, "levelNumber", cfg.Number);
            SetField(lm, "levelName", cfg.Name);
            SetField(lm, "levelDescription", cfg.Description);
            SetField(lm, "targetScore", cfg.TargetScore);
            SetField(lm, "timeLimit", cfg.TimeLimit);
            SetField(lm, "meteorIntervalStart", cfg.MeteorIntervalStart);
            SetField(lm, "meteorIntervalMin", cfg.MeteorIntervalMin);
            SetField(lm, "meteorSpeedMin", cfg.MeteorSpeedMin);
            SetField(lm, "meteorSpeedMax", cfg.MeteorSpeedMax);
            SetField(lm, "chaserChance", cfg.ChaserChance);
            SetField(lm, "chaserFromWave", cfg.ChaserFromWave);
            SetField(lm, "enableLasers", cfg.EnableLasers);
            SetField(lm, "laserFromWave", cfg.LaserFromWave);
            SetField(lm, "laserIntervalStart", cfg.LaserIntervalStart);
            SetField(lm, "laserIntervalMin", cfg.LaserIntervalMin);
            SetField(lm, "starInterval", cfg.StarInterval);
            SetField(lm, "novaChance", cfg.NovaChance);

            // WaveSpawner
            GameObject spawnerGo = new GameObject("WaveSpawner");
            WaveSpawner spawner = spawnerGo.AddComponent<WaveSpawner>();
            SetField(spawner, "goldStarPrefab", goldStarPrefab.GetComponent<StarCollectible>());
            SetField(spawner, "novaStarPrefab", novaStarPrefab.GetComponent<StarCollectible>());
            SetField(spawner, "rockMeteorPrefab", rockPrefab.GetComponent<MeteorObstacle>());
            SetField(spawner, "chaserMeteorPrefab", chaserPrefab.GetComponent<MeteorObstacle>());
            SetField(spawner, "shieldPrefab", shieldPrefab.GetComponent<PowerUpItem>());
            SetField(spawner, "magnetPrefab", magnetPrefab.GetComponent<PowerUpItem>());
            SetField(spawner, "healPrefab", healPrefab.GetComponent<PowerUpItem>());
            SetField(spawner, "laserPrefab", laserPrefab.GetComponent<LaserBeam>());

            // Player
            GameObject playerGo = new GameObject("Player");
            playerGo.tag = "Player";
            playerGo.transform.position = new Vector3(0f, -3.2f, 0f);
            playerGo.transform.localScale = Vector3.one * 0.68f;

            SpriteRenderer playerSr = playerGo.AddComponent<SpriteRenderer>();
            playerSr.sprite = rocketSprite;
            playerSr.sortingOrder = 5;

            Rigidbody2D rb = playerGo.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;

            CircleCollider2D col = playerGo.AddComponent<CircleCollider2D>();
            col.radius = 0.36f;

            GameObject thrusterPt = new GameObject("ThrusterPoint");
            thrusterPt.transform.SetParent(playerGo.transform, false);
            thrusterPt.transform.localPosition = new Vector3(0f, -0.78f, 0f);

            GameObject shieldVis = new GameObject("ShieldVisual");
            shieldVis.transform.SetParent(playerGo.transform, false);
            shieldVis.transform.localScale = Vector3.one * 1.32f;
            SpriteRenderer shieldSr = shieldVis.AddComponent<SpriteRenderer>();
            shieldSr.sprite = shieldBubbleSprite;
            shieldSr.color = Palette.Sage;
            shieldSr.sortingOrder = 6;
            shieldVis.SetActive(false);

            GameObject magnetVis = new GameObject("MagnetVisual");
            magnetVis.transform.SetParent(playerGo.transform, false);
            magnetVis.transform.localScale = Vector3.one * 1.65f;
            SpriteRenderer magnetSr = magnetVis.AddComponent<SpriteRenderer>();
            magnetSr.sprite = shieldBubbleSprite;
            magnetSr.color = new Color(Palette.Ochre.r, Palette.Ochre.g, Palette.Ochre.b, 0.55f);
            magnetSr.sortingOrder = 4;
            magnetVis.SetActive(false);

            PlayerController pc = playerGo.AddComponent<PlayerController>();
            SetField(pc, "bodyRenderer", playerSr);
            SetField(pc, "shieldVisual", shieldVis);
            SetField(pc, "magnetVisual", magnetVis);
            SetField(pc, "thrusterPoint", thrusterPt.transform);

            // UI Canvas
            BuildLevelUI(cfg, font, titleFont, symbolFont, pixelSprite, uiRoundSprite, bubbleFillSprite, bubbleRingSprite, bubblePillSprite, solidCircleSprite,
                rocketSprite, goldStarSprite, rockSprite, chaserSprite, laserIconSprite);
            CreateEventSystem();

            string path = ScenesDir + "/" + SceneLoader.LevelSceneName(cfg.Number) + ".unity";
            EditorSceneManager.SaveScene(scene, path);
            return path;
        }

        private static void BuildLevelUI(LevelConfig cfg, Font font, Font titleFont, Font symbolFont, Sprite pixelSprite,
            Sprite uiRoundSprite, Sprite bubbleFillSprite, Sprite bubbleRingSprite, Sprite bubblePillSprite, Sprite solidCircleSprite,
            Sprite rocketSprite, Sprite goldStarSprite, Sprite rockSprite, Sprite chaserSprite, Sprite laserIconSprite)
        {
            GameObject canvasGo = CreateCanvas("LevelCanvas");
            LevelUIController ui = canvasGo.AddComponent<LevelUIController>();

            // Floating popup layer behind panels
            GameObject popupLayerGo = new GameObject("PopupLayer");
            popupLayerGo.transform.SetParent(canvasGo.transform, false);
            RectTransform popupRt = popupLayerGo.AddComponent<RectTransform>();
            popupRt.anchorMin = Vector2.zero;
            popupRt.anchorMax = Vector2.one;
            popupRt.offsetMin = Vector2.zero;
            popupRt.offsetMax = Vector2.zero;

            // Top HUD bar
            GameObject hud = CreatePanel(canvasGo.transform, "HudBar", new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(0f, -68f), Vector2.zero, Palette.PanelSoft);

            Text levelBadge = CreateText(hud.transform, "LevelBadge", "LEVEL " + cfg.Number, font, 14, FontStyle.Bold,
                TextAnchor.MiddleLeft, Palette.Sage, new Vector2(0f, 0.5f), new Vector2(138f, 14f), new Vector2(236f, 22f));
            Text scoreTxt = CreateText(hud.transform, "ScoreText", "SKOR  0 / " + cfg.TargetScore, font, 18, FontStyle.Bold,
                TextAnchor.MiddleLeft, Palette.TextMain, new Vector2(0f, 0.5f), new Vector2(138f, -8f), new Vector2(236f, 26f));

            // Score progress track
            GameObject scoreTrack = CreatePanel(hud.transform, "ScoreTrack", new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(20f, 5f), new Vector2(256f, 10f), Palette.Dim);
            Image scoreFill = CreateFillImage(scoreTrack.transform, "ScoreFill", pixelSprite, Palette.Sage);

            // Combo center-left
            Text comboTxt = CreateText(hud.transform, "ComboText", "x1", font, 20, FontStyle.Bold,
                TextAnchor.MiddleCenter, Palette.Sand, new Vector2(0.5f, 0.5f), new Vector2(-150f, 8f), new Vector2(96f, 26f));
            GameObject comboTrack = CreatePanel(hud.transform, "ComboTrack", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(-198f, -18f), new Vector2(-102f, -12f), Palette.Dim);
            Image comboFill = CreateFillImage(comboTrack.transform, "ComboFill", pixelSprite, Palette.Sand);

            Text waveTxt = CreateText(hud.transform, "WaveText", "WAVE 1", font, 16, FontStyle.Bold,
                TextAnchor.MiddleCenter, Palette.TextMain, new Vector2(0.5f, 0.5f), new Vector2(-16f, 0f), new Vector2(110f, 30f));

            Text timeTxt = CreateText(hud.transform, "TimeText", "01:15", font, 22, FontStyle.Bold,
                TextAnchor.MiddleCenter, Palette.TextMain, new Vector2(0.5f, 0.5f), new Vector2(104f, 0f), new Vector2(96f, 32f));

            // Dash bar right of timer
            CreateText(hud.transform, "DashLabel", "DASH", font, 12, FontStyle.Bold,
                TextAnchor.MiddleCenter, Palette.TextMuted, new Vector2(0.5f, 0.5f), new Vector2(204f, 10f), new Vector2(72f, 20f));
            GameObject dashTrack = CreatePanel(hud.transform, "DashTrack", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(168f, -14f), new Vector2(240f, -8f), Palette.Dim);
            Image dashFill = CreateFillImage(dashTrack.transform, "DashFill", pixelSprite, Palette.Ochre);
            dashFill.fillAmount = 1f;

            // Lives + Health Bar
            Text livesTxt = CreateText(hud.transform, "LivesText", "♥ ♥ ♥", symbolFont, 22, FontStyle.Bold,
                TextAnchor.MiddleRight, Palette.Terracotta, new Vector2(1f, 0.5f), new Vector2(-290f, 8f), new Vector2(140f, 28f));
            GameObject livesTrack = CreatePanel(hud.transform, "LivesTrack", new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
                new Vector2(-336f, -18f), new Vector2(-220f, -12f), Palette.Dim);
            Image livesFill = CreateFillImage(livesTrack.transform, "LivesFill", pixelSprite, Palette.Terracotta);
            livesFill.fillAmount = 1f;

            Button sfxBtn = CreateRoundedButton(hud.transform, "HudSfxBtn", "SFX: ON", bubblePillSprite, font, 13,
                Palette.Slate, Palette.TextMain, new Vector2(1f, 0.5f), new Vector2(-154f, 0f), new Vector2(92f, 36f));
            Button pauseBtn = CreateRoundedButton(hud.transform, "PauseBtn", "JEDA", bubblePillSprite, font, 13,
                Palette.Slate, Palette.TextMain, new Vector2(1f, 0.5f), new Vector2(-56f, 0f), new Vector2(84f, 36f));

            Text powerUpTxt = CreateText(canvasGo.transform, "PowerUpStatus", "", font, 16, FontStyle.Bold,
                TextAnchor.UpperLeft, Palette.Sage, new Vector2(0f, 1f), new Vector2(170f, -92f), new Vector2(300f, 30f));

            // Wave Banner
            GameObject waveBanner = CreateRoundedPanel(canvasGo.transform, "WaveBanner", bubblePillSprite,
                Palette.Panel, new Vector2(0.5f, 0.5f), new Vector2(0f, 150f), new Vector2(250f, 54f));
            Text waveBannerTxt = CreateText(waveBanner.transform, "WaveBannerText", "WAVE 1", titleFont, 28, FontStyle.Normal,
                TextAnchor.MiddleCenter, Palette.Sand, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(230f, 44f));
            waveBanner.SetActive(false);

            // Countdown text
            Text countdownTxt = CreateText(canvasGo.transform, "CountdownText", "3", titleFont, 72, FontStyle.Normal,
                TextAnchor.MiddleCenter, Palette.Sand, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(280f, 96f));
            countdownTxt.gameObject.SetActive(false);

            // Intro Panel (Visual bubble icons, ringkas)
            GameObject introPanel = CreateFullOverlay(canvasGo.transform, "IntroPanel", Palette.Overlay);
            GameObject introCard = CreateRoundedPanel(introPanel.transform, "Card", uiRoundSprite,
                Palette.Panel, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(520f, 340f));
            Text introTitle = CreateText(introCard.transform, "Title", "LEVEL " + cfg.Number, titleFont, 32, FontStyle.Normal,
                TextAnchor.MiddleCenter, Palette.Sand, new Vector2(0.5f, 1f), new Vector2(0f, -44f), new Vector2(480f, 44f));

            GameObject b1 = CreateBubbleDisc(introCard.transform, "BubbleShip", bubbleFillSprite, bubbleRingSprite,
                Palette.PanelSoft, Palette.Sage, new Vector2(0.5f, 0.5f), new Vector2(-114f, 38f), new Vector2(92f, 92f));
            CreateUiIcon(b1.transform, "ShipIcon", rocketSprite, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(56f, 56f), Color.white);

            GameObject b2 = CreateBubbleDisc(introCard.transform, "BubbleStar", bubbleFillSprite, bubbleRingSprite,
                Palette.PanelSoft, Palette.Sand, new Vector2(0.5f, 0.5f), new Vector2(0f, 38f), new Vector2(92f, 92f));
            CreateUiIcon(b2.transform, "StarIcon", goldStarSprite, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(54f, 54f), Color.white);

            GameObject b3 = CreateBubbleDisc(introCard.transform, "BubbleThreat", bubbleFillSprite, bubbleRingSprite,
                Palette.PanelSoft, Palette.Terracotta, new Vector2(0.5f, 0.5f), new Vector2(114f, 38f), new Vector2(92f, 92f));
            Sprite threatSprite = cfg.Number == 1 ? rockSprite : (cfg.Number == 2 ? chaserSprite : laserIconSprite);
            CreateUiIcon(b3.transform, "ThreatIcon", threatSprite, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(58f, 58f), Color.white);

            Text introTarget = CreateText(introCard.transform, "Target", "", symbolFont, 16, FontStyle.Bold,
                TextAnchor.MiddleCenter, Palette.Sage, new Vector2(0.5f, 0.5f), new Vector2(0f, -38f), new Vector2(480f, 28f));
            Text introBest = CreateText(introCard.transform, "Best", "", font, 14, FontStyle.Normal,
                TextAnchor.MiddleCenter, Palette.TextMuted, new Vector2(0.5f, 0.5f), new Vector2(0f, -66f), new Vector2(400f, 24f));
            CreateText(introCard.transform, "ControlsHint", "WASD / Mouse   •   Shift: Dash   •   P: Jeda", font, 13,
                FontStyle.Normal, TextAnchor.MiddleCenter, Palette.TextMuted, new Vector2(0.5f, 0f), new Vector2(0f, 98f), new Vector2(480f, 22f));

            Button introStartBtn = CreateRoundedButton(introCard.transform, "StartBtn", "MULAI", bubblePillSprite, font, 16,
                Palette.SageDark, Palette.TextMain, new Vector2(0.5f, 0f), new Vector2(-88f, 44f), new Vector2(180f, 46f));
            Button introMenuBtn = CreateRoundedButton(introCard.transform, "MenuBtn", "MENU", bubblePillSprite, font, 15,
                Palette.Slate, Palette.TextMain, new Vector2(0.5f, 0f), new Vector2(102f, 44f), new Vector2(140f, 46f));

            // Pause Panel
            GameObject pausePanel = CreateFullOverlay(canvasGo.transform, "PausePanel", Palette.Overlay);
            GameObject pauseCard = CreateRoundedPanel(pausePanel.transform, "Card", uiRoundSprite,
                Palette.Panel, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(450f, 380f));
            CreateText(pauseCard.transform, "PauseTitle", "GAME DIJEDA", titleFont, 32, FontStyle.Normal,
                TextAnchor.MiddleCenter, Palette.TextMain, new Vector2(0.5f, 1f), new Vector2(0f, -44f), new Vector2(360f, 42f));
            Button resumeBtn = CreateRoundedButton(pauseCard.transform, "ResumeBtn", "Lanjutkan", bubblePillSprite, font, 16,
                Palette.SageDark, Palette.TextMain, new Vector2(0.5f, 0.5f), new Vector2(0f, 84f), new Vector2(310f, 44f));

            Button pauseSfxBtn = CreateRoundedButton(pauseCard.transform, "PauseSfxBtn", "SFX: ON", bubblePillSprite, font, 13,
                Palette.Slate, Palette.TextMain, new Vector2(0.5f, 0.5f), new Vector2(-100f, 22f), new Vector2(110f, 34f));
            Slider pauseSfxSlider = CreateSlider(pauseCard.transform, "PauseSfxSlider", bubblePillSprite, solidCircleSprite,
                Palette.Dim, Palette.Sage, Palette.TextMain, new Vector2(0.5f, 0.5f), new Vector2(68f, 22f), new Vector2(190f, 20f));

            Button pauseMusicBtn = CreateRoundedButton(pauseCard.transform, "PauseMusicBtn", "Musik: ON", bubblePillSprite, font, 13,
                Palette.Slate, Palette.TextMain, new Vector2(0.5f, 0.5f), new Vector2(-100f, -30f), new Vector2(110f, 34f));
            Slider pauseMusicSlider = CreateSlider(pauseCard.transform, "PauseMusicSlider", bubblePillSprite, solidCircleSprite,
                Palette.Dim, Palette.Ochre, Palette.TextMain, new Vector2(0.5f, 0.5f), new Vector2(68f, -30f), new Vector2(190f, 20f));

            Button restartPauseBtn = CreateRoundedButton(pauseCard.transform, "RestartPauseBtn", "Ulangi Level", bubblePillSprite, font, 15,
                Palette.Slate, Palette.TextMain, new Vector2(0.5f, 0f), new Vector2(-80f, 44f), new Vector2(146f, 42f));
            Button pauseMenuBtn = CreateRoundedButton(pauseCard.transform, "PauseMenuBtn", "Main Menu", bubblePillSprite, font, 15,
                Palette.Clay, Palette.TextMain, new Vector2(0.5f, 0f), new Vector2(80f, 44f), new Vector2(146f, 42f));
            pausePanel.SetActive(false);

            // Result Panel (Win / Lose)
            GameObject resultPanel = CreateFullOverlay(canvasGo.transform, "ResultPanel", Palette.Overlay);
            GameObject resCard = CreateRoundedPanel(resultPanel.transform, "Card", uiRoundSprite,
                Palette.Panel, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(540f, 380f));
            Text resTitle = CreateText(resCard.transform, "ResultTitle", "LEVEL SELESAI!", titleFont, 34, FontStyle.Normal,
                TextAnchor.MiddleCenter, Palette.Sage, new Vector2(0.5f, 1f), new Vector2(0f, -44f), new Vector2(480f, 44f));
            Text resSub = CreateText(resCard.transform, "ResultSub", "", font, 15, FontStyle.Normal,
                TextAnchor.MiddleCenter, Palette.TextMuted, new Vector2(0.5f, 1f), new Vector2(0f, -80f), new Vector2(480f, 32f));
            Text resStars = CreateText(resCard.transform, "ResultStars", "★ ★ ★", symbolFont, 34, FontStyle.Bold,
                TextAnchor.MiddleCenter, Palette.Sand, new Vector2(0.5f, 1f), new Vector2(0f, -120f), new Vector2(360f, 42f));
            GameObject newBestGo = CreateRoundedPanel(resCard.transform, "NewBestBadge", bubblePillSprite,
                Palette.Dim, new Vector2(0.5f, 1f), new Vector2(0f, -158f), new Vector2(180f, 26f));
            CreateText(newBestGo.transform, "Text", "★ REKOR BARU! ★", symbolFont, 13, FontStyle.Bold,
                TextAnchor.MiddleCenter, Palette.Sand, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(170f, 24f));
            Text resStats = CreateText(resCard.transform, "ResultStats", "", font, 15, FontStyle.Normal,
                TextAnchor.MiddleCenter, Palette.TextMain, new Vector2(0.5f, 0.5f), new Vector2(0f, -44f), new Vector2(480f, 96f));

            Button nextBtn = CreateRoundedButton(resCard.transform, "NextLevelBtn", "Level Berikutnya", bubblePillSprite, font, 15,
                Palette.SageDark, Palette.TextMain, new Vector2(0.5f, 0f), new Vector2(-148f, 44f), new Vector2(168f, 44f));
            Button retryBtn = CreateRoundedButton(resCard.transform, "RetryBtn", "Coba Lagi", bubblePillSprite, font, 15,
                Palette.Slate, Palette.TextMain, new Vector2(0.5f, 0f), new Vector2(20f, 44f), new Vector2(132f, 44f));
            Button resMenuBtn = CreateRoundedButton(resCard.transform, "ResultMenuBtn", "Main Menu", bubblePillSprite, font, 15,
                Palette.Dim, Palette.TextMain, new Vector2(0.5f, 0f), new Vector2(166f, 44f), new Vector2(132f, 44f));
            resultPanel.SetActive(false);

            // Wire LevelUIController
            SetField(ui, "popupFont", font);
            SetField(ui, "levelBadgeText", levelBadge);
            SetField(ui, "scoreText", scoreTxt);
            SetField(ui, "scoreProgressFill", scoreFill);
            SetField(ui, "comboText", comboTxt);
            SetField(ui, "comboFillBar", comboFill);
            SetField(ui, "waveText", waveTxt);
            SetField(ui, "timeText", timeTxt);
            SetField(ui, "livesText", livesTxt);
            SetField(ui, "livesFillBar", livesFill);
            SetField(ui, "dashFillBar", dashFill);
            SetField(ui, "powerUpText", powerUpTxt);
            SetField(ui, "waveBanner", waveBanner);
            SetField(ui, "waveBannerText", waveBannerTxt);
            SetField(ui, "countdownText", countdownTxt);
            SetField(ui, "popupLayer", popupRt);
            SetField(ui, "pauseButton", pauseBtn);
            SetField(ui, "hudSfxButton", sfxBtn);
            SetField(ui, "hudSfxLabel", sfxBtn.GetComponentInChildren<Text>());

            SetField(ui, "introPanel", introPanel);
            SetField(ui, "introTitleText", introTitle);
            SetField(ui, "introTargetText", introTarget);
            SetField(ui, "introBestText", introBest);
            SetField(ui, "introStartButton", introStartBtn);
            SetField(ui, "introMenuButton", introMenuBtn);

            SetField(ui, "pausePanel", pausePanel);
            SetField(ui, "resumeButton", resumeBtn);
            SetField(ui, "restartPauseButton", restartPauseBtn);
            SetField(ui, "pauseSfxButton", pauseSfxBtn);
            SetField(ui, "pauseSfxLabel", pauseSfxBtn.GetComponentInChildren<Text>());
            SetField(ui, "pauseSfxSlider", pauseSfxSlider);
            SetField(ui, "pauseMusicButton", pauseMusicBtn);
            SetField(ui, "pauseMusicLabel", pauseMusicBtn.GetComponentInChildren<Text>());
            SetField(ui, "pauseMusicSlider", pauseMusicSlider);
            SetField(ui, "pauseMenuButton", pauseMenuBtn);

            SetField(ui, "resultPanel", resultPanel);
            SetField(ui, "resultTitleText", resTitle);
            SetField(ui, "resultSubtitleText", resSub);
            SetField(ui, "resultStarsText", resStars);
            SetField(ui, "newBestBadge", newBestGo);
            SetField(ui, "resultStatsText", resStats);
            SetField(ui, "nextLevelButton", nextBtn);
            SetField(ui, "retryButton", retryBtn);
            SetField(ui, "resultMenuButton", resMenuBtn);
        }

        // ------------------------------------------------------------------
        // Scene & UI Helpers
        // ------------------------------------------------------------------

        private static void CreateCamera(Color bgColor, bool addShake)
        {
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(0f, 0f, -10f);
            Camera cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.backgroundColor = bgColor;
            cam.clearFlags = CameraClearFlags.SolidColor;
            camGo.AddComponent<AudioListener>();
            if (addShake) camGo.AddComponent<CameraShake>();
        }

        private static GameObject CreateCanvas(string name)
        {
            GameObject go = new GameObject(name);
            Canvas c = go.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler cs = go.AddComponent<CanvasScaler>();
            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(1280f, 720f);
            cs.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            return go;
        }

        private static void CreateEventSystem()
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        private static GameObject CreateFullOverlay(Transform parent, string name, Color color)
        {
            return CreatePanel(parent, name, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, color);
        }

        private static GameObject CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 offsetMin, Vector2 offsetMax, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Image img = go.AddComponent<Image>();
            img.color = color;
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            return go;
        }

        private static GameObject CreateRoundedPanel(Transform parent, string name, Sprite sprite, Color color,
            Vector2 anchor, Vector2 pos, Vector2 size)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Image img = go.AddComponent<Image>();
            img.sprite = sprite;
            img.type = Image.Type.Sliced;
            img.color = color;
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return go;
        }

        private static Image CreateFillImage(Transform parent, string name, Sprite pixelSprite, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Image img = go.AddComponent<Image>();
            img.sprite = pixelSprite;
            img.type = Image.Type.Filled;
            img.fillMethod = Image.FillMethod.Horizontal;
            img.fillAmount = 0f;
            img.color = color;
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return img;
        }

        private static Text CreateText(Transform parent, string name, string content, Font font, int size, FontStyle style,
            TextAnchor align, Color color, Vector2 anchor, Vector2 pos, Vector2 sizeDelta)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Text txt = go.AddComponent<Text>();
            txt.text = content;
            txt.font = font;
            txt.fontSize = size;
            txt.fontStyle = style;
            txt.alignment = align;
            txt.color = color;
            txt.horizontalOverflow = HorizontalWrapMode.Wrap;
            txt.verticalOverflow = VerticalWrapMode.Overflow;

            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = sizeDelta;
            return txt;
        }

        private static Button CreateRoundedButton(Transform parent, string name, string label, Sprite sprite, Font font,
            int fontSize, Color bgColor, Color textColor, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            GameObject go = CreateRoundedPanel(parent, name, sprite, bgColor, anchor, pos, size);
            Button btn = go.AddComponent<Button>();
            btn.targetGraphic = go.GetComponent<Image>();

            ColorBlock cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1.08f, 1.08f, 1.08f, 1f);
            cb.pressedColor = new Color(0.86f, 0.86f, 0.86f, 1f);
            cb.disabledColor = new Color(0.75f, 0.75f, 0.75f, 0.85f);
            btn.colors = cb;

            Text txt = CreateText(go.transform, "Label", label, font, fontSize, FontStyle.Bold,
                TextAnchor.MiddleCenter, textColor, new Vector2(0.5f, 0.5f), Vector2.zero, size);
            RectTransform trt = txt.GetComponent<RectTransform>();
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;

            return btn;
        }

        private static Slider CreateSlider(Transform parent, string name, Sprite trackSprite, Sprite knobSprite,
            Color trackColor, Color fillColor, Color knobColor, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent, false);
            RectTransform rt = root.AddComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            Slider slider = root.AddComponent<Slider>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 0.8f;

            GameObject bg = new GameObject("Background");
            bg.transform.SetParent(root.transform, false);
            Image bgImg = bg.AddComponent<Image>();
            bgImg.sprite = trackSprite;
            bgImg.type = Image.Type.Sliced;
            bgImg.color = trackColor;
            RectTransform bgRt = bg.GetComponent<RectTransform>();
            bgRt.anchorMin = new Vector2(0f, 0.25f);
            bgRt.anchorMax = new Vector2(1f, 0.75f);
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;

            GameObject fillArea = new GameObject("Fill Area");
            fillArea.transform.SetParent(root.transform, false);
            RectTransform faRt = fillArea.AddComponent<RectTransform>();
            faRt.anchorMin = new Vector2(0f, 0.25f);
            faRt.anchorMax = new Vector2(1f, 0.75f);
            faRt.offsetMin = Vector2.zero;
            faRt.offsetMax = Vector2.zero;

            GameObject fill = new GameObject("Fill");
            fill.transform.SetParent(fillArea.transform, false);
            Image fillImg = fill.AddComponent<Image>();
            fillImg.sprite = trackSprite;
            fillImg.type = Image.Type.Sliced;
            fillImg.color = fillColor;
            RectTransform fillRt = fill.GetComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = Vector2.zero;
            fillRt.offsetMax = Vector2.zero;

            GameObject handleArea = new GameObject("Handle Slide Area");
            handleArea.transform.SetParent(root.transform, false);
            RectTransform haRt = handleArea.AddComponent<RectTransform>();
            haRt.anchorMin = Vector2.zero;
            haRt.anchorMax = Vector2.one;
            haRt.offsetMin = new Vector2(8f, 0f);
            haRt.offsetMax = new Vector2(-8f, 0f);

            GameObject handle = new GameObject("Handle");
            handle.transform.SetParent(handleArea.transform, false);
            Image handleImg = handle.AddComponent<Image>();
            handleImg.sprite = knobSprite;
            handleImg.color = knobColor;
            RectTransform hRt = handle.GetComponent<RectTransform>();
            hRt.sizeDelta = new Vector2(20f, 20f);

            slider.fillRect = fillRt;
            slider.handleRect = hRt;
            slider.targetGraphic = handleImg;
            slider.direction = Slider.Direction.LeftToRight;
            return slider;
        }

        private static Image CreateUiIcon(Transform parent, string name, Sprite sprite, Vector2 anchor, Vector2 pos, Vector2 size, Color tint)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Image img = go.AddComponent<Image>();
            img.sprite = sprite;
            img.preserveAspect = true;
            img.raycastTarget = false;
            img.color = tint;
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return img;
        }

        private static GameObject CreateBubbleDisc(Transform parent, string name, Sprite fillSprite, Sprite ringSprite,
            Color fillColor, Color ringColor, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Image fillImg = go.AddComponent<Image>();
            fillImg.sprite = fillSprite;
            fillImg.preserveAspect = true;
            fillImg.color = fillColor;

            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            GameObject ringGo = new GameObject("Ring");
            ringGo.transform.SetParent(go.transform, false);
            Image ringImg = ringGo.AddComponent<Image>();
            ringImg.sprite = ringSprite;
            ringImg.preserveAspect = true;
            ringImg.raycastTarget = false;
            ringImg.color = ringColor;

            RectTransform rrt = ringGo.GetComponent<RectTransform>();
            rrt.anchorMin = Vector2.zero;
            rrt.anchorMax = Vector2.one;
            rrt.offsetMin = Vector2.zero;
            rrt.offsetMax = Vector2.zero;

            return go;
        }

        private static void CreateVisualGuideTile(Transform parent, Sprite bubbleFillSprite, Sprite bubbleRingSprite,
            Font font, Sprite icon, string label, Vector2 pos, Color ringColor)
        {
            GameObject tile = new GameObject("Tile_" + label);
            tile.transform.SetParent(parent, false);
            RectTransform rt = tile.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(138f, 130f);

            GameObject disc = CreateBubbleDisc(tile.transform, "Disc", bubbleFillSprite, bubbleRingSprite,
                Palette.PanelSoft, ringColor, new Vector2(0.5f, 0.5f), new Vector2(0f, 16f), new Vector2(92f, 92f));
            CreateUiIcon(disc.transform, "Icon", icon, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(50f, 50f), Color.white);
            CreateText(tile.transform, "Label", label, font, 14, FontStyle.Normal,
                TextAnchor.MiddleCenter, Palette.TextMain, new Vector2(0.5f, 0f), new Vector2(0f, 14f), new Vector2(136f, 24f));
        }

        private static void AddMenuBob(GameObject go, float amplitude, float speed, float phase, float rotSpeed)
        {
            MenuVisualBob bob = go.AddComponent<MenuVisualBob>();
            SetField(bob, "amplitude", amplitude);
            SetField(bob, "speed", speed);
            SetField(bob, "phaseOffset", phase);
            SetField(bob, "rotateSpeed", rotSpeed);
        }

        private static Font GetTitleFont()
        {
            Font f = AssetDatabase.LoadAssetAtPath<Font>(FontsDir + "/TitleFont.ttf");
            return f != null ? f : GetBuiltinFont();
        }

        private static Font GetUiFont()
        {
            Font f = AssetDatabase.LoadAssetAtPath<Font>(FontsDir + "/UiRoundedFont.ttf");
            return f != null ? f : GetBuiltinFont();
        }

        private static Font GetBuiltinFont()
        {
            Font f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (f == null) f = Resources.GetBuiltinResource<Font>("Arial.ttf");
            return f;
        }

        private static void SetField(Object target, string fieldName, object value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty prop = so.FindProperty(fieldName);
            if (prop == null)
            {
                Debug.LogWarning("[StarfallRush] Field not found: " + target.GetType().Name + "." + fieldName);
                return;
            }
            if (value is Object objVal) prop.objectReferenceValue = objVal;
            else if (value is int intVal) prop.intValue = intVal;
            else if (value is float floatVal) prop.floatValue = floatVal;
            else if (value is bool boolVal) prop.boolValue = boolVal;
            else if (value is string strVal) prop.stringValue = strVal;
            else if (value is Color colVal) prop.colorValue = colVal;
            else if (value is Vector3 v3Val) prop.vector3Value = v3Val;
            else if (value is Vector2 v2Val) prop.vector2Value = v2Val;
            else if (value is System.Enum enumVal) prop.enumValueIndex = System.Convert.ToInt32(enumVal);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace("\\", "/");
            string name = Path.GetFileName(path);
            if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, name);
        }
    }
}
#endif
