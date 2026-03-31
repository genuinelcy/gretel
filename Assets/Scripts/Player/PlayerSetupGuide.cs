using UnityEngine;

namespace RogueAction2D.Player
{
    public sealed class PlayerSetupGuide : MonoBehaviour
    {
        [TextArea(6, 12)]
        [SerializeField]
        private string notes =
            "Player setup checklist:\n" +
            "1. Add Rigidbody2D and Collider2D.\n" +
            "2. Add PlayerMover, PlayerAttack, PlayerCombatPivot.\n" +
            "3. Create a child named GroundCheck and assign it to PlayerMover.\n" +
            "4. Create a child named AttackPivot and assign it.\n" +
            "5. Create a child under AttackPivot for the hit point and assign it to PlayerAttack.\n" +
            "6. Add BoxCollider2D platforms for jump testing.";
    }
}
