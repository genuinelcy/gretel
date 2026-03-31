using RogueAction2D.Player;
using RogueAction2D.Progression;
using RogueAction2D.Prototype;
using UnityEngine;

namespace RogueAction2D
{
    public static class ForestSceneStyler
    {
        private static Sprite _sharedSquareSprite;

        public static void EnsureForestBackdrop()
        {
            GameObject root = GameObject.Find("Forest Backdrop");
            if (root == null)
            {
                root = new GameObject("Forest Backdrop");
            }

            root.transform.position = Vector3.zero;

            EnsureBackdropPanel(root.transform, "Night Wash", new Vector3(26.5f, 2.4f, 0f), new Vector2(126f, 22f), new Color(0.05f, 0.05f, 0.09f, 1f), -60);
            EnsureBackdropPanel(root.transform, "Blood Haze", new Vector3(33f, 5.4f, 0f), new Vector2(106f, 7.2f), new Color(0.22f, 0.08f, 0.1f, 0.06f), -45, -3f);
            SpriteRenderer mistLow = EnsureBackdropPanel(root.transform, "Mist Low", new Vector3(30f, -0.35f, 0f), new Vector2(110f, 3.8f), new Color(0.32f, 0.28f, 0.34f, 0.11f), -24);
            SpriteRenderer mistUpper = EnsureBackdropPanel(root.transform, "Mist Upper", new Vector3(34f, 4.65f, 0f), new Vector2(100f, 2.1f), new Color(0.28f, 0.24f, 0.31f, 0.07f), -28);
            EnsureBackdropPanel(root.transform, "Ground Haze", new Vector3(30f, -2.05f, 0f), new Vector2(118f, 1.8f), new Color(0.12f, 0.08f, 0.09f, 0.22f), -18);
            SpriteRenderer moonBeamA = EnsureBackdropPanel(root.transform, "Moon Beam A", new Vector3(8.4f, 2.4f, 0f), new Vector2(1.8f, 10.2f), new Color(0.6f, 0.44f, 0.34f, 0.03f), -31, 12f);
            SpriteRenderer moonBeamB = EnsureBackdropPanel(root.transform, "Moon Beam B", new Vector3(49.8f, 3.1f, 0f), new Vector2(2.2f, 12.8f), new Color(0.54f, 0.38f, 0.32f, 0.026f), -31, 8f);

            ConfigureAmbient(mistLow.gameObject, new Vector3(0.18f, 0.08f, 0f), 0.18f, new Vector3(0.03f, 0.02f, 0f), 0.33f, false, 0f, 0f, 0.15f);
            ConfigureAmbient(mistUpper.gameObject, new Vector3(0.16f, 0.06f, 0f), 0.22f, new Vector3(0.02f, 0.02f, 0f), 0.29f, false, 0f, 0f, 1.6f);
            ConfigureAmbient(moonBeamA.gameObject, new Vector3(0.06f, 0.05f, 0f), 0.24f, new Vector3(0.02f, 0.02f, 0f), 0.41f, true, 0.03f, 0.48f, 0.6f);
            ConfigureAmbient(moonBeamB.gameObject, new Vector3(0.05f, 0.04f, 0f), 0.21f, new Vector3(0.02f, 0.02f, 0f), 0.37f, true, 0.025f, 0.44f, 1.1f);

            float[] trunkPositions = { -10.8f, -5.6f, -0.8f, 4.6f, 10.8f, 16.7f, 22.8f, 28.6f, 34.2f, 40.5f, 46.7f, 52.9f, 58.8f };
            float[] trunkHeights = { 9f, 10.5f, 8.8f, 11.6f, 10.1f, 12.4f, 9.8f, 11.8f, 10.2f, 11.6f, 10.4f, 12.2f, 11f };
            float[] trunkWidths = { 0.85f, 0.95f, 0.82f, 1.1f, 0.92f, 1.18f, 0.88f, 1.05f, 0.92f, 0.98f, 0.9f, 1.08f, 0.96f };

            for (int i = 0; i < trunkPositions.Length; i++)
            {
                float trunkHeight = trunkHeights[i];
                EnsureBackdropPanel(
                    root.transform,
                    $"Trunk {i}",
                    new Vector3(trunkPositions[i], -2.5f + trunkHeight * 0.5f, 0f),
                    new Vector2(trunkWidths[i], trunkHeight),
                    new Color(0.08f, 0.06f, 0.06f, 0.82f),
                    -34);

                SpriteRenderer canopy = EnsureBackdropPanel(
                    root.transform,
                    $"Canopy {i}",
                    new Vector3(trunkPositions[i] + 0.2f, 3.4f + (i % 3) * 0.55f, 0f),
                    new Vector2(4.6f + (i % 2) * 1.1f, 2.8f + (i % 3) * 0.35f),
                    new Color(0.11f, 0.09f, 0.1f, 0.54f),
                    -33,
                    (i % 2 == 0 ? -8f : 7f));

                ConfigureAmbient(
                    canopy.gameObject,
                    new Vector3(0.08f + i * 0.004f, 0.05f, 0f),
                    0.22f + i * 0.015f,
                    new Vector3(0.015f, 0.015f, 0f),
                    0.32f,
                    false,
                    0f,
                    0f,
                    i * 0.37f);
            }

            SpriteRenderer canopySweepLeft = EnsureBackdropPanel(root.transform, "Canopy Sweep Left", new Vector3(-3.8f, 6.45f, 0f), new Vector2(10.5f, 1.8f), new Color(0.09f, 0.07f, 0.08f, 0.42f), -32, -6f);
            SpriteRenderer canopySweepMid = EnsureBackdropPanel(root.transform, "Canopy Sweep Mid", new Vector3(13.8f, 7.05f, 0f), new Vector2(13.4f, 1.95f), new Color(0.09f, 0.07f, 0.08f, 0.4f), -32, 4f);
            SpriteRenderer canopySweepRight = EnsureBackdropPanel(root.transform, "Canopy Sweep Right", new Vector3(31.6f, 7.35f, 0f), new Vector2(10.8f, 1.75f), new Color(0.09f, 0.07f, 0.08f, 0.38f), -32, -5f);
            SpriteRenderer canopySweepFar = EnsureBackdropPanel(root.transform, "Canopy Sweep Far", new Vector3(53.8f, 7.1f, 0f), new Vector2(13.4f, 1.9f), new Color(0.09f, 0.07f, 0.08f, 0.38f), -32, 6f);
            ConfigureAmbient(canopySweepLeft.gameObject, new Vector3(0.05f, 0.04f, 0f), 0.18f, new Vector3(0.01f, 0.01f, 0f), 0.26f, false, 0f, 0f, 0.5f);
            ConfigureAmbient(canopySweepMid.gameObject, new Vector3(0.07f, 0.04f, 0f), 0.2f, new Vector3(0.01f, 0.01f, 0f), 0.24f, false, 0f, 0f, 1.2f);
            ConfigureAmbient(canopySweepRight.gameObject, new Vector3(0.05f, 0.05f, 0f), 0.19f, new Vector3(0.01f, 0.01f, 0f), 0.25f, false, 0f, 0f, 1.8f);
            ConfigureAmbient(canopySweepFar.gameObject, new Vector3(0.05f, 0.04f, 0f), 0.2f, new Vector3(0.01f, 0.01f, 0f), 0.25f, false, 0f, 0f, 2.4f);

            EnsureRidgeStrip(root.transform, "Ridge Far", -11.8f, -1.35f, new float[] { 6.2f, 7.8f, 5.4f, 8.6f, 6.8f, 7.2f, 8.4f, 7.6f, 6.8f }, new float[] { 1.8f, 2.2f, 1.6f, 2.5f, 1.9f, 2.1f, 2.4f, 2.2f, 1.9f }, new Color(0.08f, 0.07f, 0.09f, 0.4f), -37);
            EnsureRidgeStrip(root.transform, "Ridge Mid", -12.2f, -1.7f, new float[] { 4.2f, 5.8f, 4.7f, 6.4f, 5.1f, 4.9f, 5.6f, 4.4f, 5.4f, 4.8f, 5.2f }, new float[] { 1.2f, 1.6f, 1.35f, 1.8f, 1.25f, 1.4f, 1.55f, 1.2f, 1.5f, 1.28f, 1.45f }, new Color(0.1f, 0.08f, 0.09f, 0.56f), -35);

            EnsureBackdropPanel(root.transform, "Candy Trail Glow", new Vector3(28.8f, -1.64f, 0f), new Vector2(9.4f, 0.32f), new Color(0.62f, 0.24f, 0.14f, 0.07f), -9);
            EnsureBackdropPanel(root.transform, "Candy Trail Glow Far", new Vector3(52.2f, 5.82f, 0f), new Vector2(10.4f, 0.34f), new Color(0.68f, 0.26f, 0.16f, 0.06f), -9);
            EnsureCrookedCottage(root.transform);
            EnsureCageKeeperSetpiece(root.transform);
            EnsureHundredthThreshold(root.transform);
            EnsureCottageYard(root.transform);
            EnsureKeeperArena(root.transform);
            EnsureFeastSetpieces(root.transform);
            EnsureRavenSilhouettes(root.transform);
            EnsureCandyTrail(root.transform);
            EnsureTwistedSignposts(root.transform);
            EnsureLureLights(root.transform);

            SpriteRenderer branchLeft = EnsureBackdropPanel(root.transform, "Foreground Branch Left", new Vector3(-5.6f, 8.5f, 0f), new Vector2(6.4f, 0.34f), new Color(0.06f, 0.04f, 0.05f, 0.56f), -12, -14f);
            SpriteRenderer branchMid = EnsureBackdropPanel(root.transform, "Foreground Branch Mid", new Vector3(13.4f, 8.8f, 0f), new Vector2(8.4f, 0.38f), new Color(0.06f, 0.04f, 0.05f, 0.52f), -12, 9f);
            SpriteRenderer branchRight = EnsureBackdropPanel(root.transform, "Foreground Branch Right", new Vector3(31.4f, 8.65f, 0f), new Vector2(7.1f, 0.34f), new Color(0.06f, 0.04f, 0.05f, 0.54f), -12, -11f);
            SpriteRenderer branchFar = EnsureBackdropPanel(root.transform, "Foreground Branch Far", new Vector3(55.8f, 8.48f, 0f), new Vector2(8.2f, 0.36f), new Color(0.06f, 0.04f, 0.05f, 0.54f), -12, 13f);
            ConfigureAmbient(branchLeft.gameObject, new Vector3(0.04f, 0.03f, 0f), 0.15f, new Vector3(0.01f, 0.01f, 0f), 0.2f, false, 0f, 0f, 0.9f);
            ConfigureAmbient(branchMid.gameObject, new Vector3(0.05f, 0.03f, 0f), 0.17f, new Vector3(0.01f, 0.01f, 0f), 0.2f, false, 0f, 0f, 1.4f);
            ConfigureAmbient(branchRight.gameObject, new Vector3(0.04f, 0.03f, 0f), 0.16f, new Vector3(0.01f, 0.01f, 0f), 0.2f, false, 0f, 0f, 2.1f);
            ConfigureAmbient(branchFar.gameObject, new Vector3(0.05f, 0.03f, 0f), 0.16f, new Vector3(0.01f, 0.01f, 0f), 0.2f, false, 0f, 0f, 2.8f);

            EnsureForegroundCluster(root.transform, "Fern Cluster Left", new Vector3(-7.4f, -1.7f, 0f), 1.1f, -2);
            EnsureForegroundCluster(root.transform, "Fern Cluster Mid", new Vector3(11.2f, -1.74f, 0f), 1.35f, -2);
            EnsureForegroundCluster(root.transform, "Fern Cluster Right", new Vector3(29.4f, -1.72f, 0f), 1.2f, -2);
            EnsureForegroundCluster(root.transform, "Fern Cluster Far", new Vector3(53.2f, 4.92f, 0f), 1.26f, -2);

            Vector3[] motePositions =
            {
                new(-6.2f, 0.8f, 0f),
                new(-1.4f, 2.5f, 0f),
                new(4.8f, 3.3f, 0f),
                new(9.7f, 5.2f, 0f),
                new(15.9f, 4.5f, 0f),
                new(21.8f, 6.6f, 0f),
                new(24.4f, 3.8f, 0f),
                new(28.9f, 5.1f, 0f),
                new(32.5f, 6.2f, 0f),
                new(39.8f, 5.6f, 0f),
                new(45.2f, 6.4f, 0f),
                new(51.4f, 5.9f, 0f),
                new(57.2f, 6.9f, 0f),
            };

            for (int i = 0; i < motePositions.Length; i++)
            {
                SpriteRenderer mote = EnsureBackdropPanel(
                    root.transform,
                    $"Firefly {i}",
                    motePositions[i],
                    new Vector2(0.12f + (i % 3) * 0.03f, 0.12f + (i % 3) * 0.03f),
                    new Color(1f, 0.76f, 0.36f, 0.8f),
                    -5);

                ConfigureAmbient(
                    mote.gameObject,
                    new Vector3(0.1f + i * 0.01f, 0.14f, 0f),
                    0.52f + i * 0.04f,
                    new Vector3(0.03f, 0.03f, 0f),
                    0.9f,
                    true,
                    0.28f,
                    1.2f + i * 0.08f,
                    i * 0.41f);
            }
        }

        public static void EnsureForestInteractives()
        {
            PlayerCheckpoint[] checkpoints = Object.FindObjectsByType<PlayerCheckpoint>(FindObjectsSortMode.None);
            for (int i = 0; i < checkpoints.Length; i++)
            {
                if (checkpoints[i] != null)
                {
                    StyleCheckpoint(checkpoints[i].gameObject);
                }
            }

            AbilityShrine[] shrines = Object.FindObjectsByType<AbilityShrine>(FindObjectsSortMode.None);
            for (int i = 0; i < shrines.Length; i++)
            {
                if (shrines[i] != null)
                {
                    StyleAbilityShrine(shrines[i].gameObject);
                }
            }

            SimpleStageGate[] gates = Object.FindObjectsByType<SimpleStageGate>(FindObjectsSortMode.None);
            for (int i = 0; i < gates.Length; i++)
            {
                if (gates[i] != null)
                {
                    StyleStageGate(gates[i].gameObject);
                }
            }

            StageGoalTrigger[] goals = Object.FindObjectsByType<StageGoalTrigger>(FindObjectsSortMode.None);
            for (int i = 0; i < goals.Length; i++)
            {
                if (goals[i] != null)
                {
                    StyleStageGoal(goals[i].gameObject);
                }
            }

            EnsureLeafDrift();
            EnsureHanselTraces();
        }

        public static void ApplyForestTerrain(GameObject target, bool isWall)
        {
            if (target == null)
            {
                return;
            }

            SpriteRenderer renderer = target.GetComponent<SpriteRenderer>();
            if (renderer == null)
            {
                return;
            }

            Vector2 size = renderer.size;
            renderer.sprite = GetSquareSprite();
            renderer.drawMode = SpriteDrawMode.Sliced;
            renderer.color = isWall
                ? new Color(0.16f, 0.13f, 0.12f, 1f)
                : new Color(0.21f, 0.13f, 0.11f, 1f);

            float mossHeight = Mathf.Clamp(size.y * 0.28f, 0.12f, 0.22f);
            float faceHeight = Mathf.Clamp(size.y * 0.62f, 0.28f, 0.72f);
            float shadowHeight = Mathf.Clamp(size.y * 0.12f, 0.06f, 0.14f);

            EnsureDecorRenderer(
                target.transform,
                "MossTop",
                new Vector3(0f, size.y * 0.5f - mossHeight * 0.45f, 0f),
                new Vector2(size.x + 0.14f, mossHeight),
                new Color(0.29f, 0.34f, 0.16f, 1f),
                renderer.sortingOrder + 1);

            EnsureDecorRenderer(
                target.transform,
                "MossHighlight",
                new Vector3(0f, size.y * 0.5f - mossHeight * 0.2f, 0f),
                new Vector2(size.x * 0.92f, mossHeight * 0.38f),
                new Color(0.54f, 0.42f, 0.18f, 0.72f),
                renderer.sortingOrder + 2);

            EnsureDecorRenderer(
                target.transform,
                "BarkFace",
                new Vector3(0f, -size.y * 0.08f, 0f),
                new Vector2(size.x, faceHeight),
                isWall ? new Color(0.18f, 0.12f, 0.12f, 1f) : new Color(0.24f, 0.14f, 0.13f, 1f),
                renderer.sortingOrder);

            EnsureDecorRenderer(
                target.transform,
                "TopEdgeShadow",
                new Vector3(0f, size.y * 0.5f - mossHeight * 0.9f, 0f),
                new Vector2(size.x, mossHeight * 0.24f),
                new Color(0.08f, 0.08f, 0.06f, 0.34f),
                renderer.sortingOrder + 2);

            EnsureDecorRenderer(
                target.transform,
                "BottomShadow",
                new Vector3(0f, -size.y * 0.5f + shadowHeight * 0.5f, 0f),
                new Vector2(size.x, shadowHeight),
                new Color(0.11f, 0.09f, 0.07f, 0.58f),
                renderer.sortingOrder + 1);

            ConfigureAmbient(target.transform.Find("MossTop")?.gameObject, new Vector3(0.02f, 0.02f, 0f), 0.38f, new Vector3(0.01f, 0.01f, 0f), 0.5f);
            ConfigureAmbient(target.transform.Find("MossHighlight")?.gameObject, new Vector3(0.02f, 0.01f, 0f), 0.45f, new Vector3(0.01f, 0.01f, 0f), 0.56f);
            ConfigureBarkStreaks(target.transform, size, renderer.sortingOrder + 1, isWall);

            if (isWall)
            {
                EnsureDecorRenderer(
                    target.transform,
                    "WallMossPatchA",
                    new Vector3(0.08f, size.y * 0.24f, 0f),
                    new Vector2(size.x * 0.68f, 0.32f),
                    new Color(0.24f, 0.18f, 0.12f, 0.92f),
                    renderer.sortingOrder + 2,
                    -10f);
                EnsureDecorRenderer(
                    target.transform,
                    "WallMossPatchB",
                    new Vector3(-0.06f, -size.y * 0.08f, 0f),
                    new Vector2(size.x * 0.56f, 0.22f),
                    new Color(0.42f, 0.16f, 0.14f, 0.62f),
                    renderer.sortingOrder + 2,
                    8f);
                ConfigureAmbient(target.transform.Find("WallMossPatchA")?.gameObject, new Vector3(0.015f, 0.03f, 0f), 0.32f, new Vector3(0.01f, 0.01f, 0f), 0.46f);
                ConfigureAmbient(target.transform.Find("WallMossPatchB")?.gameObject, new Vector3(0.014f, 0.02f, 0f), 0.29f, new Vector3(0.01f, 0.01f, 0f), 0.41f);
                SetChildActive(target.transform, "VineA", false);
                SetChildActive(target.transform, "VineB", false);
                SetChildActive(target.transform, "VineC", false);
                SetChildActive(target.transform, "MushroomCap", false);
                SetChildActive(target.transform, "MushroomStem", false);
                SetChildActive(target.transform, "FernFrontA", false);
                SetChildActive(target.transform, "FernFrontB", false);
                return;
            }

            float tuftY = size.y * 0.5f + 0.12f;
            EnsureDecorRenderer(target.transform, "LeafTuftA", new Vector3(-size.x * 0.28f, tuftY, 0f), new Vector2(0.44f, 0.22f), new Color(0.18f, 0.13f, 0.14f, 0.94f), renderer.sortingOrder + 3, -8f);
            EnsureDecorRenderer(target.transform, "LeafTuftB", new Vector3(0f, tuftY + 0.02f, 0f), new Vector2(0.58f, 0.24f), new Color(0.22f, 0.15f, 0.16f, 0.95f), renderer.sortingOrder + 3, 5f);
            EnsureDecorRenderer(target.transform, "LeafTuftC", new Vector3(size.x * 0.27f, tuftY - 0.01f, 0f), new Vector2(0.42f, 0.2f), new Color(0.16f, 0.11f, 0.13f, 0.92f), renderer.sortingOrder + 3, 9f);
            ConfigureAmbient(target.transform.Find("LeafTuftA")?.gameObject, new Vector3(0.025f, 0.025f, 0f), 0.42f, new Vector3(0.015f, 0.015f, 0f), 0.48f);
            ConfigureAmbient(target.transform.Find("LeafTuftB")?.gameObject, new Vector3(0.03f, 0.025f, 0f), 0.44f, new Vector3(0.015f, 0.015f, 0f), 0.51f, false, 0f, 0f, 0.4f);
            ConfigureAmbient(target.transform.Find("LeafTuftC")?.gameObject, new Vector3(0.025f, 0.02f, 0f), 0.39f, new Vector3(0.014f, 0.014f, 0f), 0.45f, false, 0f, 0f, 0.7f);

            int vineCount = Mathf.Clamp(Mathf.RoundToInt(size.x / 2.2f), 1, 3);
            ConfigureVine(target.transform, "VineA", vineCount >= 1, -size.x * 0.28f, size.y);
            ConfigureVine(target.transform, "VineB", vineCount >= 2, 0f, size.y);
            ConfigureVine(target.transform, "VineC", vineCount >= 3, size.x * 0.31f, size.y);
            ConfigureRootCluster(target.transform, "RootClusterA", true, -size.x * 0.24f, -size.y * 0.5f - 0.08f, 0.34f);
            ConfigureRootCluster(target.transform, "RootClusterB", size.x >= 4.4f, size.x * 0.22f, -size.y * 0.5f - 0.06f, 0.28f);
            ConfigureStonePatch(target.transform, "StonePatchA", true, -size.x * 0.18f, -size.y * 0.18f);
            ConfigureStonePatch(target.transform, "StonePatchB", size.x >= 4f, size.x * 0.2f, -size.y * 0.1f);

            bool spawnTopDecor = target.name != "Ground";
            ConfigureMushroom(target.transform, "Mushroom", spawnTopDecor && size.x >= 3.5f, -size.x * 0.32f, size.y * 0.5f + 0.08f);
            ConfigureFern(target.transform, "FernFrontA", spawnTopDecor, size.x * 0.2f, size.y * 0.5f + 0.05f, 0.24f);
            ConfigureFern(target.transform, "FernFrontB", spawnTopDecor && size.x >= 4.5f, size.x * 0.34f, size.y * 0.5f + 0.03f, 0.2f);
        }

        private static void ConfigureVine(Transform parent, string name, bool isVisible, float localX, float platformHeight)
        {
            Transform existing = parent.Find(name);
            if (!isVisible)
            {
                if (existing != null)
                {
                    existing.gameObject.SetActive(false);
                }

                return;
            }

            float vineHeight = Mathf.Clamp(0.4f + Mathf.Abs(localX) * 0.06f, 0.34f, 0.86f);
            SpriteRenderer renderer = EnsureDecorRenderer(
                parent,
                name,
                new Vector3(localX, -platformHeight * 0.5f - vineHeight * 0.44f, 0f),
                new Vector2(0.07f, vineHeight),
                new Color(0.2f, 0.31f, 0.18f, 0.88f),
                2);

            renderer.gameObject.SetActive(true);
            ConfigureAmbient(renderer.gameObject, new Vector3(0.03f, 0.04f, 0f), 0.54f, new Vector3(0.01f, 0.01f, 0f), 0.4f, false, 0f, 0f, Mathf.Abs(localX));
        }

        private static void ConfigureMushroom(Transform parent, string name, bool isVisible, float localX, float localY)
        {
            string stemName = $"{name}Stem";
            string capName = $"{name}Cap";
            if (!isVisible)
            {
                SetChildActive(parent, stemName, false);
                SetChildActive(parent, capName, false);
                return;
            }

            SpriteRenderer stem = EnsureDecorRenderer(parent, stemName, new Vector3(localX, localY, 0f), new Vector2(0.08f, 0.18f), new Color(0.83f, 0.79f, 0.72f, 0.92f), 5);
            SpriteRenderer cap = EnsureDecorRenderer(parent, capName, new Vector3(localX, localY + 0.12f, 0f), new Vector2(0.32f, 0.14f), new Color(0.69f, 0.24f, 0.18f, 0.94f), 6);
            stem.gameObject.SetActive(true);
            cap.gameObject.SetActive(true);
            ConfigureAmbient(cap.gameObject, new Vector3(0.02f, 0.02f, 0f), 0.44f, new Vector3(0.015f, 0.015f, 0f), 0.5f, false, 0f, 0f, 0.35f);
        }

        private static void EnsureCrookedCottage(Transform parent)
        {
            GameObject root = parent.Find("Crooked Cottage")?.gameObject;
            if (root == null)
            {
                root = new GameObject("Crooked Cottage");
                root.transform.SetParent(parent);
            }

            root.transform.localPosition = Vector3.zero;

            EnsureBackdropPanel(root.transform, "Body", new Vector3(55.8f, 0.75f, 0f), new Vector2(4.2f, 2.55f), new Color(0.08f, 0.06f, 0.07f, 0.7f), -30, -3f);
            EnsureBackdropPanel(root.transform, "Roof", new Vector3(55.7f, 2.38f, 0f), new Vector2(5.1f, 0.46f), new Color(0.11f, 0.06f, 0.06f, 0.82f), -29, -9f);
            EnsureBackdropPanel(root.transform, "Chimney", new Vector3(57.1f, 3.14f, 0f), new Vector2(0.42f, 1.36f), new Color(0.09f, 0.06f, 0.06f, 0.72f), -29, 8f);
            SpriteRenderer windowLeft = EnsureBackdropPanel(root.transform, "Window Left", new Vector3(55.06f, 1.04f, 0f), new Vector2(0.38f, 0.48f), new Color(1f, 0.68f, 0.28f, 0.5f), -27);
            SpriteRenderer windowRight = EnsureBackdropPanel(root.transform, "Window Right", new Vector3(56.12f, 1.1f, 0f), new Vector2(0.34f, 0.44f), new Color(1f, 0.56f, 0.26f, 0.42f), -27);
            SpriteRenderer doorway = EnsureBackdropPanel(root.transform, "Door", new Vector3(55.58f, 0.18f, 0f), new Vector2(0.6f, 1.06f), new Color(0.1f, 0.05f, 0.05f, 0.75f), -28);
            EnsureBackdropPanel(root.transform, "Icing Edge", new Vector3(55.5f, 1.78f, 0f), new Vector2(3.68f, 0.2f), new Color(0.74f, 0.64f, 0.58f, 0.34f), -28, -8f);
            EnsureBackdropPanel(root.transform, "Icing Drip Left", new Vector3(54.52f, 1.58f, 0f), new Vector2(0.22f, 0.36f), new Color(0.8f, 0.68f, 0.6f, 0.3f), -28, -11f);
            EnsureBackdropPanel(root.transform, "Icing Drip Mid", new Vector3(55.56f, 1.5f, 0f), new Vector2(0.2f, 0.46f), new Color(0.82f, 0.7f, 0.62f, 0.28f), -28, -6f);
            EnsureBackdropPanel(root.transform, "Icing Drip Right", new Vector3(56.52f, 1.58f, 0f), new Vector2(0.2f, 0.32f), new Color(0.78f, 0.66f, 0.58f, 0.28f), -28, -4f);
            SpriteRenderer candyPoleLeft = EnsureBackdropPanel(root.transform, "Candy Pole Left", new Vector3(54.18f, 0.7f, 0f), new Vector2(0.18f, 1.94f), new Color(0.46f, 0.14f, 0.16f, 0.54f), -28, -4f);
            SpriteRenderer candyPoleRight = EnsureBackdropPanel(root.transform, "Candy Pole Right", new Vector3(56.82f, 0.76f, 0f), new Vector2(0.18f, 1.8f), new Color(0.54f, 0.16f, 0.18f, 0.5f), -28, 7f);
            SpriteRenderer candyLamp = EnsureBackdropPanel(root.transform, "Candy Lamp", new Vector3(57.62f, 1.74f, 0f), new Vector2(0.38f, 0.38f), new Color(1f, 0.48f, 0.34f, 0.44f), -27);
            EnsureBackdropPanel(root.transform, "Candy Trim", new Vector3(55.7f, 2f, 0f), new Vector2(4.45f, 0.08f), new Color(0.58f, 0.18f, 0.18f, 0.5f), -28, -8f);
            ConfigureAmbient(windowLeft.gameObject, new Vector3(0.02f, 0.02f, 0f), 0.26f, new Vector3(0.02f, 0.02f, 0f), 0.32f, true, 0.14f, 0.88f, 0.5f);
            ConfigureAmbient(windowRight.gameObject, new Vector3(0.02f, 0.02f, 0f), 0.24f, new Vector3(0.02f, 0.02f, 0f), 0.34f, true, 0.16f, 0.96f, 1.1f);
            ConfigureAmbient(doorway.gameObject, new Vector3(0.01f, 0.01f, 0f), 0.1f, new Vector3(0.01f, 0.01f, 0f), 0.12f, false, 0f, 0f, 0.7f);
            ConfigureAmbient(candyPoleLeft.gameObject, new Vector3(0.04f, 0.03f, 0f), 0.18f, new Vector3(0.02f, 0.02f, 0f), 0.24f, false, 0f, 0f, 0.8f);
            ConfigureAmbient(candyPoleRight.gameObject, new Vector3(0.03f, 0.03f, 0f), 0.2f, new Vector3(0.02f, 0.02f, 0f), 0.24f, false, 0f, 0f, 1.2f);
            ConfigureAmbient(candyLamp.gameObject, new Vector3(0.02f, 0.04f, 0f), 0.28f, new Vector3(0.05f, 0.05f, 0f), 0.42f, true, 0.18f, 0.92f, 0.4f);
        }

        private static void EnsureCageKeeperSetpiece(Transform parent)
        {
            GameObject root = parent.Find("Cage Keeper Setpiece")?.gameObject;
            if (root == null)
            {
                root = new GameObject("Cage Keeper Setpiece");
                root.transform.SetParent(parent);
            }

            root.transform.localPosition = Vector3.zero;

            SpriteRenderer cloak = EnsureBackdropPanel(root.transform, "Keeper Cloak", new Vector3(51.6f, 4.76f, 0f), new Vector2(1.76f, 2.54f), new Color(0.08f, 0.05f, 0.07f, 0.82f), -23, 5f);
            SpriteRenderer body = EnsureBackdropPanel(root.transform, "Keeper Body", new Vector3(51.54f, 4.88f, 0f), new Vector2(0.72f, 2.9f), new Color(0.05f, 0.04f, 0.05f, 0.9f), -22, -4f);
            SpriteRenderer hood = EnsureBackdropPanel(root.transform, "Keeper Hood", new Vector3(51.46f, 6.08f, 0f), new Vector2(0.96f, 0.82f), new Color(0.06f, 0.04f, 0.05f, 0.92f), -21, -10f);
            SpriteRenderer staff = EnsureBackdropPanel(root.transform, "Keeper Staff", new Vector3(50.86f, 4.62f, 0f), new Vector2(0.14f, 3.74f), new Color(0.19f, 0.1f, 0.08f, 0.92f), -22, 3f);
            SpriteRenderer arm = EnsureBackdropPanel(root.transform, "Keeper Arm", new Vector3(52.06f, 5.1f, 0f), new Vector2(0.18f, 1.52f), new Color(0.08f, 0.05f, 0.06f, 0.84f), -21, 22f);
            SpriteRenderer eyeGlow = EnsureBackdropPanel(root.transform, "Keeper Eye Glow", new Vector3(51.58f, 6.14f, 0f), new Vector2(0.12f, 0.06f), new Color(1f, 0.44f, 0.28f, 0.6f), -20);
            SpriteRenderer cageFrame = EnsureBackdropPanel(root.transform, "Hansel Cage Frame", new Vector3(53.08f, 5.74f, 0f), new Vector2(1.02f, 1.24f), new Color(0.16f, 0.12f, 0.11f, 0.72f), -21, 6f);
            SpriteRenderer cageDoor = EnsureBackdropPanel(root.transform, "Hansel Cage Door", new Vector3(53.28f, 5.52f, 0f), new Vector2(0.26f, 0.74f), new Color(0.12f, 0.08f, 0.07f, 0.72f), -20, -4f);
            SpriteRenderer chain = EnsureBackdropPanel(root.transform, "Hansel Cage Chain", new Vector3(52.86f, 6.86f, 0f), new Vector2(0.08f, 1.14f), new Color(0.28f, 0.2f, 0.18f, 0.62f), -22, 8f);
            SpriteRenderer ribbon = EnsureBackdropPanel(root.transform, "Hansel Ribbon", new Vector3(53.06f, 5.4f, 0f), new Vector2(0.16f, 0.28f), new Color(0.6f, 0.12f, 0.16f, 0.78f), -19, -8f);
            SpriteRenderer emptyCage = EnsureBackdropPanel(root.transform, "Empty Cage", new Vector3(48.9f, 5.16f, 0f), new Vector2(0.72f, 0.92f), new Color(0.14f, 0.11f, 0.1f, 0.58f), -24, -5f);
            SpriteRenderer emptyChain = EnsureBackdropPanel(root.transform, "Empty Cage Chain", new Vector3(48.74f, 6.1f, 0f), new Vector2(0.06f, 0.84f), new Color(0.24f, 0.18f, 0.16f, 0.54f), -25, -4f);

            EnsureBackdropPanel(root.transform, "Hansel Cage Bar A", new Vector3(52.82f, 5.74f, 0f), new Vector2(0.06f, 1.02f), new Color(0.2f, 0.16f, 0.15f, 0.68f), -20);
            EnsureBackdropPanel(root.transform, "Hansel Cage Bar B", new Vector3(53.08f, 5.74f, 0f), new Vector2(0.06f, 1.02f), new Color(0.2f, 0.16f, 0.15f, 0.68f), -20);
            EnsureBackdropPanel(root.transform, "Hansel Cage Bar C", new Vector3(53.34f, 5.74f, 0f), new Vector2(0.06f, 1.02f), new Color(0.2f, 0.16f, 0.15f, 0.68f), -20);
            EnsureBackdropPanel(root.transform, "Empty Cage Bar A", new Vector3(48.74f, 5.16f, 0f), new Vector2(0.05f, 0.74f), new Color(0.18f, 0.14f, 0.13f, 0.52f), -23);
            EnsureBackdropPanel(root.transform, "Empty Cage Bar B", new Vector3(48.92f, 5.16f, 0f), new Vector2(0.05f, 0.74f), new Color(0.18f, 0.14f, 0.13f, 0.52f), -23);
            EnsureBackdropPanel(root.transform, "Empty Cage Bar C", new Vector3(49.1f, 5.16f, 0f), new Vector2(0.05f, 0.74f), new Color(0.18f, 0.14f, 0.13f, 0.52f), -23);

            ConfigureAmbient(cloak.gameObject, new Vector3(0.03f, 0.03f, 0f), 0.14f, new Vector3(0.02f, 0.02f, 0f), 0.18f, false, 0f, 0f, 0.3f);
            ConfigureAmbient(body.gameObject, new Vector3(0.02f, 0.03f, 0f), 0.12f, new Vector3(0.01f, 0.01f, 0f), 0.16f, false, 0f, 0f, 0.5f);
            ConfigureAmbient(hood.gameObject, new Vector3(0.02f, 0.03f, 0f), 0.15f, new Vector3(0.01f, 0.01f, 0f), 0.18f, false, 0f, 0f, 0.7f);
            ConfigureAmbient(arm.gameObject, new Vector3(0.03f, 0.04f, 0f), 0.2f, new Vector3(0.02f, 0.02f, 0f), 0.24f, false, 0f, 0f, 0.9f);
            ConfigureAmbient(cageFrame.gameObject, new Vector3(0.02f, 0.03f, 0f), 0.18f, new Vector3(0.02f, 0.02f, 0f), 0.22f, false, 0f, 0f, 1.1f);
            ConfigureAmbient(chain.gameObject, new Vector3(0.03f, 0.05f, 0f), 0.26f, new Vector3(0.01f, 0.01f, 0f), 0.18f, false, 0f, 0f, 1.3f);
            ConfigureAmbient(emptyCage.gameObject, new Vector3(0.03f, 0.04f, 0f), 0.22f, new Vector3(0.01f, 0.01f, 0f), 0.18f, false, 0f, 0f, 1.5f);
            ConfigureAmbient(emptyChain.gameObject, new Vector3(0.03f, 0.05f, 0f), 0.24f, new Vector3(0.01f, 0.01f, 0f), 0.16f, false, 0f, 0f, 1.7f);
            ConfigureAmbient(ribbon.gameObject, new Vector3(0.04f, 0.05f, 0f), 0.34f, new Vector3(0.02f, 0.02f, 0f), 0.3f, false, 0f, 0f, 1.1f);
            ConfigureAmbient(eyeGlow.gameObject, new Vector3(0.02f, 0.03f, 0f), 0.22f, new Vector3(0.04f, 0.04f, 0f), 0.38f, true, 0.12f, 0.82f, 0.6f);
        }

        private static void EnsureHundredthThreshold(Transform parent)
        {
            GameObject root = parent.Find("Hundredth Threshold")?.gameObject;
            if (root == null)
            {
                root = new GameObject("Hundredth Threshold");
                root.transform.SetParent(parent);
            }

            root.transform.localPosition = Vector3.zero;

            SpriteRenderer pathGlow = EnsureBackdropPanel(root.transform, "Procession Glow", new Vector3(66.3f, 5.02f, 0f), new Vector2(13.4f, 0.34f), new Color(0.68f, 0.18f, 0.14f, 0.08f), -10);
            SpriteRenderer fenceLeft = EnsureBackdropPanel(root.transform, "Thorn Fence Left", new Vector3(60.7f, 5.3f, 0f), new Vector2(0.18f, 2.5f), new Color(0.16f, 0.08f, 0.08f, 0.84f), -16, -6f);
            SpriteRenderer fenceRight = EnsureBackdropPanel(root.transform, "Thorn Fence Right", new Vector3(71.8f, 5.34f, 0f), new Vector2(0.18f, 2.7f), new Color(0.16f, 0.08f, 0.08f, 0.84f), -16, 7f);
            SpriteRenderer seatGlow = EnsureBackdropPanel(root.transform, "Hundredth Seat Glow", new Vector3(70.3f, 5.72f, 0f), new Vector2(1.08f, 0.36f), new Color(1f, 0.54f, 0.3f, 0.24f), -11);
            SpriteRenderer sigilNinety = EnsureBackdropPanel(root.transform, "Sigil Ninety", new Vector3(62.4f, 6.22f, 0f), new Vector2(0.42f, 0.16f), new Color(0.76f, 0.64f, 0.48f, 0.54f), -14, -8f);
            SpriteRenderer sigilNine = EnsureBackdropPanel(root.transform, "Sigil Nine", new Vector3(62.92f, 6.1f, 0f), new Vector2(0.28f, 0.34f), new Color(0.8f, 0.68f, 0.52f, 0.56f), -14, 8f);
            SpriteRenderer sigilHundred = EnsureBackdropPanel(root.transform, "Sigil Hundred", new Vector3(70.82f, 6.04f, 0f), new Vector2(0.54f, 0.24f), new Color(1f, 0.72f, 0.42f, 0.68f), -13, 4f);

            ConfigureAmbient(pathGlow.gameObject, new Vector3(0.03f, 0.03f, 0f), 0.24f, new Vector3(0.02f, 0.02f, 0f), 0.28f, true, 0.12f, 0.78f, 0.2f);
            ConfigureAmbient(fenceLeft.gameObject, new Vector3(0.02f, 0.03f, 0f), 0.2f, new Vector3(0.01f, 0.01f, 0f), 0.2f, false, 0f, 0f, 0.4f);
            ConfigureAmbient(fenceRight.gameObject, new Vector3(0.02f, 0.03f, 0f), 0.22f, new Vector3(0.01f, 0.01f, 0f), 0.22f, false, 0f, 0f, 0.7f);
            ConfigureAmbient(seatGlow.gameObject, new Vector3(0.02f, 0.03f, 0f), 0.28f, new Vector3(0.04f, 0.04f, 0f), 0.42f, true, 0.18f, 0.88f, 0.5f);
            ConfigureAmbient(sigilHundred.gameObject, new Vector3(0.02f, 0.03f, 0f), 0.26f, new Vector3(0.02f, 0.02f, 0f), 0.36f, true, 0.1f, 0.74f, 0.8f);

            float[] plateXs = { 61.7f, 63.2f, 64.8f, 66.3f, 67.9f, 69.5f, 70.9f };
            for (int i = 0; i < plateXs.Length; i++)
            {
                SpriteRenderer plate = EnsureBackdropPanel(
                    root.transform,
                    $"Plate {i}",
                    new Vector3(plateXs[i], 5.28f, 0f),
                    new Vector2(0.54f, 0.12f),
                    i == plateXs.Length - 1 ? new Color(0.88f, 0.54f, 0.3f, 0.66f) : new Color(0.6f, 0.5f, 0.42f, 0.42f),
                    -13,
                    i % 2 == 0 ? -4f : 4f);
                ConfigureAmbient(plate.gameObject, new Vector3(0.02f, 0.02f, 0f), 0.18f, new Vector3(0.01f, 0.01f, 0f), 0.22f, i == plateXs.Length - 1, 0.08f, 0.66f, i * 0.16f);

                if (i % 2 == 0)
                {
                    SpriteRenderer candleStem = EnsureBackdropPanel(root.transform, $"Candle Stem {i}", new Vector3(plateXs[i], 5.6f, 0f), new Vector2(0.06f, 0.28f), new Color(0.54f, 0.44f, 0.36f, 0.74f), -12);
                    SpriteRenderer candleGlow = EnsureBackdropPanel(root.transform, $"Candle Glow {i}", new Vector3(plateXs[i], 5.8f, 0f), new Vector2(0.14f, 0.14f), new Color(1f, 0.6f, 0.34f, 0.34f), -11);
                    ConfigureAmbient(candleStem.gameObject, new Vector3(0.01f, 0.02f, 0f), 0.16f, new Vector3(0.01f, 0.01f, 0f), 0.18f, false, 0f, 0f, i * 0.2f);
                    ConfigureAmbient(candleGlow.gameObject, new Vector3(0.01f, 0.02f, 0f), 0.24f, new Vector3(0.03f, 0.03f, 0f), 0.4f, true, 0.16f, 0.92f, i * 0.21f);
                }
            }

            float[] cageXs = { 60.9f, 65.8f, 69.8f };
            float[] cageYs = { 7.28f, 7.74f, 7.34f };
            for (int i = 0; i < cageXs.Length; i++)
            {
                SpriteRenderer chain = EnsureBackdropPanel(root.transform, $"Procession Chain {i}", new Vector3(cageXs[i], cageYs[i] + 0.7f, 0f), new Vector2(0.06f, 1.1f), new Color(0.24f, 0.18f, 0.16f, 0.56f), -18, i % 2 == 0 ? -5f : 5f);
                SpriteRenderer cage = EnsureBackdropPanel(root.transform, $"Procession Cage {i}", new Vector3(cageXs[i], cageYs[i], 0f), new Vector2(0.82f, 1.02f), new Color(0.14f, 0.11f, 0.1f, 0.52f), -17, i % 2 == 0 ? -4f : 6f);
                EnsureBackdropPanel(root.transform, $"Procession Cage Bar A {i}", new Vector3(cageXs[i] - 0.18f, cageYs[i], 0f), new Vector2(0.05f, 0.82f), new Color(0.18f, 0.14f, 0.13f, 0.48f), -16);
                EnsureBackdropPanel(root.transform, $"Procession Cage Bar B {i}", new Vector3(cageXs[i], cageYs[i], 0f), new Vector2(0.05f, 0.82f), new Color(0.18f, 0.14f, 0.13f, 0.48f), -16);
                EnsureBackdropPanel(root.transform, $"Procession Cage Bar C {i}", new Vector3(cageXs[i] + 0.18f, cageYs[i], 0f), new Vector2(0.05f, 0.82f), new Color(0.18f, 0.14f, 0.13f, 0.48f), -16);
                ConfigureAmbient(chain.gameObject, new Vector3(0.03f, 0.05f, 0f), 0.22f, new Vector3(0.01f, 0.01f, 0f), 0.18f, false, 0f, 0f, i * 0.33f);
                ConfigureAmbient(cage.gameObject, new Vector3(0.03f, 0.05f, 0f), 0.24f, new Vector3(0.02f, 0.02f, 0f), 0.2f, false, 0f, 0f, i * 0.42f);
            }
        }

        private static void EnsureCottageYard(Transform parent)
        {
            GameObject root = parent.Find("Crooked Cottage Yard")?.gameObject;
            if (root == null)
            {
                root = new GameObject("Crooked Cottage Yard");
                root.transform.SetParent(parent);
            }

            root.transform.localPosition = Vector3.zero;

            SpriteRenderer yardGlow = EnsureBackdropPanel(root.transform, "Yard Glow", new Vector3(80.8f, 4.95f, 0f), new Vector2(12.8f, 0.32f), new Color(0.74f, 0.24f, 0.16f, 0.08f), -10);
            SpriteRenderer thornArchLeft = EnsureBackdropPanel(root.transform, "Yard Arch Left", new Vector3(76.2f, 5.42f, 0f), new Vector2(0.18f, 2.86f), new Color(0.18f, 0.08f, 0.08f, 0.86f), -15, -10f);
            SpriteRenderer thornArchRight = EnsureBackdropPanel(root.transform, "Yard Arch Right", new Vector3(86.1f, 5.48f, 0f), new Vector2(0.18f, 3.04f), new Color(0.18f, 0.08f, 0.08f, 0.86f), -15, 10f);
            SpriteRenderer lanternLeft = EnsureBackdropPanel(root.transform, "Yard Lantern Left", new Vector3(77.1f, 6.2f, 0f), new Vector2(0.26f, 0.3f), new Color(1f, 0.56f, 0.34f, 0.46f), -12);
            SpriteRenderer lanternRight = EnsureBackdropPanel(root.transform, "Yard Lantern Right", new Vector3(85.2f, 6.34f, 0f), new Vector2(0.26f, 0.3f), new Color(1f, 0.56f, 0.34f, 0.42f), -12);
            SpriteRenderer cageChain = EnsureBackdropPanel(root.transform, "Yard Hansel Chain", new Vector3(82.84f, 7.24f, 0f), new Vector2(0.08f, 1.36f), new Color(0.28f, 0.2f, 0.18f, 0.66f), -18, 6f);
            SpriteRenderer cageFrame = EnsureBackdropPanel(root.transform, "Yard Hansel Cage Frame", new Vector3(82.92f, 6.24f, 0f), new Vector2(1.16f, 1.42f), new Color(0.17f, 0.12f, 0.11f, 0.78f), -17, 5f);
            SpriteRenderer cageDoor = EnsureBackdropPanel(root.transform, "Yard Hansel Cage Door", new Vector3(83.18f, 6.02f, 0f), new Vector2(0.28f, 0.84f), new Color(0.12f, 0.08f, 0.07f, 0.76f), -16, -6f);
            SpriteRenderer cageGlow = EnsureBackdropPanel(root.transform, "Yard Hansel Cage Glow", new Vector3(82.92f, 6.08f, 0f), new Vector2(0.86f, 0.96f), new Color(0.9f, 0.42f, 0.3f, 0.14f), -18);
            SpriteRenderer ribbon = EnsureBackdropPanel(root.transform, "Yard Hansel Ribbon", new Vector3(82.76f, 5.94f, 0f), new Vector2(0.18f, 0.32f), new Color(0.7f, 0.14f, 0.18f, 0.82f), -15, -10f);
            SpriteRenderer postLeft = EnsureBackdropPanel(root.transform, "Yard Post Left", new Vector3(79.2f, 5.02f, 0f), new Vector2(0.14f, 1.56f), new Color(0.24f, 0.16f, 0.12f, 0.9f), -14, -6f);
            SpriteRenderer postRight = EnsureBackdropPanel(root.transform, "Yard Post Right", new Vector3(84.7f, 5.08f, 0f), new Vector2(0.14f, 1.62f), new Color(0.24f, 0.16f, 0.12f, 0.9f), -14, 6f);
            SpriteRenderer board = EnsureBackdropPanel(root.transform, "Yard Warning Board", new Vector3(79.5f, 5.92f, 0f), new Vector2(1.24f, 0.24f), new Color(0.34f, 0.2f, 0.14f, 0.94f), -13, -10f);
            SpriteRenderer boardMark = EnsureBackdropPanel(root.transform, "Yard Warning Mark", new Vector3(79.52f, 5.92f, 0f), new Vector2(0.24f, 0.12f), new Color(0.88f, 0.68f, 0.46f, 0.54f), -12, -10f);

            EnsureBackdropPanel(root.transform, "Yard Hansel Cage Bar A", new Vector3(82.66f, 6.24f, 0f), new Vector2(0.05f, 1.18f), new Color(0.22f, 0.16f, 0.15f, 0.72f), -16);
            EnsureBackdropPanel(root.transform, "Yard Hansel Cage Bar B", new Vector3(82.92f, 6.24f, 0f), new Vector2(0.05f, 1.18f), new Color(0.22f, 0.16f, 0.15f, 0.72f), -16);
            EnsureBackdropPanel(root.transform, "Yard Hansel Cage Bar C", new Vector3(83.18f, 6.24f, 0f), new Vector2(0.05f, 1.18f), new Color(0.22f, 0.16f, 0.15f, 0.72f), -16);

            ConfigureAmbient(yardGlow.gameObject, new Vector3(0.03f, 0.03f, 0f), 0.24f, new Vector3(0.02f, 0.02f, 0f), 0.28f, true, 0.1f, 0.8f, 0.2f);
            ConfigureAmbient(thornArchLeft.gameObject, new Vector3(0.02f, 0.03f, 0f), 0.22f, new Vector3(0.01f, 0.01f, 0f), 0.24f, false, 0f, 0f, 0.3f);
            ConfigureAmbient(thornArchRight.gameObject, new Vector3(0.02f, 0.03f, 0f), 0.23f, new Vector3(0.01f, 0.01f, 0f), 0.24f, false, 0f, 0f, 0.6f);
            ConfigureAmbient(lanternLeft.gameObject, new Vector3(0.02f, 0.04f, 0f), 0.26f, new Vector3(0.05f, 0.05f, 0f), 0.4f, true, 0.18f, 0.9f, 0.4f);
            ConfigureAmbient(lanternRight.gameObject, new Vector3(0.02f, 0.04f, 0f), 0.28f, new Vector3(0.05f, 0.05f, 0f), 0.42f, true, 0.18f, 0.94f, 0.8f);
            ConfigureAmbient(cageChain.gameObject, new Vector3(0.03f, 0.05f, 0f), 0.28f, new Vector3(0.01f, 0.01f, 0f), 0.18f, false, 0f, 0f, 1f);
            ConfigureAmbient(cageFrame.gameObject, new Vector3(0.02f, 0.03f, 0f), 0.2f, new Vector3(0.02f, 0.02f, 0f), 0.22f, false, 0f, 0f, 1.2f);
            ConfigureAmbient(cageGlow.gameObject, new Vector3(0.02f, 0.03f, 0f), 0.28f, new Vector3(0.04f, 0.04f, 0f), 0.44f, true, 0.2f, 0.92f, 0.9f);
            ConfigureAmbient(ribbon.gameObject, new Vector3(0.04f, 0.05f, 0f), 0.36f, new Vector3(0.02f, 0.02f, 0f), 0.34f, false, 0f, 0f, 1.3f);
            ConfigureAmbient(board.gameObject, new Vector3(0.03f, 0.03f, 0f), 0.2f, new Vector3(0.02f, 0.02f, 0f), 0.22f, false, 0f, 0f, 0.55f);
            ConfigureAmbient(postLeft.gameObject, new Vector3(0.02f, 0.03f, 0f), 0.18f, new Vector3(0.01f, 0.01f, 0f), 0.18f, false, 0f, 0f, 0.4f);
            ConfigureAmbient(postRight.gameObject, new Vector3(0.02f, 0.03f, 0f), 0.18f, new Vector3(0.01f, 0.01f, 0f), 0.18f, false, 0f, 0f, 0.7f);
        }

        private static void EnsureKeeperArena(Transform parent)
        {
            GameObject root = parent.Find("Cage Keeper Arena")?.gameObject;
            if (root == null)
            {
                root = new GameObject("Cage Keeper Arena");
                root.transform.SetParent(parent);
            }

            root.transform.localPosition = Vector3.zero;

            SpriteRenderer arenaGlow = EnsureBackdropPanel(root.transform, "Keeper Arena Glow", new Vector3(91.8f, 5.12f, 0f), new Vector2(10.6f, 0.42f), new Color(0.68f, 0.2f, 0.14f, 0.09f), -10);
            SpriteRenderer chainLeft = EnsureBackdropPanel(root.transform, "Keeper Chain Left", new Vector3(89.3f, 7.05f, 0f), new Vector2(0.08f, 1.6f), new Color(0.22f, 0.18f, 0.16f, 0.72f), -18);
            SpriteRenderer chainRight = EnsureBackdropPanel(root.transform, "Keeper Chain Right", new Vector3(94.8f, 7.35f, 0f), new Vector2(0.08f, 1.88f), new Color(0.22f, 0.18f, 0.16f, 0.72f), -18);
            SpriteRenderer hangingCageA = EnsureBackdropPanel(root.transform, "Keeper Hanging Cage A", new Vector3(89.3f, 6.02f, 0f), new Vector2(0.86f, 1.08f), new Color(0.14f, 0.11f, 0.1f, 0.62f), -17, -6f);
            SpriteRenderer hangingCageB = EnsureBackdropPanel(root.transform, "Keeper Hanging Cage B", new Vector3(94.8f, 6.28f, 0f), new Vector2(0.94f, 1.16f), new Color(0.14f, 0.11f, 0.1f, 0.66f), -17, 6f);
            SpriteRenderer thornCurtain = EnsureBackdropPanel(root.transform, "Keeper Thorn Curtain", new Vector3(96.8f, 5.95f, 0f), new Vector2(1.2f, 3.1f), new Color(0.16f, 0.08f, 0.08f, 0.88f), -15, 8f);
            SpriteRenderer cottageDoorGlow = EnsureBackdropPanel(root.transform, "Crooked Door Glow", new Vector3(97.84f, 5.88f, 0f), new Vector2(0.92f, 1.34f), new Color(0.98f, 0.62f, 0.38f, 0.16f), -13);
            SpriteRenderer cottageDoor = EnsureBackdropPanel(root.transform, "Crooked Door Slab", new Vector3(97.92f, 5.78f, 0f), new Vector2(0.78f, 1.5f), new Color(0.24f, 0.14f, 0.12f, 0.9f), -14, 4f);
            SpriteRenderer candleA = EnsureBackdropPanel(root.transform, "Keeper Candle A", new Vector3(90.5f, 5.72f, 0f), new Vector2(0.08f, 0.3f), new Color(0.56f, 0.42f, 0.34f, 0.78f), -12);
            SpriteRenderer candleAGlow = EnsureBackdropPanel(root.transform, "Keeper Candle Glow A", new Vector3(90.5f, 5.94f, 0f), new Vector2(0.16f, 0.16f), new Color(1f, 0.6f, 0.34f, 0.34f), -11);
            SpriteRenderer candleB = EnsureBackdropPanel(root.transform, "Keeper Candle B", new Vector3(93.2f, 5.72f, 0f), new Vector2(0.08f, 0.3f), new Color(0.56f, 0.42f, 0.34f, 0.78f), -12);
            SpriteRenderer candleBGlow = EnsureBackdropPanel(root.transform, "Keeper Candle Glow B", new Vector3(93.2f, 5.94f, 0f), new Vector2(0.16f, 0.16f), new Color(1f, 0.6f, 0.34f, 0.34f), -11);

            ConfigureAmbient(arenaGlow.gameObject, new Vector3(0.03f, 0.03f, 0f), 0.24f, new Vector3(0.02f, 0.02f, 0f), 0.28f, true, 0.12f, 0.82f, 0.2f);
            ConfigureAmbient(chainLeft.gameObject, new Vector3(0.03f, 0.05f, 0f), 0.24f, new Vector3(0.01f, 0.01f, 0f), 0.18f, false, 0f, 0f, 0.5f);
            ConfigureAmbient(chainRight.gameObject, new Vector3(0.03f, 0.05f, 0f), 0.26f, new Vector3(0.01f, 0.01f, 0f), 0.18f, false, 0f, 0f, 0.9f);
            ConfigureAmbient(hangingCageA.gameObject, new Vector3(0.03f, 0.05f, 0f), 0.22f, new Vector3(0.02f, 0.02f, 0f), 0.18f, false, 0f, 0f, 0.7f);
            ConfigureAmbient(hangingCageB.gameObject, new Vector3(0.03f, 0.05f, 0f), 0.24f, new Vector3(0.02f, 0.02f, 0f), 0.18f, false, 0f, 0f, 1.1f);
            ConfigureAmbient(thornCurtain.gameObject, new Vector3(0.02f, 0.03f, 0f), 0.22f, new Vector3(0.01f, 0.01f, 0f), 0.2f, false, 0f, 0f, 1.4f);
            ConfigureAmbient(cottageDoorGlow.gameObject, new Vector3(0.02f, 0.03f, 0f), 0.28f, new Vector3(0.03f, 0.03f, 0f), 0.4f, true, 0.14f, 0.84f, 1.7f);
            ConfigureAmbient(candleA.gameObject, new Vector3(0.01f, 0.02f, 0f), 0.16f, new Vector3(0.01f, 0.01f, 0f), 0.18f, false, 0f, 0f, 0.2f);
            ConfigureAmbient(candleAGlow.gameObject, new Vector3(0.01f, 0.02f, 0f), 0.26f, new Vector3(0.03f, 0.03f, 0f), 0.42f, true, 0.16f, 0.9f, 0.24f);
            ConfigureAmbient(candleB.gameObject, new Vector3(0.01f, 0.02f, 0f), 0.16f, new Vector3(0.01f, 0.01f, 0f), 0.18f, false, 0f, 0f, 0.56f);
            ConfigureAmbient(candleBGlow.gameObject, new Vector3(0.01f, 0.02f, 0f), 0.28f, new Vector3(0.03f, 0.03f, 0f), 0.42f, true, 0.16f, 0.9f, 0.6f);
        }

        private static void EnsureFeastSetpieces(Transform parent)
        {
            GameObject root = parent.Find("Witch Feast")?.gameObject;
            if (root == null)
            {
                root = new GameObject("Witch Feast");
                root.transform.SetParent(parent);
            }

            root.transform.localPosition = Vector3.zero;

            SpriteRenderer table = EnsureBackdropPanel(root.transform, "Feast Table", new Vector3(67.1f, 5.54f, 0f), new Vector2(4.8f, 0.26f), new Color(0.3f, 0.18f, 0.13f, 0.94f), -12, -2f);
            EnsureBackdropPanel(root.transform, "Feast Leg Left", new Vector3(65.8f, 5.1f, 0f), new Vector2(0.12f, 0.74f), new Color(0.22f, 0.12f, 0.1f, 0.86f), -13, -4f);
            EnsureBackdropPanel(root.transform, "Feast Leg Right", new Vector3(68.4f, 5.08f, 0f), new Vector2(0.12f, 0.78f), new Color(0.22f, 0.12f, 0.1f, 0.86f), -13, 5f);
            SpriteRenderer emptyPlate = EnsureBackdropPanel(root.transform, "Hundredth Plate", new Vector3(68.4f, 5.7f, 0f), new Vector2(0.72f, 0.12f), new Color(0.86f, 0.64f, 0.48f, 0.42f), -11, 6f);
            SpriteRenderer syrup = EnsureBackdropPanel(root.transform, "Syrup Spill", new Vector3(67.24f, 5.46f, 0f), new Vector2(1.4f, 0.16f), new Color(0.48f, 0.12f, 0.1f, 0.3f), -11, -4f);
            SpriteRenderer candyApple = EnsureBackdropPanel(root.transform, "Candy Apple", new Vector3(66.22f, 5.82f, 0f), new Vector2(0.22f, 0.26f), new Color(0.86f, 0.16f, 0.12f, 0.84f), -10);
            EnsureBackdropPanel(root.transform, "Candy Apple Stick", new Vector3(66.22f, 5.58f, 0f), new Vector2(0.04f, 0.18f), new Color(0.54f, 0.38f, 0.24f, 0.84f), -11);
            SpriteRenderer sugarStick = EnsureBackdropPanel(root.transform, "Sugar Stick", new Vector3(67.9f, 5.82f, 0f), new Vector2(0.36f, 0.08f), new Color(0.9f, 0.78f, 0.68f, 0.7f), -10, 14f);
            SpriteRenderer emptyChair = EnsureBackdropPanel(root.transform, "Empty Chair", new Vector3(69.55f, 5.32f, 0f), new Vector2(0.66f, 0.78f), new Color(0.16f, 0.1f, 0.08f, 0.82f), -12, 8f);
            SpriteRenderer chairGlow = EnsureBackdropPanel(root.transform, "Empty Chair Glow", new Vector3(69.42f, 5.58f, 0f), new Vector2(0.88f, 0.56f), new Color(1f, 0.58f, 0.34f, 0.14f), -11, 6f);

            ConfigureAmbient(table.gameObject, new Vector3(0.02f, 0.02f, 0f), 0.18f, new Vector3(0.01f, 0.01f, 0f), 0.18f, false, 0f, 0f, 0.2f);
            ConfigureAmbient(emptyPlate.gameObject, new Vector3(0.02f, 0.03f, 0f), 0.22f, new Vector3(0.02f, 0.02f, 0f), 0.26f, true, 0.12f, 0.76f, 0.34f);
            ConfigureAmbient(syrup.gameObject, new Vector3(0.02f, 0.01f, 0f), 0.14f, new Vector3(0.01f, 0.01f, 0f), 0.18f, false, 0f, 0f, 0.6f);
            ConfigureAmbient(candyApple.gameObject, new Vector3(0.02f, 0.03f, 0f), 0.25f, new Vector3(0.02f, 0.02f, 0f), 0.28f, true, 0.18f, 0.92f, 0.48f);
            ConfigureAmbient(sugarStick.gameObject, new Vector3(0.02f, 0.03f, 0f), 0.23f, new Vector3(0.02f, 0.02f, 0f), 0.24f, true, 0.16f, 0.84f, 0.58f);
            ConfigureAmbient(chairGlow.gameObject, new Vector3(0.03f, 0.03f, 0f), 0.28f, new Vector3(0.03f, 0.03f, 0f), 0.42f, true, 0.16f, 0.86f, 0.72f);
        }

        private static void EnsureRavenSilhouettes(Transform parent)
        {
            GameObject root = parent.Find("Raven Silhouettes")?.gameObject;
            if (root == null)
            {
                root = new GameObject("Raven Silhouettes");
                root.transform.SetParent(parent);
            }

            root.transform.localPosition = Vector3.zero;
            Vector3[] perchPositions =
            {
                new(24.8f, 5.85f, 0f),
                new(44.6f, 4.92f, 0f),
                new(70.9f, 6.42f, 0f),
                new(95.6f, 6.68f, 0f),
            };

            for (int i = 0; i < perchPositions.Length; i++)
            {
                float bodyWidth = 0.26f + (i % 2) * 0.04f;
                float bodyHeight = 0.2f + (i % 3) * 0.03f;
                SpriteRenderer body = EnsureBackdropPanel(root.transform, $"Raven Body {i}", perchPositions[i], new Vector2(bodyWidth, bodyHeight), new Color(0.07f, 0.05f, 0.06f, 0.82f), -19, i % 2 == 0 ? -6f : 7f);
                EnsureBackdropPanel(root.transform, $"Raven Head {i}", perchPositions[i] + new Vector3(0.13f, 0.08f, 0f), new Vector2(0.12f, 0.12f), new Color(0.07f, 0.05f, 0.06f, 0.86f), -18);
                SpriteRenderer wing = EnsureBackdropPanel(root.transform, $"Raven Wing {i}", perchPositions[i] + new Vector3(-0.08f, 0.02f, 0f), new Vector2(0.2f, 0.14f), new Color(0.08f, 0.05f, 0.06f, 0.84f), -18, i % 2 == 0 ? -16f : 18f);
                ConfigureAmbient(body.gameObject, new Vector3(0.02f, 0.03f, 0f), 0.18f, new Vector3(0.01f, 0.01f, 0f), 0.18f, false, 0f, 0f, i * 0.4f);
                ConfigureAmbient(wing.gameObject, new Vector3(0.03f, 0.03f, 0f), 0.26f, new Vector3(0.02f, 0.02f, 0f), 0.24f, false, 0f, 0f, 0.2f + i * 0.5f);
            }
        }

        private static void EnsureLureLights(Transform parent)
        {
            Vector3[] lightPositions =
            {
                new Vector3(6.4f, 1.55f, 0f),
                new Vector3(11.8f, 3.15f, 0f),
                new Vector3(18.7f, 4.3f, 0f),
                new Vector3(25.1f, 5.35f, 0f),
                new Vector3(30.6f, 6.4f, 0f),
                new Vector3(40.8f, 6.85f, 0f),
                new Vector3(48.6f, 5.65f, 0f),
                new Vector3(57f, 6.9f, 0f),
            };

            for (int i = 0; i < lightPositions.Length; i++)
            {
                SpriteRenderer glow = EnsureBackdropPanel(
                    parent,
                    $"Lure Light {i}",
                    lightPositions[i],
                    new Vector2(0.18f + i * 0.02f, 0.18f + i * 0.02f),
                    new Color(1f, 0.56f, 0.3f, 0.62f),
                    -8);

                ConfigureAmbient(
                    glow.gameObject,
                    new Vector3(0.08f, 0.1f, 0f),
                    0.34f + i * 0.04f,
                    new Vector3(0.04f, 0.04f, 0f),
                    0.74f,
                    true,
                    0.26f,
                    1.22f + i * 0.08f,
                    0.6f + i * 0.4f);
            }
        }

        private static void EnsureCandyTrail(Transform parent)
        {
            GameObject root = parent.Find("Candy Trail")?.gameObject;
            if (root == null)
            {
                root = new GameObject("Candy Trail");
                root.transform.SetParent(parent);
            }

            root.transform.localPosition = Vector3.zero;

            Vector3[] crumbPositions =
            {
                new Vector3(-1.8f, -1.84f, 0f),
                new Vector3(2.8f, -1.8f, 0f),
                new Vector3(7.2f, -1.77f, 0f),
                new Vector3(10.2f, 2.45f, 0f),
                new Vector3(14.9f, 0.62f, 0f),
                new Vector3(19.4f, 2.48f, 0f),
                new Vector3(23.6f, 5.32f, 0f),
                new Vector3(27.2f, 4.34f, 0f),
                new Vector3(31.4f, 5.86f, 0f),
                new Vector3(38.8f, 6.58f, 0f),
                new Vector3(43.4f, 4.44f, 0f),
                new Vector3(48.2f, 3.42f, 0f),
                new Vector3(53.3f, 5.08f, 0f),
                new Vector3(57.2f, 7f, 0f),
            };

            Color[] candyColors =
            {
                new Color(0.86f, 0.28f, 0.28f, 0.72f),
                new Color(0.88f, 0.72f, 0.3f, 0.68f),
                new Color(0.58f, 0.86f, 0.54f, 0.66f),
                new Color(0.8f, 0.48f, 0.72f, 0.68f),
            };

            for (int i = 0; i < crumbPositions.Length; i++)
            {
                GameObject crumbRoot = root.transform.Find($"Crumb {i}")?.gameObject;
                if (crumbRoot == null)
                {
                    crumbRoot = new GameObject($"Crumb {i}");
                    crumbRoot.transform.SetParent(root.transform);
                }

                crumbRoot.transform.localPosition = Vector3.zero;
                Color candyColor = candyColors[i % candyColors.Length];
                float baseWidth = 0.22f + (i % 3) * 0.04f;
                float baseHeight = 0.18f + (i % 2) * 0.02f;
                float rotation = i % 2 == 0 ? -8f : 10f;

                SpriteRenderer body = EnsureDecorRenderer(
                    crumbRoot.transform,
                    "Sweet",
                    crumbPositions[i],
                    new Vector2(baseWidth, baseHeight),
                    candyColor,
                    4,
                    rotation);
                body.drawMode = SpriteDrawMode.Sliced;

                SpriteRenderer shine = EnsureDecorRenderer(
                    crumbRoot.transform,
                    "Sweet Shine",
                    crumbPositions[i] + new Vector3(-baseWidth * 0.12f, baseHeight * 0.08f, 0f),
                    new Vector2(baseWidth * 0.38f, baseHeight * 0.32f),
                    new Color(1f, 0.88f, 0.84f, 0.36f),
                    5,
                    rotation);

                ConfigureAmbient(body.gameObject, new Vector3(0.02f, 0.03f, 0f), 0.22f + i * 0.02f, new Vector3(0.04f, 0.04f, 0f), 0.34f, true, 0.16f, 0.72f + i * 0.05f, i * 0.23f);
                ConfigureAmbient(shine.gameObject, new Vector3(0.01f, 0.02f, 0f), 0.2f, new Vector3(0.02f, 0.02f, 0f), 0.28f, true, 0.18f, 0.8f, 0.2f + i * 0.1f);

                bool addStick = i == 3 || i == 6 || i == 8 || i == 11 || i == 13;
                SetChildActive(crumbRoot.transform, "Stick", addStick);
                if (addStick)
                {
                    SpriteRenderer stick = EnsureDecorRenderer(
                        crumbRoot.transform,
                        "Stick",
                        crumbPositions[i] + new Vector3(0f, -0.24f, 0f),
                        new Vector2(0.05f, 0.42f),
                        new Color(0.48f, 0.34f, 0.22f, 0.8f),
                        3,
                        rotation * 0.3f);
                    stick.gameObject.SetActive(true);
                }
            }
        }

        private static void EnsureTwistedSignposts(Transform parent)
        {
            GameObject root = parent.Find("Twisted Signposts")?.gameObject;
            if (root == null)
            {
                root = new GameObject("Twisted Signposts");
                root.transform.SetParent(parent);
            }

            root.transform.localPosition = Vector3.zero;

            ConfigureTwistedSignpost(root.transform, "Sign Start", new Vector3(-6.7f, -1.26f, 0f), -16f, 0.9f, 12f, 0.2f, false, 0.2f);
            ConfigureTwistedSignpost(root.transform, "Sign Shrine", new Vector3(9.9f, 1.72f, 0f), 14f, 1.04f, -18f, -0.18f, true, 0.7f);
            ConfigureTwistedSignpost(root.transform, "Sign Grove", new Vector3(24.6f, 5.08f, 0f), -12f, 1.12f, 15f, 0.22f, true, 1.3f);
            ConfigureTwistedSignpost(root.transform, "Sign Cottage", new Vector3(42.6f, 4.36f, 0f), 18f, 1.18f, -20f, -0.24f, true, 1.8f);
            ConfigureTwistedSignpost(root.transform, "Sign Far Grove", new Vector3(55.4f, 6.22f, 0f), -18f, 1.22f, 22f, 0.24f, true, 2.3f);
        }

        private static void ConfigureTwistedSignpost(
            Transform parent,
            string name,
            Vector3 position,
            float lean,
            float boardWidth,
            float boardRotation,
            float boardOffsetX,
            bool addCandyLantern,
            float phase)
        {
            GameObject root = parent.Find(name)?.gameObject;
            if (root == null)
            {
                root = new GameObject(name);
                root.transform.SetParent(parent);
            }

            root.transform.localPosition = Vector3.zero;

            SpriteRenderer post = EnsureDecorRenderer(
                root.transform,
                "Post",
                position + new Vector3(0f, 0.76f, 0f),
                new Vector2(0.14f, 1.62f),
                new Color(0.2f, 0.13f, 0.09f, 0.94f),
                4,
                lean);
            SpriteRenderer board = EnsureDecorRenderer(
                root.transform,
                "Board",
                position + new Vector3(boardOffsetX, 1.18f, 0f),
                new Vector2(boardWidth, 0.28f),
                new Color(0.34f, 0.2f, 0.14f, 0.96f),
                5,
                boardRotation);
            SpriteRenderer arrow = EnsureDecorRenderer(
                root.transform,
                "Arrow",
                position + new Vector3(boardOffsetX + boardWidth * 0.44f * Mathf.Sign(boardOffsetX == 0f ? 1f : boardOffsetX), 1.18f, 0f),
                new Vector2(0.22f, 0.2f),
                new Color(0.4f, 0.24f, 0.16f, 0.96f),
                5,
                boardRotation + (boardOffsetX >= 0f ? 18f : -18f));
            SpriteRenderer ribbon = EnsureDecorRenderer(
                root.transform,
                "Ribbon",
                position + new Vector3(boardOffsetX - boardWidth * 0.18f, 1.04f, 0f),
                new Vector2(0.18f, 0.36f),
                new Color(0.56f, 0.14f, 0.18f, 0.78f),
                6,
                boardRotation - 12f);

            ConfigureAmbient(post.gameObject, new Vector3(0.01f, 0.02f, 0f), 0.16f, new Vector3(0.01f, 0.01f, 0f), 0.2f, false, 0f, 0f, phase);
            ConfigureAmbient(board.gameObject, new Vector3(0.03f, 0.03f, 0f), 0.2f, new Vector3(0.02f, 0.02f, 0f), 0.24f, false, 0f, 0f, phase + 0.2f);
            ConfigureAmbient(ribbon.gameObject, new Vector3(0.05f, 0.04f, 0f), 0.36f, new Vector3(0.03f, 0.03f, 0f), 0.34f, false, 0f, 0f, phase + 0.4f);

            SetChildActive(root.transform, "Lantern", addCandyLantern);
            SetChildActive(root.transform, "Lantern Glow", addCandyLantern);
            if (addCandyLantern)
            {
                SpriteRenderer lantern = EnsureDecorRenderer(
                    root.transform,
                    "Lantern",
                    position + new Vector3(boardOffsetX - 0.34f, 0.82f, 0f),
                    new Vector2(0.18f, 0.24f),
                    new Color(0.68f, 0.2f, 0.22f, 0.82f),
                    6,
                    boardRotation * 0.25f);
                SpriteRenderer lanternGlow = EnsureDecorRenderer(
                    root.transform,
                    "Lantern Glow",
                    position + new Vector3(boardOffsetX - 0.34f, 0.82f, 0f),
                    new Vector2(0.34f, 0.34f),
                    new Color(1f, 0.62f, 0.34f, 0.34f),
                    5);
                lantern.gameObject.SetActive(true);
                lanternGlow.gameObject.SetActive(true);
                ConfigureAmbient(lanternGlow.gameObject, new Vector3(0.02f, 0.03f, 0f), 0.26f, new Vector3(0.04f, 0.04f, 0f), 0.42f, true, 0.18f, 0.88f, phase + 0.6f);
            }
        }

        private static void ConfigureRootCluster(Transform parent, string name, bool isVisible, float localX, float localY, float width)
        {
            if (!isVisible)
            {
                SetChildActive(parent, name, false);
                return;
            }

            SpriteRenderer root = EnsureDecorRenderer(parent, name, new Vector3(localX, localY, 0f), new Vector2(width, 0.12f), new Color(0.19f, 0.13f, 0.1f, 0.82f), 2, -18f);
            root.gameObject.SetActive(true);
            ConfigureAmbient(root.gameObject, new Vector3(0.02f, 0.02f, 0f), 0.28f, new Vector3(0.01f, 0.01f, 0f), 0.34f, false, 0f, 0f, width);
        }

        private static void ConfigureStonePatch(Transform parent, string name, bool isVisible, float localX, float localY)
        {
            if (!isVisible)
            {
                SetChildActive(parent, name, false);
                return;
            }

            SpriteRenderer patch = EnsureDecorRenderer(parent, name, new Vector3(localX, localY, 0f), new Vector2(0.28f, 0.16f), new Color(0.38f, 0.33f, 0.28f, 0.3f), 1, 4f);
            patch.gameObject.SetActive(true);
        }

        private static void ConfigureBarkStreaks(Transform parent, Vector2 size, int sortingOrder, bool isWall)
        {
            float faceY = -size.y * 0.06f;
            float streakHeight = isWall ? 0.72f : 0.42f;
            float alpha = isWall ? 0.18f : 0.14f;

            EnsureDecorRenderer(parent, "BarkStreakA", new Vector3(-size.x * 0.22f, faceY, 0f), new Vector2(0.08f, streakHeight), new Color(0.18f, 0.12f, 0.09f, alpha), sortingOrder);
            EnsureDecorRenderer(parent, "BarkStreakB", new Vector3(0f, faceY + 0.03f, 0f), new Vector2(0.06f, streakHeight * 0.88f), new Color(0.16f, 0.11f, 0.08f, alpha * 0.9f), sortingOrder);
            EnsureDecorRenderer(parent, "BarkStreakC", new Vector3(size.x * 0.24f, faceY - 0.02f, 0f), new Vector2(0.08f, streakHeight * 0.94f), new Color(0.17f, 0.12f, 0.09f, alpha), sortingOrder);
        }

        private static void ConfigureFern(Transform parent, string name, bool isVisible, float localX, float localY, float width)
        {
            if (!isVisible)
            {
                SetChildActive(parent, name, false);
                return;
            }

            SpriteRenderer fern = EnsureDecorRenderer(parent, name, new Vector3(localX, localY, 0f), new Vector2(width, 0.26f), new Color(0.24f, 0.37f, 0.18f, 0.92f), 5, 18f);
            fern.gameObject.SetActive(true);
            ConfigureAmbient(fern.gameObject, new Vector3(0.03f, 0.03f, 0f), 0.46f, new Vector3(0.015f, 0.015f, 0f), 0.52f, false, 0f, 0f, width);
        }

        private static void StyleCheckpoint(GameObject root)
        {
            Transform pole = root.transform.Find("Pole");
            Transform glow = root.transform.Find("Glow");
            if (pole != null && pole.TryGetComponent(out SpriteRenderer poleRenderer))
            {
                poleRenderer.color = new Color(0.24f, 0.18f, 0.12f, 1f);
                poleRenderer.size = new Vector2(0.18f, 1.28f);
                ConfigureAmbient(pole.gameObject, new Vector3(0.01f, 0.02f, 0f), 0.28f, new Vector3(0.01f, 0.01f, 0f), 0.32f, false, 0f, 0f, 0.2f);
            }

            if (glow != null && glow.TryGetComponent(out SpriteRenderer glowRenderer))
            {
                glowRenderer.color = new Color(1f, 0.72f, 0.38f, 0.84f);
                glowRenderer.transform.localScale = new Vector3(0.42f, 0.42f, 1f);
                ConfigureAmbient(glow.gameObject, new Vector3(0.02f, 0.03f, 0f), 0.48f, new Vector3(0.04f, 0.04f, 0f), 0.56f, true, 0.24f, 0.9f, 0.4f);
            }

            EnsureDecorRenderer(root.transform, "Crossbar", new Vector3(0.16f, 1.06f, 0f), new Vector2(0.74f, 0.12f), new Color(0.28f, 0.2f, 0.12f, 0.95f), 3, -10f);
            EnsureDecorRenderer(root.transform, "Banner", new Vector3(0.34f, 0.86f, 0f), new Vector2(0.34f, 0.5f), new Color(0.46f, 0.1f, 0.12f, 0.9f), 4, -6f);
            EnsureDecorRenderer(root.transform, "PoleMoss", new Vector3(-0.04f, 0.24f, 0f), new Vector2(0.22f, 0.24f), new Color(0.28f, 0.19f, 0.12f, 0.88f), 3, 8f);
            ConfigureFern(root.transform, "CheckpointFern", true, -0.26f, -0.06f, 0.28f);
            ConfigureMushroom(root.transform, "CheckpointMushroom", true, 0.22f, 0.02f);
            ConfigureAmbient(root.transform.Find("Banner")?.gameObject, new Vector3(0.03f, 0.03f, 0f), 0.4f, new Vector3(0.015f, 0.015f, 0f), 0.5f, false, 0f, 0f, 0.25f);
        }

        private static void StyleAbilityShrine(GameObject root)
        {
            Transform plinth = root.transform.Find("Plinth");
            Transform idol = root.transform.Find("Idol");
            Transform glow = root.transform.Find("Glow");

            if (plinth != null && plinth.TryGetComponent(out SpriteRenderer plinthRenderer))
            {
                plinthRenderer.color = new Color(0.22f, 0.16f, 0.14f, 1f);
                plinthRenderer.size = new Vector2(0.92f, 0.66f);
            }

            if (idol != null && idol.TryGetComponent(out SpriteRenderer idolRenderer))
            {
                idolRenderer.color = new Color(0.56f, 0.62f, 0.56f, 1f);
                idolRenderer.transform.localScale = new Vector3(0.24f, 0.48f, 1f);
                ConfigureAmbient(idol.gameObject, new Vector3(0.01f, 0.03f, 0f), 0.34f, new Vector3(0.02f, 0.02f, 0f), 0.42f, false, 0f, 0f, 0.3f);
            }

            if (glow != null && glow.TryGetComponent(out SpriteRenderer glowRenderer))
            {
                glowRenderer.color = new Color(1f, 0.64f, 0.34f, 0.82f);
                glowRenderer.transform.localScale = new Vector3(0.72f, 0.72f, 1f);
                ConfigureAmbient(glow.gameObject, new Vector3(0.03f, 0.04f, 0f), 0.42f, new Vector3(0.06f, 0.06f, 0f), 0.58f, true, 0.22f, 1.04f, 0.6f);
            }

            EnsureDecorRenderer(root.transform, "ShrineArch", new Vector3(0f, 1.18f, 0f), new Vector2(1.28f, 0.14f), new Color(0.32f, 0.12f, 0.12f, 0.92f), 5, -4f);
            EnsureDecorRenderer(root.transform, "ShrineRootLeft", new Vector3(-0.42f, 0.36f, 0f), new Vector2(0.16f, 0.86f), new Color(0.18f, 0.09f, 0.09f, 0.88f), 3, -12f);
            EnsureDecorRenderer(root.transform, "ShrineRootRight", new Vector3(0.42f, 0.36f, 0f), new Vector2(0.16f, 0.86f), new Color(0.18f, 0.09f, 0.09f, 0.88f), 3, 12f);
            EnsureDecorRenderer(root.transform, "ShrineMoss", new Vector3(0f, 0.46f, 0f), new Vector2(0.82f, 0.18f), new Color(0.4f, 0.22f, 0.16f, 0.78f), 4);
            ConfigureFern(root.transform, "ShrineFernLeft", true, -0.46f, 0.12f, 0.3f);
            ConfigureFern(root.transform, "ShrineFernRight", true, 0.46f, 0.1f, 0.26f);
            ConfigureMushroom(root.transform, "ShrineMushroom", true, -0.18f, 0.1f);
        }

        private static void StyleStageGate(GameObject root)
        {
            float gateHeight = 4.6f;
            BoxCollider2D gateCollider = root.GetComponent<BoxCollider2D>();
            if (gateCollider != null)
            {
                gateHeight = gateCollider.size.y;
            }

            float topY = gateHeight * 0.5f;
            SpriteRenderer[] renderers = root.GetComponentsInChildren<SpriteRenderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i].name.StartsWith("Beam"))
                {
                    renderers[i].color = new Color(0.92f, 0.34f, 0.26f, 0.88f);
                    ConfigureAmbient(renderers[i].gameObject, new Vector3(0.01f, 0.02f, 0f), 0.34f, new Vector3(0.02f, 0.02f, 0f), 0.46f, true, 0.08f, 0.7f, i * 0.4f);
                }
            }

            EnsureDecorRenderer(root.transform, "GatePostLeft", new Vector3(-0.5f, 0f, 0f), new Vector2(0.24f, gateHeight + 0.55f), new Color(0.24f, 0.17f, 0.11f, 0.92f), 2);
            EnsureDecorRenderer(root.transform, "GatePostRight", new Vector3(0.5f, 0f, 0f), new Vector2(0.24f, gateHeight + 0.55f), new Color(0.24f, 0.17f, 0.11f, 0.92f), 2);
            EnsureDecorRenderer(root.transform, "GateArch", new Vector3(0f, topY + 0.18f, 0f), new Vector2(1.42f, 0.16f), new Color(0.26f, 0.19f, 0.12f, 0.92f), 2, -2f);
            EnsureDecorRenderer(root.transform, "GateCanopy", new Vector3(0f, topY + 0.48f, 0f), new Vector2(1.66f, 0.26f), new Color(0.32f, 0.12f, 0.12f, 0.88f), 3, 4f);
            EnsureDecorRenderer(root.transform, "GateThornLeft", new Vector3(-0.62f, topY - 0.4f, 0f), new Vector2(0.12f, 1.2f), new Color(0.18f, 0.06f, 0.06f, 0.84f), 3, -26f);
            EnsureDecorRenderer(root.transform, "GateThornRight", new Vector3(0.62f, topY - 0.28f, 0f), new Vector2(0.12f, 1.1f), new Color(0.18f, 0.06f, 0.06f, 0.84f), 3, 26f);
            ConfigureAmbient(root.transform.Find("GateCanopy")?.gameObject, new Vector3(0.03f, 0.03f, 0f), 0.4f, new Vector3(0.02f, 0.02f, 0f), 0.44f);
        }

        private static void StyleStageGoal(GameObject root)
        {
            Transform shrine = root.transform.Find("Shrine");
            Transform glow = root.transform.Find("Glow");

            if (shrine != null && shrine.TryGetComponent(out SpriteRenderer shrineRenderer))
            {
                shrineRenderer.color = new Color(0.25f, 0.27f, 0.22f, 1f);
                shrineRenderer.size = new Vector2(1f, 1.24f);
            }

            if (glow != null && glow.TryGetComponent(out SpriteRenderer glowRenderer))
            {
                glowRenderer.color = new Color(1f, 0.7f, 0.36f, 0.9f);
                glowRenderer.transform.localScale = new Vector3(0.58f, 0.58f, 1f);
                ConfigureAmbient(glow.gameObject, new Vector3(0.02f, 0.03f, 0f), 0.38f, new Vector3(0.05f, 0.05f, 0f), 0.54f, true, 0.2f, 0.98f, 0.8f);
            }

            EnsureDecorRenderer(root.transform, "GoalCanopy", new Vector3(0f, 1.44f, 0f), new Vector2(1.32f, 0.24f), new Color(0.29f, 0.1f, 0.1f, 0.86f), 4, 5f);
            EnsureDecorRenderer(root.transform, "GoalRootLeft", new Vector3(-0.42f, 0.34f, 0f), new Vector2(0.16f, 0.82f), new Color(0.16f, 0.08f, 0.08f, 0.86f), 2, -10f);
            EnsureDecorRenderer(root.transform, "GoalRootRight", new Vector3(0.42f, 0.34f, 0f), new Vector2(0.16f, 0.82f), new Color(0.16f, 0.08f, 0.08f, 0.86f), 2, 10f);
            ConfigureFern(root.transform, "GoalFernLeft", true, -0.46f, 0.06f, 0.28f);
            ConfigureFern(root.transform, "GoalFernRight", true, 0.46f, 0.05f, 0.26f);
        }

        private static void EnsureLeafDrift()
        {
            GameObject root = GameObject.Find("Forest Leaf Drift");
            if (root == null)
            {
                root = new GameObject("Forest Leaf Drift");
            }

            root.transform.position = Vector3.zero;

            Vector3[] positions =
            {
                new(-8.6f, 7.2f, 0f),
                new(-3.4f, 6.6f, 0f),
                new(1.8f, 7.8f, 0f),
                new(6.7f, 8.4f, 0f),
                new(12.6f, 7.1f, 0f),
                new(17.4f, 8.3f, 0f),
                new(22.2f, 7.6f, 0f),
                new(27.8f, 8.6f, 0f),
                new(33.4f, 7.4f, 0f),
            };

            for (int i = 0; i < positions.Length; i++)
            {
                string name = $"Leaf {i}";
                Transform child = root.transform.Find(name);
                GameObject leaf = child != null ? child.gameObject : new GameObject(name);
                leaf.transform.SetParent(root.transform);
                leaf.transform.localPosition = positions[i];
                leaf.transform.localScale = Vector3.one;

                SpriteRenderer renderer = leaf.GetComponent<SpriteRenderer>();
                if (renderer == null)
                {
                    renderer = leaf.AddComponent<SpriteRenderer>();
                }

                renderer.sprite = GetSquareSprite();
                renderer.drawMode = SpriteDrawMode.Sliced;
                renderer.size = new Vector2(0.18f + (i % 3) * 0.03f, 0.12f + (i % 2) * 0.02f);
                renderer.color = i % 2 == 0
                    ? new Color(0.56f, 0.35f, 0.19f, 0.74f)
                    : new Color(0.7f, 0.48f, 0.2f, 0.68f);
                renderer.sortingOrder = -3;

                ForestLeafDrifter drifter = leaf.GetComponent<ForestLeafDrifter>();
                if (drifter == null)
                {
                    drifter = leaf.AddComponent<ForestLeafDrifter>();
                }

                drifter.Configure(
                    new Vector2(-13f, -1.6f),
                    new Vector2(36f, 8.8f),
                    new Vector2(-0.16f - i * 0.01f, -0.3f - (i % 3) * 0.03f),
                    0.08f + (i % 2) * 0.02f,
                    0.7f + i * 0.06f,
                    18f + i * 2f,
                    i * 0.47f);
            }
        }

        private static void EnsureHanselTraces()
        {
            GameObject root = GameObject.Find("Hansel Traces");
            if (root == null)
            {
                root = new GameObject("Hansel Traces");
            }

            root.transform.position = Vector3.zero;

            Vector3[] positions =
            {
                new Vector3(-2.2f, -1.34f, 0f),
                new Vector3(10.2f, 2.08f, 0f),
                new Vector3(24.8f, 4.36f, 0f),
                new Vector3(41.3f, 4.5f, 0f),
                new Vector3(56.2f, 6.78f, 0f),
            };

            float[] tilts = { -12f, 8f, -6f, 11f, -9f };

            for (int i = 0; i < positions.Length; i++)
            {
                string traceName = $"Trace {i}";
                Transform trace = root.transform.Find(traceName);
                if (trace == null)
                {
                    GameObject traceRoot = new(traceName);
                    traceRoot.transform.SetParent(root.transform);
                    trace = traceRoot.transform;
                }

                trace.localPosition = positions[i];
                trace.localRotation = Quaternion.identity;
                trace.localScale = Vector3.one;

                EnsureDecorRenderer(trace, "Scratch A", new Vector3(-0.08f, 0.08f, 0f), new Vector2(0.34f, 0.04f), new Color(0.78f, 0.73f, 0.58f, 0.86f), 7, -34f + tilts[i]);
                EnsureDecorRenderer(trace, "Scratch B", new Vector3(0.05f, -0.01f, 0f), new Vector2(0.28f, 0.04f), new Color(0.78f, 0.73f, 0.58f, 0.82f), 7, -18f + tilts[i]);
                EnsureDecorRenderer(trace, "Scratch C", new Vector3(-0.04f, -0.12f, 0f), new Vector2(0.24f, 0.03f), new Color(0.78f, 0.73f, 0.58f, 0.7f), 7, -42f + tilts[i]);
                EnsureDecorRenderer(trace, "Arrow Stem", new Vector3(0.22f, -0.06f, 0f), new Vector2(0.18f, 0.03f), new Color(0.84f, 0.78f, 0.62f, 0.88f), 8, i % 2 == 0 ? 12f : -12f);
                EnsureDecorRenderer(trace, "Arrow Head", new Vector3(0.33f, -0.02f, 0f), new Vector2(0.08f, 0.08f), new Color(0.84f, 0.78f, 0.62f, 0.92f), 8, 45f);
                EnsureDecorRenderer(trace, "Ribbon", new Vector3(-0.28f, 0.12f, 0f), new Vector2(0.1f, 0.16f), new Color(0.58f, 0.14f, 0.16f, 0.9f), 8, -14f + i * 3f);
                ConfigureAmbient(trace.Find("Ribbon")?.gameObject, new Vector3(0.02f, 0.03f, 0f), 0.36f, new Vector3(0.01f, 0.01f, 0f), 0.4f, false, 0f, 0f, i * 0.5f);
            }
        }

        private static void EnsureRidgeStrip(Transform parent, string name, float startX, float baseY, float[] widths, float[] heights, Color color, int sortingOrder)
        {
            GameObject root = parent.Find(name)?.gameObject;
            if (root == null)
            {
                root = new GameObject(name);
                root.transform.SetParent(parent);
            }

            root.transform.localPosition = Vector3.zero;
            float cursor = startX;
            int segmentCount = Mathf.Min(widths.Length, heights.Length);
            for (int i = 0; i < segmentCount; i++)
            {
                string segmentName = $"Segment {i}";
                float width = widths[i];
                float height = heights[i];
                SpriteRenderer segment = EnsureDecorRenderer(
                    root.transform,
                    segmentName,
                    new Vector3(cursor + width * 0.5f, baseY + height * 0.5f, 0f),
                    new Vector2(width, height),
                    color,
                    sortingOrder,
                    i % 2 == 0 ? -4f : 5f);
                ConfigureAmbient(segment.gameObject, new Vector3(0.03f, 0.02f, 0f), 0.1f + i * 0.01f, new Vector3(0.01f, 0.01f, 0f), 0.14f, false, 0f, 0f, i * 0.4f);
                cursor += width * 0.72f;
            }
        }

        private static void SetChildActive(Transform parent, string name, bool isActive)
        {
            Transform child = parent.Find(name);
            if (child != null)
            {
                child.gameObject.SetActive(isActive);
            }
        }

        private static void EnsureForegroundCluster(Transform parent, string name, Vector3 localPosition, float width, int sortingOrder)
        {
            SpriteRenderer baseFern = EnsureBackdropPanel(parent, name, localPosition, new Vector2(width, 0.65f), new Color(0.12f, 0.18f, 0.12f, 0.28f), sortingOrder, 6f);
            SpriteRenderer accentFern = EnsureBackdropPanel(parent, $"{name} Accent", localPosition + new Vector3(width * 0.12f, 0.08f, 0f), new Vector2(width * 0.72f, 0.46f), new Color(0.18f, 0.25f, 0.16f, 0.2f), sortingOrder + 1, -10f);
            ConfigureAmbient(baseFern.gameObject, new Vector3(0.05f, 0.03f, 0f), 0.24f, new Vector3(0.01f, 0.01f, 0f), 0.36f, false, 0f, 0f, width);
            ConfigureAmbient(accentFern.gameObject, new Vector3(0.04f, 0.03f, 0f), 0.28f, new Vector3(0.01f, 0.01f, 0f), 0.34f, false, 0f, 0f, width + 0.4f);
        }

        private static void ConfigureAmbient(
            GameObject target,
            Vector3 sway,
            float swayHz,
            Vector3 scalePulse,
            float scaleHz,
            bool pulseAlpha = false,
            float alphaAmount = 0.12f,
            float alphaHz = 1.6f,
            float phase = 0f)
        {
            if (target == null)
            {
                return;
            }

            ForestAmbientElement ambient = target.GetComponent<ForestAmbientElement>();
            if (ambient == null)
            {
                ambient = target.AddComponent<ForestAmbientElement>();
            }

            ambient.Configure(sway, swayHz, scalePulse, scaleHz, pulseAlpha, alphaAmount, alphaHz, phase);
        }

        private static SpriteRenderer EnsureBackdropPanel(Transform parent, string name, Vector3 localPosition, Vector2 size, Color color, int sortingOrder, float rotationZ = 0f)
        {
            SpriteRenderer renderer = EnsureDecorRenderer(parent, name, localPosition, size, color, sortingOrder, rotationZ);
            renderer.maskInteraction = SpriteMaskInteraction.None;
            return renderer;
        }

        private static SpriteRenderer EnsureDecorRenderer(Transform parent, string name, Vector3 localPosition, Vector2 size, Color color, int sortingOrder, float rotationZ = 0f)
        {
            Transform child = parent.Find(name);
            GameObject target = child != null ? child.gameObject : new GameObject(name);
            target.transform.SetParent(parent);
            target.transform.localPosition = localPosition;
            target.transform.localRotation = Quaternion.Euler(0f, 0f, rotationZ);
            target.transform.localScale = Vector3.one;

            SpriteRenderer renderer = target.GetComponent<SpriteRenderer>();
            if (renderer == null)
            {
                renderer = target.AddComponent<SpriteRenderer>();
            }

            renderer.sprite = GetSquareSprite();
            renderer.drawMode = SpriteDrawMode.Sliced;
            renderer.size = size;
            renderer.color = color;
            renderer.sortingOrder = sortingOrder;
            return renderer;
        }

        private static Sprite GetSquareSprite()
        {
            if (_sharedSquareSprite != null)
            {
                return _sharedSquareSprite;
            }

            Texture2D texture = new(16, 16);
            Color[] pixels = new Color[16 * 16];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = Color.white;
            }

            texture.SetPixels(pixels);
            texture.Apply();
            _sharedSquareSprite = Sprite.Create(
                texture,
                new Rect(0, 0, 16, 16),
                new Vector2(0.5f, 0.5f),
                16f,
                0,
                SpriteMeshType.FullRect,
                Vector4.zero);
            return _sharedSquareSprite;
        }
    }
}
