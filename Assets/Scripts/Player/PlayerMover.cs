using UnityEngine;
using System;
using RogueAction2D.Progression;
using RogueAction2D.Inputs;

namespace RogueAction2D.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class PlayerMover : MonoBehaviour
    {
        [Header("Run")]
        [SerializeField] private float moveSpeed = 7.5f;
        [SerializeField] private float acceleration = 14f;
        [SerializeField] private float deceleration = 18f;
        [SerializeField] private float turnAccelerationMultiplier = 1.45f;
        [SerializeField] private float airborneControlMultiplier = 0.86f;
        [SerializeField] private float attackMoveSpeedMultiplier = 0.78f;

        [Header("Jump")]
        [SerializeField] private float jumpForce = 14f;
        [SerializeField] private float doubleJumpForce = 13.2f;
        [SerializeField] private float wallJumpForceX = 11f;
        [SerializeField] private float wallJumpForceY = 13f;
        [SerializeField] private float wallJumpLockDuration = 0.16f;
        [SerializeField] private float coyoteTime = 0.12f;
        [SerializeField] private float jumpBufferTime = 0.15f;
        [SerializeField] private float fallGravityMultiplier = 2.2f;
        [SerializeField] private float lowJumpGravityMultiplier = 1.8f;
        [SerializeField] private float wallSlideSpeed = 2.5f;
        [SerializeField] private bool useDoubleJumpOnlyProfile = false;
        [SerializeField] private int maxAirActions = 2;
        [SerializeField] private KeyCode jumpKey = KeyCode.Space;

        [Header("Dash")]
        [SerializeField] private float dashSpeed = 18f;
        [SerializeField] private float dashDuration = 0.18f;
        [SerializeField] private float dashCooldown = 0.55f;
        [SerializeField] private float dashExitVelocityMultiplier = 0.42f;
        [SerializeField] private KeyCode dashKey = KeyCode.LeftShift;

        [Header("Controller")]
        [SerializeField] private float controllerMoveDeadzone = 0.18f;

        [Header("Ground Check")]
        [SerializeField] private Transform groundCheck;
        [SerializeField] private Transform wallCheck;
        [SerializeField] private LayerMask groundLayers;
        [SerializeField] private float groundCheckRadius = 0.18f;
        [SerializeField] private Vector2 wallCheckSize = new(0.2f, 1.1f);
        [SerializeField] private PlayerAttack attack;
        [SerializeField] private PlayerChargedAttack chargedAttack;
        [SerializeField] private PlayerAbilityState abilityState;

        private Rigidbody2D _rigidbody2D;
        private Collider2D _collider2D;
        private float _moveInput;
        private float _facingSign = 1f;
        private float _lastGroundedTime = -999f;
        private float _lastJumpPressedTime = -999f;
        private float _dashEndTime;
        private float _nextDashTime;
        private float _wallJumpLockEndTime;
        private float _lastVerticalVelocity;
        private float _lastLandingImpact;
        private float _dashCooldownMultiplier = 1f;
        private bool _doubleJumpConsumed;
        private bool _jumpConsumed;
        private bool _jumpHeld;
        private bool _dashPressedThisFrame;
        private bool _wasGroundedLastFrame;
        private bool _wasDashingLastFixedFrame;

        public float MoveInput => _moveInput;
        public Vector2 FacingDirection => new(_facingSign, 0f);
        public bool IsGrounded { get; private set; }
        public bool IsDashing => Time.time < _dashEndTime;
        public bool IsWallSliding { get; private set; }
        public bool IsTouchingWall { get; private set; }
        public Rigidbody2D Body => _rigidbody2D;
        public float DashCooldownRemaining => Mathf.Max(0f, _nextDashTime - Time.time);
        public float DashReadyNormalized => EffectiveDashCooldown <= 0.0001f ? 1f : 1f - Mathf.Clamp01(DashCooldownRemaining / EffectiveDashCooldown);
        public float LastLandingImpact => _lastLandingImpact;
        public event Action Jumped;
        public event Action Landed;
        public event Action Dashed;
        private float EffectiveDashCooldown => Mathf.Max(0.05f, dashCooldown * _dashCooldownMultiplier);

        public void SetDashCooldownMultiplier(float multiplier)
        {
            _dashCooldownMultiplier = Mathf.Clamp(multiplier, 0.35f, 2.5f);
        }

        private void Awake()
        {
            _rigidbody2D = GetComponent<Rigidbody2D>();
            _collider2D = GetComponent<Collider2D>();
            _rigidbody2D.gravityScale = 3f;
            _rigidbody2D.freezeRotation = true;
            _rigidbody2D.interpolation = RigidbodyInterpolation2D.Interpolate;
            if (attack == null)
            {
                attack = GetComponent<PlayerAttack>();
            }

            if (chargedAttack == null)
            {
                chargedAttack = GetComponent<PlayerChargedAttack>();
            }

            if (abilityState == null)
            {
                abilityState = GetComponent<PlayerAbilityState>();
            }

            ResetAirResources();
        }

        private void Update()
        {
            _lastVerticalVelocity = _rigidbody2D != null ? _rigidbody2D.velocity.y : 0f;
            ReadInput();
            UpdateGroundedState();
            TryJump();
            TryStartDash();
            ApplyVariableGravity();
            UpdateFacing();
            PublishLandingEvent();
            _lastLandingImpact = Mathf.MoveTowards(_lastLandingImpact, 0f, Time.deltaTime * 2.4f);
        }

        private void FixedUpdate()
        {
            if (IsDashing)
            {
                _rigidbody2D.velocity = new Vector2(_facingSign * dashSpeed, 0f);
                _wasDashingLastFixedFrame = true;
                return;
            }

            if (_wasDashingLastFixedFrame)
            {
                float carryVelocityX = _facingSign * dashSpeed * dashExitVelocityMultiplier;
                if (Mathf.Abs(_rigidbody2D.velocity.x) < Mathf.Abs(carryVelocityX))
                {
                    _rigidbody2D.velocity = new Vector2(carryVelocityX, _rigidbody2D.velocity.y);
                }

                _wasDashingLastFixedFrame = false;
            }

            if (IsWallSliding && _rigidbody2D.velocity.y < -wallSlideSpeed)
            {
                _rigidbody2D.velocity = new Vector2(_rigidbody2D.velocity.x, -wallSlideSpeed);
            }

            if (Time.time < _wallJumpLockEndTime)
            {
                return;
            }

            float speedMultiplier = 1f;
            if (!IsGrounded)
            {
                speedMultiplier *= airborneControlMultiplier;
            }

            if (attack != null && attack.IsAttackInProgress)
            {
                speedMultiplier *= attackMoveSpeedMultiplier;
            }

            if (chargedAttack != null)
            {
                if (chargedAttack.IsCharging)
                {
                    speedMultiplier *= 0.58f;
                }
                else if (chargedAttack.IsAttackInProgress)
                {
                    speedMultiplier *= 0.72f;
                }
            }

            float effectiveMoveSpeed = moveSpeed * speedMultiplier;
            float targetVelocityX = _moveInput * effectiveMoveSpeed;
            float speedDelta = targetVelocityX - _rigidbody2D.velocity.x;
            float rate = Mathf.Abs(targetVelocityX) > 0.01f ? acceleration : deceleration;
            if (Mathf.Abs(targetVelocityX) > 0.01f && Mathf.Abs(_rigidbody2D.velocity.x) > 0.05f && Mathf.Sign(targetVelocityX) != Mathf.Sign(_rigidbody2D.velocity.x))
            {
                rate *= turnAccelerationMultiplier;
            }

            float movement = speedDelta * rate;

            _rigidbody2D.AddForce(Vector2.right * movement, ForceMode2D.Force);

            if (Mathf.Abs(_rigidbody2D.velocity.x) > effectiveMoveSpeed)
            {
                _rigidbody2D.velocity = new Vector2(Mathf.Sign(_rigidbody2D.velocity.x) * effectiveMoveSpeed, _rigidbody2D.velocity.y);
            }
        }

        private void ReadInput()
        {
            _moveInput = ReadMoveAxis();
            _jumpHeld = IsJumpHeld();
            _dashPressedThisFrame = WasDashPressedThisFrame();

            if (WasJumpPressedThisFrame())
            {
                _lastJumpPressedTime = Time.time;
            }
        }

        private void UpdateGroundedState()
        {
            int layerMask = groundLayers.value == 0 ? Physics2D.AllLayers : groundLayers.value;
            Vector2 checkPosition = groundCheck != null ? groundCheck.position : (Vector2)transform.position + Vector2.down * 0.55f;
            bool groundedNow = DetectGrounded(checkPosition, layerMask);
            Vector2 wallPosition = wallCheck != null ? wallCheck.position : (Vector2)transform.position + Vector2.right * (_facingSign * 0.55f);
            IsTouchingWall = Physics2D.OverlapBox(wallPosition, wallCheckSize, 0f, layerMask) != null;
            bool landedThisFrame = groundedNow && !_wasGroundedLastFrame;
            IsGrounded = groundedNow;
            IsWallSliding = false;

            if (!IsGrounded)
            {
                return;
            }

            _lastGroundedTime = Time.time;
            if (landedThisFrame || _rigidbody2D.velocity.y <= 0.05f)
            {
                _jumpConsumed = false;
                ResetAirResources();
            }
        }

        private bool DetectGrounded(Vector2 checkPosition, int layerMask)
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(checkPosition, groundCheckRadius, layerMask);
            for (int i = 0; i < hits.Length; i++)
            {
                Collider2D hit = hits[i];
                if (hit == null || hit.isTrigger)
                {
                    continue;
                }

                if (_collider2D != null && (hit == _collider2D || hit.transform == transform || hit.transform.IsChildOf(transform)))
                {
                    continue;
                }

                return true;
            }

            return false;
        }

        private void TryJump()
        {
            bool hasBufferedJump = Time.time <= _lastJumpPressedTime + jumpBufferTime;
            bool hasGroundGrace = Time.time <= _lastGroundedTime + coyoteTime;

            if (!hasBufferedJump || IsDashing)
            {
                return;
            }

            if (!hasGroundGrace || _jumpConsumed)
            {
                if (CanDoubleJump && !IsGrounded && !_doubleJumpConsumed)
                {
                    PerformDoubleJump();
                }

                return;
            }

            PerformGroundJump();
        }

        private void PerformGroundJump()
        {
            _jumpConsumed = true;
            _lastJumpPressedTime = -999f;
            _lastGroundedTime = -999f;
            _doubleJumpConsumed = false;

            Vector2 velocity = _rigidbody2D.velocity;
            velocity.y = jumpForce;
            _rigidbody2D.velocity = velocity;
            Jumped?.Invoke();
        }

        private void PerformWallJump()
        {
            _jumpConsumed = true;
            _lastJumpPressedTime = -999f;
            _lastGroundedTime = -999f;
            _wallJumpLockEndTime = Time.time + wallJumpLockDuration;
            ResetAirResources();

            float jumpDirection = -_facingSign;
            _facingSign = jumpDirection;
            _rigidbody2D.velocity = new Vector2(jumpDirection * wallJumpForceX, wallJumpForceY);
            Jumped?.Invoke();
        }

        private void PerformDoubleJump()
        {
            _doubleJumpConsumed = true;
            _lastJumpPressedTime = -999f;
            _lastGroundedTime = -999f;
            _jumpConsumed = true;

            Vector2 velocity = _rigidbody2D.velocity;
            velocity.y = Mathf.Max(velocity.y * 0.15f, 0f);
            velocity.y += doubleJumpForce;
            _rigidbody2D.velocity = velocity;
            Jumped?.Invoke();
        }

        private void TryStartDash()
        {
            if (!_dashPressedThisFrame)
            {
                return;
            }

            if (!CanDash)
            {
                return;
            }

            if (Time.time < _nextDashTime)
            {
                return;
            }

            _dashEndTime = Time.time + dashDuration;
            _nextDashTime = Time.time + EffectiveDashCooldown;
            Dashed?.Invoke();
        }

        private bool CanDash
        {
            get
            {
                if (abilityState == null)
                {
                    abilityState = GetComponent<PlayerAbilityState>();
                }

                return abilityState == null || abilityState.IsUnlocked(PlayerAbility.Dash);
            }
        }

        private bool CanWallJump
        {
            get
            {
                if (abilityState == null)
                {
                    abilityState = GetComponent<PlayerAbilityState>();
                }

                return abilityState == null || abilityState.IsUnlocked(PlayerAbility.WallJump);
            }
        }

        private bool CanDoubleJump
        {
            get
            {
                if (abilityState == null)
                {
                    abilityState = GetComponent<PlayerAbilityState>();
                }

                return abilityState != null && abilityState.IsUnlocked(PlayerAbility.DoubleJump);
            }
        }

        private void PublishLandingEvent()
        {
            if (IsGrounded && !_wasGroundedLastFrame)
            {
                _lastLandingImpact = Mathf.Clamp01(Mathf.InverseLerp(3f, 16f, Mathf.Abs(_lastVerticalVelocity)));
                Landed?.Invoke();
            }

            _wasGroundedLastFrame = IsGrounded;
        }

        private void ApplyVariableGravity()
        {
            if (IsDashing)
            {
                _rigidbody2D.gravityScale = 0f;
                return;
            }

            float gravityScale = 3f;

            if (_rigidbody2D.velocity.y < -0.01f)
            {
                gravityScale *= fallGravityMultiplier;
            }
            else if (_rigidbody2D.velocity.y > 0.01f && !_jumpHeld)
            {
                gravityScale *= lowJumpGravityMultiplier;
            }

            _rigidbody2D.gravityScale = gravityScale;
        }

        private void UpdateFacing()
        {
            if (attack != null && attack.IsAttackInProgress && Mathf.Abs(attack.AttackFacingSign) > 0.01f)
            {
                _facingSign = Mathf.Sign(attack.AttackFacingSign);
                return;
            }

            if (chargedAttack != null && chargedAttack.IsPoseActive && Mathf.Abs(chargedAttack.AttackFacingSign) > 0.01f)
            {
                _facingSign = Mathf.Sign(chargedAttack.AttackFacingSign);
                return;
            }

            if (_moveInput > 0.01f)
            {
                _facingSign = 1f;
            }
            else if (_moveInput < -0.01f)
            {
                _facingSign = -1f;
            }
        }

        private void ResetAirResources()
        {
            _doubleJumpConsumed = false;
        }

        private float ReadMoveAxis()
        {
            if (InputBindingManager.HasInstance)
            {
                return InputBindingManager.Instance.ReadHorizontalAxis();
            }

            float move = Input.GetAxisRaw("Horizontal");
            if (Mathf.Abs(move) < controllerMoveDeadzone)
            {
                move = 0f;
            }

            return Mathf.Clamp(move, -1f, 1f);
        }

        private bool WasJumpPressedThisFrame()
        {
            if (InputBindingManager.HasInstance)
            {
                return InputBindingManager.Instance.WasActionPressedThisFrame(ControllerAction.Jump, jumpKey);
            }

            return Input.GetKeyDown(jumpKey)
                || Input.GetKeyDown(KeyCode.JoystickButton0);
        }

        private bool IsJumpHeld()
        {
            if (InputBindingManager.HasInstance)
            {
                return InputBindingManager.Instance.IsActionHeld(ControllerAction.Jump, jumpKey);
            }

            return Input.GetKey(jumpKey)
                || Input.GetKey(KeyCode.JoystickButton0);
        }

        private bool WasDashPressedThisFrame()
        {
            if (InputBindingManager.HasInstance)
            {
                return InputBindingManager.Instance.WasActionPressedThisFrame(ControllerAction.Dash, dashKey);
            }

            return Input.GetKeyDown(dashKey)
                || Input.GetKeyDown(KeyCode.JoystickButton4);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.3f, 1f, 0.35f, 0.75f);
            Vector3 checkPosition = groundCheck != null ? groundCheck.position : transform.position + Vector3.down * 0.55f;
            Gizmos.DrawWireSphere(checkPosition, groundCheckRadius);

            Gizmos.color = new Color(0.35f, 0.7f, 1f, 0.75f);
            Vector3 sideCheckPosition = wallCheck != null ? wallCheck.position : transform.position + Vector3.right * (_facingSign * 0.55f);
            Gizmos.DrawWireCube(sideCheckPosition, wallCheckSize);
        }
    }
}
