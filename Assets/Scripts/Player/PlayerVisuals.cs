using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace RogueAction2D.Player
{
    public sealed class PlayerVisuals : MonoBehaviour
    {
        [SerializeField] private PlayerMover mover;
        [SerializeField] private PlayerAttack attack;
        [SerializeField] private PlayerChargedAttack chargedAttack;
        [SerializeField] private PlayerAnimationController animationController;
        [SerializeField] private Transform visualRoot;
        [SerializeField] private SpriteRenderer bodyRenderer;
        [SerializeField] private TrailRenderer dashTrail;
        [SerializeField] private Transform headRoot;
        [SerializeField] private Transform armFrontRoot;
        [SerializeField] private Transform armBackRoot;
        [SerializeField] private Transform legFrontRoot;
        [SerializeField] private Transform legBackRoot;
        [SerializeField] private Transform bladeRoot;
        [SerializeField] private SpriteRenderer headRenderer;
        [SerializeField] private SpriteRenderer armFrontRenderer;
        [SerializeField] private SpriteRenderer armBackRenderer;
        [SerializeField] private SpriteRenderer legFrontRenderer;
        [SerializeField] private SpriteRenderer legBackRenderer;
        [SerializeField] private SpriteRenderer bladeRenderer;
        [SerializeField] private SpriteRenderer eyeRenderer;

        [Header("Reference Art")]
        [SerializeField] private bool preferReferenceArt = true;
        [SerializeField] private string referenceSpriteResourcePath = "PlayerReference/Char1Pose5";
        [SerializeField] private string referenceIdleSequenceResourcePath = "PlayerReference/Idle";
        [SerializeField] private string referenceRunSequenceResourcePath = "PlayerReference/Run";
        [SerializeField] private string referencePoseLibraryResourcePath = "PlayerReference/PlayerReferencePoseLibrary";
        [SerializeField] private Vector3 referenceVisualRootScale = Vector3.one;
        [SerializeField] private Vector3 referenceSpriteScale = new(0.34f, 0.34f, 1f);
        [SerializeField] private Vector3 referenceSpritePosition = new(0f, -0.075f, 0f);
        [SerializeField] private float referencePoseBlend = 0.5f;
        [SerializeField] private float referenceRotationBlend = 0.4f;
        [SerializeField] private float referenceIdleFrameRate = 7f;
        [SerializeField] private float referenceRunFrameRate = 35f;

        private static readonly int[] PreferredRunFrameOrder = { 1, 2, 4, 5, 7, 8, 10, 12 };

        [Header("Palette")]
        [SerializeField] private Color idleColor = new(0.58f, 0.09f, 0.16f, 1f);
        [SerializeField] private Color runColor = new(0.72f, 0.14f, 0.2f, 1f);
        [SerializeField] private Color airColor = new(0.49f, 0.08f, 0.14f, 1f);
        [SerializeField] private Color dashColor = new(0.85f, 0.22f, 0.28f, 1f);
        [SerializeField] private Color attackColor = new(0.86f, 0.18f, 0.24f, 1f);

        [Header("Motion")]
        [SerializeField] private float runBobAmount = 0.06f;
        [SerializeField] private float runBobSpeed = 12f;
        [SerializeField] private float squashLerp = 10f;
        [SerializeField] private float tiltAmount = 7f;

        private Vector3 _baseScale = Vector3.one;
        private Vector3 _currentVelocity;
        private float _runTime;
        private float _attackFlashTimer;
        private Vector3 _headBasePosition;
        private Vector3 _armFrontBasePosition;
        private Vector3 _armBackBasePosition;
        private Vector3 _legFrontBasePosition;
        private Vector3 _legBackBasePosition;
        private Vector3 _bladeBasePosition;
        private bool _usesReferenceArt;
        private Material _referenceMaterial;
        private Sprite _runtimeLoadedReferenceSprite;
        private Sprite[] _runtimeLoadedIdleSprites;
        private Sprite[] _runtimeLoadedRunSprites;
        private Sprite[] _referenceIdleFrames;
        private Sprite[] _referenceRunFrames;
        private PlayerReferencePoseLibrary _poseLibrary;
        private static Sprite _referenceForkSprite;

        private void Awake()
        {
            if (visualRoot == null)
            {
                visualRoot = transform;
            }

            ApplyReferenceOverrides();
            TryConfigureReferenceArt();
            _baseScale = visualRoot.localScale;
            if (_usesReferenceArt)
            {
                ApplyStableReferenceRootScale();
            }
            _headBasePosition = headRoot != null ? headRoot.localPosition : Vector3.zero;
            _armFrontBasePosition = armFrontRoot != null ? armFrontRoot.localPosition : Vector3.zero;
            _armBackBasePosition = armBackRoot != null ? armBackRoot.localPosition : Vector3.zero;
            _legFrontBasePosition = legFrontRoot != null ? legFrontRoot.localPosition : Vector3.zero;
            _legBackBasePosition = legBackRoot != null ? legBackRoot.localPosition : Vector3.zero;
            _bladeBasePosition = bladeRoot != null ? bladeRoot.localPosition : Vector3.zero;
        }

        private void Update()
        {
            if (mover == null || visualRoot == null || bodyRenderer == null)
            {
                return;
            }

            if (chargedAttack == null)
            {
                chargedAttack = GetComponent<PlayerChargedAttack>();
            }

            ApplyReferenceOverrides();
            if (!_usesReferenceArt && ShouldUseReferenceArt())
            {
                TryConfigureReferenceArt();
            }

            if (_usesReferenceArt)
            {
                ApplyStableReferenceRootScale();
                RefreshReferenceSpriteForState();
            }

            UpdateFacing();
            UpdateAttackFlash();
            UpdatePose();
            UpdateRigPose();
            UpdateColor();
            UpdateTrail();
        }

        private void LateUpdate()
        {
            if (!_usesReferenceArt || bodyRenderer == null)
            {
                return;
            }

            // Animator clips still write a fallback sprite each frame.
            // Re-apply the active reference frame in LateUpdate so custom idle
            // sequences win visually without rebuilding the whole animator asset.
            RefreshReferenceSpriteForState();
        }

        private void UpdateFacing()
        {
            float facing = animationController != null ? animationController.FacingSign : mover.FacingDirection.x;
            if (Mathf.Abs(facing) < 0.01f)
            {
                return;
            }

            Vector3 scale = visualRoot.localScale;
            scale.x = Mathf.Abs(_baseScale.x) * Mathf.Sign(facing);
            visualRoot.localScale = scale;
        }

        private void ApplyStableReferenceRootScale()
        {
            if (!_usesReferenceArt || visualRoot == null)
            {
                return;
            }

            float facingSign = visualRoot.localScale.x < 0f ? -1f : 1f;
            Vector3 fixedScale = referenceVisualRootScale;
            fixedScale.x = Mathf.Abs(referenceVisualRootScale.x) * facingSign;
            fixedScale.y = referenceVisualRootScale.y;
            fixedScale.z = referenceVisualRootScale.z;
            visualRoot.localScale = fixedScale;
            _baseScale = new Vector3(Mathf.Abs(referenceVisualRootScale.x), referenceVisualRootScale.y, referenceVisualRootScale.z);
        }

        private void UpdateAttackFlash()
        {
            if (attack != null && attack.IsAttackingThisFrame)
            {
                _attackFlashTimer = 0.12f;
            }

            if (_attackFlashTimer > 0f)
            {
                _attackFlashTimer -= Time.deltaTime;
            }
        }

        private void UpdatePose()
        {
            Vector3 targetScale = _baseScale;
            Vector3 localPosition = Vector3.zero;
            float rotationZ = 0f;
            PlayerAnimationState state = CurrentState;

            if (state == PlayerAnimationState.Dash)
            {
                targetScale = new Vector3(_baseScale.x * 1.22f, _baseScale.y * 0.8f, 1f);
                rotationZ = -mover.FacingDirection.x * tiltAmount;
            }
            else if (state == PlayerAnimationState.WallSlide)
            {
                targetScale = new Vector3(_baseScale.x * 0.9f, _baseScale.y * 1.08f, 1f);
                rotationZ = mover.FacingDirection.x * tiltAmount * 0.65f;
            }
            else if (state == PlayerAnimationState.Jump)
            {
                targetScale = new Vector3(_baseScale.x * 0.9f, _baseScale.y * 1.12f, 1f);
            }
            else if (state == PlayerAnimationState.Fall)
            {
                targetScale = new Vector3(_baseScale.x * 1.08f, _baseScale.y * 0.9f, 1f);
            }
            else if (state == PlayerAnimationState.Run)
            {
                _runTime += Time.deltaTime * runBobSpeed;
                localPosition.y = Mathf.Sin(_runTime) * runBobAmount;
                targetScale = new Vector3(_baseScale.x * 1.06f, _baseScale.y * 0.94f, 1f);
                rotationZ = -mover.MoveInput * tiltAmount * 0.35f;
            }
            else if (state == PlayerAnimationState.Attack)
            {
                float thrust = GetAttackThrustAmount();
                int comboStep = attack != null && attack.IsAttackInProgress ? attack.CurrentComboStep : 1;
                float comboPoseBoost = 1f + ((comboStep - 1) * 0.12f);
                targetScale = _usesReferenceArt
                    ? _baseScale
                    : new Vector3(
                        _baseScale.x * Mathf.Lerp(1.04f, 1.16f + ((comboStep - 1) * 0.05f), thrust),
                        _baseScale.y * Mathf.Lerp(1f, 0.96f, thrust),
                        1f);
                rotationZ = _usesReferenceArt ? 0f : -mover.FacingDirection.x * tiltAmount * 0.03f;
                localPosition.x = _usesReferenceArt
                    ? mover.FacingDirection.x * Mathf.Lerp(0.008f, 0.03f * comboPoseBoost, thrust)
                    : mover.FacingDirection.x * Mathf.Lerp(0.06f, 0.16f * comboPoseBoost, thrust);
                localPosition.y = 0f;
                _runTime = 0f;
            }
            else if (state == PlayerAnimationState.Hurt)
            {
                targetScale = new Vector3(_baseScale.x * 0.86f, _baseScale.y * 1.15f, 1f);
                rotationZ = mover.FacingDirection.x * tiltAmount * 0.75f;
                _runTime = 0f;
            }
            else if (state == PlayerAnimationState.Dead)
            {
                targetScale = new Vector3(_baseScale.x * 1.2f, _baseScale.y * 0.72f, 1f);
                rotationZ = mover.FacingDirection.x * tiltAmount;
                _runTime = 0f;
            }
            else
            {
                _runTime = 0f;
            }

            if (_usesReferenceArt)
            {
                switch (state)
                {
                    case PlayerAnimationState.Run:
                        targetScale = new Vector3(_baseScale.x * 1.01f, _baseScale.y * 0.995f, 1f);
                        rotationZ *= 0.18f;
                        break;
                    case PlayerAnimationState.Jump:
                        targetScale = new Vector3(_baseScale.x * 0.995f, _baseScale.y * 1.02f, 1f);
                        rotationZ = -mover.FacingDirection.x * 0.65f;
                        break;
                    case PlayerAnimationState.Fall:
                        targetScale = new Vector3(_baseScale.x * 1.01f, _baseScale.y * 0.985f, 1f);
                        rotationZ = mover.FacingDirection.x * 0.4f;
                        break;
                    case PlayerAnimationState.Dash:
                        targetScale = new Vector3(_baseScale.x * 1.03f, _baseScale.y * 0.98f, 1f);
                        rotationZ = -mover.FacingDirection.x * 1.2f;
                        break;
                    case PlayerAnimationState.Attack:
                        bool usingChargedPose = chargedAttack != null && chargedAttack.IsPoseActive;
                        float attackPoseStrength = usingChargedPose
                            ? 1f + (chargedAttack.IsCharging ? chargedAttack.ChargePowerNormalized * 0.4f : chargedAttack.ReleasePowerNormalized * 0.7f)
                            : attack != null ? 1f + ((attack.CurrentComboStep - 1) * 0.22f) : 1f;
                        targetScale = new Vector3(_baseScale.x * (usingChargedPose ? 1.01f : 1f), _baseScale.y * (usingChargedPose ? 0.995f : 1f), 1f);
                        rotationZ = -mover.FacingDirection.x * (usingChargedPose ? 1.9f * attackPoseStrength : 0.85f * attackPoseStrength);
                        break;
                    case PlayerAnimationState.Hurt:
                        targetScale = new Vector3(_baseScale.x * 0.99f, _baseScale.y * 1.02f, 1f);
                        rotationZ = mover.FacingDirection.x * 2.6f;
                        break;
                    case PlayerAnimationState.Dead:
                        targetScale = new Vector3(_baseScale.x * 1.02f, _baseScale.y * 0.92f, 1f);
                        rotationZ = mover.FacingDirection.x * 4f;
                        break;
                    default:
                        targetScale = Vector3.Lerp(_baseScale, targetScale, 0.18f);
                        rotationZ *= 0.2f;
                        break;
                }

                // Reference art should stay locked to the idle anchor so movement,
                // dash, and attack states do not appear to slide away from the floor.
                localPosition = Vector3.zero;
            }

            visualRoot.localPosition = Vector3.SmoothDamp(visualRoot.localPosition, localPosition, ref _currentVelocity, 0.07f);
            if (_usesReferenceArt)
            {
                targetScale = Vector3.Lerp(_baseScale, targetScale, referencePoseBlend * 0.75f);
                rotationZ *= referenceRotationBlend * 0.6f;
            }

            Vector3 desiredScale = new(Mathf.Sign(visualRoot.localScale.x) * Mathf.Abs(targetScale.x), targetScale.y, targetScale.z);
            visualRoot.localScale = Vector3.Lerp(visualRoot.localScale, desiredScale, Time.deltaTime * squashLerp);
            visualRoot.localRotation = Quaternion.Lerp(visualRoot.localRotation, Quaternion.Euler(0f, 0f, rotationZ), Time.deltaTime * squashLerp);
        }

        private void UpdateRigPose()
        {
            if (_usesReferenceArt)
            {
                UpdateReferenceForkPose();
                return;
            }

            PlayerAnimationState state = CurrentState;
            float step = state == PlayerAnimationState.Run ? Mathf.Sin(_runTime * 1.1f) : 0f;
            float armSwing = step * 16f;
            float legSwing = step * 12f;
            float headBob = state == PlayerAnimationState.Run ? Mathf.Sin(_runTime * 2f) * 0.035f : 0f;

            ApplyPartTransform(headRoot, _headBasePosition + new Vector3(0f, headBob, 0f), Quaternion.identity);
            ApplyPartTransform(armBackRoot, _armBackBasePosition, Quaternion.Euler(0f, 0f, armSwing * -0.6f));
            ApplyPartTransform(armFrontRoot, _armFrontBasePosition, Quaternion.Euler(0f, 0f, armSwing));
            ApplyPartTransform(legBackRoot, _legBackBasePosition, Quaternion.Euler(0f, 0f, legSwing * -0.8f));
            ApplyPartTransform(legFrontRoot, _legFrontBasePosition, Quaternion.Euler(0f, 0f, legSwing));
            ApplyPartTransform(bladeRoot, _bladeBasePosition, Quaternion.identity);

            switch (state)
            {
                case PlayerAnimationState.Jump:
                    ApplyPartTransform(headRoot, _headBasePosition + new Vector3(0f, 0.06f, 0f), Quaternion.Euler(0f, 0f, -4f));
                    ApplyPartTransform(armBackRoot, _armBackBasePosition + new Vector3(-0.03f, 0.05f, 0f), Quaternion.Euler(0f, 0f, -28f));
                    ApplyPartTransform(armFrontRoot, _armFrontBasePosition + new Vector3(0.06f, 0.1f, 0f), Quaternion.Euler(0f, 0f, 18f));
                    ApplyPartTransform(legBackRoot, _legBackBasePosition + new Vector3(0f, 0.03f, 0f), Quaternion.Euler(0f, 0f, -12f));
                    ApplyPartTransform(legFrontRoot, _legFrontBasePosition + new Vector3(0f, 0.06f, 0f), Quaternion.Euler(0f, 0f, 20f));
                    break;
                case PlayerAnimationState.Fall:
                    ApplyPartTransform(headRoot, _headBasePosition + new Vector3(0f, -0.02f, 0f), Quaternion.Euler(0f, 0f, 2f));
                    ApplyPartTransform(armBackRoot, _armBackBasePosition + new Vector3(-0.02f, -0.01f, 0f), Quaternion.Euler(0f, 0f, 20f));
                    ApplyPartTransform(armFrontRoot, _armFrontBasePosition + new Vector3(0.08f, -0.02f, 0f), Quaternion.Euler(0f, 0f, 38f));
                    ApplyPartTransform(legBackRoot, _legBackBasePosition + new Vector3(0f, -0.02f, 0f), Quaternion.Euler(0f, 0f, 8f));
                    ApplyPartTransform(legFrontRoot, _legFrontBasePosition + new Vector3(0f, -0.03f, 0f), Quaternion.Euler(0f, 0f, -20f));
                    break;
                case PlayerAnimationState.Dash:
                    ApplyPartTransform(headRoot, _headBasePosition + new Vector3(0.04f, -0.01f, 0f), Quaternion.Euler(0f, 0f, -10f));
                    ApplyPartTransform(armBackRoot, _armBackBasePosition + new Vector3(-0.08f, 0.02f, 0f), Quaternion.Euler(0f, 0f, -52f));
                    ApplyPartTransform(armFrontRoot, _armFrontBasePosition + new Vector3(0.18f, -0.02f, 0f), Quaternion.Euler(0f, 0f, 10f));
                    ApplyPartTransform(legBackRoot, _legBackBasePosition + new Vector3(-0.03f, 0.02f, 0f), Quaternion.Euler(0f, 0f, -20f));
                    ApplyPartTransform(legFrontRoot, _legFrontBasePosition + new Vector3(0.08f, 0.02f, 0f), Quaternion.Euler(0f, 0f, 22f));
                    ApplyPartTransform(bladeRoot, _bladeBasePosition + new Vector3(0.2f, 0f, 0f), Quaternion.Euler(0f, 0f, -14f));
                    break;
                case PlayerAnimationState.WallSlide:
                    ApplyPartTransform(headRoot, _headBasePosition + new Vector3(0f, 0.03f, 0f), Quaternion.Euler(0f, 0f, 7f));
                    ApplyPartTransform(armBackRoot, _armBackBasePosition + new Vector3(-0.02f, 0.12f, 0f), Quaternion.Euler(0f, 0f, -64f));
                    ApplyPartTransform(armFrontRoot, _armFrontBasePosition + new Vector3(0.04f, 0.08f, 0f), Quaternion.Euler(0f, 0f, 36f));
                    ApplyPartTransform(legBackRoot, _legBackBasePosition + new Vector3(0f, 0.05f, 0f), Quaternion.Euler(0f, 0f, -14f));
                    ApplyPartTransform(legFrontRoot, _legFrontBasePosition + new Vector3(0.06f, 0.08f, 0f), Quaternion.Euler(0f, 0f, 38f));
                    break;
                case PlayerAnimationState.Attack:
                    float comboReach = attack != null ? 0.08f * (attack.CurrentComboStep - 1) : 0f;
                    ApplyPartTransform(headRoot, _headBasePosition + new Vector3(0.03f, 0.02f, 0f), Quaternion.Euler(0f, 0f, -8f));
                    ApplyPartTransform(armBackRoot, _armBackBasePosition + new Vector3(-0.05f, 0.02f, 0f), Quaternion.Euler(0f, 0f, -28f));
                    ApplyPartTransform(armFrontRoot, _armFrontBasePosition + new Vector3(0.34f + comboReach, 0.02f, 0f), Quaternion.Euler(0f, 0f, -2f + (attack != null ? attack.CurrentComboStep - 1 : 0)));
                    ApplyPartTransform(bladeRoot, _bladeBasePosition + new Vector3(0.52f + (comboReach * 1.1f), -0.01f, 0f), Quaternion.Euler(0f, 0f, 0f));
                    break;
                case PlayerAnimationState.Hurt:
                    ApplyPartTransform(headRoot, _headBasePosition + new Vector3(-0.04f, -0.03f, 0f), Quaternion.Euler(0f, 0f, 14f));
                    ApplyPartTransform(armBackRoot, _armBackBasePosition + new Vector3(-0.05f, -0.04f, 0f), Quaternion.Euler(0f, 0f, 42f));
                    ApplyPartTransform(armFrontRoot, _armFrontBasePosition + new Vector3(0.02f, -0.02f, 0f), Quaternion.Euler(0f, 0f, -28f));
                    break;
                case PlayerAnimationState.Dead:
                    ApplyPartTransform(headRoot, _headBasePosition + new Vector3(0.08f, -0.08f, 0f), Quaternion.Euler(0f, 0f, 18f));
                    ApplyPartTransform(armBackRoot, _armBackBasePosition + new Vector3(-0.05f, -0.08f, 0f), Quaternion.Euler(0f, 0f, 56f));
                    ApplyPartTransform(armFrontRoot, _armFrontBasePosition + new Vector3(0.1f, -0.05f, 0f), Quaternion.Euler(0f, 0f, -50f));
                    ApplyPartTransform(legBackRoot, _legBackBasePosition + new Vector3(-0.03f, -0.03f, 0f), Quaternion.Euler(0f, 0f, 20f));
                    ApplyPartTransform(legFrontRoot, _legFrontBasePosition + new Vector3(0.06f, -0.02f, 0f), Quaternion.Euler(0f, 0f, -18f));
                    ApplyPartTransform(bladeRoot, _bladeBasePosition + new Vector3(-0.04f, -0.12f, 0f), Quaternion.Euler(0f, 0f, -78f));
                    break;
            }
        }

        private void UpdateReferenceForkPose()
        {
            if (bladeRoot == null || bladeRenderer == null)
            {
                return;
            }

            bladeRenderer.enabled = false;
            bladeRoot.localRotation = Quaternion.identity;
            bladeRoot.localScale = Vector3.one;
        }

        private void UpdateColor()
        {
            if (_usesReferenceArt)
            {
                // Keep original art colors intact. Tinting a photographed/cropped sprite
                // causes the whole rectangular source area to shift color and reads as a box.
                bodyRenderer.color = Color.white;
                UpdateReferenceForkColor();
                return;
            }

            Color targetColor;
            PlayerAnimationState state = CurrentState;

            if (state == PlayerAnimationState.Hurt)
            {
                targetColor = new Color(1f, 0.48f, 0.45f, 1f);
            }
            else if (state == PlayerAnimationState.Dead)
            {
                targetColor = new Color(0.38f, 0.48f, 0.6f, 0.8f);
            }
            else if (_attackFlashTimer > 0f || state == PlayerAnimationState.Attack)
            {
                targetColor = attackColor;
            }
            else if (state == PlayerAnimationState.Dash)
            {
                targetColor = dashColor;
            }
            else if (state == PlayerAnimationState.Jump || state == PlayerAnimationState.Fall || state == PlayerAnimationState.WallSlide)
            {
                targetColor = airColor;
            }
            else if (state == PlayerAnimationState.Run)
            {
                targetColor = runColor;
            }
            else
            {
                targetColor = idleColor;
            }

            Color skinColor = state == PlayerAnimationState.Hurt
                ? new Color(0.88f, 0.63f, 0.63f, 1f)
                : new Color(0.93f, 0.82f, 0.72f, 1f);
            Color shadowColor = new Color(0.1f, 0.1f, 0.14f, targetColor.a);
            Color bladeColor = state switch
            {
                PlayerAnimationState.Attack => new Color(0.92f, 0.94f, 0.98f, 1f),
                PlayerAnimationState.Dash => new Color(0.82f, 0.88f, 0.95f, 1f),
                PlayerAnimationState.Hurt => new Color(0.88f, 0.72f, 0.72f, 1f),
                _ => new Color(0.74f, 0.78f, 0.84f, 1f),
            };

            LerpColor(bodyRenderer, targetColor, 14f);
            LerpColor(headRenderer, skinColor, 14f);
            LerpColor(armFrontRenderer, skinColor, 14f);
            LerpColor(legFrontRenderer, shadowColor, 14f);
            LerpColor(armBackRenderer, shadowColor, 14f);
            LerpColor(legBackRenderer, shadowColor, 14f);
            LerpColor(bladeRenderer, bladeColor, 18f);
            LerpColor(eyeRenderer, new Color(0.12f, 0.08f, 0.08f, state == PlayerAnimationState.Dead ? 0.2f : 0.92f), 18f);
        }

        private void UpdateReferenceForkColor()
        {
            if (bladeRoot == null || bladeRenderer == null)
            {
                return;
            }

            bladeRenderer.enabled = false;

            if (_referenceMaterial != null)
            {
                _referenceMaterial.SetFloat("_ForkMaskStrength", 0f);
            }
        }

        private float GetAttackThrustAmount()
        {
            if (attack != null && attack.IsAttackInProgress)
            {
                return attack.AttackThrustAmount;
            }

            if (chargedAttack != null && chargedAttack.IsPoseActive)
            {
                return chargedAttack.PoseForwardAmount;
            }

            if (attack == null && chargedAttack == null)
            {
                return CurrentState == PlayerAnimationState.Attack ? 1f : 0f;
            }

            return 0f;
        }

        private void UpdateTrail()
        {
            if (dashTrail == null)
            {
                return;
            }

            dashTrail.emitting = animationController != null
                ? animationController.CurrentState == PlayerAnimationState.Dash
                : mover.IsDashing;
        }

        private PlayerAnimationState CurrentState => animationController != null ? animationController.CurrentState : ResolveFallbackState();

        private float GetVerticalVelocity()
        {
            if (!TryGetComponent(out Rigidbody2D body))
            {
                return 0f;
            }

            return body.velocity.y;
        }

        private PlayerAnimationState ResolveFallbackState()
        {
            if (mover.IsDashing)
            {
                return PlayerAnimationState.Dash;
            }

            if (mover.IsWallSliding)
            {
                return PlayerAnimationState.WallSlide;
            }

            if (!mover.IsGrounded)
            {
                return GetVerticalVelocity() >= 0f ? PlayerAnimationState.Jump : PlayerAnimationState.Fall;
            }

            if (Mathf.Abs(mover.MoveInput) > 0.01f)
            {
                return PlayerAnimationState.Run;
            }

            return PlayerAnimationState.Idle;
        }

        private static void LerpColor(SpriteRenderer renderer, Color targetColor, float speed)
        {
            if (renderer == null)
            {
                return;
            }

            renderer.color = Color.Lerp(renderer.color, targetColor, Time.deltaTime * speed);
        }

        private void ApplyPartTransform(Transform part, Vector3 localPosition, Quaternion localRotation)
        {
            if (part == null)
            {
                return;
            }

            part.localPosition = Vector3.Lerp(part.localPosition, localPosition, Time.deltaTime * 14f);
            part.localRotation = Quaternion.Lerp(part.localRotation, localRotation, Time.deltaTime * 14f);
        }

        private void TryConfigureReferenceArt()
        {
            if (!ShouldUseReferenceArt() || bodyRenderer == null)
            {
                return;
            }

            Sprite referenceSprite = LoadReferenceSprite();

            if (referenceSprite == null)
            {
                Debug.LogWarning($"PlayerVisuals could not load reference sprite at Resources/{referenceSpriteResourcePath}");
                return;
            }

            _usesReferenceArt = true;
            bodyRenderer.sprite = referenceSprite;
            bodyRenderer.color = Color.white;
            bodyRenderer.drawMode = SpriteDrawMode.Simple;
            bodyRenderer.sortingOrder = 12;
            bodyRenderer.transform.localScale = referenceSpriteScale;
            bodyRenderer.transform.localPosition = referenceSpritePosition;

            Shader referenceShader = Shader.Find("RogueAction2D/ReferenceSpriteChroma");
            if (referenceShader != null)
            {
                _referenceMaterial = new Material(referenceShader);
                _referenceMaterial.SetColor("_PaperColor", new Color(0.08f, 0.09f, 0.12f, 1f));
                _referenceMaterial.SetFloat("_LumaThreshold", 0.94f);
                _referenceMaterial.SetFloat("_LumaSoftness", 0.05f);
                _referenceMaterial.SetFloat("_SaturationThreshold", 0.035f);
                _referenceMaterial.SetFloat("_SaturationSoftness", 0.05f);
                bodyRenderer.material = _referenceMaterial;
            }

            HideRenderer(headRenderer);
            HideRenderer(armFrontRenderer);
            HideRenderer(armBackRenderer);
            HideRenderer(legFrontRenderer);
            HideRenderer(legBackRenderer);
            HideRenderer(eyeRenderer);

            if (bladeRenderer != null)
            {
                bladeRenderer.sprite = GetReferenceForkSprite();
                bladeRenderer.drawMode = SpriteDrawMode.Simple;
                bladeRenderer.enabled = false;
                bladeRenderer.sortingOrder = 26;
                bladeRenderer.color = new Color(0.9f, 0.93f, 0.98f, 1f);
            }

            if (bladeRoot != null)
            {
                SpriteRenderer[] forkRenderers = bladeRoot.GetComponentsInChildren<SpriteRenderer>(true);
                for (int i = 0; i < forkRenderers.Length; i++)
                {
                    if (forkRenderers[i] == bladeRenderer)
                    {
                        continue;
                    }

                    forkRenderers[i].enabled = false;
                }
            }
        }

        private bool ShouldUseReferenceArt()
        {
            return preferReferenceArt;
        }

        private Sprite LoadReferenceSprite()
        {
            Sprite poseSprite = ResolveReferencePoseSprite();
            if (poseSprite != null)
            {
                return poseSprite;
            }

            Sprite referenceSprite = Resources.Load<Sprite>(referenceSpriteResourcePath);
            if (referenceSprite != null)
            {
                return referenceSprite;
            }

            Sprite[] candidates = Resources.LoadAll<Sprite>(referenceSpriteResourcePath);
            if (candidates != null && candidates.Length > 0)
            {
                return candidates[0];
            }

            if (_runtimeLoadedReferenceSprite != null)
            {
                return _runtimeLoadedReferenceSprite;
            }

            string[] candidatePaths =
            {
                Path.Combine(Application.dataPath, "Resources", referenceSpriteResourcePath + ".png"),
                Path.Combine(Application.dataPath, "Resources", referenceSpriteResourcePath + ".jpg"),
            };

            for (int i = 0; i < candidatePaths.Length; i++)
            {
                if (!File.Exists(candidatePaths[i]))
                {
                    continue;
                }

                byte[] bytes = File.ReadAllBytes(candidatePaths[i]);
                Texture2D texture = new(2, 2, TextureFormat.RGBA32, false);
                if (!texture.LoadImage(bytes))
                {
                    continue;
                }

                texture.filterMode = FilterMode.Bilinear;
                texture.wrapMode = TextureWrapMode.Clamp;
                _runtimeLoadedReferenceSprite = Sprite.Create(
                    texture,
                    new Rect(0f, 0f, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f),
                    100f);
                _runtimeLoadedReferenceSprite.name = Path.GetFileNameWithoutExtension(candidatePaths[i]) + "_Runtime";
                return _runtimeLoadedReferenceSprite;
            }

            return null;
        }

        private void ApplyReferenceOverrides()
        {
            string forcedPngPath = Path.Combine(Application.dataPath, "Resources", "PlayerReference", "Char1Pose5.png");
            if (!File.Exists(forcedPngPath))
            {
                return;
            }

            preferReferenceArt = true;
            referenceSpriteResourcePath = "PlayerReference/Char1Pose5";
            referenceIdleSequenceResourcePath = "PlayerReference/Idle";
            referenceRunSequenceResourcePath = "PlayerReference/Run";
            referencePoseLibraryResourcePath = "PlayerReference/PlayerReferencePoseLibrary";
            referenceVisualRootScale = Vector3.one;
            referenceSpriteScale = new Vector3(0.34f, 0.34f, 1f);
            referenceSpritePosition = new Vector3(0f, -0.075f, 0f);
        }

        private void RefreshReferenceSpriteForState()
        {
            if (bodyRenderer == null)
            {
                return;
            }

            PlayerReferencePoseLibrary.PoseDefinition? pose = ResolveReferencePose();
            PlayerAnimationState state = CurrentState;
            Sprite targetSprite = null;

            if (state == PlayerAnimationState.Idle)
            {
                Sprite idleFrame = ResolveReferenceIdleFrame();
                if (idleFrame != null)
                {
                    targetSprite = idleFrame;
                }
            }
            else if (state == PlayerAnimationState.Run)
            {
                Sprite runFrame = ResolveReferenceRunFrame();
                if (runFrame != null)
                {
                    targetSprite = runFrame;
                }
            }
            else if (HasDedicatedReferencePoseSprite(state) && pose.HasValue)
            {
                targetSprite = pose.Value.Sprite;
            }
            else
            {
                targetSprite = ResolveReferenceAnchorSprite();
            }

            if (targetSprite != null && bodyRenderer.sprite != targetSprite)
            {
                bodyRenderer.sprite = targetSprite;
            }

            // Keep every reference-art state anchored to the same idle position/scale.
            // Different pose sprites should change the drawing, not shift Gretel's feet.
            bodyRenderer.transform.localPosition = referenceSpritePosition;
            bodyRenderer.transform.localScale = referenceSpriteScale;
        }

        private Sprite ResolveReferenceIdleFrame()
        {
            Sprite[] idleFrames = LoadReferenceIdleFrames();
            if (idleFrames == null || idleFrames.Length == 0)
            {
                return null;
            }

            if (idleFrames.Length == 1)
            {
                return idleFrames[0];
            }

            int sequenceLength = Mathf.Max(1, (idleFrames.Length * 2) - 2);
            int sequenceStep = Mathf.FloorToInt(Time.time * Mathf.Max(1f, referenceIdleFrameRate)) % sequenceLength;
            int frameIndex = sequenceStep < idleFrames.Length
                ? sequenceStep
                : sequenceLength - sequenceStep;
            return idleFrames[frameIndex];
        }

        private Sprite ResolveReferenceRunFrame()
        {
            Sprite[] runFrames = LoadReferenceRunFrames();
            if (runFrames == null || runFrames.Length == 0)
            {
                return null;
            }

            if (runFrames.Length == 1)
            {
                return runFrames[0];
            }

            float speedMultiplier = mover != null ? Mathf.Lerp(0.8f, 1.25f, Mathf.Clamp01(Mathf.Abs(mover.MoveInput))) : 1f;
            int frameIndex = Mathf.FloorToInt(Time.time * Mathf.Max(1f, referenceRunFrameRate) * speedMultiplier) % runFrames.Length;
            return runFrames[frameIndex];
        }

        private Sprite[] LoadReferenceIdleFrames()
        {
            if (_referenceIdleFrames != null && _referenceIdleFrames.Length > 0)
            {
                return _referenceIdleFrames;
            }

            Sprite[] loaded = Resources.LoadAll<Sprite>(referenceIdleSequenceResourcePath);
            if (loaded != null && loaded.Length > 0)
            {
                System.Array.Sort(loaded, CompareSpritesByNumericName);
                _referenceIdleFrames = loaded;
                return _referenceIdleFrames;
            }

            if (_runtimeLoadedIdleSprites != null && _runtimeLoadedIdleSprites.Length > 0)
            {
                return _runtimeLoadedIdleSprites;
            }

            string folderPath = Path.Combine(Application.dataPath, "Resources", "PlayerReference", "Idle");
            if (!Directory.Exists(folderPath))
            {
                return null;
            }

            string[] filePaths = Directory.GetFiles(folderPath, "*.png");
            if (filePaths.Length == 0)
            {
                filePaths = Directory.GetFiles(folderPath, "*.jpg");
            }

            if (filePaths.Length == 0)
            {
                return null;
            }

            System.Array.Sort(filePaths, CompareFilePathsByNumericName);
            _runtimeLoadedIdleSprites = new Sprite[filePaths.Length];
            int spriteCount = 0;

            for (int i = 0; i < filePaths.Length; i++)
            {
                byte[] bytes = File.ReadAllBytes(filePaths[i]);
                Texture2D texture = new(2, 2, TextureFormat.RGBA32, false);
                if (!texture.LoadImage(bytes))
                {
                    continue;
                }

                texture.filterMode = FilterMode.Bilinear;
                texture.wrapMode = TextureWrapMode.Clamp;
                Sprite sprite = Sprite.Create(
                    texture,
                    new Rect(0f, 0f, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f),
                    100f);
                sprite.name = Path.GetFileNameWithoutExtension(filePaths[i]) + "_Runtime";
                _runtimeLoadedIdleSprites[spriteCount++] = sprite;
            }

            if (spriteCount == 0)
            {
                _runtimeLoadedIdleSprites = null;
                return null;
            }

            if (spriteCount != _runtimeLoadedIdleSprites.Length)
            {
                System.Array.Resize(ref _runtimeLoadedIdleSprites, spriteCount);
            }

            return _runtimeLoadedIdleSprites;
        }

        private Sprite[] LoadReferenceRunFrames()
        {
            if (_referenceRunFrames != null && _referenceRunFrames.Length > 0)
            {
                return _referenceRunFrames;
            }

            Sprite[] loaded = Resources.LoadAll<Sprite>(referenceRunSequenceResourcePath);
            if (loaded != null && loaded.Length > 0)
            {
                System.Array.Sort(loaded, CompareSpritesByNumericName);
                _referenceRunFrames = SelectPreferredRunSprites(loaded);
                return _referenceRunFrames;
            }

            if (_runtimeLoadedRunSprites != null && _runtimeLoadedRunSprites.Length > 0)
            {
                return _runtimeLoadedRunSprites;
            }

            string folderPath = Path.Combine(Application.dataPath, "Resources", "PlayerReference", "Run");
            if (!Directory.Exists(folderPath))
            {
                return null;
            }

            string[] filePaths = Directory.GetFiles(folderPath, "*.png");
            if (filePaths.Length == 0)
            {
                filePaths = Directory.GetFiles(folderPath, "*.jpg");
            }

            if (filePaths.Length == 0)
            {
                return null;
            }

            System.Array.Sort(filePaths, CompareFilePathsByNumericName);
            filePaths = SelectPreferredRunFilePaths(filePaths);
            _runtimeLoadedRunSprites = new Sprite[filePaths.Length];
            int spriteCount = 0;

            for (int i = 0; i < filePaths.Length; i++)
            {
                byte[] bytes = File.ReadAllBytes(filePaths[i]);
                Texture2D texture = new(2, 2, TextureFormat.RGBA32, false);
                if (!texture.LoadImage(bytes))
                {
                    continue;
                }

                texture.filterMode = FilterMode.Bilinear;
                texture.wrapMode = TextureWrapMode.Clamp;
                Sprite sprite = Sprite.Create(
                    texture,
                    new Rect(0f, 0f, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f),
                    100f);
                sprite.name = Path.GetFileNameWithoutExtension(filePaths[i]) + "_Runtime";
                _runtimeLoadedRunSprites[spriteCount++] = sprite;
            }

            if (spriteCount == 0)
            {
                _runtimeLoadedRunSprites = null;
                return null;
            }

            if (spriteCount != _runtimeLoadedRunSprites.Length)
            {
                System.Array.Resize(ref _runtimeLoadedRunSprites, spriteCount);
            }

            return _runtimeLoadedRunSprites;
        }

        private static Sprite[] SelectPreferredRunSprites(Sprite[] sprites)
        {
            if (sprites == null || sprites.Length == 0)
            {
                return sprites;
            }

            List<Sprite> selected = new(PreferredRunFrameOrder.Length);
            for (int i = 0; i < PreferredRunFrameOrder.Length; i++)
            {
                int desiredIndex = PreferredRunFrameOrder[i];
                for (int j = 0; j < sprites.Length; j++)
                {
                    if (ExtractTrailingNumber(sprites[j] != null ? sprites[j].name : string.Empty) == desiredIndex)
                    {
                        selected.Add(sprites[j]);
                        break;
                    }
                }
            }

            return selected.Count > 0 ? selected.ToArray() : sprites;
        }

        private static string[] SelectPreferredRunFilePaths(string[] filePaths)
        {
            if (filePaths == null || filePaths.Length == 0)
            {
                return filePaths;
            }

            List<string> selected = new(PreferredRunFrameOrder.Length);
            for (int i = 0; i < PreferredRunFrameOrder.Length; i++)
            {
                int desiredIndex = PreferredRunFrameOrder[i];
                for (int j = 0; j < filePaths.Length; j++)
                {
                    if (ExtractTrailingNumber(Path.GetFileNameWithoutExtension(filePaths[j])) == desiredIndex)
                    {
                        selected.Add(filePaths[j]);
                        break;
                    }
                }
            }

            return selected.Count > 0 ? selected.ToArray() : filePaths;
        }

        private Sprite ResolveReferencePoseSprite()
        {
            PlayerReferencePoseLibrary.PoseDefinition? pose = ResolveReferencePose();
            return pose.HasValue ? pose.Value.Sprite : null;
        }

        private bool HasDedicatedReferencePoseSprite(PlayerAnimationState state)
        {
            if (state == PlayerAnimationState.Idle)
            {
                return false;
            }

            if (_poseLibrary == null)
            {
                _poseLibrary = Resources.Load<PlayerReferencePoseLibrary>(referencePoseLibraryResourcePath);
            }

            if (_poseLibrary == null)
            {
                return false;
            }

            PlayerReferencePoseLibrary.PoseDefinition idlePose = _poseLibrary.GetPose(PlayerAnimationState.Idle);
            PlayerReferencePoseLibrary.PoseDefinition statePose = _poseLibrary.GetPose(state);
            return statePose.Sprite != null && statePose.Sprite != idlePose.Sprite;
        }

        private Sprite ResolveReferenceAnchorSprite()
        {
            Sprite[] idleFrames = LoadReferenceIdleFrames();
            if (idleFrames != null && idleFrames.Length > 0)
            {
                return idleFrames[idleFrames.Length / 2];
            }

            return LoadReferenceSprite();
        }

        private PlayerReferencePoseLibrary.PoseDefinition? ResolveReferencePose()
        {
            if (_poseLibrary == null)
            {
                _poseLibrary = Resources.Load<PlayerReferencePoseLibrary>(referencePoseLibraryResourcePath);
            }

            if (_poseLibrary == null)
            {
                return null;
            }

            return _poseLibrary.GetPose(CurrentState);
        }

        private static void HideRenderer(SpriteRenderer renderer)
        {
            if (renderer == null)
            {
                return;
            }

            renderer.enabled = false;
        }

        private static int CompareSpritesByNumericName(Sprite left, Sprite right)
        {
            return CompareNamesByNumericSuffix(left != null ? left.name : string.Empty, right != null ? right.name : string.Empty);
        }

        private static int CompareFilePathsByNumericName(string left, string right)
        {
            return CompareNamesByNumericSuffix(Path.GetFileNameWithoutExtension(left), Path.GetFileNameWithoutExtension(right));
        }

        private static int CompareNamesByNumericSuffix(string left, string right)
        {
            int leftNumber = ExtractTrailingNumber(left);
            int rightNumber = ExtractTrailingNumber(right);
            if (leftNumber != rightNumber)
            {
                return leftNumber.CompareTo(rightNumber);
            }

            return string.CompareOrdinal(left, right);
        }

        private static int ExtractTrailingNumber(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return int.MaxValue;
            }

            int end = name.Length - 1;
            while (end >= 0 && !char.IsDigit(name[end]))
            {
                end--;
            }

            if (end < 0)
            {
                return int.MaxValue;
            }

            int start = end;
            while (start >= 0 && char.IsDigit(name[start]))
            {
                start--;
            }

            string numeric = name.Substring(start + 1, end - start);
            return int.TryParse(numeric, out int value) ? value : int.MaxValue;
        }

        private static Sprite GetReferenceForkSprite()
        {
            if (_referenceForkSprite != null)
            {
                return _referenceForkSprite;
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

            _referenceForkSprite = Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.08f, 0.5f), 64f);
            _referenceForkSprite.name = "ReferenceFork_Runtime";
            return _referenceForkSprite;
        }
    }
}
