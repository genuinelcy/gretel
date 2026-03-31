using RogueAction2D.Player;
using RogueAction2D.Combat;
using RogueAction2D.Enemy;
using RogueAction2D.Prototype;
using RogueAction2D.Progression;
using RogueAction2D.Save;
using RogueAction2D.Items;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace RogueAction2D
{
    public static class PrototypeSceneRuntime
    {
        private static readonly Vector2 PlayerAttackBoxSize = new(0.34f, 0.1f);
        private static readonly Vector3 ReferenceBodyLocalPosition = new(0f, -0.075f, 0f);
        private static readonly Vector3 ReferenceBodyLocalScale = new(0.34f, 0.34f, 1f);
        private const float PlayerAttackPivotDistance = 0.98f;
        private const float PlayerAttackForwardReach = 0.54f;
        private const float PlayerAttackWindup = 0.04f;
        private const float PlayerAttackActive = 0.07f;
        private const float PlayerAttackRecovery = 0.12f;
        private const string CombatSandboxSceneName = "CombatSandbox";
        private const string ForestIntroSceneName = "ForestIntro";
        private const string CrookedCottageInteriorSceneName = "CrookedCottageInterior";
        private const string RitualCellarSceneName = "RitualCellar";
        private const bool BatOnlyEnemyMode = true;
        private static Sprite _sharedSquareSprite;
        private static Sprite _sharedReferenceForkSprite;
        private static Sprite _cachedReferenceSprite;
        private static Material _cachedReferenceMaterial;
        private const string PlayerAnimatorControllerPath = "Assets/Animation/Player/PrototypePlayer.controller";

        public static void EnsureRuntimeOnlySetup()
        {
            EnsureHud();
            EnsureAudioListener();
            EnsurePlayerAnimationStateMachine();
            EnsureProgressionAndSave();
            EnsureChapterOneItemLoadout();
        }

        public static bool ShouldPreserveAuthoredSceneLayout(string sceneName)
        {
            return sceneName == CombatSandboxSceneName
                || sceneName == ForestIntroSceneName
                || sceneName == CrookedCottageInteriorSceneName
                || sceneName == RitualCellarSceneName;
        }

        public static void EnsureSetup()
        {
            string sceneName = SceneManager.GetActiveScene().name;
            EnsureHud();
            EnsureAudioListener();
            EnsurePlayerAnimationStateMachine();
            EnsureProgressionAndSave();
            EnsureChapterOneItemLoadout();
            if (sceneName == ForestIntroSceneName)
            {
                EnsureForestIntroLayout();
            }
            else if (sceneName == CrookedCottageInteriorSceneName)
            {
                EnsureCottageInteriorLayout();
            }
            else if (sceneName == RitualCellarSceneName)
            {
                EnsureRitualCellarLayout();
            }
            else
            {
                EnsureExpandedArena();
            }

            EnsureCheckpoint();
            EnsureChapterOneItems();
            CleanupLegacyEnemiesForBatOnly();
            DisableAutomaticEncountersForBatOnly();
            EnsureAbilityShrine();
            if (sceneName == ForestIntroSceneName)
            {
                EnsureForestPresentation();
                EnsureForestWhispers();
                EnsureForestStoryBeats();
                EnsureForestAudio();
            }
            else if (sceneName == CrookedCottageInteriorSceneName)
            {
                EnsureCottageInteriorPresentation();
                EnsureCottageInteriorStoryBeats();
                EnsureCottageAudio();
            }
            else if (sceneName == RitualCellarSceneName)
            {
                EnsureRitualCellarPresentation();
                EnsureRitualCellarStoryBeats();
                CleanupForestAudio();
                CleanupCottageAudio();
            }
            else
            {
                CleanupForestAudio();
                CleanupCottageAudio();
            }
        }

        private static void CleanupLegacyEnemiesForBatOnly()
        {
            Scene activeScene = SceneManager.GetActiveScene();
            GameObject[] sceneRoots = activeScene.GetRootGameObjects();
            HashSet<GameObject> legacyRoots = new();

            bool ShouldRemoveLegacyEnemy(GameObject candidate)
            {
                if (candidate == null || !candidate.scene.IsValid() || candidate.scene != activeScene)
                {
                    return false;
                }

                if (candidate.GetComponent<PlayerMover>() != null || candidate.GetComponent<PlayerHealthController>() != null)
                {
                    return false;
                }

                if (candidate.GetComponentInParent<BatEnemy>() != null || candidate.GetComponent<BatEnemy>() != null)
                {
                    return false;
                }

                Health health = candidate.GetComponent<Health>();
                if (health != null && candidate.GetComponent<PlayerHealthController>() == null)
                {
                    return true;
                }

                string name = candidate.name.ToLowerInvariant();
                return
                    name.Contains("enemy") ||
                    name.Contains("charger") ||
                    name.Contains("shooter") ||
                    name.Contains("boss") ||
                    name.Contains("keeper") ||
                    name.Contains("matron") ||
                    name.Contains("maid") ||
                    name.Contains("licorice") ||
                    name.Contains("sugar") ||
                    name.Contains("cantor") ||
                    name.Contains("butler") ||
                    name.Contains("penitent") ||
                    name.Contains("butcher") ||
                    name.Contains("ladler") ||
                    name.Contains("caller") ||
                    name.Contains("warden");
            }

            for (int i = 0; i < sceneRoots.Length; i++)
            {
                Transform[] transforms = sceneRoots[i].GetComponentsInChildren<Transform>(true);
                for (int j = 0; j < transforms.Length; j++)
                {
                    GameObject candidate = transforms[j].gameObject;
                    if (ShouldRemoveLegacyEnemy(candidate))
                    {
                        legacyRoots.Add(candidate);
                    }
                }
            }

            foreach (GameObject legacyRoot in legacyRoots)
            {
                if (legacyRoot != null)
                {
                    Object.Destroy(legacyRoot);
                }
            }
        }

        private static void DisableAutomaticEncountersForBatOnly()
        {
            ArenaEncounterTrigger[] encounters = Object.FindObjectsByType<ArenaEncounterTrigger>(FindObjectsSortMode.None);
            for (int i = 0; i < encounters.Length; i++)
            {
                if (encounters[i] == null)
                {
                    continue;
                }

                encounters[i].enabled = false;
                BoxCollider2D trigger = encounters[i].GetComponent<BoxCollider2D>();
                if (trigger != null)
                {
                    trigger.enabled = false;
                }
            }

            SimpleStageGate[] gates = Object.FindObjectsByType<SimpleStageGate>(FindObjectsSortMode.None);
            for (int i = 0; i < gates.Length; i++)
            {
                if (gates[i] == null)
                {
                    continue;
                }

                gates[i].SetClosed(false);
            }
        }

        private static void EnsureProgressionAndSave()
        {
            PlayerRespawnController respawnController = Object.FindFirstObjectByType<PlayerRespawnController>();
            if (respawnController == null)
            {
                return;
            }

            PlayerAbilityState abilityState = respawnController.GetComponent<PlayerAbilityState>();
            if (abilityState == null)
            {
                abilityState = respawnController.gameObject.AddComponent<PlayerAbilityState>();
            }

            SaveGameService saveGame = SaveGameService.Instance;
            if (saveGame == null || !saveGame.HasSave)
            {
                abilityState.SetUnlocked(PlayerAbility.Dash, true);
                abilityState.SetUnlocked(PlayerAbility.WallJump, false);
                abilityState.SetUnlocked(PlayerAbility.DoubleJump, true);
                abilityState.SetUnlocked(PlayerAbility.ThreadArrow, true);
                abilityState.SetUnlocked(PlayerAbility.ChargedThrust, true);
                return;
            }

            PlayerHealthController playerHealth = respawnController.GetComponent<PlayerHealthController>();
            saveGame.Apply(respawnController, abilityState, playerHealth);
            MigrateForestBossCheckpoint(saveGame, respawnController);

            string sceneName = SceneManager.GetActiveScene().name;
            if (sceneName == CombatSandboxSceneName || sceneName == ForestIntroSceneName || sceneName == CrookedCottageInteriorSceneName || sceneName == RitualCellarSceneName)
            {
                abilityState.SetUnlocked(PlayerAbility.Dash, true);
                abilityState.SetUnlocked(PlayerAbility.WallJump, false);
                abilityState.SetUnlocked(PlayerAbility.DoubleJump, true);
                abilityState.SetUnlocked(PlayerAbility.ThreadArrow, true);
                abilityState.SetUnlocked(PlayerAbility.ChargedThrust, true);
            }
        }

        private static void MigrateForestBossCheckpoint(SaveGameService saveGame, PlayerRespawnController respawnController)
        {
            if (saveGame == null || respawnController == null || SceneManager.GetActiveScene().name != ForestIntroSceneName)
            {
                return;
            }

            Vector3 currentSpawn = respawnController.SpawnPoint;
            if (currentSpawn.x < 88f || currentSpawn.x > 100.4f || currentSpawn.y < 4f)
            {
                return;
            }

            Vector3 migratedSpawn = new(98.4f, 6.05f, 0f);
            respawnController.SetSpawnPoint(migratedSpawn);
            PlayerMover player = respawnController.GetComponent<PlayerMover>();
            if (player != null && Vector3.Distance(player.transform.position, currentSpawn) < 2.8f)
            {
                player.transform.position = migratedSpawn;
                Rigidbody2D playerBody = player.GetComponent<Rigidbody2D>();
                if (playerBody != null)
                {
                    playerBody.position = migratedSpawn;
                    playerBody.velocity = Vector2.zero;
                }
            }

            saveGame.CurrentData.checkpointPosition = new SerializableVector3(migratedSpawn);
            saveGame.SaveNow();
        }

        private static void EnsureChapterOneItemLoadout()
        {
            PlayerMover mover = Object.FindFirstObjectByType<PlayerMover>();
            if (mover == null)
            {
                return;
            }

            ChapterOneItemLoadout loadout = mover.GetComponent<ChapterOneItemLoadout>();
            if (loadout == null)
            {
                loadout = mover.gameObject.AddComponent<ChapterOneItemLoadout>();
            }

            loadout.ApplyCollectedItemsFromSave();
        }

        private static void EnsureChapterOneItems()
        {
            string sceneName = SceneManager.GetActiveScene().name;
            if (sceneName == ForestIntroSceneName)
            {
                EnsureItemPickup("Pickup Crumb Vial", ChapterOneItemId.CrumbVial, new Vector3(5.2f, -0.95f, 0f));
                EnsureItemPickup("Pickup Trail Crumb Vial A", ChapterOneItemId.CrumbVial, new Vector3(12.8f, -0.95f, 0f), false);
                EnsureItemPickup("Pickup Thread Bundle", ChapterOneItemId.ThreadBundle, new Vector3(27.2f, 3.25f, 0f));
                EnsureItemPickup("Pickup Trail Thread Bundle B", ChapterOneItemId.ThreadBundle, new Vector3(33.8f, 4.05f, 0f), false);
                EnsureItemPickup("Pickup Iron Thimble", ChapterOneItemId.IronThimble, new Vector3(39.6f, 4.95f, 0f));
                EnsureItemPickup("Pickup Trail Crumb Vial C", ChapterOneItemId.CrumbVial, new Vector3(48.4f, 4.92f, 0f), false);
                EnsureItemPickup("Pickup Hansels Ribbon", ChapterOneItemId.HanselsRibbon, new Vector3(58.2f, 5.85f, 0f));
                EnsureItemPickup("Pickup Trail Thread Bundle D", ChapterOneItemId.ThreadBundle, new Vector3(63.4f, 5.84f, 0f), false);
                EnsureItemPickup("Pickup Torn Sleeve Scrap", ChapterOneItemId.TornSleeveScrap, new Vector3(69.4f, 6.1f, 0f));
                EnsureItemPickup("Pickup Trail Crumb Vial E", ChapterOneItemId.CrumbVial, new Vector3(76.8f, 5.58f, 0f), false);
                EnsureItemPickup("Pickup Trail Thread Bundle F", ChapterOneItemId.ThreadBundle, new Vector3(84.4f, 5.58f, 0f), false);
                EnsureItemPickup("Pickup Ninety-Ninth Plate Shard", ChapterOneItemId.NinetyNinthPlateShard, new Vector3(90.6f, 6.1f, 0f));
                EnsureItemPickup("Pickup Cage Key Shard", ChapterOneItemId.CageKeyShard, new Vector3(96.6f, 6.1f, 0f));
            }
            else if (sceneName == CrookedCottageInteriorSceneName)
            {
                EnsureItemPickup("Pickup Sugar Apple Slice", ChapterOneItemId.SugarAppleSlice, new Vector3(5.1f, 1.25f, 0f));
                EnsureItemPickup("Pickup Kitchen Fork Charm", ChapterOneItemId.KitchenForkCharm, new Vector3(12.2f, 3.1f, 0f));
                EnsureItemPickup("Pickup Licorice Knot", ChapterOneItemId.LicoriceKnot, new Vector3(23.8f, -0.95f, 0f));
                EnsureItemPickup("Pickup Silver Tine", ChapterOneItemId.SilverTine, new Vector3(34.8f, 5.15f, 0f));
                EnsureItemPickup("Pickup Crimson Cloak Scrap", ChapterOneItemId.CrimsonCloakScrap, new Vector3(49.8f, -0.15f, 0f));
            }
        }

        private static ChapterOneItemPickup EnsureItemPickup(string objectName, ChapterOneItemId itemId, Vector3 position, bool rememberCollection = true)
        {
            GameObject root = GameObject.Find(objectName);
            if (root == null)
            {
                root = new GameObject(objectName);
            }

            root.transform.position = position;

            ChapterOneItemDefinition definition = ChapterOneItems.Get(itemId);
            SpriteRenderer glowRenderer = EnsureItemRenderer(root.transform, "Glow", new Vector3(0f, 0.44f, 0f), new Vector3(0.86f, 0.56f, 1f), 10);
            glowRenderer.sprite = ChapterOneItemSpriteFactory.GlowSprite;
            glowRenderer.color = new Color(definition.AccentColor.r, definition.AccentColor.g, definition.AccentColor.b, 0.24f);

            SpriteRenderer baseRenderer = EnsureItemRenderer(root.transform, "Base", new Vector3(0f, 0.1f, 0f), new Vector3(0.34f, 0.24f, 1f), 11);
            baseRenderer.sprite = ChapterOneItemSpriteFactory.PedestalSprite;
            baseRenderer.color = Color.Lerp(definition.AccentColor, new Color(0.18f, 0.15f, 0.12f, 1f), 0.82f);

            SpriteRenderer bodyRenderer = EnsureItemRenderer(root.transform, "Body", new Vector3(0f, 0.54f, 0f), GetItemBodyScale(itemId), 12);
            bodyRenderer.sprite = ChapterOneItemSpriteFactory.GetBodySprite(itemId);
            bodyRenderer.color = Color.Lerp(definition.AccentColor, Color.white, 0.08f);

            SpriteRenderer topperRenderer = EnsureItemRenderer(root.transform, "Topper", GetItemDetailPosition(itemId), GetItemDetailScale(itemId), 13);
            topperRenderer.sprite = ChapterOneItemSpriteFactory.GetDetailSprite(itemId);
            topperRenderer.enabled = topperRenderer.sprite != null;
            topperRenderer.color = Color.Lerp(definition.AccentColor, Color.white, 0.52f);

            BoxCollider2D trigger = root.GetComponent<BoxCollider2D>();
            if (trigger == null)
            {
                trigger = root.AddComponent<BoxCollider2D>();
            }
            trigger.isTrigger = true;
            trigger.size = new Vector2(1.12f, 1.68f);
            trigger.offset = new Vector2(0f, 0.48f);

            ChapterOneItemPickup pickup = root.GetComponent<ChapterOneItemPickup>();
            if (pickup == null)
            {
                pickup = root.AddComponent<ChapterOneItemPickup>();
            }

            pickup.Configure(itemId, bodyRenderer, glowRenderer, rememberCollection);
            return pickup;
        }

        private static Vector3 GetItemBodyScale(ChapterOneItemId itemId)
        {
            return itemId switch
            {
                ChapterOneItemId.CrumbVial => new Vector3(0.42f, 0.52f, 1f),
                ChapterOneItemId.SugarAppleSlice => new Vector3(0.48f, 0.44f, 1f),
                ChapterOneItemId.IronThimble => new Vector3(0.42f, 0.42f, 1f),
                ChapterOneItemId.ThreadBundle => new Vector3(0.48f, 0.46f, 1f),
                ChapterOneItemId.KitchenForkCharm => new Vector3(0.42f, 0.56f, 1f),
                ChapterOneItemId.LicoriceKnot => new Vector3(0.46f, 0.44f, 1f),
                ChapterOneItemId.HanselsRibbon => new Vector3(0.5f, 0.46f, 1f),
                ChapterOneItemId.SilverTine => new Vector3(0.34f, 0.58f, 1f),
                ChapterOneItemId.CrimsonCloakScrap => new Vector3(0.52f, 0.5f, 1f),
                ChapterOneItemId.CageKeyShard => new Vector3(0.48f, 0.48f, 1f),
                ChapterOneItemId.TornSleeveScrap => new Vector3(0.5f, 0.38f, 1f),
                ChapterOneItemId.NinetyNinthPlateShard => new Vector3(0.48f, 0.44f, 1f),
                _ => new Vector3(0.4f, 0.4f, 1f),
            };
        }

        private static Vector3 GetItemDetailPosition(ChapterOneItemId itemId)
        {
            return itemId switch
            {
                ChapterOneItemId.CrumbVial => new Vector3(0.18f, 0.86f, 0f),
                ChapterOneItemId.SugarAppleSlice => new Vector3(0.14f, 0.86f, 0f),
                ChapterOneItemId.ThreadBundle => new Vector3(0.24f, 0.78f, 0f),
                ChapterOneItemId.KitchenForkCharm => new Vector3(-0.16f, 0.84f, 0f),
                ChapterOneItemId.HanselsRibbon => new Vector3(0.18f, 0.86f, 0f),
                ChapterOneItemId.CageKeyShard => new Vector3(0.22f, 0.86f, 0f),
                ChapterOneItemId.NinetyNinthPlateShard => new Vector3(0.2f, 0.82f, 0f),
                _ => new Vector3(0f, 0.8f, 0f),
            };
        }

        private static Vector3 GetItemDetailScale(ChapterOneItemId itemId)
        {
            return itemId switch
            {
                ChapterOneItemId.ThreadBundle => new Vector3(0.2f, 0.32f, 1f),
                ChapterOneItemId.HanselsRibbon => new Vector3(0.22f, 0.22f, 1f),
                ChapterOneItemId.SugarAppleSlice => new Vector3(0.18f, 0.18f, 1f),
                ChapterOneItemId.CageKeyShard => new Vector3(0.22f, 0.22f, 1f),
                ChapterOneItemId.NinetyNinthPlateShard => new Vector3(0.22f, 0.22f, 1f),
                _ => new Vector3(0.18f, 0.18f, 1f),
            };
        }

        private static SpriteRenderer EnsureItemRenderer(Transform parent, string name, Vector3 localPosition, Vector3 localScale, int sortingOrder)
        {
            Transform existing = parent.Find(name);
            GameObject target = existing != null ? existing.gameObject : new GameObject(name);
            target.transform.SetParent(parent);
            target.transform.localPosition = localPosition;
            target.transform.localRotation = Quaternion.identity;
            target.transform.localScale = localScale;

            SpriteRenderer renderer = target.GetComponent<SpriteRenderer>();
            if (renderer == null)
            {
                renderer = target.AddComponent<SpriteRenderer>();
            }

            renderer.sprite = GetSquareSprite();
            renderer.sortingOrder = sortingOrder;
            return renderer;
        }

        private static void EnsurePlayerAnimationStateMachine()
        {
            PlayerMover mover = Object.FindFirstObjectByType<PlayerMover>();
            if (mover == null)
            {
                return;
            }

            PlayerAttack attack = mover.GetComponent<PlayerAttack>();
            PlayerChargedAttack chargedAttack = mover.GetComponent<PlayerChargedAttack>();
            if (chargedAttack == null)
            {
                chargedAttack = mover.gameObject.AddComponent<PlayerChargedAttack>();
            }

            PlayerArrowShooter arrowShooter = mover.GetComponent<PlayerArrowShooter>();
            if (arrowShooter == null)
            {
                arrowShooter = mover.gameObject.AddComponent<PlayerArrowShooter>();
            }

            PlayerParry parry = mover.GetComponent<PlayerParry>();
            if (parry == null)
            {
                parry = mover.gameObject.AddComponent<PlayerParry>();
            }

            PlayerHealthController healthController = mover.GetComponent<PlayerHealthController>();
            PlayerAnimationController animationController = mover.GetComponent<PlayerAnimationController>();
            if (animationController == null)
            {
                animationController = mover.gameObject.AddComponent<PlayerAnimationController>();
            }

            SetObjectField(animationController, "mover", mover);
            SetObjectField(animationController, "attack", attack);
            SetObjectField(animationController, "chargedAttack", chargedAttack);
            SetObjectField(animationController, "healthController", healthController);
            SetValueField(animationController, "attackStateDuration", PlayerAttackWindup + PlayerAttackActive + PlayerAttackRecovery);

            PlayerVisuals visuals = mover.GetComponent<PlayerVisuals>();
            if (visuals != null)
            {
                SetObjectField(visuals, "animationController", animationController);
                SetObjectField(visuals, "chargedAttack", chargedAttack);
            }

            SetObjectField(mover, "chargedAttack", chargedAttack);
            EnsurePlayerSupportWeapons(mover.gameObject, mover, attack, chargedAttack, arrowShooter, parry, healthController);
            EnsurePlayerAudioFeedback(mover.gameObject, mover, attack, chargedAttack, arrowShooter, parry);

            EnsurePlayerPrototypeRig(mover.gameObject, visuals, healthController);
            EnsurePlayerAnimator(mover.gameObject, animationController);
            EnsurePlayerAttackTelegraph(mover.gameObject, attack);
        }

        private static void EnsureExpandedArena()
        {
            ResizePlatform("Ground", new Vector3(2f, -2.5f, 0f), new Vector2(28f, 1.2f));
            // Raise the first low ceiling platform so the player cannot get body-blocked underneath it.
            ResizePlatform("Platform A", new Vector3(1.5f, 0.25f, 0f), new Vector2(4.5f, 0.7f));
            ResizePlatform("Platform B", new Vector3(6.8f, 1.8f, 0f), new Vector2(4.2f, 0.7f));
            ResizePlatform("Platform C", new Vector3(-3.8f, 1.1f, 0f), new Vector2(3.4f, 0.7f));
            // Raise the right lower platform to reduce another low-ceiling body-block zone.
            EnsurePlatform("Platform D", new Vector3(10.5f, 0.35f, 0f), new Vector2(4.6f, 0.7f));
            // Give the charger a wider upper-right perch with more room away from the wall.
            EnsurePlatform("Platform E", new Vector3(13.1f, 2.85f, 0f), new Vector2(4.8f, 0.7f));
            ResizeWall("Wall Left", new Vector3(-11.2f, -0.2f, 0f), new Vector2(1f, 7.2f));
            ResizeWall("Wall Right", new Vector3(15.8f, 0.5f, 0f), new Vector2(1f, 8f));
        }

        private static void EnsureForestIntroLayout()
        {
            ResizePlatform("Ground", new Vector3(49.8f, -2.5f, 0f), new Vector2(126f, 1.2f));
            ResizePlatform("Platform A", new Vector3(-4.2f, -0.2f, 0f), new Vector2(4.8f, 0.7f));
            ResizePlatform("Platform B", new Vector3(1.4f, 1.2f, 0f), new Vector2(4.6f, 0.7f));
            ResizePlatform("Platform C", new Vector3(7.8f, 2.15f, 0f), new Vector2(5.2f, 0.7f));
            EnsurePlatform("Platform D", new Vector3(14.2f, 0.9f, 0f), new Vector2(5.8f, 0.7f));
            EnsurePlatform("Platform E", new Vector3(20.4f, 2.75f, 0f), new Vector2(5.1f, 0.7f));
            EnsurePlatform("Platform F", new Vector3(17.6f, 3.95f, 0f), new Vector2(4f, 0.65f));
            EnsurePlatform("Platform G", new Vector3(13.6f, 4.95f, 0f), new Vector2(4.1f, 0.62f));
            EnsurePlatform("Platform H", new Vector3(21.4f, 5.75f, 0f), new Vector2(4.8f, 0.62f));
            EnsurePlatform("Platform I", new Vector3(26f, 4.75f, 0f), new Vector2(3.8f, 0.62f));
            EnsurePlatform("Platform J", new Vector3(28.1f, 2.7f, 0f), new Vector2(4.8f, 0.68f));
            EnsurePlatform("Platform K", new Vector3(31.2f, 6.25f, 0f), new Vector2(4.9f, 0.62f));
            EnsurePlatform("Platform L", new Vector3(33.2f, 4.55f, 0f), new Vector2(3.8f, 0.62f));
            EnsurePlatform("Platform M", new Vector3(38.1f, 6.95f, 0f), new Vector2(4.6f, 0.62f));
            EnsurePlatform("Platform N", new Vector3(41.6f, 4.8f, 0f), new Vector2(4.3f, 0.62f));
            EnsurePlatform("Platform O", new Vector3(45.8f, 6.15f, 0f), new Vector2(4.7f, 0.62f));
            EnsurePlatform("Platform P", new Vector3(49.5f, 3.75f, 0f), new Vector2(4.6f, 0.64f));
            EnsurePlatform("Platform Q", new Vector3(54.1f, 5.2f, 0f), new Vector2(4.8f, 0.62f));
            EnsurePlatform("Platform R", new Vector3(57.8f, 7.1f, 0f), new Vector2(4.4f, 0.62f));
            EnsurePlatform("Platform S", new Vector3(61.8f, 5.95f, 0f), new Vector2(4.1f, 0.62f));
            EnsurePlatform("Platform T", new Vector3(65.5f, 4.2f, 0f), new Vector2(3.8f, 0.62f));
            EnsurePlatform("Platform U", new Vector3(68.8f, 6.55f, 0f), new Vector2(4.1f, 0.62f));
            EnsurePlatform("Platform V", new Vector3(72.2f, 5.15f, 0f), new Vector2(4.4f, 0.62f));
            EnsurePlatform("Platform W", new Vector3(76f, 6.05f, 0f), new Vector2(4.1f, 0.62f));
            EnsurePlatform("Platform X", new Vector3(79.5f, 4.45f, 0f), new Vector2(3.9f, 0.62f));
            EnsurePlatform("Platform Y", new Vector3(82.8f, 6.2f, 0f), new Vector2(4.2f, 0.62f));
            EnsurePlatform("Platform Z", new Vector3(85.7f, 5.15f, 0f), new Vector2(4.6f, 0.62f));
            EnsurePlatform("Platform AA", new Vector3(89.8f, 6.05f, 0f), new Vector2(6.2f, 0.62f));
            // Turn the forest boss section into a broad, flat duel lane instead of a cramped scaffold bridge.
            EnsurePlatform("Platform AB", new Vector3(100.2f, 6.05f, 0f), new Vector2(22.8f, 0.72f));
            EnsurePlatform("Platform AC", new Vector3(112.6f, 6.05f, 0f), new Vector2(5.8f, 0.72f));
            ResizeWall("Wall Left", new Vector3(-12.6f, -0.25f, 0f), new Vector2(1f, 7.4f));
            ResizeWall("Wall Right", new Vector3(112.1f, 3.6f, 0f), new Vector2(1f, 16.6f));
        }

        private static void EnsureCottageInteriorLayout()
        {
            ResizePlatform("Ground", new Vector3(24.8f, -2.55f, 0f), new Vector2(74f, 1.25f));
            EnsurePlatform("Table Platform", new Vector3(-1.2f, -0.15f, 0f), new Vector2(4.1f, 0.72f));
            EnsurePlatform("Shelf Lower", new Vector3(5.8f, 1.35f, 0f), new Vector2(4.7f, 0.68f));
            EnsurePlatform("Shelf Upper", new Vector3(10.8f, 3.15f, 0f), new Vector2(4.6f, 0.62f));
            EnsurePlatform("Oven Ledge", new Vector3(16.8f, 1.05f, 0f), new Vector2(4.9f, 0.72f));
            EnsurePlatform("Rafter A", new Vector3(22.1f, 4.2f, 0f), new Vector2(4.3f, 0.62f));
            EnsurePlatform("Rafter B", new Vector3(27.1f, 5.55f, 0f), new Vector2(4.8f, 0.62f));
            EnsurePlatform("Rafter C", new Vector3(31.7f, 3.55f, 0f), new Vector2(4.1f, 0.62f));
            EnsurePlatform("Back Passage", new Vector3(35.9f, 5.15f, 0f), new Vector2(4.6f, 0.62f));
            EnsurePlatform("Spice Shelf", new Vector3(40.9f, 3.55f, 0f), new Vector2(4.2f, 0.64f));
            EnsurePlatform("Hearth Bridge", new Vector3(45.4f, 1.05f, 0f), new Vector2(5.4f, 0.72f));
            EnsurePlatform("Boss Catwalk A", new Vector3(50.2f, 4.45f, 0f), new Vector2(4.8f, 0.62f));
            EnsurePlatform("Boss Catwalk B", new Vector3(54.9f, 6.05f, 0f), new Vector2(4.8f, 0.62f));
            EnsurePlatform("Grate Ledge", new Vector3(59.2f, 4.9f, 0f), new Vector2(4.5f, 0.62f));
            ResizeWall("Wall Left", new Vector3(-11.2f, 1.2f, 0f), new Vector2(1f, 10.4f));
            ResizeWall("Wall Right", new Vector3(62.1f, 3.05f, 0f), new Vector2(1f, 15.8f));
        }

        private static void EnsureRitualCellarLayout()
        {
            ResizePlatform("Ground", new Vector3(28.4f, -2.55f, 0f), new Vector2(88f, 1.25f));
            EnsurePlatform("Platform A", new Vector3(-4.4f, -0.25f, 0f), new Vector2(4.8f, 0.72f));
            EnsurePlatform("Platform B", new Vector3(2.4f, 1.2f, 0f), new Vector2(4.6f, 0.68f));
            EnsurePlatform("Platform C", new Vector3(8.8f, 2.5f, 0f), new Vector2(5.4f, 0.68f));
            EnsurePlatform("Platform D", new Vector3(15.6f, 0.95f, 0f), new Vector2(5.1f, 0.68f));
            EnsurePlatform("Platform E", new Vector3(22.8f, 3.25f, 0f), new Vector2(5f, 0.68f));
            EnsurePlatform("Platform F", new Vector3(30.9f, 1.15f, 0f), new Vector2(6.2f, 0.72f));
            EnsurePlatform("Platform G", new Vector3(37.8f, 3.6f, 0f), new Vector2(5.4f, 0.68f));
            EnsurePlatform("Platform H", new Vector3(44.4f, 5f, 0f), new Vector2(6.4f, 0.68f));
            EnsurePlatform("Platform I", new Vector3(51.8f, 4.2f, 0f), new Vector2(4.8f, 0.64f));
            EnsurePlatform("Platform J", new Vector3(58.1f, 6.05f, 0f), new Vector2(5.2f, 0.64f));
            EnsurePlatform("Platform K", new Vector3(64.2f, 4.7f, 0f), new Vector2(4.8f, 0.64f));
            EnsurePlatform("Platform L", new Vector3(69.8f, 5.45f, 0f), new Vector2(5.6f, 0.68f));
            ResizeWall("Wall Left", new Vector3(-14.4f, 1.2f, 0f), new Vector2(1f, 12.4f));
            ResizeWall("Wall Right", new Vector3(74.8f, 3.2f, 0f), new Vector2(1f, 17.2f));
        }

        private static void EnsureForestPresentation()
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

        private static void EnsureCottageInteriorPresentation()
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

        private static void EnsureRitualCellarPresentation()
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

        private static void EnsureForestAudio()
        {
            CleanupForestAudio();
        }

        private static void EnsureCottageAudio()
        {
            CleanupCottageAudio();
        }

        private static void CleanupForestAudio()
        {
            GameObject root = GameObject.Find("Forest Music");
            if (root != null)
            {
                Object.Destroy(root);
            }
        }

        private static void CleanupCottageAudio()
        {
            GameObject root = GameObject.Find("Cottage Music");
            if (root != null)
            {
                Object.Destroy(root);
            }
        }

        private static void EnsureAudioListener()
        {
            if (Object.FindFirstObjectByType<AudioListener>() != null)
            {
                return;
            }

            Camera camera = Camera.main;
            if (camera == null)
            {
                camera = Object.FindFirstObjectByType<Camera>();
            }

            if (camera != null && camera.GetComponent<AudioListener>() == null)
            {
                camera.gameObject.AddComponent<AudioListener>();
            }
        }

        private static void EnsureHud()
        {
            if (Object.FindFirstObjectByType<PlayerHudOverlay>() != null)
            {
                return;
            }

            GameObject hudRoot = new("Player HUD");
            hudRoot.AddComponent<PlayerHudOverlay>();
            Object.DontDestroyOnLoad(hudRoot);
        }

        private static void EnsureCheckpoint()
        {
            PlayerCheckpoint[] checkpoints = Object.FindObjectsByType<PlayerCheckpoint>(FindObjectsSortMode.None);
            string sceneName = SceneManager.GetActiveScene().name;
            bool isForestIntro = sceneName == ForestIntroSceneName;
            bool isCottageInterior = sceneName == CrookedCottageInteriorSceneName;

            if (checkpoints.Length == 0)
            {
                PlayerRespawnController player = Object.FindFirstObjectByType<PlayerRespawnController>();
                if (player == null)
                {
                    return;
                }

                Vector3 checkpointPosition = player.transform.position + new Vector3(4f, -0.3f, 0f);
                CreateCheckpoint(checkpointPosition);
                checkpoints = Object.FindObjectsByType<PlayerCheckpoint>(FindObjectsSortMode.None);
            }

            if (isCottageInterior)
            {
                Vector3[] desiredCheckpointPositions =
                {
                    new(-5.4f, -1.8f, 0f),
                    new(13.7f, 4.05f, 0f),
                    new(34.4f, 4.9f, 0f),
                    new(52.8f, 5.2f, 0f),
                };

                int repositionCount = Mathf.Min(checkpoints.Length, desiredCheckpointPositions.Length);
                for (int i = 0; i < repositionCount; i++)
                {
                    if (checkpoints[i] != null)
                    {
                        checkpoints[i].transform.position = desiredCheckpointPositions[i];
                    }
                }

                for (int i = checkpoints.Length; i < desiredCheckpointPositions.Length; i++)
                {
                    CreateCheckpoint(desiredCheckpointPositions[i]);
                }

                for (int i = desiredCheckpointPositions.Length; i < checkpoints.Length; i++)
                {
                    if (checkpoints[i] != null)
                    {
                        Object.Destroy(checkpoints[i].gameObject);
                    }
                }

                return;
            }

            if (!isForestIntro)
            {
                return;
            }

            bool hasUpperCheckpoint = false;
            bool hasDeepUpperCheckpoint = false;
            bool hasFarCheckpoint = false;
            bool hasThresholdCheckpoint = false;
            bool hasYardCheckpoint = false;
            bool hasBossCheckpoint = false;
            Vector3 bossCheckpointPosition = new(98.4f, 6.05f, 0f);
            for (int i = 0; i < checkpoints.Length; i++)
            {
                if (checkpoints[i] == null)
                {
                    continue;
                }

                if (checkpoints[i].transform.position.y > 3f)
                {
                    hasUpperCheckpoint = true;
                }

                if (checkpoints[i].transform.position.x > 24f && checkpoints[i].transform.position.y > 4f)
                {
                    hasDeepUpperCheckpoint = true;
                }

                if (checkpoints[i].transform.position.x > 42f && checkpoints[i].transform.position.y > 4f)
                {
                    hasFarCheckpoint = true;
                }

                if (checkpoints[i].transform.position.x > 60f && checkpoints[i].transform.position.y > 4f)
                {
                    hasThresholdCheckpoint = true;
                }

                if (checkpoints[i].transform.position.x > 78f && checkpoints[i].transform.position.y > 4f)
                {
                    hasYardCheckpoint = true;
                }

                if (checkpoints[i].transform.position.x > 88f && checkpoints[i].transform.position.y > 4f)
                {
                    checkpoints[i].transform.position = bossCheckpointPosition;
                    hasBossCheckpoint = true;
                }
            }

            if (!hasUpperCheckpoint)
            {
                CreateCheckpoint(new Vector3(14.8f, 4.15f, 0f));
            }

            if (!hasDeepUpperCheckpoint)
            {
                CreateCheckpoint(new Vector3(28.7f, 5.55f, 0f));
            }

            if (!hasFarCheckpoint)
            {
                CreateCheckpoint(new Vector3(46.9f, 5.85f, 0f));
            }

            if (!hasThresholdCheckpoint)
            {
                CreateCheckpoint(new Vector3(63.6f, 5.95f, 0f));
            }

            if (!hasYardCheckpoint)
            {
                CreateCheckpoint(new Vector3(80.6f, 5.15f, 0f));
            }

            if (!hasBossCheckpoint)
            {
                CreateCheckpoint(bossCheckpointPosition);
            }
        }

        private static GameObject CreateCheckpoint(Vector3 position)
        {
            GameObject root = new("Checkpoint Runtime");
            root.transform.position = position;

            GameObject pole = new("Pole");
            pole.transform.SetParent(root.transform);
            pole.transform.localPosition = new Vector3(0f, 0.6f, 0f);
            SpriteRenderer poleRenderer = pole.AddComponent<SpriteRenderer>();
            poleRenderer.sprite = GetSquareSprite();
            poleRenderer.drawMode = SpriteDrawMode.Sliced;
            poleRenderer.size = new Vector2(0.16f, 1.2f);
            poleRenderer.color = new Color(0.4f, 0.45f, 0.5f, 1f);

            GameObject glow = new("Glow");
            glow.transform.SetParent(root.transform);
            glow.transform.localPosition = new Vector3(0.25f, 1.05f, 0f);
            SpriteRenderer glowRenderer = glow.AddComponent<SpriteRenderer>();
            glowRenderer.sprite = GetSquareSprite();
            glowRenderer.color = new Color(0.35f, 0.45f, 0.38f, 1f);
            glowRenderer.transform.localScale = new Vector3(0.35f, 0.35f, 1f);
            glowRenderer.sortingOrder = 2;

            BoxCollider2D trigger = root.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(0.8f, 2f);
            trigger.offset = new Vector2(0f, 0.9f);

            PlayerCheckpoint checkpoint = root.AddComponent<PlayerCheckpoint>();
            CheckpointTrigger checkpointTrigger = root.AddComponent<CheckpointTrigger>();

            checkpoint.SetCheckpointGlow(glowRenderer);
            checkpointTrigger.SetCheckpoint(checkpoint);
            checkpoint.SetActiveVisual(false);
            return root;
        }

        private static void EnsureAbilityShrine()
        {
            // Safe-mode recovery: do not synthesize or move shrine content here.
            // Existing scene-authored shrines continue to work as-is.
        }

        private static void EnsureForestWhispers()
        {
            // Safe-mode recovery: keep authored whisper triggers untouched.
        }

        private static void EnsureForestStoryBeats()
        {
            // Safe-mode recovery: keep authored story beat triggers untouched.
        }

        private static void EnsureCottageInteriorStoryBeats()
        {
            // Safe-mode recovery: keep authored story beat triggers untouched.
        }

        private static void EnsureRitualCellarStoryBeats()
        {
            // Safe-mode recovery: keep authored story beat triggers untouched.
        }


        private static void EnsurePlayerAnimator(GameObject playerRoot, PlayerAnimationController animationController)
        {
#if UNITY_EDITOR
            if (playerRoot == null || animationController == null)
            {
                return;
            }

            Transform body = playerRoot.transform.Find("VisualRoot/Body");
            if (body == null)
            {
                return;
            }

            Animator animator = body.GetComponent<Animator>();
            if (animator == null)
            {
                animator = body.gameObject.AddComponent<Animator>();
            }

            RuntimeAnimatorController controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(PlayerAnimatorControllerPath);
            if (controller != null)
            {
                animator.runtimeAnimatorController = controller;
            }

            SetObjectField(animationController, "animator", animator);
#endif
        }

        private static void EnsurePlayerPrototypeRig(GameObject playerRoot, PlayerVisuals visuals, PlayerHealthController healthController)
        {
            if (playerRoot == null || visuals == null)
            {
                return;
            }

            Transform visualRoot = playerRoot.transform.Find("VisualRoot");
            if (visualRoot == null)
            {
                return;
            }

            visualRoot.localPosition = new Vector3(0f, 0.16f, 0f);
            visualRoot.localScale = new Vector3(1.55f, 1.55f, 1f);

            Transform body = visualRoot.Find("Body");
            if (body == null)
            {
                return;
            }

            SpriteRenderer bodyRenderer = body.GetComponent<SpriteRenderer>();
            if (bodyRenderer == null)
            {
                bodyRenderer = body.gameObject.AddComponent<SpriteRenderer>();
            }

            bodyRenderer.sprite = GetSquareSprite();
            bodyRenderer.drawMode = SpriteDrawMode.Simple;
            bodyRenderer.material = null;
            bodyRenderer.enabled = true;
            body.localScale = new Vector3(0.34f, 0.22f, 1f);
            bodyRenderer.color = new Color(0.57f, 0.11f, 0.16f, 1f);
            bodyRenderer.sortingOrder = 5;

            EnsurePlayerRigPart(visualRoot, body, "HairBack", new Vector3(-0.15f, 0.29f, 0f), new Vector3(0.32f, 0.38f, 1f), new Color(0.1f, 0.1f, 0.11f, 1f), 3, 18f);
            EnsurePlayerRigPart(visualRoot, body, "HairBackLower", new Vector3(-0.28f, 0.15f, 0f), new Vector3(0.24f, 0.3f, 1f), new Color(0.1f, 0.1f, 0.11f, 1f), 3, 30f);
            EnsurePlayerRigPart(visualRoot, body, "HairSpike", new Vector3(0.02f, 0.46f, 0f), new Vector3(0.16f, 0.08f, 1f), new Color(0.1f, 0.1f, 0.11f, 1f), 11, 24f);
            EnsurePlayerRigPart(visualRoot, body, "Cape", new Vector3(-0.03f, 0.04f, 0f), new Vector3(0.6f, 0.28f, 1f), new Color(0.63f, 0.1f, 0.16f, 0.98f), 2, -2f);
            EnsurePlayerRigPart(visualRoot, body, "CapeLeft", new Vector3(-0.23f, -0.02f, 0f), new Vector3(0.24f, 0.22f, 1f), new Color(0.63f, 0.1f, 0.16f, 1f), 4, 20f);
            EnsurePlayerRigPart(visualRoot, body, "CapeRight", new Vector3(0.18f, 0f, 0f), new Vector3(0.22f, 0.2f, 1f), new Color(0.69f, 0.13f, 0.19f, 1f), 4, -12f);
            EnsurePlayerRigPart(visualRoot, body, "CapeTie", new Vector3(0.02f, 0.12f, 0f), new Vector3(0.05f, 0.03f, 1f), new Color(0.13f, 0.08f, 0.08f, 1f), 7);
            EnsurePlayerRigPart(visualRoot, body, "Skirt", new Vector3(0.02f, -0.24f, 0f), new Vector3(0.38f, 0.18f, 1f), new Color(0.11f, 0.11f, 0.14f, 1f), 5);
            EnsurePlayerRigPart(visualRoot, body, "Charm", new Vector3(-0.17f, 0.08f, 0f), new Vector3(0.1f, 0.1f, 1f), new Color(0.76f, 0.76f, 0.8f, 1f), 8, -24f);
            SpriteRenderer legBack = EnsurePlayerRigPart(visualRoot, body, "LegBack", new Vector3(-0.07f, -0.48f, 0f), new Vector3(0.11f, 0.44f, 1f), new Color(0.09f, 0.09f, 0.11f, 1f), 2);
            SpriteRenderer legFront = EnsurePlayerRigPart(visualRoot, body, "LegFront", new Vector3(0.06f, -0.48f, 0f), new Vector3(0.12f, 0.45f, 1f), new Color(0.08f, 0.08f, 0.1f, 1f), 6);
            EnsurePlayerRigPart(legBack.transform, legBack.transform, "LaceBack", new Vector3(0.01f, 0.03f, 0f), new Vector3(0.024f, 0.22f, 1f), new Color(0.88f, 0.88f, 0.9f, 0.9f), 3);
            EnsurePlayerRigPart(legFront.transform, legFront.transform, "LaceFront", new Vector3(0.01f, 0.04f, 0f), new Vector3(0.03f, 0.24f, 1f), new Color(0.92f, 0.92f, 0.94f, 0.95f), 7);
            SpriteRenderer armBack = EnsurePlayerRigPart(visualRoot, body, "ArmBack", new Vector3(-0.17f, 0.05f, 0f), new Vector3(0.06f, 0.22f, 1f), new Color(0.17f, 0.12f, 0.12f, 1f), 4, 12f);
            SpriteRenderer armFront = EnsurePlayerRigPart(visualRoot, body, "ArmFront", new Vector3(0.23f, 0.03f, 0f), new Vector3(0.06f, 0.24f, 1f), new Color(0.93f, 0.82f, 0.72f, 1f), 8, 6f);
            SpriteRenderer head = EnsurePlayerRigPart(visualRoot, body, "Head", new Vector3(0.01f, 0.31f, 0f), new Vector3(0.24f, 0.26f, 1f), new Color(0.93f, 0.82f, 0.72f, 1f), 9);
            EnsurePlayerRigPart(visualRoot, body, "HairFront", new Vector3(0.02f, 0.35f, 0f), new Vector3(0.38f, 0.32f, 1f), new Color(0.1f, 0.1f, 0.11f, 1f), 10, -8f);
            EnsurePlayerRigPart(head.transform, head.transform, "Bang", new Vector3(0.08f, 0.05f, 0f), new Vector3(0.18f, 0.18f, 1f), new Color(0.1f, 0.1f, 0.11f, 1f), 11, -16f);
            EnsurePlayerRigPart(head.transform, head.transform, "EarBack", new Vector3(-0.15f, 0.08f, 0f), new Vector3(0.1f, 0.18f, 1f), new Color(0.11f, 0.11f, 0.12f, 1f), 8, 24f);
            EnsurePlayerRigPart(head.transform, head.transform, "EarFront", new Vector3(0.14f, 0.14f, 0f), new Vector3(0.08f, 0.17f, 1f), new Color(0.11f, 0.11f, 0.12f, 1f), 12, -14f);
            EnsurePlayerRigPart(head.transform, head.transform, "CheekMark", new Vector3(-0.04f, 0.01f, 0f), new Vector3(0.05f, 0.12f, 1f), new Color(0.22f, 0.16f, 0.16f, 0.85f), 10, 20f);
            EnsurePlayerRigPart(head.transform, head.transform, "Mouth", new Vector3(0.02f, -0.04f, 0f), new Vector3(0.06f, 0.012f, 1f), new Color(0.18f, 0.11f, 0.11f, 0.95f), 12);
            SpriteRenderer eye = EnsurePlayerRigPart(head.transform, head.transform, "Eye", new Vector3(0.09f, 0.02f, 0f), new Vector3(0.07f, 0.024f, 1f), new Color(0.12f, 0.08f, 0.08f, 1f), 12);
            SpriteRenderer blade = EnsurePlayerRigPart(armFront.transform, armFront.transform, "Blade", new Vector3(0.33f, -0.01f, 0f), new Vector3(0.28f, 0.045f, 1f), new Color(0.7f, 0.74f, 0.8f, 1f), 11, -8f);
            EnsurePlayerRigPart(blade.transform, blade.transform, "ForkProngTop", new Vector3(0.24f, 0.065f, 0f), new Vector3(0.05f, 0.15f, 1f), new Color(0.79f, 0.81f, 0.86f, 1f), 12);
            EnsurePlayerRigPart(blade.transform, blade.transform, "ForkProngMid", new Vector3(0.3f, 0f, 0f), new Vector3(0.05f, 0.16f, 1f), new Color(0.82f, 0.84f, 0.88f, 1f), 12);
            EnsurePlayerRigPart(blade.transform, blade.transform, "ForkProngBottom", new Vector3(0.24f, -0.065f, 0f), new Vector3(0.05f, 0.15f, 1f), new Color(0.79f, 0.81f, 0.86f, 1f), 12);

            SetObjectField(visuals, "visualRoot", visualRoot);
            SetValueField(visuals, "preferReferenceArt", true);
            SetObjectField(visuals, "bodyRenderer", bodyRenderer);
            SetObjectField(visuals, "headRoot", head.transform);
            SetObjectField(visuals, "armFrontRoot", armFront.transform);
            SetObjectField(visuals, "armBackRoot", armBack.transform);
            SetObjectField(visuals, "legFrontRoot", legFront.transform);
            SetObjectField(visuals, "legBackRoot", legBack.transform);
            SetObjectField(visuals, "bladeRoot", blade.transform);
            SetObjectField(visuals, "headRenderer", head);
            SetObjectField(visuals, "armFrontRenderer", armFront);
            SetObjectField(visuals, "armBackRenderer", armBack);
            SetObjectField(visuals, "legFrontRenderer", legFront);
            SetObjectField(visuals, "legBackRenderer", legBack);
            SetObjectField(visuals, "bladeRenderer", blade);
            SetObjectField(visuals, "eyeRenderer", eye);
            ApplyReferenceArtOverride(visualRoot, body, bodyRenderer, visuals);

            if (healthController != null)
            {
                SetObjectField(healthController, "bodyRenderer", bodyRenderer);
            }
        }

        private static void ApplyReferenceArtOverride(Transform visualRoot, Transform body, SpriteRenderer bodyRenderer, PlayerVisuals visuals)
        {
            if (visualRoot == null || body == null || bodyRenderer == null || visuals == null)
            {
                return;
            }

            Sprite referenceSprite = LoadReferenceSpriteFromDisk();
            if (referenceSprite == null)
            {
                return;
            }

            visualRoot.localPosition = new Vector3(0f, 0.08f, 0f);
            visualRoot.localScale = Vector3.one;

            body.localPosition = ReferenceBodyLocalPosition;
            body.localScale = ReferenceBodyLocalScale;
            bodyRenderer.sprite = referenceSprite;
            bodyRenderer.drawMode = SpriteDrawMode.Simple;
            bodyRenderer.color = Color.white;
            bodyRenderer.sortingOrder = 12;
            bodyRenderer.enabled = true;

            Transform playerRoot = visualRoot.parent;
            Transform bladeRoot = playerRoot != null ? playerRoot.Find("ReferenceForkOverlay") : null;
            if (bladeRoot == null && playerRoot != null)
            {
                GameObject forkOverlay = new("ReferenceForkOverlay");
                forkOverlay.transform.SetParent(playerRoot);
                forkOverlay.transform.localPosition = Vector3.zero;
                forkOverlay.transform.localRotation = Quaternion.identity;
                forkOverlay.transform.localScale = Vector3.one;
                bladeRoot = forkOverlay.transform;
            }

            if (bladeRoot != null)
            {
                SpriteRenderer bladeRenderer = bladeRoot.GetComponent<SpriteRenderer>();
                if (bladeRenderer != null)
                {
                    bladeRenderer.sprite = GetReferenceForkSprite();
                    bladeRenderer.drawMode = SpriteDrawMode.Simple;
                    bladeRenderer.color = new Color(0.9f, 0.93f, 0.98f, 1f);
                    bladeRenderer.sortingOrder = 20;
                    bladeRenderer.enabled = false;
                }
                else
                {
                    bladeRenderer = bladeRoot.gameObject.AddComponent<SpriteRenderer>();
                    bladeRenderer.sprite = GetReferenceForkSprite();
                    bladeRenderer.drawMode = SpriteDrawMode.Simple;
                    bladeRenderer.color = new Color(0.9f, 0.93f, 0.98f, 1f);
                    bladeRenderer.sortingOrder = 20;
                    bladeRenderer.enabled = false;
                }

                SetObjectField(visuals, "bladeRoot", bladeRoot);
                SetObjectField(visuals, "bladeRenderer", bladeRenderer);
            }

            Transform legacyBladeRoot = visualRoot.Find("ArmFront/Blade");
            if (legacyBladeRoot != null)
            {
                SpriteRenderer legacyBladeRenderer = legacyBladeRoot.GetComponent<SpriteRenderer>();
                if (legacyBladeRenderer != null)
                {
                    legacyBladeRenderer.enabled = false;
                }

                for (int i = legacyBladeRoot.childCount - 1; i >= 0; i--)
                {
                    SpriteRenderer childRenderer = legacyBladeRoot.GetChild(i).GetComponent<SpriteRenderer>();
                    if (childRenderer != null)
                    {
                        childRenderer.enabled = false;
                    }
                }
            }

            Shader referenceShader = Shader.Find("RogueAction2D/ReferenceSpriteChroma");
            if (referenceShader != null)
            {
                if (_cachedReferenceMaterial == null || _cachedReferenceMaterial.shader != referenceShader)
                {
                    _cachedReferenceMaterial = new Material(referenceShader);
                }

                _cachedReferenceMaterial.SetColor("_PaperColor", new Color(0.08f, 0.09f, 0.12f, 1f));
                _cachedReferenceMaterial.SetVector("_ForkMaskRect", new Vector4(0.62f, 0.22f, 1f, 0.72f));
                _cachedReferenceMaterial.SetFloat("_ForkMaskSoftness", 0.02f);
                _cachedReferenceMaterial.SetFloat("_ForkMaskStrength", 0f);
                _cachedReferenceMaterial.SetFloat("_LumaThreshold", 0.94f);
                _cachedReferenceMaterial.SetFloat("_LumaSoftness", 0.05f);
                _cachedReferenceMaterial.SetFloat("_SaturationThreshold", 0.035f);
                _cachedReferenceMaterial.SetFloat("_SaturationSoftness", 0.05f);

                bodyRenderer.material = _cachedReferenceMaterial;
                SetValueField(visuals, "_referenceMaterial", _cachedReferenceMaterial);
            }
            else
            {
                bodyRenderer.material = null;
            }

            SpriteRenderer[] allRenderers = visualRoot.GetComponentsInChildren<SpriteRenderer>(true);
            for (int i = 0; i < allRenderers.Length; i++)
            {
                if (allRenderers[i] == bodyRenderer)
                {
                    continue;
                }

                allRenderers[i].enabled = false;
            }

            SetValueField(visuals, "preferReferenceArt", true);
            SetValueField(visuals, "referenceSpriteResourcePath", "PlayerReference/Char1Pose5");
            SetValueField(visuals, "referenceSpriteScale", ReferenceBodyLocalScale);
            SetValueField(visuals, "referenceSpritePosition", ReferenceBodyLocalPosition);
            SetValueField(visuals, "_usesReferenceArt", true);
        }

        private static void EnsureEnemyAnimator(GameObject enemyRoot, Component animationController, bool isCharger)
        {
            // Legacy multi-enemy animation pipeline retired in favor of a bat-only baseline.
        }

        private static void EnsurePlayerAttackTelegraph(GameObject playerRoot, PlayerAttack attack)
        {
            if (playerRoot == null || attack == null)
            {
                return;
            }

            SetValueField(attack, "attackBoxSize", PlayerAttackBoxSize);
            SetValueField(attack, "attackWindupDuration", PlayerAttackWindup);
            SetValueField(attack, "attackActiveDuration", PlayerAttackActive);
            SetValueField(attack, "attackRecoveryDuration", PlayerAttackRecovery);

            Transform attackPoint = playerRoot.transform.Find("AttackPivot/HitPoint");
            if (attackPoint == null)
            {
                return;
            }

            Transform attackPivot = playerRoot.transform.Find("AttackPivot");
            if (attackPivot != null)
            {
                attackPivot.localPosition = new Vector3(PlayerAttackPivotDistance, 0f, 0f);
            }

            PlayerCombatPivot combatPivot = playerRoot.GetComponent<PlayerCombatPivot>();
            if (combatPivot != null)
            {
                SetValueField(combatPivot, "pivotDistance", PlayerAttackPivotDistance);
                SetValueField(combatPivot, "attackForwardReach", PlayerAttackForwardReach);
                SetValueField(combatPivot, "attackVerticalLift", 0.02f);
                SetObjectField(combatPivot, "chargedAttack", playerRoot.GetComponent<PlayerChargedAttack>());
            }

            Transform telegraphRoot = playerRoot.transform.Find("AttackTelegraph");
            SpriteRenderer telegraphRenderer;
            if (telegraphRoot == null)
            {
                GameObject root = new("AttackTelegraph");
                root.transform.SetParent(playerRoot.transform);
                root.transform.localPosition = Vector3.zero;
                telegraphRoot = root.transform;
                telegraphRenderer = root.AddComponent<SpriteRenderer>();
                telegraphRenderer.sprite = GetSquareSprite();
                telegraphRenderer.drawMode = SpriteDrawMode.Sliced;
                telegraphRenderer.size = PlayerAttackBoxSize;
                telegraphRenderer.color = new Color(0.9f, 0.92f, 0.98f, 0f);
                telegraphRenderer.sortingOrder = 2;
            }
            else
            {
                telegraphRenderer = telegraphRoot.GetComponent<SpriteRenderer>();
                if (telegraphRenderer != null)
                {
                    telegraphRenderer.size = PlayerAttackBoxSize;
                    telegraphRenderer.color = new Color(0.9f, 0.92f, 0.98f, 0f);
                    telegraphRenderer.sortingOrder = 2;
                }
            }

            PlayerAttackTelegraph telegraph = playerRoot.GetComponent<PlayerAttackTelegraph>();
            if (telegraph == null)
            {
                telegraph = playerRoot.AddComponent<PlayerAttackTelegraph>();
            }

            telegraph.Configure(attack, attackPoint, telegraphRenderer);
            SetObjectField(telegraph, "chargedAttack", playerRoot.GetComponent<PlayerChargedAttack>());
        }

        private static void EnsurePlayerSupportWeapons(GameObject playerRoot, PlayerMover mover, PlayerAttack attack, PlayerChargedAttack chargedAttack, PlayerArrowShooter arrowShooter, PlayerParry parry, PlayerHealthController healthController)
        {
            if (playerRoot == null)
            {
                return;
            }

            Transform attackPoint = playerRoot.transform.Find("AttackPivot/HitPoint");
            if (attackPoint == null)
            {
                return;
            }

            PlayerAbilityState abilityState = playerRoot.GetComponent<PlayerAbilityState>();

            if (chargedAttack != null)
            {
                SetObjectField(chargedAttack, "attackPoint", attackPoint);
                SetObjectField(chargedAttack, "mover", mover);
                SetObjectField(chargedAttack, "lightAttack", attack);
                SetObjectField(chargedAttack, "abilityState", abilityState);
            }

            if (arrowShooter != null)
            {
                SetObjectField(arrowShooter, "muzzlePoint", attackPoint);
                SetObjectField(arrowShooter, "mover", mover);
                SetObjectField(arrowShooter, "lightAttack", attack);
                SetObjectField(arrowShooter, "chargedAttack", chargedAttack);
                SetObjectField(arrowShooter, "abilityState", abilityState);
            }

            if (parry != null)
            {
                SetObjectField(parry, "mover", mover);
                SetObjectField(parry, "attack", attack);
                SetObjectField(parry, "chargedAttack", chargedAttack);
                SetObjectField(parry, "healthController", healthController);
            }

            if (healthController != null)
            {
                SetObjectField(healthController, "parry", parry);
            }
        }

        private static void EnsurePlayerAudioFeedback(GameObject playerRoot, PlayerMover mover, PlayerAttack attack, PlayerChargedAttack chargedAttack, PlayerArrowShooter arrowShooter, PlayerParry parry)
        {
            if (playerRoot == null)
            {
                return;
            }

            PlayerAudioFeedback audioFeedback = playerRoot.GetComponent<PlayerAudioFeedback>();
            if (audioFeedback == null)
            {
                audioFeedback = playerRoot.AddComponent<PlayerAudioFeedback>();
            }

            SetObjectField(audioFeedback, "mover", mover);
            SetObjectField(audioFeedback, "attack", attack);
            SetObjectField(audioFeedback, "chargedAttack", chargedAttack);
            SetObjectField(audioFeedback, "arrowShooter", arrowShooter);
            SetObjectField(audioFeedback, "parry", parry);

            Transform effectAnchor = playerRoot.transform.Find("EffectAnchor");
            if (effectAnchor != null)
            {
                SetObjectField(audioFeedback, "effectAnchor", effectAnchor);
            }
        }

        private static void EnsureChargerTelegraph(GameObject enemyRoot, Component charger)
        {
            // Legacy charger telegraph retired in favor of a bat-only baseline.
        }

        private static void ResizePlatform(string objectName, Vector3 position, Vector2 size)
        {
            GameObject platform = GameObject.Find(objectName);
            if (platform == null)
            {
                EnsurePlatform(objectName, position, size);
                return;
            }

            platform.transform.position = position;
            ApplyPlatformVisual(platform, size, new Color(0.22f, 0.25f, 0.31f, 1f));
        }

        private static void EnsurePlatform(string objectName, Vector3 position, Vector2 size)
        {
            GameObject platform = GameObject.Find(objectName);
            if (platform != null)
            {
                ResizePlatform(objectName, position, size);
                return;
            }

            platform = new GameObject(objectName);
            platform.transform.position = position;
            ApplyPlatformVisual(platform, size, new Color(0.22f, 0.25f, 0.31f, 1f));
        }

        private static void ResizeWall(string objectName, Vector3 position, Vector2 size)
        {
            GameObject wall = GameObject.Find(objectName);
            if (wall == null)
            {
                wall = new GameObject(objectName);
            }

            wall.transform.position = position;
            ApplyPlatformVisual(wall, size, new Color(0.18f, 0.2f, 0.26f, 1f));
        }

        private static void ApplyPlatformVisual(GameObject target, Vector2 size, Color color)
        {
            SpriteRenderer renderer = target.GetComponent<SpriteRenderer>();
            if (renderer == null)
            {
                renderer = target.AddComponent<SpriteRenderer>();
            }

            renderer.sprite = GetSquareSprite();
            renderer.drawMode = SpriteDrawMode.Sliced;
            renderer.size = size;
            renderer.color = color;

            BoxCollider2D collider2D = target.GetComponent<BoxCollider2D>();
            if (collider2D == null)
            {
                collider2D = target.AddComponent<BoxCollider2D>();
            }

            collider2D.size = size;
        }

        private static float GetPlatformTopY(string objectName)
        {
            GameObject platform = GameObject.Find(objectName);
            if (platform == null || !platform.TryGetComponent(out BoxCollider2D collider2D))
            {
                return 0f;
            }

            return platform.transform.position.y + (collider2D.size.y * 0.5f * platform.transform.lossyScale.y);
        }

        private static void AlignBossToPlatformTop(Component bossComponent, float worldX, float platformTopY, float clearance = 0.02f)
        {
            if (bossComponent == null)
            {
                return;
            }

            Transform bossTransform = bossComponent.transform;
            Collider2D collider2D = bossComponent.GetComponent<Collider2D>();
            Rigidbody2D body = bossComponent.GetComponent<Rigidbody2D>();
            float centerY = platformTopY + clearance;

            if (collider2D != null)
            {
                centerY += collider2D.bounds.extents.y;
            }

            Vector3 alignedPosition = new(worldX, centerY, 0f);
            bossTransform.position = alignedPosition;

            if (body != null)
            {
                body.position = alignedPosition;
                body.velocity = Vector2.zero;
            }
        }

        private static void SetObjectField(Object target, string fieldName, Object value)
        {
            System.Reflection.FieldInfo field = target.GetType().GetField(fieldName, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            if (field != null)
            {
                field.SetValue(target, value);
            }
        }

        private static SpriteRenderer EnsurePlayerRigPart(Transform preferredParent, Transform legacyParent, string name, Vector3 localPosition, Vector3 localScale, Color color, int sortingOrder, float rotationZ = 0f)
        {
            Transform child = preferredParent.Find(name);
            if (child == null && legacyParent != null && legacyParent != preferredParent)
            {
                child = legacyParent.Find(name);
            }
            GameObject target = child != null ? child.gameObject : new GameObject(name);
            target.transform.SetParent(preferredParent);
            target.transform.localPosition = localPosition;
            target.transform.localRotation = Quaternion.Euler(0f, 0f, rotationZ);
            target.transform.localScale = localScale;

            SpriteRenderer renderer = target.GetComponent<SpriteRenderer>();
            if (renderer == null)
            {
                renderer = target.AddComponent<SpriteRenderer>();
            }

            renderer.sprite = GetSquareSprite();
            renderer.color = color;
            renderer.sortingOrder = sortingOrder;
            return renderer;
        }

        private static void SetValueField(object target, string fieldName, object value)
        {
            if (target == null)
            {
                return;
            }

            System.Reflection.FieldInfo field = target.GetType().GetField(fieldName, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            if (field != null)
            {
                field.SetValue(target, value);
            }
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

        private static Sprite GetReferenceForkSprite()
        {
            if (_sharedReferenceForkSprite != null)
            {
                return _sharedReferenceForkSprite;
            }

            const int width = 96;
            const int height = 32;
            Texture2D texture = new(width, height, TextureFormat.RGBA32, false);
            Color clear = new(0f, 0f, 0f, 0f);
            Color handle = new(0.28f, 0.22f, 0.2f, 1f);
            Color metal = new(0.9f, 0.93f, 0.98f, 1f);
            Color edge = new(0.56f, 0.6f, 0.68f, 1f);
            Color[] pixels = new Color[width * height];

            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = clear;
            }

            void FillRect(int xMin, int yMin, int xMax, int yMax, Color color)
            {
                for (int y = yMin; y <= yMax; y++)
                {
                    for (int x = xMin; x <= xMax; x++)
                    {
                        if (x < 0 || x >= width || y < 0 || y >= height)
                        {
                            continue;
                        }

                        pixels[(y * width) + x] = color;
                    }
                }
            }

            FillRect(0, 13, 46, 18, handle);
            FillRect(44, 12, 62, 19, metal);
            FillRect(62, 20, 82, 23, metal);
            FillRect(62, 14, 88, 17, metal);
            FillRect(62, 8, 82, 11, metal);

            FillRect(0, 13, 46, 13, edge);
            FillRect(0, 18, 46, 18, edge);
            FillRect(44, 12, 62, 12, edge);
            FillRect(44, 19, 62, 19, edge);
            FillRect(62, 8, 82, 8, edge);
            FillRect(62, 11, 82, 11, edge);
            FillRect(62, 14, 88, 14, edge);
            FillRect(62, 17, 88, 17, edge);
            FillRect(62, 20, 82, 20, edge);
            FillRect(62, 23, 82, 23, edge);

            texture.SetPixels(pixels);
            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.Apply();

            _sharedReferenceForkSprite = Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.08f, 0.5f), 64f);
            _sharedReferenceForkSprite.name = "ReferenceFork_Runtime";
            return _sharedReferenceForkSprite;
        }

        private static Sprite LoadReferenceSpriteFromDisk()
        {
            if (_cachedReferenceSprite != null)
            {
                return _cachedReferenceSprite;
            }

            string path = Path.Combine(Application.dataPath, "Resources", "PlayerReference", "Char1Pose5.png");
            if (!File.Exists(path))
            {
                return null;
            }

            byte[] bytes = File.ReadAllBytes(path);
            Texture2D texture = new(2, 2, TextureFormat.RGBA32, false);
            if (!texture.LoadImage(bytes))
            {
                return null;
            }

            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;
            _cachedReferenceSprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f),
                100f);
            _cachedReferenceSprite.name = "Char1Pose5_Runtime";
            return _cachedReferenceSprite;
        }
    }
}
