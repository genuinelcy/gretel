using UnityEngine;

namespace RogueAction2D.Combat
{
    public interface IParryableProjectile
    {
        bool CanBeParried { get; }
        void Parry(Transform newOwnerRoot, Vector2 direction, float speedMultiplier, int damageBonus);
    }
}
