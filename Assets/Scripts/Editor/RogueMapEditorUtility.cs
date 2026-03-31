using System.Collections.Generic;
using System.Linq;
using RogueAction2D.Combat;
using RogueAction2D.Enemy;
using RogueAction2D.Player;
using RogueAction2D.Progression;
using RogueAction2D.Prototype;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RogueAction2D.EditorTools
{
    internal static class RogueMapEditorUtility
    {
        private static Sprite _sharedSquareSprite;

        internal static GameObject EnsureBootstrap()
        {
            RogueAction2D.GameBootstrap bootstrap = Object.FindFirstObjectByType<RogueAction2D.GameBootstrap>();
            if (bootstrap != null)
            {
                return bootstrap.gameObject;
            }

            GameObject created = TestEntityFactory.CreateBootstrap();
            MarkSceneDirty();
            return created;
        }

        internal static Camera CreateCamera(Vector3 position, Transform followTarget)
        {
            Camera camera = TestEntityFactory.CreateCamera(position, followTarget);
            MarkSceneDirty();
            return camera;
        }

        internal static GameObject CreatePlayer(Vector3 position)
        {
            GameObject player = TestEntityFactory.CreatePlayer(position);
            MarkSceneDirty();
            return player;
        }

        internal static GameObject CreateBat(Vector3 position)
        {
            GameObject bat = TestEntityFactory.CreateBat(position);
            MarkSceneDirty();
            return bat;
        }

        internal static int ClearEnemiesInCurrentScene()
        {
            Scene activeScene = SceneManager.GetActiveScene();
            HashSet<GameObject> enemyRoots = new();
            string[] enemyNames =
            {
                "bat enemy",
                "enemy",
                "charger",
                "shooter",
                "boss",
                "keeper",
                "matron",
                "maid",
                "cantor",
                "butler",
                "penitent",
                "butcher",
                "ladler",
                "caller",
                "warden",
            };

            void AddRootsByTraversal()
            {
                GameObject[] sceneRoots = activeScene.GetRootGameObjects();
                for (int i = 0; i < sceneRoots.Length; i++)
                {
                    Transform[] transforms = sceneRoots[i].GetComponentsInChildren<Transform>(true);
                    for (int j = 0; j < transforms.Length; j++)
                    {
                        GameObject candidate = transforms[j].gameObject;
                        if (candidate.scene != activeScene)
                        {
                            continue;
                        }

                        bool nameMatch = enemyNames.Contains(candidate.name);
                        if (!nameMatch)
                        {
                            string lowerName = candidate.name.ToLowerInvariant();
                            for (int k = 0; k < enemyNames.Length; k++)
                            {
                                if (lowerName.Contains(enemyNames[k]))
                                {
                                    nameMatch = true;
                                    break;
                                }
                            }
                        }

                        bool componentMatch =
                            candidate.GetComponent<BatEnemy>() != null ||
                            (candidate.GetComponent<Health>() != null && candidate.GetComponent<PlayerHealthController>() == null);

                        if (nameMatch || componentMatch)
                        {
                            enemyRoots.Add(candidate);
                        }
                    }
                }
            }

            AddRootsByTraversal();

            int removed = 0;
            foreach (GameObject root in enemyRoots)
            {
                Object.DestroyImmediate(root);
                removed++;
            }

            if (removed > 0)
            {
                MarkSceneDirty();
            }

            return removed;
        }

        internal static GameObject CreateCheckpoint(Vector3 position)
        {
            GameObject checkpoint = TestEntityFactory.CreateCheckpoint(position);
            MarkSceneDirty();
            return checkpoint;
        }

        internal static GameObject CreateAbilityShrine(Vector3 position, PlayerAbility ability, string label, string message)
        {
            GameObject shrine = TestEntityFactory.CreateAbilityShrine(position, ability, label, message);
            MarkSceneDirty();
            return shrine;
        }

        internal static GameObject CreatePlatform(string platformName, Vector3 position, Vector2 size, Color? tint = null)
        {
            GameObject platform = CreateSizedSpriteObject(platformName, position, size, tint ?? new Color(0.22f, 0.25f, 0.31f, 1f));
            BoxCollider2D collider2D = platform.AddComponent<BoxCollider2D>();
            collider2D.size = size;
            MarkSceneDirty();
            return platform;
        }

        internal static GameObject CreateWall(string wallName, Vector3 position, Vector2 size, Color? tint = null)
        {
            GameObject wall = CreateSizedSpriteObject(wallName, position, size, tint ?? new Color(0.18f, 0.2f, 0.26f, 1f));
            BoxCollider2D collider2D = wall.AddComponent<BoxCollider2D>();
            collider2D.size = size;
            MarkSceneDirty();
            return wall;
        }

        internal static GameObject CreateGate(string gateName, Vector3 position, Vector2 size)
        {
            GameObject root = new(gateName);
            Undo.RegisterCreatedObjectUndo(root, $"Create {gateName}");
            root.transform.position = position;

            BoxCollider2D gateCollider = root.AddComponent<BoxCollider2D>();
            gateCollider.size = size;

            float barWidth = Mathf.Clamp(size.x * 0.1f, 0.18f, 0.34f);
            Vector2 barSize = new(barWidth, size.y);
            float halfGap = Mathf.Max(size.x * 0.28f, 0.18f);

            SpriteRenderer left = CreateGateBar(root.transform, "Gate Bar Left", new Vector3(-halfGap, 0f, 0f), barSize);
            SpriteRenderer right = CreateGateBar(root.transform, "Gate Bar Right", new Vector3(halfGap, 0f, 0f), barSize);

            SimpleStageGate gate = root.AddComponent<SimpleStageGate>();
            gate.Configure(gateCollider, new[] { left, right });
            gate.SetPalette(new Color(0.33f, 0.92f, 1f, 0.95f), new Color(0.22f, 0.44f, 0.48f, 0.14f));
            gate.SetClosed(true);

            MarkSceneDirty();
            return root;
        }

        internal static GameObject CreateStageGoal(
            string goalName,
            Vector3 position,
            Vector2 triggerSize,
            string goalId,
            string goalLabel,
            string clearMessage,
            string bannerText,
            float bannerDuration,
            float fadeAlpha)
        {
            GameObject root = new(string.IsNullOrWhiteSpace(goalName) ? "Stage Goal" : goalName);
            Undo.RegisterCreatedObjectUndo(root, "Create Stage Goal");
            root.transform.position = position;

            BoxCollider2D trigger = root.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = triggerSize;

            GameObject glow = new("Glow");
            Undo.RegisterCreatedObjectUndo(glow, "Create Goal Glow");
            glow.transform.SetParent(root.transform);
            glow.transform.localPosition = new Vector3(0f, triggerSize.y * 0.33f, 0f);

            SpriteRenderer glowRenderer = glow.AddComponent<SpriteRenderer>();
            glowRenderer.sprite = GetSquareSprite();
            glowRenderer.color = new Color(0.72f, 1f, 0.82f, 0.75f);
            glowRenderer.transform.localScale = new Vector3(0.55f, 0.55f, 1f);
            glowRenderer.sortingOrder = 5;

            StageGoalTrigger goal = root.AddComponent<StageGoalTrigger>();
            goal.SetGlow(glowRenderer);
            goal.ConfigureGoal(goalLabel, clearMessage);
            goal.ConfigurePresentation(goalId, bannerText, bannerDuration, fadeAlpha);

            MarkSceneDirty();
            return root;
        }

        internal static GameObject CreateStoryBeat(
            string objectName,
            Vector3 position,
            Vector2 triggerSize,
            string storyBeatId,
            string requiredGoalId,
            string requiredStoryBeatId,
            string hudMessage,
            float hudDuration,
            string bannerText,
            float bannerDuration,
            float fadeAlpha,
            bool persistInSave,
            bool oneShot)
        {
            GameObject root = new(string.IsNullOrWhiteSpace(objectName) ? "Story Beat" : objectName);
            Undo.RegisterCreatedObjectUndo(root, "Create Story Beat");
            root.transform.position = position;

            BoxCollider2D trigger = root.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = triggerSize;

            GameObject accent = new("Accent");
            Undo.RegisterCreatedObjectUndo(accent, "Create Story Beat Accent");
            accent.transform.SetParent(root.transform);
            accent.transform.localPosition = new Vector3(0f, triggerSize.y * 0.32f, 0f);

            SpriteRenderer accentRenderer = accent.AddComponent<SpriteRenderer>();
            accentRenderer.sprite = GetSquareSprite();
            accentRenderer.color = new Color(1f, 0.44f, 0.28f, 0.45f);
            accentRenderer.transform.localScale = new Vector3(0.42f, 0.42f, 1f);
            accentRenderer.sortingOrder = 5;

            StoryBeatTrigger beat = root.AddComponent<StoryBeatTrigger>();
            beat.Configure(
                storyBeatId,
                requiredGoalId,
                requiredStoryBeatId,
                hudMessage,
                hudDuration,
                bannerText,
                bannerDuration,
                fadeAlpha,
                accentRenderer,
                persistInSave,
                oneShot);

            MarkSceneDirty();
            return root;
        }

        internal static GameObject CreateEncounterTrigger(
            Vector3 position,
            Vector2 triggerSize,
            string encounterId,
            string objectiveLabel,
            string startMessage,
            string clearMessage,
            SimpleStageGate primaryGate,
            SimpleStageGate secondaryGate,
            Health[] enemies)
        {
            GameObject root = new(string.IsNullOrWhiteSpace(encounterId) ? "Encounter Trigger" : encounterId);
            Undo.RegisterCreatedObjectUndo(root, "Create Encounter Trigger");
            root.transform.position = position;

            BoxCollider2D trigger = root.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = triggerSize;

            ArenaEncounterTrigger encounter = root.AddComponent<ArenaEncounterTrigger>();
            encounter.Configure(
                primaryGate,
                enemies ?? System.Array.Empty<Health>(),
                encounterId,
                objectiveLabel,
                startMessage,
                clearMessage,
                secondaryGate,
                null);

            MarkSceneDirty();
            return root;
        }

        internal static void ApplyForestTerrainToSelection(bool treatAsWall)
        {
            GameObject[] selection = Selection.gameObjects;
            for (int i = 0; i < selection.Length; i++)
            {
                ForestSceneStyler.ApplyForestTerrain(selection[i], treatAsWall);
            }

            MarkSceneDirty();
        }

        internal static void EnsureForestBackdrop()
        {
            ForestSceneStyler.EnsureForestBackdrop();
            MarkSceneDirty();
        }

        internal static void EnsureForestInteractives()
        {
            ForestSceneStyler.EnsureForestInteractives();
            MarkSceneDirty();
        }

        internal static void SaveActiveSceneWithPrompt()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (scene.IsValid() && !string.IsNullOrWhiteSpace(scene.path))
            {
                EditorSceneManager.SaveScene(scene);
                AssetDatabase.SaveAssets();
                return;
            }

            string path = EditorUtility.SaveFilePanelInProject(
                "Save Scene",
                string.IsNullOrWhiteSpace(scene.name) ? "NewScene" : scene.name,
                "unity",
                "Save the current map scene.");

            if (!string.IsNullOrWhiteSpace(path))
            {
                EditorSceneManager.SaveScene(scene, path);
                AssetDatabase.SaveAssets();
            }
        }

        internal static Vector3 GetSceneViewPivotOrFallback(Vector3 fallback)
        {
            return SceneView.lastActiveSceneView != null
                ? SceneView.lastActiveSceneView.pivot
                : fallback;
        }

        internal static Transform FindFollowTargetFromSelectionOrScene()
        {
            for (int i = 0; i < Selection.gameObjects.Length; i++)
            {
                GameObject selected = Selection.gameObjects[i];
                if (selected == null)
                {
                    continue;
                }

                if (selected.name.Contains("Player"))
                {
                    return selected.transform;
                }
            }

            PlayerRespawnController player = Object.FindFirstObjectByType<PlayerRespawnController>();
            return player != null ? player.transform : null;
        }

        internal static bool TryCollectEncounterSelection(out Health[] enemies, out SimpleStageGate primaryGate, out SimpleStageGate secondaryGate)
        {
            List<Health> enemyList = new();
            List<SimpleStageGate> gateList = new();

            for (int i = 0; i < Selection.gameObjects.Length; i++)
            {
                GameObject selected = Selection.gameObjects[i];
                if (selected == null)
                {
                    continue;
                }

                Health health = selected.GetComponent<Health>() ?? selected.GetComponentInParent<Health>();
                if (health != null && !enemyList.Contains(health))
                {
                    enemyList.Add(health);
                }

                SimpleStageGate gate = selected.GetComponent<SimpleStageGate>() ?? selected.GetComponentInParent<SimpleStageGate>();
                if (gate != null && !gateList.Contains(gate))
                {
                    gateList.Add(gate);
                }
            }

            enemies = enemyList.ToArray();
            primaryGate = gateList.Count > 0 ? gateList[0] : null;
            secondaryGate = gateList.Count > 1 ? gateList[1] : null;

            return enemies.Length > 0;
        }

        internal static void MarkSceneDirty()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (scene.IsValid())
            {
                EditorSceneManager.MarkSceneDirty(scene);
            }
        }

        private static GameObject CreateSizedSpriteObject(string objectName, Vector3 position, Vector2 size, Color tint)
        {
            GameObject root = new(objectName);
            Undo.RegisterCreatedObjectUndo(root, $"Create {objectName}");
            root.transform.position = position;

            SpriteRenderer renderer = root.AddComponent<SpriteRenderer>();
            renderer.sprite = GetSquareSprite();
            renderer.drawMode = SpriteDrawMode.Sliced;
            renderer.size = size;
            renderer.color = tint;

            return root;
        }

        private static SpriteRenderer CreateGateBar(Transform parent, string name, Vector3 localPosition, Vector2 size)
        {
            GameObject bar = new(name);
            Undo.RegisterCreatedObjectUndo(bar, $"Create {name}");
            bar.transform.SetParent(parent);
            bar.transform.localPosition = localPosition;

            SpriteRenderer renderer = bar.AddComponent<SpriteRenderer>();
            renderer.sprite = GetSquareSprite();
            renderer.drawMode = SpriteDrawMode.Sliced;
            renderer.size = size;
            renderer.color = new Color(0.32f, 0.95f, 1f, 0.95f);
            renderer.sortingOrder = 6;
            return renderer;
        }

        private static Sprite GetSquareSprite()
        {
            if (_sharedSquareSprite != null)
            {
                return _sharedSquareSprite;
            }

            Texture2D texture = new(16, 16);
            Color[] pixels = Enumerable.Repeat(Color.white, 16 * 16).ToArray();
            texture.SetPixels(pixels);
            texture.Apply();
            texture.hideFlags = HideFlags.HideAndDontSave;

            _sharedSquareSprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, 16f, 16f),
                new Vector2(0.5f, 0.5f),
                16f,
                0,
                SpriteMeshType.FullRect,
                Vector4.zero);
            _sharedSquareSprite.hideFlags = HideFlags.HideAndDontSave;
            return _sharedSquareSprite;
        }
    }
}
