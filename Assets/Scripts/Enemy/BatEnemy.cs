using RogueAction2D.Combat;
using RogueAction2D.Player;
using UnityEngine;

namespace RogueAction2D.Enemy
{
    public sealed class BatEnemy : MonoBehaviour
    {
        private enum BatState
        {
            Idle,
            Alert,
            Swoop,
            Return
        }

        [SerializeField] private Rigidbody2D body;
        [SerializeField] private SpriteRenderer bodyRenderer;
        [SerializeField] private DamageOnTouch touchDamage;
        [SerializeField] private Transform visualRoot;
        [SerializeField] private float detectionRange = 5.4f;
        [SerializeField] private float disengageRange = 8.6f;
        [SerializeField] private float hoverAmplitude = 0.18f;
        [SerializeField] private float hoverFrequency = 2.6f;
        [SerializeField] private float alertDuration = 0.28f;
        [SerializeField] private float swoopSpeed = 8.8f;
        [SerializeField] private float returnSpeed = 5.4f;
        [SerializeField] private float biteRange = 0.7f;
        [SerializeField] private float attackCooldown = 1.4f;
        [SerializeField] private Vector2 alertOffset = new(0f, 0.12f);

        private PlayerMover _player;
        private Vector2 _homePosition;
        private Vector2 _currentTarget;
        private Vector2 _swoopTarget;
        private BatState _state;
        private float _stateEndsAt;
        private float _nextAttackAt;

        public bool IsAlerting => _state == BatState.Alert;
        public bool IsSwooping => _state == BatState.Swoop;
        public bool IsReturning => _state == BatState.Return;
        public float FacingSign { get; private set; } = 1f;
        public float FlapSpeedMultiplier => IsSwooping ? 2.3f : IsAlerting ? 1.45f : 1f;

        private void Awake()
        {
            if (body == null)
            {
                body = GetComponent<Rigidbody2D>();
            }

            if (bodyRenderer == null)
            {
                bodyRenderer = GetComponent<SpriteRenderer>();
            }

            if (touchDamage == null)
            {
                touchDamage = GetComponent<DamageOnTouch>();
            }

            if (visualRoot == null)
            {
                visualRoot = transform;
            }

            _homePosition = body != null ? body.position : (Vector2)transform.position;
            _currentTarget = _homePosition;

            if (body != null)
            {
                body.gravityScale = 0f;
                body.freezeRotation = true;
                body.interpolation = RigidbodyInterpolation2D.Interpolate;
            }

            if (touchDamage != null)
            {
                touchDamage.SetDamageProfile(0, 0, 1, 0.55f);
                touchDamage.SetActiveState(ContactDamageState.Passive);
            }

            Health health = GetComponent<Health>();
            if (health != null)
            {
                health.SetEntityLabel("Bat");
                health.SetMaxHealth(2, true);
            }
        }

        private void Update()
        {
            if (_player == null)
            {
                _player = Object.FindFirstObjectByType<PlayerMover>();
            }

            if (_player == null)
            {
                UpdateIdleTarget();
                return;
            }

            float distanceToPlayer = Vector2.Distance(CurrentPosition, _player.transform.position);
            UpdateFacing(distanceToPlayer);

            switch (_state)
            {
                case BatState.Idle:
                    UpdateIdleTarget();
                    if (distanceToPlayer <= detectionRange && Time.time >= _nextAttackAt)
                    {
                        _state = BatState.Alert;
                        _stateEndsAt = Time.time + alertDuration;
                    }
                    break;

                case BatState.Alert:
                    _currentTarget = _homePosition + alertOffset;
                    if (Time.time >= _stateEndsAt)
                    {
                        _state = BatState.Swoop;
                        _stateEndsAt = Time.time + 0.7f;
                        Vector3 playerPosition = _player.transform.position;
                        _swoopTarget = new Vector2(playerPosition.x, playerPosition.y + 0.1f);
                    }
                    break;

                case BatState.Swoop:
                    _currentTarget = _swoopTarget;
                    if (distanceToPlayer <= biteRange || Vector2.Distance(CurrentPosition, _swoopTarget) <= 0.12f || Time.time >= _stateEndsAt)
                    {
                        _state = BatState.Return;
                        _stateEndsAt = Time.time + 0.8f;
                        _nextAttackAt = Time.time + attackCooldown;
                    }
                    break;

                case BatState.Return:
                    UpdateIdleTarget();
                    if (distanceToPlayer > disengageRange || Vector2.Distance(CurrentPosition, _homePosition) <= 0.18f || Time.time >= _stateEndsAt)
                    {
                        _state = BatState.Idle;
                    }
                    break;
            }

            if (touchDamage != null)
            {
                touchDamage.SetActiveState(_state == BatState.Swoop ? ContactDamageState.Attack : ContactDamageState.Passive);
            }
        }

        private void FixedUpdate()
        {
            if (body == null)
            {
                return;
            }

            float speed = _state switch
            {
                BatState.Swoop => swoopSpeed,
                BatState.Alert => returnSpeed * 0.75f,
                BatState.Return => returnSpeed,
                _ => returnSpeed * 0.8f
            };

            Vector2 nextPosition = Vector2.MoveTowards(body.position, _currentTarget, speed * Time.fixedDeltaTime);
            body.MovePosition(nextPosition);
        }

        private Vector2 CurrentPosition => body != null ? body.position : (Vector2)transform.position;

        private void UpdateIdleTarget()
        {
            float hover = Mathf.Sin(Time.time * hoverFrequency) * hoverAmplitude;
            _currentTarget = _homePosition + new Vector2(0f, hover);
        }

        private void UpdateFacing(float distanceToPlayer)
        {
            if (_player == null)
            {
                return;
            }

            float direction = _player.transform.position.x >= transform.position.x ? 1f : -1f;
            if (_state == BatState.Swoop && distanceToPlayer > 0.05f)
            {
                direction = _currentTarget.x >= transform.position.x ? 1f : -1f;
            }

            FacingSign = Mathf.Abs(direction) < 0.01f ? FacingSign : direction;

            if (bodyRenderer != null)
            {
                bodyRenderer.flipX = FacingSign < 0f;
            }

            if (visualRoot != null && visualRoot != transform)
            {
                Vector3 scale = visualRoot.localScale;
                scale.x = Mathf.Abs(scale.x) * (FacingSign < 0f ? -1f : 1f);
                visualRoot.localScale = scale;
            }
        }
    }

    public sealed class BatEnemyVisuals : MonoBehaviour
    {
        [SerializeField] private BatEnemy bat;
        [SerializeField] private SpriteRenderer bodyRenderer;
        [SerializeField] private Transform leftWing;
        [SerializeField] private Transform rightWing;
        [SerializeField] private Transform tailRoot;
        [SerializeField] private SpriteRenderer eyeRenderer;
        [SerializeField] private Color idleColor = new(0.16f, 0.11f, 0.16f, 1f);
        [SerializeField] private Color alertColor = new(0.31f, 0.14f, 0.17f, 1f);
        [SerializeField] private Color swoopColor = new(0.43f, 0.17f, 0.19f, 1f);

        private Quaternion _leftWingBaseRotation;
        private Quaternion _rightWingBaseRotation;

        private void Awake()
        {
            if (bat == null)
            {
                bat = GetComponent<BatEnemy>();
            }

            if (bodyRenderer == null)
            {
                bodyRenderer = GetComponent<SpriteRenderer>();
            }

            if (leftWing != null)
            {
                _leftWingBaseRotation = leftWing.localRotation;
            }

            if (rightWing != null)
            {
                _rightWingBaseRotation = rightWing.localRotation;
            }
        }

        private void LateUpdate()
        {
            if (bat == null)
            {
                return;
            }

            float flap = Mathf.Sin(Time.time * 11.5f * bat.FlapSpeedMultiplier);
            float wingAngle = bat.IsSwooping ? 58f : bat.IsAlerting ? 42f : 28f;

            if (leftWing != null)
            {
                leftWing.localRotation = _leftWingBaseRotation * Quaternion.Euler(0f, 0f, -wingAngle + flap * wingAngle);
            }

            if (rightWing != null)
            {
                rightWing.localRotation = _rightWingBaseRotation * Quaternion.Euler(0f, 0f, wingAngle - flap * wingAngle);
            }

            if (tailRoot != null)
            {
                tailRoot.localRotation = Quaternion.Euler(0f, 0f, flap * 6f);
            }

            if (bodyRenderer != null)
            {
                bodyRenderer.color = bat.IsSwooping ? swoopColor : bat.IsAlerting ? alertColor : idleColor;
            }

            if (eyeRenderer != null)
            {
                eyeRenderer.color = bat.IsSwooping
                    ? new Color(1f, 0.6f, 0.42f, 1f)
                    : bat.IsAlerting ? new Color(0.95f, 0.78f, 0.5f, 1f) : new Color(0.7f, 0.56f, 0.44f, 1f);
            }
        }
    }
}
