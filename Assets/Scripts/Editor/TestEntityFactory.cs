using RogueAction2D.Combat;
using RogueAction2D.CameraSystem;
using RogueAction2D.Enemy;
using RogueAction2D.Player;
using RogueAction2D.Progression;
using UnityEditor;
using UnityEngine;
using UnityEditor.Animations;

namespace RogueAction2D.EditorTools
{
    internal static class TestEntityFactory
    {
        internal static GameObject CreatePlayer(Vector3 position)
        {
            PrototypeAnimatorAssetBootstrap.EnsureAssets();

            GameObject root = new("Player");
            Undo.RegisterCreatedObjectUndo(root, "Create Test Player");

            root.transform.position = position;

            Rigidbody2D body = root.AddComponent<Rigidbody2D>();
            body.gravityScale = 3f;
            body.freezeRotation = true;

            BoxCollider2D collider2D = root.AddComponent<BoxCollider2D>();
            collider2D.size = new Vector2(0.8f, 1.4f);

            GameObject visualRoot = new("VisualRoot");
            Undo.RegisterCreatedObjectUndo(visualRoot, "Create Visual Root");
            visualRoot.transform.SetParent(root.transform);
            visualRoot.transform.localPosition = new Vector3(0f, 0.16f, 0f);
            visualRoot.transform.localScale = new Vector3(1.38f, 1.38f, 1f);

            GameObject bodyVisual = new("Body");
            Undo.RegisterCreatedObjectUndo(bodyVisual, "Create Body");
            bodyVisual.transform.SetParent(visualRoot.transform);
            bodyVisual.transform.localPosition = Vector3.zero;

            SpriteRenderer renderer = bodyVisual.AddComponent<SpriteRenderer>();
            renderer.sprite = BuildSquareSprite();
            renderer.color = new Color(0.57f, 0.11f, 0.16f, 1f);
            renderer.sortingOrder = 5;
            bodyVisual.transform.localScale = new Vector3(0.29f, 0.2f, 1f);
            Animator playerAnimator = bodyVisual.AddComponent<Animator>();
            playerAnimator.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<AnimatorController>(PrototypeAnimatorAssetBootstrap.PlayerControllerPath);

            CreatePlayerRigPart("HairBack", visualRoot.transform, new Vector3(-0.15f, 0.29f, 0f), new Vector3(0.32f, 0.38f, 1f), new Color(0.1f, 0.1f, 0.11f, 1f), 3, 18f);
            CreatePlayerRigPart("HairBackLower", visualRoot.transform, new Vector3(-0.28f, 0.15f, 0f), new Vector3(0.24f, 0.3f, 1f), new Color(0.1f, 0.1f, 0.11f, 1f), 3, 30f);
            CreatePlayerRigPart("HairSpike", visualRoot.transform, new Vector3(0.02f, 0.46f, 0f), new Vector3(0.16f, 0.08f, 1f), new Color(0.1f, 0.1f, 0.11f, 1f), 11, 24f);
            CreatePlayerRigPart("Cape", visualRoot.transform, new Vector3(-0.03f, 0.04f, 0f), new Vector3(0.6f, 0.28f, 1f), new Color(0.63f, 0.1f, 0.16f, 0.98f), 2, -2f);
            CreatePlayerRigPart("CapeLeft", visualRoot.transform, new Vector3(-0.23f, -0.02f, 0f), new Vector3(0.24f, 0.22f, 1f), new Color(0.63f, 0.1f, 0.16f, 1f), 4, 20f);
            CreatePlayerRigPart("CapeRight", visualRoot.transform, new Vector3(0.18f, 0f, 0f), new Vector3(0.22f, 0.2f, 1f), new Color(0.69f, 0.13f, 0.19f, 1f), 4, -12f);
            CreatePlayerRigPart("CapeTie", visualRoot.transform, new Vector3(0.02f, 0.12f, 0f), new Vector3(0.05f, 0.03f, 1f), new Color(0.13f, 0.08f, 0.08f, 1f), 7);
            CreatePlayerRigPart("Skirt", visualRoot.transform, new Vector3(0.02f, -0.24f, 0f), new Vector3(0.38f, 0.18f, 1f), new Color(0.11f, 0.11f, 0.14f, 1f), 5);
            CreatePlayerRigPart("Charm", visualRoot.transform, new Vector3(-0.17f, 0.08f, 0f), new Vector3(0.1f, 0.1f, 1f), new Color(0.76f, 0.76f, 0.8f, 1f), 8, -24f);
            SpriteRenderer legBackRenderer = CreatePlayerRigPart("LegBack", visualRoot.transform, new Vector3(-0.07f, -0.48f, 0f), new Vector3(0.11f, 0.44f, 1f), new Color(0.09f, 0.09f, 0.11f, 1f), 2);
            SpriteRenderer legFrontRenderer = CreatePlayerRigPart("LegFront", visualRoot.transform, new Vector3(0.06f, -0.48f, 0f), new Vector3(0.12f, 0.45f, 1f), new Color(0.08f, 0.08f, 0.1f, 1f), 6);
            CreatePlayerRigPart("LaceBack", legBackRenderer.transform, new Vector3(0.01f, 0.03f, 0f), new Vector3(0.024f, 0.22f, 1f), new Color(0.88f, 0.88f, 0.9f, 0.9f), 3);
            CreatePlayerRigPart("LaceFront", legFrontRenderer.transform, new Vector3(0.01f, 0.04f, 0f), new Vector3(0.03f, 0.24f, 1f), new Color(0.92f, 0.92f, 0.94f, 0.95f), 7);
            SpriteRenderer armBackRenderer = CreatePlayerRigPart("ArmBack", visualRoot.transform, new Vector3(-0.17f, 0.05f, 0f), new Vector3(0.06f, 0.22f, 1f), new Color(0.17f, 0.12f, 0.12f, 1f), 4, 12f);
            SpriteRenderer armFrontRenderer = CreatePlayerRigPart("ArmFront", visualRoot.transform, new Vector3(0.23f, 0.03f, 0f), new Vector3(0.06f, 0.24f, 1f), new Color(0.93f, 0.82f, 0.72f, 1f), 8, 6f);
            SpriteRenderer headRenderer = CreatePlayerRigPart("Head", visualRoot.transform, new Vector3(0.01f, 0.31f, 0f), new Vector3(0.24f, 0.26f, 1f), new Color(0.93f, 0.82f, 0.72f, 1f), 9);
            CreatePlayerRigPart("HairFront", visualRoot.transform, new Vector3(0.02f, 0.35f, 0f), new Vector3(0.38f, 0.32f, 1f), new Color(0.1f, 0.1f, 0.11f, 1f), 10, -8f);
            CreatePlayerRigPart("Bang", headRenderer.transform, new Vector3(0.08f, 0.05f, 0f), new Vector3(0.18f, 0.18f, 1f), new Color(0.1f, 0.1f, 0.11f, 1f), 11, -16f);
            CreatePlayerRigPart("EarBack", headRenderer.transform, new Vector3(-0.15f, 0.08f, 0f), new Vector3(0.1f, 0.18f, 1f), new Color(0.11f, 0.11f, 0.12f, 1f), 8, 24f);
            CreatePlayerRigPart("EarFront", headRenderer.transform, new Vector3(0.14f, 0.14f, 0f), new Vector3(0.08f, 0.17f, 1f), new Color(0.11f, 0.11f, 0.12f, 1f), 12, -14f);
            CreatePlayerRigPart("CheekMark", headRenderer.transform, new Vector3(-0.04f, 0.01f, 0f), new Vector3(0.05f, 0.12f, 1f), new Color(0.22f, 0.16f, 0.16f, 0.85f), 10, 20f);
            CreatePlayerRigPart("Mouth", headRenderer.transform, new Vector3(0.02f, -0.04f, 0f), new Vector3(0.06f, 0.012f, 1f), new Color(0.18f, 0.11f, 0.11f, 0.95f), 12);
            SpriteRenderer eyeRenderer = CreatePlayerRigPart("Eye", headRenderer.transform, new Vector3(0.09f, 0.02f, 0f), new Vector3(0.07f, 0.024f, 1f), new Color(0.12f, 0.08f, 0.08f, 1f), 12);
            SpriteRenderer bladeRenderer = CreatePlayerRigPart("Blade", armFrontRenderer.transform, new Vector3(0.33f, -0.01f, 0f), new Vector3(0.28f, 0.045f, 1f), new Color(0.7f, 0.74f, 0.8f, 1f), 11, -8f);
            CreatePlayerRigPart("ForkProngTop", bladeRenderer.transform, new Vector3(0.24f, 0.065f, 0f), new Vector3(0.05f, 0.15f, 1f), new Color(0.79f, 0.81f, 0.86f, 1f), 12);
            CreatePlayerRigPart("ForkProngMid", bladeRenderer.transform, new Vector3(0.3f, 0f, 0f), new Vector3(0.05f, 0.16f, 1f), new Color(0.82f, 0.84f, 0.88f, 1f), 12);
            CreatePlayerRigPart("ForkProngBottom", bladeRenderer.transform, new Vector3(0.24f, -0.065f, 0f), new Vector3(0.05f, 0.15f, 1f), new Color(0.79f, 0.81f, 0.86f, 1f), 12);

            GameObject attackTelegraphRoot = new("AttackTelegraph");
            Undo.RegisterCreatedObjectUndo(attackTelegraphRoot, "Create Attack Telegraph");
            attackTelegraphRoot.transform.SetParent(root.transform);
            attackTelegraphRoot.transform.localPosition = Vector3.zero;

            SpriteRenderer attackTelegraphRenderer = attackTelegraphRoot.AddComponent<SpriteRenderer>();
            attackTelegraphRenderer.sprite = BuildSquareSprite();
            attackTelegraphRenderer.drawMode = SpriteDrawMode.Sliced;
            attackTelegraphRenderer.size = new Vector2(0.42f, 0.1f);
            attackTelegraphRenderer.color = new Color(0.9f, 0.92f, 0.98f, 0f);
            attackTelegraphRenderer.sortingOrder = 2;

            TrailRenderer trail = bodyVisual.AddComponent<TrailRenderer>();
            trail.time = 0.14f;
            trail.startWidth = 0.45f;
            trail.endWidth = 0.05f;
            trail.minVertexDistance = 0.02f;
            trail.emitting = false;
            trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            trail.receiveShadows = false;
            trail.material = new Material(Shader.Find("Sprites/Default"));
            trail.startColor = new Color(0.7f, 0.95f, 1f, 0.75f);
            trail.endColor = new Color(0.7f, 0.95f, 1f, 0f);

            PlayerMover mover = root.AddComponent<PlayerMover>();
            PlayerAttack attack = root.AddComponent<PlayerAttack>();
            PlayerChargedAttack chargedAttack = root.AddComponent<PlayerChargedAttack>();
            PlayerArrowShooter arrowShooter = root.AddComponent<PlayerArrowShooter>();
            PlayerParry parry = root.AddComponent<PlayerParry>();
            PlayerCombatPivot pivot = root.AddComponent<PlayerCombatPivot>();
            PlayerAnimationController animationController = root.AddComponent<PlayerAnimationController>();
            PlayerVisuals visuals = root.AddComponent<PlayerVisuals>();
            PlayerEffects effects = root.AddComponent<PlayerEffects>();
            PlayerAudioFeedback audioFeedback = root.AddComponent<PlayerAudioFeedback>();
            PlayerAttackTelegraph attackTelegraph = root.AddComponent<PlayerAttackTelegraph>();
            PlayerAbilityState abilityState = root.AddComponent<PlayerAbilityState>();
            Health health = root.AddComponent<Health>();
            PlayerHealthController healthController = root.AddComponent<PlayerHealthController>();
            PlayerRespawnController respawnController = root.AddComponent<PlayerRespawnController>();
            root.AddComponent<PlayerSetupGuide>();

            GameObject groundCheck = new("GroundCheck");
            Undo.RegisterCreatedObjectUndo(groundCheck, "Create Ground Check");
            groundCheck.transform.SetParent(root.transform);
            groundCheck.transform.localPosition = new Vector3(0f, -0.75f, 0f);

            GameObject wallCheck = new("WallCheck");
            Undo.RegisterCreatedObjectUndo(wallCheck, "Create Wall Check");
            wallCheck.transform.SetParent(root.transform);
            wallCheck.transform.localPosition = new Vector3(0.55f, 0f, 0f);

            GameObject attackPivot = new("AttackPivot");
            Undo.RegisterCreatedObjectUndo(attackPivot, "Create Attack Pivot");
            attackPivot.transform.SetParent(root.transform);
            attackPivot.transform.localPosition = new Vector3(1.38f, 0f, 0f);

            GameObject hitPoint = new("HitPoint");
            Undo.RegisterCreatedObjectUndo(hitPoint, "Create Hit Point");
            hitPoint.transform.SetParent(attackPivot.transform);
            hitPoint.transform.localPosition = Vector3.zero;

            GameObject effectAnchor = new("EffectAnchor");
            Undo.RegisterCreatedObjectUndo(effectAnchor, "Create Effect Anchor");
            effectAnchor.transform.SetParent(root.transform);
            effectAnchor.transform.localPosition = new Vector3(0f, -0.65f, 0f);

            ParticleSystem jumpEffect = CreateBurstEffect("JumpEffect", root.transform, new Color(0.7f, 0.95f, 1f, 0.85f), 0.18f, 8, new Vector2(0.8f, 1.7f));
            ParticleSystem landEffect = CreateBurstEffect("LandEffect", root.transform, new Color(0.9f, 1f, 1f, 0.85f), 0.24f, 12, new Vector2(1.3f, 0.8f));
            ParticleSystem dashEffect = CreateBurstEffect("DashEffect", root.transform, new Color(0.8f, 1f, 1f, 0.9f), 0.16f, 10, new Vector2(1.8f, 0.4f));
            ParticleSystem attackHitEffect = CreateBurstEffect("AttackHitEffect", root.transform, new Color(1f, 0.95f, 0.72f, 0.95f), 0.12f, 10, new Vector2(0.5f, 1.4f));
            ParticleSystem hurtEffect = CreateBurstEffect("HurtEffect", root.transform, new Color(1f, 0.45f, 0.42f, 0.95f), 0.16f, 12, new Vector2(0.8f, 1.7f));

            AssignObjectReference(pivot, "mover", mover);
            AssignObjectReference(pivot, "attackPivot", attackPivot.transform);
            AssignObjectReference(pivot, "chargedAttack", chargedAttack);
            AssignObjectReference(attack, "attackPoint", hitPoint.transform);
            AssignObjectReference(chargedAttack, "attackPoint", hitPoint.transform);
            AssignObjectReference(chargedAttack, "mover", mover);
            AssignObjectReference(chargedAttack, "lightAttack", attack);
            AssignObjectReference(chargedAttack, "abilityState", abilityState);
            AssignObjectReference(arrowShooter, "muzzlePoint", hitPoint.transform);
            AssignObjectReference(arrowShooter, "mover", mover);
            AssignObjectReference(arrowShooter, "lightAttack", attack);
            AssignObjectReference(arrowShooter, "chargedAttack", chargedAttack);
            AssignObjectReference(arrowShooter, "abilityState", abilityState);
            AssignObjectReference(parry, "mover", mover);
            AssignObjectReference(parry, "attack", attack);
            AssignObjectReference(parry, "chargedAttack", chargedAttack);
            AssignObjectReference(parry, "healthController", healthController);
            attackTelegraph.Configure(attack, hitPoint.transform, attackTelegraphRenderer);
            AssignObjectReference(mover, "groundCheck", groundCheck.transform);
            AssignObjectReference(mover, "wallCheck", wallCheck.transform);
            AssignObjectReference(mover, "chargedAttack", chargedAttack);
            AssignObjectReference(visuals, "mover", mover);
            AssignObjectReference(visuals, "attack", attack);
            AssignObjectReference(visuals, "chargedAttack", chargedAttack);
            AssignObjectReference(visuals, "animationController", animationController);
            AssignObjectReference(visuals, "visualRoot", visualRoot.transform);
            AssignObjectReference(visuals, "bodyRenderer", renderer);
            AssignObjectReference(visuals, "dashTrail", trail);
            AssignObjectReference(visuals, "headRoot", headRenderer.transform);
            AssignObjectReference(visuals, "armFrontRoot", armFrontRenderer.transform);
            AssignObjectReference(visuals, "armBackRoot", armBackRenderer.transform);
            AssignObjectReference(visuals, "legFrontRoot", legFrontRenderer.transform);
            AssignObjectReference(visuals, "legBackRoot", legBackRenderer.transform);
            AssignObjectReference(visuals, "bladeRoot", bladeRenderer.transform);
            AssignObjectReference(visuals, "headRenderer", headRenderer);
            AssignObjectReference(visuals, "armFrontRenderer", armFrontRenderer);
            AssignObjectReference(visuals, "armBackRenderer", armBackRenderer);
            AssignObjectReference(visuals, "legFrontRenderer", legFrontRenderer);
            AssignObjectReference(visuals, "legBackRenderer", legBackRenderer);
            AssignObjectReference(visuals, "bladeRenderer", bladeRenderer);
            AssignObjectReference(visuals, "eyeRenderer", eyeRenderer);
            AssignObjectReference(effects, "mover", mover);
            AssignObjectReference(effects, "attack", attack);
            AssignObjectReference(effects, "chargedAttack", chargedAttack);
            AssignObjectReference(effects, "arrowShooter", arrowShooter);
            AssignObjectReference(effects, "parry", parry);
            AssignObjectReference(effects, "healthController", healthController);
            AssignObjectReference(effects, "effectAnchor", effectAnchor.transform);
            AssignObjectReference(effects, "jumpEffect", jumpEffect);
            AssignObjectReference(effects, "landEffect", landEffect);
            AssignObjectReference(effects, "dashEffect", dashEffect);
            AssignObjectReference(effects, "attackHitEffect", attackHitEffect);
            AssignObjectReference(effects, "hurtEffect", hurtEffect);
            AssignObjectReference(audioFeedback, "mover", mover);
            AssignObjectReference(audioFeedback, "attack", attack);
            AssignObjectReference(audioFeedback, "chargedAttack", chargedAttack);
            AssignObjectReference(audioFeedback, "arrowShooter", arrowShooter);
            AssignObjectReference(audioFeedback, "parry", parry);
            AssignObjectReference(audioFeedback, "effectAnchor", effectAnchor.transform);
            AssignObjectReference(healthController, "health", health);
            AssignObjectReference(healthController, "mover", mover);
            AssignObjectReference(healthController, "parry", parry);
            AssignObjectReference(healthController, "bodyRenderer", renderer);
            AssignObjectReference(animationController, "mover", mover);
            AssignObjectReference(animationController, "attack", attack);
            AssignObjectReference(animationController, "chargedAttack", chargedAttack);
            AssignObjectReference(animationController, "healthController", healthController);
            AssignObjectReference(animationController, "animator", playerAnimator);
            AssignObjectReference(mover, "abilityState", abilityState);
            AssignObjectReference(respawnController, "mover", mover);
            AssignObjectReference(respawnController, "playerHealth", healthController);
            AssignObjectReference(respawnController, "visualRoot", visualRoot.transform);

            return root;
        }

        internal static GameObject CreateBat(Vector3 position)
        {
            GameObject root = new("Bat Enemy");
            Undo.RegisterCreatedObjectUndo(root, "Create Bat Enemy");
            root.transform.position = position;

            Rigidbody2D body = root.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;

            CircleCollider2D collider2D = root.AddComponent<CircleCollider2D>();
            collider2D.radius = 0.24f;

            GameObject visualRoot = new("VisualRoot");
            Undo.RegisterCreatedObjectUndo(visualRoot, "Create Bat Visual Root");
            visualRoot.transform.SetParent(root.transform);
            visualRoot.transform.localPosition = Vector3.zero;

            SpriteRenderer bodyRenderer = CreatePlayerRigPart(
                "Body",
                visualRoot.transform,
                new Vector3(0f, 0f, 0f),
                new Vector3(0.28f, 0.16f, 1f),
                new Color(0.17f, 0.08f, 0.16f, 1f),
                6);

            Transform leftWing = CreatePlayerRigPart(
                "LeftWing",
                visualRoot.transform,
                new Vector3(-0.2f, 0.02f, 0f),
                new Vector3(0.24f, 0.07f, 1f),
                new Color(0.12f, 0.05f, 0.12f, 1f),
                5,
                24f).transform;

            Transform rightWing = CreatePlayerRigPart(
                "RightWing",
                visualRoot.transform,
                new Vector3(0.2f, 0.02f, 0f),
                new Vector3(0.24f, 0.07f, 1f),
                new Color(0.12f, 0.05f, 0.12f, 1f),
                5,
                -24f).transform;

            Transform tailRoot = CreatePlayerRigPart(
                "Tail",
                visualRoot.transform,
                new Vector3(0f, -0.11f, 0f),
                new Vector3(0.12f, 0.08f, 1f),
                new Color(0.11f, 0.04f, 0.11f, 1f),
                4).transform;

            SpriteRenderer eyeRenderer = CreatePlayerRigPart(
                "Eye",
                visualRoot.transform,
                new Vector3(0.08f, 0.03f, 0f),
                new Vector3(0.04f, 0.025f, 1f),
                new Color(1f, 0.46f, 0.46f, 1f),
                7);

            Health health = root.AddComponent<Health>();
            DamageOnTouch touchDamage = root.AddComponent<DamageOnTouch>();
            SimpleHitFlash flash = root.AddComponent<SimpleHitFlash>();
            EnemyBillboardHealth healthBar = root.AddComponent<EnemyBillboardHealth>();
            BatEnemy bat = root.AddComponent<BatEnemy>();
            BatEnemyVisuals visuals = root.AddComponent<BatEnemyVisuals>();

            AssignObjectReference(flash, "health", health);
            AssignObjectReference(healthBar, "health", health);
            AssignObjectReference(bat, "body", body);
            AssignObjectReference(bat, "bodyRenderer", bodyRenderer);
            AssignObjectReference(bat, "touchDamage", touchDamage);
            AssignObjectReference(bat, "visualRoot", visualRoot.transform);
            AssignObjectReference(visuals, "bat", bat);
            AssignObjectReference(visuals, "bodyRenderer", bodyRenderer);
            AssignObjectReference(visuals, "leftWing", leftWing);
            AssignObjectReference(visuals, "rightWing", rightWing);
            AssignObjectReference(visuals, "tailRoot", tailRoot);
            AssignObjectReference(visuals, "eyeRenderer", eyeRenderer);

            return root;
        }

        internal static Camera CreateCamera(Vector3 position, Transform followTarget = null)
        {
            GameObject root = new("Main Camera");
            Undo.RegisterCreatedObjectUndo(root, "Create Main Camera");

            root.tag = "MainCamera";
            root.transform.position = position;

            Camera camera = root.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.08f, 0.09f, 0.12f, 1f);

            if (Object.FindFirstObjectByType<AudioListener>() == null)
            {
                root.AddComponent<AudioListener>();
            }

            CameraFollow2D follow = root.AddComponent<CameraFollow2D>();
            AssignObjectReference(follow, "target", followTarget);

            return camera;
        }

        internal static GameObject CreateBootstrap()
        {
            GameObject root = new("GameBootstrap");
            Undo.RegisterCreatedObjectUndo(root, "Create GameBootstrap");
            root.AddComponent<GameBootstrap>();
            return root;
        }

        internal static GameObject CreateCheckpoint(Vector3 position)
        {
            GameObject root = new("Checkpoint");
            Undo.RegisterCreatedObjectUndo(root, "Create Checkpoint");
            root.transform.position = position;

            GameObject pole = new("Pole");
            pole.transform.SetParent(root.transform);
            pole.transform.localPosition = new Vector3(0f, 0.6f, 0f);
            SpriteRenderer poleRenderer = pole.AddComponent<SpriteRenderer>();
            poleRenderer.sprite = BuildSquareSprite();
            poleRenderer.drawMode = SpriteDrawMode.Sliced;
            poleRenderer.size = new Vector2(0.16f, 1.2f);
            poleRenderer.color = new Color(0.4f, 0.45f, 0.5f, 1f);

            GameObject glow = new("Glow");
            glow.transform.SetParent(root.transform);
            glow.transform.localPosition = new Vector3(0.25f, 1.05f, 0f);
            SpriteRenderer glowRenderer = glow.AddComponent<SpriteRenderer>();
            glowRenderer.sprite = BuildSquareSprite();
            glowRenderer.color = new Color(0.35f, 0.45f, 0.38f, 1f);
            glowRenderer.transform.localScale = new Vector3(0.35f, 0.35f, 1f);
            glowRenderer.sortingOrder = 2;

            BoxCollider2D trigger = root.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(0.8f, 2f);
            trigger.offset = new Vector2(0f, 0.9f);

            PlayerCheckpoint checkpoint = root.AddComponent<PlayerCheckpoint>();
            CheckpointTrigger checkpointTrigger = root.AddComponent<CheckpointTrigger>();

            AssignObjectReference(checkpoint, "checkpointGlow", glowRenderer);
            AssignObjectReference(checkpointTrigger, "checkpoint", checkpoint);
            checkpoint.SetActiveVisual(false);

            return root;
        }

        internal static GameObject CreateAbilityShrine(Vector3 position, PlayerAbility ability, string label, string message)
        {
            GameObject root = new("Ability Shrine");
            Undo.RegisterCreatedObjectUndo(root, "Create Ability Shrine");
            root.transform.position = position;

            GameObject plinth = new("Plinth");
            plinth.transform.SetParent(root.transform);
            plinth.transform.localPosition = new Vector3(0f, 0.18f, 0f);
            SpriteRenderer plinthRenderer = plinth.AddComponent<SpriteRenderer>();
            plinthRenderer.sprite = BuildSquareSprite();
            plinthRenderer.drawMode = SpriteDrawMode.Sliced;
            plinthRenderer.size = new Vector2(0.72f, 0.58f);
            plinthRenderer.color = new Color(0.3f, 0.34f, 0.4f, 1f);
            plinthRenderer.sortingOrder = 2;

            GameObject idol = new("Idol");
            idol.transform.SetParent(root.transform);
            idol.transform.localPosition = new Vector3(0f, 0.72f, 0f);
            SpriteRenderer idolRenderer = idol.AddComponent<SpriteRenderer>();
            idolRenderer.sprite = BuildSquareSprite();
            idolRenderer.color = new Color(0.48f, 0.52f, 0.58f, 1f);
            idolRenderer.transform.localScale = new Vector3(0.22f, 0.42f, 1f);
            idolRenderer.sortingOrder = 4;

            GameObject glow = new("Glow");
            glow.transform.SetParent(root.transform);
            glow.transform.localPosition = new Vector3(0f, 0.75f, 0f);
            SpriteRenderer glowRenderer = glow.AddComponent<SpriteRenderer>();
            glowRenderer.sprite = BuildSquareSprite();
            glowRenderer.color = new Color(0.78f, 0.95f, 1f, 0.88f);
            glowRenderer.transform.localScale = new Vector3(0.56f, 0.56f, 1f);
            glowRenderer.sortingOrder = 3;

            BoxCollider2D trigger = root.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(1.05f, 1.8f);
            trigger.offset = new Vector2(0f, 0.72f);

            AbilityShrine shrine = root.AddComponent<AbilityShrine>();
            shrine.Configure(ability, label, message, idolRenderer, glowRenderer);
            return root;
        }

        private static Sprite BuildSquareSprite()
        {
            Texture2D texture = new(32, 32);
            Color[] pixels = new Color[32 * 32];

            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = Color.white;
            }

            texture.SetPixels(pixels);
            texture.Apply();

            return Sprite.Create(texture, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 16f);
        }

        private static void AssignObjectReference(Object target, string propertyName, Object value)
        {
            SerializedObject serializedObject = new(target);
            SerializedProperty property = serializedObject.FindProperty(propertyName);
            property.objectReferenceValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static SpriteRenderer CreatePlayerRigPart(string name, Transform parent, Vector3 localPosition, Vector3 localScale, Color color, int sortingOrder, float rotationZ = 0f)
        {
            GameObject part = new(name);
            Undo.RegisterCreatedObjectUndo(part, $"Create {name}");
            part.transform.SetParent(parent);
            part.transform.localPosition = localPosition;
            part.transform.localRotation = Quaternion.Euler(0f, 0f, rotationZ);
            part.transform.localScale = localScale;

            SpriteRenderer renderer = part.AddComponent<SpriteRenderer>();
            renderer.sprite = BuildSquareSprite();
            renderer.color = color;
            renderer.sortingOrder = sortingOrder;
            return renderer;
        }

        private static ParticleSystem CreateBurstEffect(string effectName, Transform parent, Color color, float lifetime, int burstCount, Vector2 speedRange)
        {
            GameObject root = new(effectName);
            Undo.RegisterCreatedObjectUndo(root, $"Create {effectName}");
            root.transform.SetParent(parent);
            root.transform.localPosition = Vector3.zero;

            ParticleSystem system = root.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = system.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = 0.25f;
            main.startLifetime = lifetime;
            main.startSpeed = new ParticleSystem.MinMaxCurve(speedRange.x, speedRange.y);
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.18f);
            main.startColor = color;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = 0.15f;
            main.maxParticles = 24;

            ParticleSystem.EmissionModule emission = system.emission;
            emission.enabled = false;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)burstCount) });

            ParticleSystem.ShapeModule shape = system.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.08f;
            shape.arc = 180f;

            ParticleSystem.ColorOverLifetimeModule colorOverLifetime = system.colorOverLifetime;
            colorOverLifetime.enabled = true;
            Gradient gradient = new();
            gradient.SetKeys(
                new[]
                {
                    new GradientColorKey(color, 0f),
                    new GradientColorKey(color, 1f)
                },
                new[]
                {
                    new GradientAlphaKey(color.a, 0f),
                    new GradientAlphaKey(0f, 1f)
                });
            colorOverLifetime.color = gradient;

            ParticleSystemRenderer renderer = system.GetComponent<ParticleSystemRenderer>();
            renderer.material = new Material(Shader.Find("Sprites/Default"));
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.sortingOrder = 2;

            return system;
        }
    }
}
