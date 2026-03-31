using UnityEngine;
using RogueAction2D.CameraSystem;
using RogueAction2D.Combat;

namespace RogueAction2D.Player
{
    public sealed class PlayerEffects : MonoBehaviour
    {
        [SerializeField] private PlayerMover mover;
        [SerializeField] private PlayerAttack attack;
        [SerializeField] private PlayerChargedAttack chargedAttack;
        [SerializeField] private PlayerArrowShooter arrowShooter;
        [SerializeField] private PlayerParry parry;
        [SerializeField] private PlayerHealthController healthController;
        [SerializeField] private Transform effectAnchor;
        [SerializeField] private ParticleSystem jumpEffect;
        [SerializeField] private ParticleSystem landEffect;
        [SerializeField] private ParticleSystem dashEffect;
        [SerializeField] private ParticleSystem attackHitEffect;
        [SerializeField] private ParticleSystem hurtEffect;

        private PlayerMover _subscribedMover;
        private PlayerAttack _subscribedAttack;
        private PlayerChargedAttack _subscribedChargedAttack;
        private PlayerArrowShooter _subscribedArrowShooter;
        private PlayerParry _subscribedParry;
        private PlayerHealthController _subscribedHealthController;

        private void Update()
        {
            RefreshSubscriptions();
        }

        private void OnEnable()
        {
            RefreshSubscriptions();
        }

        private void OnDisable()
        {
            UnsubscribeAll();
        }

        private void HandleJumped()
        {
            Emit(jumpEffect, mover.FacingDirection.x);
            CameraFollow2D.Shake(0.05f);
        }

        private void HandleLanded()
        {
            Emit(landEffect, mover.FacingDirection.x);
            CameraFollow2D.Shake(Mathf.Lerp(0.06f, 0.16f, mover != null ? mover.LastLandingImpact : 0f));
        }

        private void HandleDashed()
        {
            Emit(dashEffect, mover.FacingDirection.x);
            CameraFollow2D.Shake(0.08f);
        }

        private void HandleAttackConnected(int _)
        {
            if (attackHitEffect == null)
            {
                return;
            }

            float comboScale = attack != null ? Mathf.Lerp(0.92f, 1.28f, (attack.CurrentComboStep - 1) / 2f) : 1f;
            attackHitEffect.transform.localScale = Vector3.one * comboScale;
            EmitAt(
                attackHitEffect,
                attack != null && attack.AttackPoint != null ? attack.AttackPoint.position : (effectAnchor != null ? effectAnchor.position : transform.position),
                attack != null && attack.IsAttackInProgress ? attack.AttackFacingSign : (mover != null ? mover.FacingDirection.x : 1f));
        }

        private void HandleChargeStarted()
        {
            ParticleSystem system = dashEffect != null ? dashEffect : attackHitEffect;
            if (system == null)
            {
                return;
            }

            system.transform.localScale = Vector3.one * 0.7f;
            EmitAt(
                system,
                attack != null && attack.AttackPoint != null ? attack.AttackPoint.position : (effectAnchor != null ? effectAnchor.position : transform.position),
                mover != null ? mover.FacingDirection.x : 1f);
        }

        private void HandleChargedAttackReleased()
        {
            ParticleSystem system = attackHitEffect != null ? attackHitEffect : dashEffect;
            if (system == null)
            {
                return;
            }

            float bonus = chargedAttack != null ? chargedAttack.ReleasePowerNormalized : 0f;
            system.transform.localScale = Vector3.one * Mathf.Lerp(1.1f, 1.65f, bonus);
            EmitAt(
                system,
                attack != null && attack.AttackPoint != null ? attack.AttackPoint.position : (effectAnchor != null ? effectAnchor.position : transform.position),
                chargedAttack != null ? chargedAttack.AttackFacingSign : (mover != null ? mover.FacingDirection.x : 1f));
            CameraFollow2D.Shake(Mathf.Lerp(0.08f, 0.15f, bonus));
        }

        private void HandleChargedAttackConnected(int _)
        {
            ParticleSystem system = attackHitEffect != null ? attackHitEffect : dashEffect;
            if (system == null)
            {
                return;
            }

            float bonus = chargedAttack != null ? chargedAttack.ReleasePowerNormalized : 0f;
            system.transform.localScale = Vector3.one * Mathf.Lerp(1.4f, 2f, bonus);
            EmitAt(
                system,
                attack != null && attack.AttackPoint != null ? attack.AttackPoint.position : (effectAnchor != null ? effectAnchor.position : transform.position),
                chargedAttack != null ? chargedAttack.AttackFacingSign : (mover != null ? mover.FacingDirection.x : 1f));
        }

        private void HandleArrowFired(Vector3 position, float direction)
        {
            ParticleSystem system = dashEffect != null ? dashEffect : attackHitEffect;
            if (system == null)
            {
                return;
            }

            system.transform.localScale = Vector3.one * 0.55f;
            EmitAt(system, position, direction);
        }

        private void HandleArrowConnected(Vector3 position, float direction)
        {
            ParticleSystem system = attackHitEffect != null ? attackHitEffect : dashEffect;
            if (system == null)
            {
                return;
            }

            system.transform.localScale = Vector3.one * 0.78f;
            EmitAt(system, position, direction);
        }

        private void HandleHealthChanged(int current, int max)
        {
            if (current >= max)
            {
                return;
            }

            EmitAt(hurtEffect, effectAnchor != null ? effectAnchor.position : transform.position, mover != null ? -mover.FacingDirection.x : -1f);
            CameraFollow2D.Shake(0.24f);
            HitStopController.Trigger(0.12f, 0.05f);
        }

        private void HandleParryStarted()
        {
            ParticleSystem system = dashEffect != null ? dashEffect : attackHitEffect;
            if (system == null)
            {
                return;
            }

            system.transform.localScale = Vector3.one * 0.52f;
            EmitAt(system, effectAnchor != null ? effectAnchor.position : transform.position, mover != null ? mover.FacingDirection.x : 1f);
        }

        private void HandleParrySucceeded()
        {
            ParticleSystem system = attackHitEffect != null ? attackHitEffect : dashEffect;
            if (system == null)
            {
                return;
            }

            Vector3 burstPosition = effectAnchor != null ? effectAnchor.position + new Vector3((mover != null ? mover.FacingDirection.x : 1f) * 0.55f, 0.08f, 0f) : transform.position;
            system.transform.localScale = Vector3.one * 1.15f;
            EmitAt(system, burstPosition, mover != null ? mover.FacingDirection.x : 1f);
        }

        private void HandleGuardBlocked()
        {
            ParticleSystem system = hurtEffect != null ? hurtEffect : dashEffect;
            if (system == null)
            {
                return;
            }

            system.transform.localScale = Vector3.one * 0.62f;
            EmitAt(system, effectAnchor != null ? effectAnchor.position : transform.position, mover != null ? mover.FacingDirection.x : 1f);
        }

        private void Emit(ParticleSystem system, float direction)
        {
            if (system == null)
            {
                return;
            }

            Transform anchor = effectAnchor != null ? effectAnchor : transform;
            system.transform.position = anchor.position;
            system.transform.rotation = Quaternion.Euler(0f, direction < 0f ? 180f : 0f, 0f);
            system.Play(true);
        }

        private void EmitAt(ParticleSystem system, Vector3 worldPosition, float direction)
        {
            if (system == null)
            {
                return;
            }

            system.transform.position = worldPosition;
            system.transform.rotation = Quaternion.Euler(0f, direction < 0f ? 180f : 0f, 0f);
            system.Play(true);
        }

        private void RefreshSubscriptions()
        {
            if (mover == null)
            {
                mover = GetComponent<PlayerMover>();
            }

            if (attack == null)
            {
                attack = GetComponent<PlayerAttack>();
            }

            if (chargedAttack == null)
            {
                chargedAttack = GetComponent<PlayerChargedAttack>();
            }

            if (arrowShooter == null)
            {
                arrowShooter = GetComponent<PlayerArrowShooter>();
            }

            if (parry == null)
            {
                parry = GetComponent<PlayerParry>();
            }

            if (healthController == null)
            {
                healthController = GetComponent<PlayerHealthController>();
            }

            if (_subscribedMover != mover)
            {
                if (_subscribedMover != null)
                {
                    _subscribedMover.Jumped -= HandleJumped;
                    _subscribedMover.Landed -= HandleLanded;
                    _subscribedMover.Dashed -= HandleDashed;
                }

                _subscribedMover = mover;
                if (_subscribedMover != null && isActiveAndEnabled)
                {
                    _subscribedMover.Jumped += HandleJumped;
                    _subscribedMover.Landed += HandleLanded;
                    _subscribedMover.Dashed += HandleDashed;
                }
            }

            if (_subscribedAttack != attack)
            {
                if (_subscribedAttack != null)
                {
                    _subscribedAttack.AttackConnected -= HandleAttackConnected;
                }

                _subscribedAttack = attack;
                if (_subscribedAttack != null && isActiveAndEnabled)
                {
                    _subscribedAttack.AttackConnected += HandleAttackConnected;
                }
            }

            if (_subscribedChargedAttack != chargedAttack)
            {
                if (_subscribedChargedAttack != null)
                {
                    _subscribedChargedAttack.ChargeStarted -= HandleChargeStarted;
                    _subscribedChargedAttack.ChargedAttackReleased -= HandleChargedAttackReleased;
                    _subscribedChargedAttack.ChargedAttackConnected -= HandleChargedAttackConnected;
                }

                _subscribedChargedAttack = chargedAttack;
                if (_subscribedChargedAttack != null && isActiveAndEnabled)
                {
                    _subscribedChargedAttack.ChargeStarted += HandleChargeStarted;
                    _subscribedChargedAttack.ChargedAttackReleased += HandleChargedAttackReleased;
                    _subscribedChargedAttack.ChargedAttackConnected += HandleChargedAttackConnected;
                }
            }

            if (_subscribedArrowShooter != arrowShooter)
            {
                if (_subscribedArrowShooter != null)
                {
                    _subscribedArrowShooter.ArrowFired -= HandleArrowFired;
                    _subscribedArrowShooter.ArrowConnected -= HandleArrowConnected;
                }

                _subscribedArrowShooter = arrowShooter;
                if (_subscribedArrowShooter != null && isActiveAndEnabled)
                {
                    _subscribedArrowShooter.ArrowFired += HandleArrowFired;
                    _subscribedArrowShooter.ArrowConnected += HandleArrowConnected;
                }
            }

            if (_subscribedHealthController != healthController)
            {
                if (_subscribedHealthController != null)
                {
                    _subscribedHealthController.HealthChanged -= HandleHealthChanged;
                }

                _subscribedHealthController = healthController;
                if (_subscribedHealthController != null && isActiveAndEnabled)
                {
                    _subscribedHealthController.HealthChanged += HandleHealthChanged;
                }
            }

            if (_subscribedParry != parry)
            {
                if (_subscribedParry != null)
                {
                    _subscribedParry.ParryStarted -= HandleParryStarted;
                    _subscribedParry.ParrySucceeded -= HandleParrySucceeded;
                    _subscribedParry.GuardBlocked -= HandleGuardBlocked;
                }

                _subscribedParry = parry;
                if (_subscribedParry != null && isActiveAndEnabled)
                {
                    _subscribedParry.ParryStarted += HandleParryStarted;
                    _subscribedParry.ParrySucceeded += HandleParrySucceeded;
                    _subscribedParry.GuardBlocked += HandleGuardBlocked;
                }
            }
        }

        private void UnsubscribeAll()
        {
            if (_subscribedMover != null)
            {
                _subscribedMover.Jumped -= HandleJumped;
                _subscribedMover.Landed -= HandleLanded;
                _subscribedMover.Dashed -= HandleDashed;
                _subscribedMover = null;
            }

            if (_subscribedAttack != null)
            {
                _subscribedAttack.AttackConnected -= HandleAttackConnected;
                _subscribedAttack = null;
            }

            if (_subscribedChargedAttack != null)
            {
                _subscribedChargedAttack.ChargeStarted -= HandleChargeStarted;
                _subscribedChargedAttack.ChargedAttackReleased -= HandleChargedAttackReleased;
                _subscribedChargedAttack.ChargedAttackConnected -= HandleChargedAttackConnected;
                _subscribedChargedAttack = null;
            }

            if (_subscribedArrowShooter != null)
            {
                _subscribedArrowShooter.ArrowFired -= HandleArrowFired;
                _subscribedArrowShooter.ArrowConnected -= HandleArrowConnected;
                _subscribedArrowShooter = null;
            }

            if (_subscribedHealthController != null)
            {
                _subscribedHealthController.HealthChanged -= HandleHealthChanged;
                _subscribedHealthController = null;
            }

            if (_subscribedParry != null)
            {
                _subscribedParry.ParryStarted -= HandleParryStarted;
                _subscribedParry.ParrySucceeded -= HandleParrySucceeded;
                _subscribedParry.GuardBlocked -= HandleGuardBlocked;
                _subscribedParry = null;
            }
        }
    }
}
