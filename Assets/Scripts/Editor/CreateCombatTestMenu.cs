using RogueAction2D.Combat;
using RogueAction2D.Progression;
using RogueAction2D.Prototype;
using UnityEditor.SceneManagement;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

namespace RogueAction2D.EditorTools
{
    public static class CreateCombatTestMenu
    {
        [MenuItem("Tools/RogueAction2D/Create Bat Enemy")]
        private static void CreateBatEnemy()
        {
            GameObject root = TestEntityFactory.CreateBat(new Vector3(2f, 0f, 0f));
            Selection.activeGameObject = root;
        }

        [MenuItem("Tools/RogueAction2D/Create Combat Sandbox Scene")]
        private static void CreateCombatSandboxScene()
        {
            GenerateCombatSandboxScene();
        }

        [MenuItem("Tools/RogueAction2D/Create Forest Intro Scene")]
        private static void CreateForestIntroScene()
        {
            GenerateForestIntroScene();
        }

        [MenuItem("Tools/RogueAction2D/Create Crooked Cottage Interior Scene")]
        private static void CreateCrookedCottageInteriorScene()
        {
            GenerateCrookedCottageInteriorScene();
        }

        [MenuItem("Tools/RogueAction2D/Create Ritual Cellar Scene")]
        private static void CreateRitualCellarScene()
        {
            GenerateRitualCellarScene();
        }

        [MenuItem("Tools/RogueAction2D/Clear Enemies In Current Scene")]
        private static void ClearEnemiesInCurrentScene()
        {
            Scene scene = SceneManager.GetActiveScene();
            int removed = RogueMapEditorUtility.ClearEnemiesInCurrentScene();
            if (scene.IsValid())
            {
                EditorSceneManager.SaveScene(scene);
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"RogueAction2D: cleared {removed} enemies from {scene.name}.");
        }

        [MenuItem("Tools/RogueAction2D/Clear Enemies In All Chapter Scenes")]
        private static void ClearEnemiesInAllChapterScenes()
        {
            ClearEnemiesInAllChapterScenesInternal();
        }

        public static void GenerateCombatSandboxScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            TestEntityFactory.CreateBootstrap();
            GameObject player = TestEntityFactory.CreatePlayer(new Vector3(-5f, -1.5f, 0f));
            TestEntityFactory.CreateCamera(new Vector3(0f, 0f, -10f), player.transform);
            TestEntityFactory.CreateCheckpoint(new Vector3(3.5f, -1.8f, 0f));

            CreatePlatform("Ground", new Vector2(2f, -2.5f), new Vector2(28f, 1.2f));
            CreatePlatform("Platform A", new Vector2(1.5f, 0.25f), new Vector2(4.5f, 0.7f));
            CreatePlatform("Platform B", new Vector2(6.8f, 1.8f), new Vector2(4.2f, 0.7f));
            CreatePlatform("Platform C", new Vector2(-3.8f, 1.1f), new Vector2(3.4f, 0.7f));
            CreatePlatform("Platform D", new Vector2(10.5f, 0.35f), new Vector2(4.6f, 0.7f));
            CreatePlatform("Platform E", new Vector2(13.1f, 2.85f), new Vector2(4.8f, 0.7f));
            CreateWall("Wall Left", new Vector2(-11.2f, -0.2f), new Vector2(1f, 7.2f));
            CreateWall("Wall Right", new Vector2(15.8f, 0.5f), new Vector2(1f, 8f));

            Selection.activeGameObject = player;

            string sceneDirectory = "Assets/Scenes";
            string scenePath = $"{sceneDirectory}/CombatSandbox.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            AssetDatabase.SaveAssets();
        }

        public static void GenerateForestIntroScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            TestEntityFactory.CreateBootstrap();
            GameObject player = TestEntityFactory.CreatePlayer(new Vector3(-8.2f, -1.5f, 0f));
            TestEntityFactory.CreateCamera(new Vector3(0f, 0f, -10f), player.transform);
            TestEntityFactory.CreateCheckpoint(new Vector3(-3.3f, -1.8f, 0f));
            TestEntityFactory.CreateCheckpoint(new Vector3(11.1f, -1.8f, 0f));
            TestEntityFactory.CreateCheckpoint(new Vector3(14.8f, 4.15f, 0f));
            TestEntityFactory.CreateCheckpoint(new Vector3(28.7f, 5.55f, 0f));
            TestEntityFactory.CreateCheckpoint(new Vector3(46.9f, 5.85f, 0f));
            TestEntityFactory.CreateCheckpoint(new Vector3(63.6f, 5.95f, 0f));
            TestEntityFactory.CreateCheckpoint(new Vector3(80.6f, 5.15f, 0f));
            TestEntityFactory.CreateCheckpoint(new Vector3(98.4f, 6.05f, 0f));
            TestEntityFactory.CreateAbilityShrine(new Vector3(10.8f, 2.75f, 0f), PlayerAbility.DoubleJump, "Second Step Relic", "Hansel's mark warms in your hand. Gretel remembers the second leap.");

            CreatePlatform("Ground", new Vector2(49.8f, -2.5f), new Vector2(126f, 1.2f));
            CreatePlatform("Platform A", new Vector2(-4.2f, -0.2f), new Vector2(4.8f, 0.7f));
            CreatePlatform("Platform B", new Vector2(1.4f, 1.2f), new Vector2(4.6f, 0.7f));
            CreatePlatform("Platform C", new Vector2(7.8f, 2.15f), new Vector2(5.2f, 0.7f));
            CreatePlatform("Platform D", new Vector2(14.2f, 0.9f), new Vector2(5.8f, 0.7f));
            CreatePlatform("Platform E", new Vector2(20.4f, 2.75f), new Vector2(5.1f, 0.7f));
            CreatePlatform("Platform F", new Vector2(17.6f, 3.95f), new Vector2(4f, 0.65f));
            CreatePlatform("Platform G", new Vector2(13.6f, 4.95f), new Vector2(4.1f, 0.62f));
            CreatePlatform("Platform H", new Vector2(21.4f, 5.75f), new Vector2(4.8f, 0.62f));
            CreatePlatform("Platform I", new Vector2(26f, 4.75f), new Vector2(3.8f, 0.62f));
            CreatePlatform("Platform J", new Vector2(28.1f, 2.7f), new Vector2(4.8f, 0.68f));
            CreatePlatform("Platform K", new Vector2(31.2f, 6.25f), new Vector2(4.9f, 0.62f));
            CreatePlatform("Platform L", new Vector2(33.2f, 4.55f), new Vector2(3.8f, 0.62f));
            CreatePlatform("Platform M", new Vector2(38.1f, 6.95f), new Vector2(4.6f, 0.62f));
            CreatePlatform("Platform N", new Vector2(41.6f, 4.8f), new Vector2(4.3f, 0.62f));
            CreatePlatform("Platform O", new Vector2(45.8f, 6.15f), new Vector2(4.7f, 0.62f));
            CreatePlatform("Platform P", new Vector2(49.5f, 3.75f), new Vector2(4.6f, 0.64f));
            CreatePlatform("Platform Q", new Vector2(54.1f, 5.2f), new Vector2(4.8f, 0.62f));
            CreatePlatform("Platform R", new Vector2(57.8f, 7.1f), new Vector2(4.4f, 0.62f));
            CreatePlatform("Platform S", new Vector2(61.8f, 5.95f), new Vector2(4.1f, 0.62f));
            CreatePlatform("Platform T", new Vector2(65.5f, 4.2f), new Vector2(3.8f, 0.62f));
            CreatePlatform("Platform U", new Vector2(68.8f, 6.55f), new Vector2(4.1f, 0.62f));
            CreatePlatform("Platform V", new Vector2(72.2f, 5.15f), new Vector2(4.4f, 0.62f));
            CreatePlatform("Platform W", new Vector2(76f, 6.05f), new Vector2(4.1f, 0.62f));
            CreatePlatform("Platform X", new Vector2(79.5f, 4.45f), new Vector2(3.9f, 0.62f));
            CreatePlatform("Platform Y", new Vector2(82.8f, 6.2f), new Vector2(4.2f, 0.62f));
            CreatePlatform("Platform Z", new Vector2(85.7f, 5.15f), new Vector2(4.6f, 0.62f));
            CreatePlatform("Platform AA", new Vector2(89.8f, 6.05f), new Vector2(6.2f, 0.62f));
            CreatePlatform("Platform AB", new Vector2(100.2f, 6.05f), new Vector2(22.8f, 0.72f));
            CreatePlatform("Platform AC", new Vector2(112.6f, 6.05f), new Vector2(5.8f, 0.72f));
            CreateWall("Wall Left", new Vector2(-12.6f, -0.25f), new Vector2(1f, 7.4f));
            CreateWall("Wall Right", new Vector2(112.1f, 3.6f), new Vector2(1f, 16.6f));
            DecorateForestIntroScene();

            Selection.activeGameObject = player;

            string sceneDirectory = "Assets/Scenes";
            string scenePath = $"{sceneDirectory}/ForestIntro.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            EnsureSceneInBuildSettings(scenePath);
            GenerateCrookedCottageInteriorScene(false);
            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            RogueMapEditorUtility.ClearEnemiesInCurrentScene();
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), scenePath);
            AssetDatabase.SaveAssets();
        }

        public static void GenerateCrookedCottageInteriorScene()
        {
            GenerateCrookedCottageInteriorScene(true);
        }

        private static void GenerateCrookedCottageInteriorScene(bool openAfterCreate)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            TestEntityFactory.CreateBootstrap();
            GameObject player = TestEntityFactory.CreatePlayer(new Vector3(-9.2f, -1.5f, 0f));
            TestEntityFactory.CreateCamera(new Vector3(0f, 0f, -10f), player.transform);
            TestEntityFactory.CreateCheckpoint(new Vector3(-5.4f, -1.8f, 0f));
            TestEntityFactory.CreateCheckpoint(new Vector3(13.7f, 4.05f, 0f));
            TestEntityFactory.CreateCheckpoint(new Vector3(34.4f, 4.9f, 0f));
            TestEntityFactory.CreateCheckpoint(new Vector3(52.8f, 5.2f, 0f));

            CreatePlatform("Ground", new Vector2(24.8f, -2.55f), new Vector2(74f, 1.25f));
            CreatePlatform("Table Platform", new Vector2(-1.2f, -0.15f), new Vector2(4.1f, 0.72f));
            CreatePlatform("Shelf Lower", new Vector2(5.8f, 1.35f), new Vector2(4.7f, 0.68f));
            CreatePlatform("Shelf Upper", new Vector2(10.8f, 3.15f), new Vector2(4.6f, 0.62f));
            CreatePlatform("Oven Ledge", new Vector2(16.8f, 1.05f), new Vector2(4.9f, 0.72f));
            CreatePlatform("Rafter A", new Vector2(22.1f, 4.2f), new Vector2(4.3f, 0.62f));
            CreatePlatform("Rafter B", new Vector2(27.1f, 5.55f), new Vector2(4.8f, 0.62f));
            CreatePlatform("Rafter C", new Vector2(31.7f, 3.55f), new Vector2(4.1f, 0.62f));
            CreatePlatform("Back Passage", new Vector2(35.9f, 5.15f), new Vector2(4.6f, 0.62f));
            CreatePlatform("Spice Shelf", new Vector2(40.9f, 3.55f), new Vector2(4.2f, 0.64f));
            CreatePlatform("Hearth Bridge", new Vector2(45.4f, 1.05f), new Vector2(5.4f, 0.72f));
            CreatePlatform("Boss Catwalk A", new Vector2(50.2f, 4.45f), new Vector2(4.8f, 0.62f));
            CreatePlatform("Boss Catwalk B", new Vector2(54.9f, 6.05f), new Vector2(4.8f, 0.62f));
            CreatePlatform("Grate Ledge", new Vector2(59.2f, 4.9f), new Vector2(4.5f, 0.62f));
            CreateWall("Wall Left", new Vector2(-11.2f, 1.2f), new Vector2(1f, 10.4f));
            CreateWall("Wall Right", new Vector2(62.1f, 3.05f), new Vector2(1f, 15.8f));

            DecorateCrookedCottageInteriorScene();

            Selection.activeGameObject = player;

            string sceneDirectory = "Assets/Scenes";
            string scenePath = $"{sceneDirectory}/CrookedCottageInterior.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            EnsureSceneInBuildSettings(scenePath);
            GenerateRitualCellarScene(false);
            AssetDatabase.SaveAssets();

            if (!openAfterCreate)
            {
                EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
                RogueMapEditorUtility.ClearEnemiesInCurrentScene();
                EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), scenePath);
                return;
            }

            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            RogueMapEditorUtility.ClearEnemiesInCurrentScene();
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), scenePath);
        }

        public static void GenerateRitualCellarScene()
        {
            GenerateRitualCellarScene(true);
        }

        private static void GenerateRitualCellarScene(bool openAfterCreate)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            TestEntityFactory.CreateBootstrap();
            GameObject player = TestEntityFactory.CreatePlayer(new Vector3(-10.6f, -1.55f, 0f));
            TestEntityFactory.CreateCamera(new Vector3(0f, 0f, -10f), player.transform);
            TestEntityFactory.CreateCheckpoint(new Vector3(-6.8f, -1.8f, 0f));
            TestEntityFactory.CreateCheckpoint(new Vector3(19.2f, 2.9f, 0f));
            TestEntityFactory.CreateCheckpoint(new Vector3(43.8f, 4.7f, 0f));
            TestEntityFactory.CreateCheckpoint(new Vector3(64.6f, 5.3f, 0f));

            CreatePlatform("Ground", new Vector2(28.4f, -2.55f), new Vector2(88f, 1.25f));
            CreatePlatform("Platform A", new Vector2(-4.4f, -0.25f), new Vector2(4.8f, 0.72f));
            CreatePlatform("Platform B", new Vector2(2.4f, 1.2f), new Vector2(4.6f, 0.68f));
            CreatePlatform("Platform C", new Vector2(8.8f, 2.5f), new Vector2(5.4f, 0.68f));
            CreatePlatform("Platform D", new Vector2(15.6f, 0.95f), new Vector2(5.1f, 0.68f));
            CreatePlatform("Platform E", new Vector2(22.8f, 3.25f), new Vector2(5f, 0.68f));
            CreatePlatform("Platform F", new Vector2(30.9f, 1.15f), new Vector2(6.2f, 0.72f));
            CreatePlatform("Platform G", new Vector2(37.8f, 3.6f), new Vector2(5.4f, 0.68f));
            CreatePlatform("Platform H", new Vector2(44.4f, 5.0f), new Vector2(6.4f, 0.68f));
            CreatePlatform("Platform I", new Vector2(51.8f, 4.2f), new Vector2(4.8f, 0.64f));
            CreatePlatform("Platform J", new Vector2(58.1f, 6.05f), new Vector2(5.2f, 0.64f));
            CreatePlatform("Platform K", new Vector2(64.2f, 4.7f), new Vector2(4.8f, 0.64f));
            CreatePlatform("Platform L", new Vector2(69.8f, 5.45f), new Vector2(5.6f, 0.68f));
            CreateWall("Wall Left", new Vector2(-14.4f, 1.2f), new Vector2(1f, 12.4f));
            CreateWall("Wall Right", new Vector2(74.8f, 3.2f), new Vector2(1f, 17.2f));

            DecorateRitualCellarScene();
            Selection.activeGameObject = player;

            string sceneDirectory = "Assets/Scenes";
            string scenePath = $"{sceneDirectory}/RitualCellar.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            EnsureSceneInBuildSettings(scenePath);
            AssetDatabase.SaveAssets();

            if (!openAfterCreate)
            {
                EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
                RogueMapEditorUtility.ClearEnemiesInCurrentScene();
                EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), scenePath);
                return;
            }

            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            RogueMapEditorUtility.ClearEnemiesInCurrentScene();
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), scenePath);
        }

        public static void ClearEnemiesInAllChapterScenesInternal()
        {
            string[] scenePaths =
            {
                "Assets/Scenes/ForestIntro.unity",
                "Assets/Scenes/CrookedCottageInterior.unity",
                "Assets/Scenes/RitualCellar.unity",
            };

            for (int i = 0; i < scenePaths.Length; i++)
            {
                if (!System.IO.File.Exists(scenePaths[i]))
                {
                    continue;
                }

                Scene opened = EditorSceneManager.OpenScene(scenePaths[i], OpenSceneMode.Single);
                RogueMapEditorUtility.ClearEnemiesInCurrentScene();
                EditorSceneManager.SaveScene(opened, scenePaths[i]);
            }

            AssetDatabase.SaveAssets();
        }

        private static void DecorateForestIntroScene()
        {
            ForestSceneStyler.EnsureForestBackdrop();

            string[] platforms =
            {
                "Ground",
                "Platform A",
                "Platform B",
                "Platform C",
                "Platform D",
                "Platform E",
                "Platform F",
                "Platform G",
                "Platform H",
                "Platform I",
                "Platform J",
                "Platform K",
                "Platform L",
                "Platform M",
                "Platform N",
                "Platform O",
                "Platform P",
                "Platform Q",
                "Platform R",
                "Platform S",
                "Platform T",
                "Platform U",
                "Platform V",
                "Platform W",
                "Platform X",
                "Platform Y",
                "Platform Z",
                "Platform AA",
                "Platform AB",
                "Platform AC",
            };

            for (int i = 0; i < platforms.Length; i++)
            {
                GameObject platform = GameObject.Find(platforms[i]);
                if (platform != null)
                {
                    ForestSceneStyler.ApplyForestTerrain(platform, false);
                }
            }

            GameObject leftWall = GameObject.Find("Wall Left");
            if (leftWall != null)
            {
                ForestSceneStyler.ApplyForestTerrain(leftWall, true);
            }

            GameObject rightWall = GameObject.Find("Wall Right");
            if (rightWall != null)
            {
                ForestSceneStyler.ApplyForestTerrain(rightWall, true);
            }

            ForestSceneStyler.EnsureForestInteractives();
        }

        private static void DecorateCrookedCottageInteriorScene()
        {
            CottageInteriorStyler.EnsureInteriorBackdrop();

            string[] platforms =
            {
                "Ground",
                "Table Platform",
                "Shelf Lower",
                "Shelf Upper",
                "Oven Ledge",
                "Rafter A",
                "Rafter B",
                "Rafter C",
                "Back Passage",
                "Spice Shelf",
                "Hearth Bridge",
                "Boss Catwalk A",
                "Boss Catwalk B",
                "Grate Ledge",
            };

            for (int i = 0; i < platforms.Length; i++)
            {
                GameObject platform = GameObject.Find(platforms[i]);
                if (platform != null)
                {
                    CottageInteriorStyler.ApplyCottageTerrain(platform, false);
                }
            }

            GameObject leftWall = GameObject.Find("Wall Left");
            if (leftWall != null)
            {
                CottageInteriorStyler.ApplyCottageTerrain(leftWall, true);
            }

            GameObject rightWall = GameObject.Find("Wall Right");
            if (rightWall != null)
            {
                CottageInteriorStyler.ApplyCottageTerrain(rightWall, true);
            }

            CottageInteriorStyler.EnsureInteriorSetpieces();
        }

        private static void DecorateRitualCellarScene()
        {
            RitualCellarStyler.EnsureCellarBackdrop();

            string[] platforms =
            {
                "Ground",
                "Platform A",
                "Platform B",
                "Platform C",
                "Platform D",
                "Platform E",
                "Platform F",
                "Platform G",
                "Platform H",
                "Platform I",
                "Platform J",
                "Platform K",
                "Platform L",
            };

            for (int i = 0; i < platforms.Length; i++)
            {
                GameObject platform = GameObject.Find(platforms[i]);
                if (platform != null)
                {
                    RitualCellarStyler.ApplyCellarTerrain(platform, false);
                }
            }

            GameObject leftWall = GameObject.Find("Wall Left");
            if (leftWall != null)
            {
                RitualCellarStyler.ApplyCellarTerrain(leftWall, true);
            }

            GameObject rightWall = GameObject.Find("Wall Right");
            if (rightWall != null)
            {
                RitualCellarStyler.ApplyCellarTerrain(rightWall, true);
            }

            RitualCellarStyler.EnsureCellarSetpieces();
        }

        private static void CreatePlatform(string platformName, Vector2 position, Vector2 size)
        {
            GameObject platform = new(platformName);
            Undo.RegisterCreatedObjectUndo(platform, $"Create {platformName}");

            platform.transform.position = position;

            SpriteRenderer renderer = platform.AddComponent<SpriteRenderer>();
            renderer.sprite = BuildPlatformSprite();
            renderer.drawMode = SpriteDrawMode.Sliced;
            renderer.size = size;
            renderer.color = new Color(0.22f, 0.25f, 0.31f, 1f);

            BoxCollider2D collider2D = platform.AddComponent<BoxCollider2D>();
            collider2D.size = size;
        }

        private static void CreateWall(string wallName, Vector2 position, Vector2 size)
        {
            GameObject wall = new(wallName);
            Undo.RegisterCreatedObjectUndo(wall, $"Create {wallName}");

            wall.transform.position = position;

            SpriteRenderer renderer = wall.AddComponent<SpriteRenderer>();
            renderer.sprite = BuildPlatformSprite();
            renderer.drawMode = SpriteDrawMode.Sliced;
            renderer.size = size;
            renderer.color = new Color(0.18f, 0.2f, 0.26f, 1f);

            BoxCollider2D collider2D = wall.AddComponent<BoxCollider2D>();
            collider2D.size = size;
        }

        private static Sprite BuildPlatformSprite()
        {
            Texture2D texture = new(16, 16);
            Color[] pixels = new Color[16 * 16];

            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = Color.white;
            }

            texture.SetPixels(pixels);
            texture.Apply();

            return Sprite.Create(texture, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16f, 0, SpriteMeshType.FullRect, Vector4.zero);
        }

        private static void EnsureSceneInBuildSettings(string scenePath)
        {
            EditorBuildSettingsScene[] currentScenes = EditorBuildSettings.scenes;
            List<EditorBuildSettingsScene> updatedScenes = new();
            bool found = false;

            for (int i = 0; i < currentScenes.Length; i++)
            {
                EditorBuildSettingsScene scene = currentScenes[i];
                if (scene == null || string.IsNullOrWhiteSpace(scene.path))
                {
                    continue;
                }

                updatedScenes.Add(scene);
                if (scene.path == scenePath)
                {
                    found = true;
                }
            }

            if (!found)
            {
                updatedScenes.Add(new EditorBuildSettingsScene(scenePath, true));
                EditorBuildSettings.scenes = updatedScenes.ToArray();
            }
        }
    }
}
