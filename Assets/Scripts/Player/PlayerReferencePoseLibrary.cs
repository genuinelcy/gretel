using UnityEngine;

namespace RogueAction2D.Player
{
    [CreateAssetMenu(fileName = "PlayerReferencePoseLibrary", menuName = "RogueAction2D/Player Reference Pose Library")]
    public sealed class PlayerReferencePoseLibrary : ScriptableObject
    {
        [System.Serializable]
        public struct PoseDefinition
        {
            public Sprite sprite;
            public Vector3 localPosition;
            public Vector3 localScale;

            public Sprite Sprite => sprite;
            public Vector3 LocalPosition => localPosition;
            public Vector3 LocalScale => localScale;
        }

        [SerializeField] private PoseDefinition idle;
        [SerializeField] private PoseDefinition run;
        [SerializeField] private PoseDefinition jump;
        [SerializeField] private PoseDefinition fall;
        [SerializeField] private PoseDefinition attack;
        [SerializeField] private PoseDefinition hurt;
        [SerializeField] private PoseDefinition dead;

        public bool HasAnySprites =>
            idle.sprite != null ||
            run.sprite != null ||
            jump.sprite != null ||
            fall.sprite != null ||
            attack.sprite != null ||
            hurt.sprite != null ||
            dead.sprite != null;

        public PoseDefinition GetPose(PlayerAnimationState state)
        {
            PoseDefinition fallback = idle;
            return state switch
            {
                PlayerAnimationState.Run => run.sprite != null ? run : fallback,
                PlayerAnimationState.Jump => jump.sprite != null ? jump : fallback,
                PlayerAnimationState.Fall => fall.sprite != null ? fall : fallback,
                PlayerAnimationState.Attack => attack.sprite != null ? attack : fallback,
                PlayerAnimationState.Hurt => hurt.sprite != null ? hurt : fallback,
                PlayerAnimationState.Dead => dead.sprite != null ? dead : fallback,
                _ => fallback,
            };
        }

        public void AssignFallback(Sprite sprite, Vector3 localPosition, Vector3 localScale)
        {
            if (sprite == null)
            {
                return;
            }

            ApplyFallback(ref idle, sprite, localPosition, localScale);
            ApplyFallback(ref run, sprite, localPosition, localScale);
            ApplyFallback(ref jump, sprite, localPosition, localScale);
            ApplyFallback(ref fall, sprite, localPosition, localScale);
            ApplyFallback(ref attack, sprite, localPosition, localScale);
            ApplyFallback(ref hurt, sprite, localPosition, localScale);
            ApplyFallback(ref dead, sprite, localPosition, localScale);
        }

        private static void ApplyFallback(ref PoseDefinition pose, Sprite sprite, Vector3 localPosition, Vector3 localScale)
        {
            if (pose.sprite != null)
            {
                return;
            }

            pose.sprite = sprite;
            pose.localPosition = localPosition;
            pose.localScale = localScale;
        }
    }
}
