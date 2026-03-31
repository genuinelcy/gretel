using UnityEngine;
using System;

namespace RogueAction2D.Player
{
    public sealed class PlayerAnimationController : MonoBehaviour
    {
        [SerializeField] private PlayerMover mover;
        [SerializeField] private PlayerAttack attack;
        [SerializeField] private PlayerChargedAttack chargedAttack;
        [SerializeField] private PlayerHealthController healthController;
        [SerializeField] private Animator animator;
        [SerializeField] private float attackStateDuration = 0.14f;
        [SerializeField] private float hurtStateDuration = 0.2f;

        private float _attackStateUntil = -999f;
        private float _hurtStateUntil = -999f;
        private PlayerAttack _subscribedAttack;
        private PlayerHealthController _subscribedHealthController;

        public PlayerAnimationState CurrentState { get; private set; } = PlayerAnimationState.Idle;
        public float FacingSign => mover != null ? mover.FacingDirection.x : 1f;
        public float HorizontalSpeed => mover != null && mover.Body != null ? Mathf.Abs(mover.Body.velocity.x) : 0f;
        public float VerticalSpeed => mover != null && mover.Body != null ? mover.Body.velocity.y : 0f;

        public event Action<PlayerAnimationState> StateChanged;

        private void Reset()
        {
            mover = GetComponent<PlayerMover>();
            attack = GetComponent<PlayerAttack>();
            chargedAttack = GetComponent<PlayerChargedAttack>();
            healthController = GetComponent<PlayerHealthController>();
            animator = GetComponentInChildren<Animator>();
        }

        private void OnEnable()
        {
            RefreshSubscriptions();
        }

        private void OnDisable()
        {
            UnsubscribeAll();
        }

        private void Update()
        {
            RefreshSubscriptions();
            PlayerAnimationState nextState = ResolveState();
            if (nextState != CurrentState)
            {
                CurrentState = nextState;
                StateChanged?.Invoke(CurrentState);
            }

            PushAnimatorParameters();
        }

        private PlayerAnimationState ResolveState()
        {
            if (healthController != null && healthController.IsDead)
            {
                return PlayerAnimationState.Dead;
            }

            if (Time.time < _hurtStateUntil)
            {
                return PlayerAnimationState.Hurt;
            }

            if (chargedAttack != null && chargedAttack.IsPoseActive)
            {
                return PlayerAnimationState.Attack;
            }

            if (mover != null && mover.IsDashing)
            {
                return PlayerAnimationState.Dash;
            }

            if (Time.time < _attackStateUntil)
            {
                return PlayerAnimationState.Attack;
            }

            if (mover != null && mover.IsWallSliding)
            {
                return PlayerAnimationState.WallSlide;
            }

            if (mover != null && !mover.IsGrounded)
            {
                return VerticalSpeed >= 0f ? PlayerAnimationState.Jump : PlayerAnimationState.Fall;
            }

            if (mover != null && Mathf.Abs(mover.MoveInput) > 0.01f)
            {
                return PlayerAnimationState.Run;
            }

            return PlayerAnimationState.Idle;
        }

        private void PushAnimatorParameters()
        {
            if (animator == null || animator.runtimeAnimatorController == null || !animator.isInitialized)
            {
                return;
            }

            animator.SetInteger("State", (int)CurrentState);
            animator.SetFloat("MoveSpeed", HorizontalSpeed);
            animator.SetFloat("VerticalSpeed", VerticalSpeed);
            animator.SetBool("Grounded", mover != null && mover.IsGrounded);
            animator.SetBool("WallSliding", mover != null && mover.IsWallSliding);
            animator.SetBool("Dashing", mover != null && mover.IsDashing);
            animator.SetFloat("Facing", FacingSign);
        }

        private void HandleAttackStarted()
        {
            float duration = attack != null && attack.TotalAttackDuration > 0.0001f
                ? attack.TotalAttackDuration
                : attackStateDuration;
            _attackStateUntil = Time.time + duration;
        }

        private void HandleTookDamage(int _, int __)
        {
            _hurtStateUntil = Time.time + hurtStateDuration;
        }

        private void HandleDied()
        {
            _hurtStateUntil = -999f;
            _attackStateUntil = -999f;
            CurrentState = PlayerAnimationState.Dead;
            StateChanged?.Invoke(CurrentState);
            PushAnimatorParameters();
        }

        private void HandleRespawned()
        {
            _hurtStateUntil = -999f;
            _attackStateUntil = -999f;
            CurrentState = PlayerAnimationState.Idle;
            StateChanged?.Invoke(CurrentState);
            PushAnimatorParameters();
        }

        private void RefreshSubscriptions()
        {
            if (_subscribedAttack != attack)
            {
                if (_subscribedAttack != null)
                {
                    _subscribedAttack.AttackStarted -= HandleAttackStarted;
                }

                _subscribedAttack = attack;

                if (_subscribedAttack != null && isActiveAndEnabled)
                {
                    _subscribedAttack.AttackStarted += HandleAttackStarted;
                }
            }

            if (_subscribedHealthController != healthController)
            {
                if (_subscribedHealthController != null)
                {
                    _subscribedHealthController.TookDamage -= HandleTookDamage;
                    _subscribedHealthController.Died -= HandleDied;
                    _subscribedHealthController.Respawned -= HandleRespawned;
                }

                _subscribedHealthController = healthController;

                if (_subscribedHealthController != null && isActiveAndEnabled)
                {
                    _subscribedHealthController.TookDamage += HandleTookDamage;
                    _subscribedHealthController.Died += HandleDied;
                    _subscribedHealthController.Respawned += HandleRespawned;
                }
            }
        }

        private void UnsubscribeAll()
        {
            if (_subscribedAttack != null)
            {
                _subscribedAttack.AttackStarted -= HandleAttackStarted;
                _subscribedAttack = null;
            }

            if (_subscribedHealthController != null)
            {
                _subscribedHealthController.TookDamage -= HandleTookDamage;
                _subscribedHealthController.Died -= HandleDied;
                _subscribedHealthController.Respawned -= HandleRespawned;
                _subscribedHealthController = null;
            }
        }
    }
}
