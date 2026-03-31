using UnityEngine;

namespace RogueAction2D.Player
{
    public sealed class PlayerCombatPivot : MonoBehaviour
    {
        [SerializeField] private PlayerMover mover;
        [SerializeField] private PlayerAttack attack;
        [SerializeField] private PlayerChargedAttack chargedAttack;
        [SerializeField] private Transform attackPivot;
        [SerializeField] private float pivotDistance = 0.98f;
        [SerializeField] private float attackForwardReach = 0.54f;
        [SerializeField] private float attackVerticalLift = 0.02f;
        [SerializeField] private float pivotLerpSpeed = 24f;

        private void Reset()
        {
            mover = GetComponent<PlayerMover>();
            attack = GetComponent<PlayerAttack>();
            chargedAttack = GetComponent<PlayerChargedAttack>();
        }

        private void LateUpdate()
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

            if (mover == null || attackPivot == null)
            {
                return;
            }

            float facingSign = mover.FacingDirection.x;
            bool useChargedPose = chargedAttack != null && chargedAttack.IsPoseActive && (attack == null || !attack.IsAttackInProgress);
            if (attack != null && attack.IsAttackInProgress && Mathf.Abs(attack.AttackFacingSign) > 0.01f)
            {
                facingSign = attack.AttackFacingSign;
            }
            else if (useChargedPose && Mathf.Abs(chargedAttack.AttackFacingSign) > 0.01f)
            {
                facingSign = chargedAttack.AttackFacingSign;
            }

            if (Mathf.Abs(facingSign) < 0.01f)
            {
                facingSign = 1f;
            }

            float thrust = useChargedPose
                ? chargedAttack.PoseForwardAmount
                : attack != null ? attack.AttackThrustAmount : 0f;
            float forwardReach = useChargedPose
                ? chargedAttack.CurrentForwardReach
                : attack != null ? attack.CurrentForwardReach : attackForwardReach;
            float comboLift = useChargedPose
                ? 0.03f * Mathf.Clamp01(chargedAttack.PoseForwardAmount)
                : attack != null ? (attack.CurrentComboStep - 1) * 0.012f : 0f;
            float comboReachBoost = !useChargedPose && attack != null
                ? (attack.CurrentComboStep - 1) * 0.04f
                : 0f;
            Vector3 targetPosition = new(
                facingSign * (pivotDistance + comboReachBoost + (forwardReach * thrust)),
                (attackVerticalLift + comboLift) * thrust,
                0f);

            float dynamicLerpSpeed = pivotLerpSpeed;
            if (useChargedPose)
            {
                dynamicLerpSpeed += chargedAttack.IsAttackInProgress ? 18f : 8f;
            }
            else if (attack != null && attack.IsAttackInProgress)
            {
                dynamicLerpSpeed += 10f + ((attack.CurrentComboStep - 1) * 6f);
            }

            attackPivot.localPosition = Vector3.Lerp(attackPivot.localPosition, targetPosition, Time.deltaTime * dynamicLerpSpeed);
        }
    }
}
