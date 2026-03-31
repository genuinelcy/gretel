using UnityEngine;

namespace RogueAction2D.Player
{
    public sealed class PlayerAttackTelegraph : MonoBehaviour
    {
        [SerializeField] private PlayerAttack attack;
        [SerializeField] private PlayerChargedAttack chargedAttack;
        [SerializeField] private Transform attackPoint;
        [SerializeField] private SpriteRenderer telegraphRenderer;
        [SerializeField] private float flashDuration = 0.08f;

        private float _startedAt = -999f;
        private PlayerAttack _subscribedAttack;

        private void OnEnable()
        {
            RefreshSubscription();
        }

        private void OnDisable()
        {
            if (_subscribedAttack != null)
            {
                _subscribedAttack.AttackStarted -= HandleAttackStarted;
                _subscribedAttack = null;
            }
        }

        private void Update()
        {
            RefreshSubscription();

            if (telegraphRenderer == null)
            {
                return;
            }

            if (chargedAttack == null)
            {
                chargedAttack = GetComponent<PlayerChargedAttack>();
            }

            if (attackPoint != null)
            {
                telegraphRenderer.transform.position = attackPoint.position;
            }

            bool showChargedTelegraph = chargedAttack != null && chargedAttack.IsPoseActive && (attack == null || !attack.IsAttackInProgress);

            if (showChargedTelegraph)
            {
                float pose = Mathf.Clamp01(chargedAttack.PoseForwardAmount);
                float chargeBonus = chargedAttack.IsCharging ? chargedAttack.ChargePowerNormalized : chargedAttack.ReleasePowerNormalized;
                Vector2 boxSize = chargedAttack.HitBoxSize;
                telegraphRenderer.size = new Vector2(
                    Mathf.Lerp(boxSize.x * 0.38f, boxSize.x * (1.02f + (chargeBonus * 0.12f)), pose),
                    Mathf.Lerp(boxSize.y * 0.62f, boxSize.y * (1f + (chargeBonus * 0.08f)), pose));
            }
            else if (attack != null)
            {
                float thrust = attack.AttackThrustAmount;
                Vector2 boxSize = attack.AttackBoxSize;
                float comboWidthBoost = 1f + ((attack.CurrentComboStep - 1) * 0.14f);
                telegraphRenderer.size = new Vector2(
                    Mathf.Lerp(boxSize.x * 0.28f, boxSize.x * comboWidthBoost, thrust),
                    Mathf.Lerp(boxSize.y * 0.72f, boxSize.y * (1f + ((attack.CurrentComboStep - 1) * 0.06f)), Mathf.Clamp01(thrust * 1.15f)));
            }

            Vector3 right = attackPoint != null ? attackPoint.right : transform.right;
            if (showChargedTelegraph)
            {
                right = new Vector3(Mathf.Sign(chargedAttack.AttackFacingSign), 0f, 0f);
            }
            else if (attack != null && attack.IsAttackInProgress)
            {
                right = new Vector3(Mathf.Sign(attack.AttackFacingSign), 0f, 0f);
            }

            telegraphRenderer.transform.right = right;

            float elapsed = Time.time - _startedAt;
            float alpha = elapsed >= 0f && elapsed <= flashDuration
                ? 1f - (elapsed / flashDuration)
                : 0f;
            if (showChargedTelegraph)
            {
                float pulse = chargedAttack.IsCharging && chargedAttack.IsFullyCharged
                    ? (Mathf.Sin(Time.time * 18f) * 0.08f)
                    : 0f;
                float chargeGlow = chargedAttack.IsCharging
                    ? Mathf.Lerp(0.18f, 0.52f + (chargedAttack.ChargePowerNormalized * 0.2f), chargedAttack.ChargeProgressNormalized) + pulse
                    : Mathf.Lerp(0.62f + (chargedAttack.ReleasePowerNormalized * 0.16f), 0.22f, chargedAttack.PoseForwardAmount);
                alpha = Mathf.Max(alpha, chargeGlow);
            }
            else if (attack != null && attack.IsAttackInProgress)
            {
                float windupGlow = Mathf.Lerp(0.1f, 0.34f, 1f - attack.AttackThrustAmount);
                float comboBoost = 1f + ((attack.CurrentComboStep - 1) * 0.2f);
                alpha = Mathf.Max(alpha, windupGlow * comboBoost);
            }

            Color color = telegraphRenderer.color;
            if (showChargedTelegraph)
            {
                color.r = 1f;
                color.g = 0.68f;
                color.b = 0.46f;
            }
            else if (attack != null && attack.CurrentComboStep >= 3)
            {
                color.r = 1f;
                color.g = 0.78f;
                color.b = 0.62f;
            }
            else if (attack != null && attack.CurrentComboStep == 2)
            {
                color.r = 0.98f;
                color.g = 0.9f;
                color.b = 0.74f;
            }
            else
            {
                color.r = 0.9f;
                color.g = 0.92f;
                color.b = 0.98f;
            }

            color.a = alpha * 0.82f;
            telegraphRenderer.color = color;
            telegraphRenderer.enabled = color.a > 0.001f;
        }

        public void Configure(PlayerAttack sourceAttack, Transform sourceAttackPoint, SpriteRenderer renderer)
        {
            attack = sourceAttack;
            attackPoint = sourceAttackPoint;
            telegraphRenderer = renderer;
            RefreshSubscription();
        }

        private void HandleAttackStarted()
        {
            _startedAt = Time.time;
        }

        private void RefreshSubscription()
        {
            if (_subscribedAttack == attack)
            {
                return;
            }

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
    }
}
