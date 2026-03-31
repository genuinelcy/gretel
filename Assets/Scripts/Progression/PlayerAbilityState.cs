using UnityEngine;

namespace RogueAction2D.Progression
{
    public enum PlayerAbility
    {
        Dash,
        WallJump,
        DoubleJump,
        ThreadArrow,
        ChargedThrust,
        AerialThrust,
    }

    public sealed class PlayerAbilityState : MonoBehaviour
    {
        [System.Serializable]
        public struct AbilitySnapshot
        {
            public bool dashUnlocked;
            public bool wallJumpUnlocked;
            public bool doubleJumpUnlocked;
            public bool threadArrowUnlocked;
            public bool chargedThrustUnlocked;
            public bool aerialThrustUnlocked;
        }

        [Header("Core Movement")]
        [SerializeField] private bool dashUnlocked = true;
        [SerializeField] private bool wallJumpUnlocked = true;
        [SerializeField] private bool doubleJumpUnlocked = true;

        [Header("Combat")]
        [SerializeField] private bool threadArrowUnlocked = true;
        [SerializeField] private bool chargedThrustUnlocked = true;
        [SerializeField] private bool aerialThrustUnlocked;

        public bool IsUnlocked(PlayerAbility ability)
        {
            return ability switch
            {
                PlayerAbility.Dash => dashUnlocked,
                PlayerAbility.WallJump => wallJumpUnlocked,
                PlayerAbility.DoubleJump => doubleJumpUnlocked,
                PlayerAbility.ThreadArrow => threadArrowUnlocked,
                PlayerAbility.ChargedThrust => chargedThrustUnlocked,
                PlayerAbility.AerialThrust => aerialThrustUnlocked,
                _ => false,
            };
        }

        public void SetUnlocked(PlayerAbility ability, bool value)
        {
            switch (ability)
            {
                case PlayerAbility.Dash:
                    dashUnlocked = value;
                    break;
                case PlayerAbility.WallJump:
                    wallJumpUnlocked = value;
                    break;
                case PlayerAbility.DoubleJump:
                    doubleJumpUnlocked = value;
                    break;
                case PlayerAbility.ThreadArrow:
                    threadArrowUnlocked = value;
                    break;
                case PlayerAbility.ChargedThrust:
                    chargedThrustUnlocked = value;
                    break;
                case PlayerAbility.AerialThrust:
                    aerialThrustUnlocked = value;
                    break;
            }
        }

        public AbilitySnapshot Capture()
        {
            return new AbilitySnapshot
            {
                dashUnlocked = dashUnlocked,
                wallJumpUnlocked = wallJumpUnlocked,
                doubleJumpUnlocked = doubleJumpUnlocked,
                threadArrowUnlocked = threadArrowUnlocked,
                chargedThrustUnlocked = chargedThrustUnlocked,
                aerialThrustUnlocked = aerialThrustUnlocked,
            };
        }

        public void Apply(AbilitySnapshot snapshot)
        {
            dashUnlocked = snapshot.dashUnlocked;
            wallJumpUnlocked = snapshot.wallJumpUnlocked;
            doubleJumpUnlocked = snapshot.doubleJumpUnlocked;
            threadArrowUnlocked = snapshot.threadArrowUnlocked;
            chargedThrustUnlocked = snapshot.chargedThrustUnlocked;
            aerialThrustUnlocked = snapshot.aerialThrustUnlocked;
        }
    }
}
