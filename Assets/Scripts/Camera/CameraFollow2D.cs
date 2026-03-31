using UnityEngine;
using RogueAction2D.Player;

namespace RogueAction2D.CameraSystem
{
    public sealed class CameraFollow2D : MonoBehaviour
    {
        private static CameraFollow2D _instance;

        [SerializeField] private Transform target;
        [SerializeField] private Rigidbody2D targetBody;
        [SerializeField] private PlayerMover targetMover;
        [SerializeField] private Vector3 offset = new(0f, 1f, -10f);
        [SerializeField] private float smoothTime = 0.18f;
        [SerializeField] private float horizontalLookAhead = 1.1f;
        [SerializeField] private float verticalLookAhead = 0.28f;
        [SerializeField] private float fallingLookAhead = 0.85f;
        [SerializeField] private float lookAheadLerp = 5f;
        [SerializeField] private float shakeDamping = 14f;

        private Vector3 _velocity;
        private Vector3 _shakeOffset;
        private Vector3 _lookAheadOffset;
        private float _shakeStrength;
        private float _shakeSeed;

        private void Awake()
        {
            _instance = this;
            _shakeSeed = Random.Range(0f, 1000f);
        }

        private void Update()
        {
            if (target != null && targetBody == null)
            {
                targetBody = target.GetComponent<Rigidbody2D>();
            }

            if (target != null && targetMover == null)
            {
                targetMover = target.GetComponent<PlayerMover>();
            }
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            UpdateLookAhead();
            Vector3 desiredPosition = target.position + offset + _lookAheadOffset;
            UpdateShake();
            transform.position = Vector3.SmoothDamp(transform.position, desiredPosition + _shakeOffset, ref _velocity, smoothTime);
        }

        public static void Shake(float strength)
        {
            if (_instance == null)
            {
                return;
            }

            _instance._shakeStrength = Mathf.Max(_instance._shakeStrength, strength);
        }

        private void UpdateShake()
        {
            if (_shakeStrength <= 0.001f)
            {
                _shakeOffset = Vector3.zero;
                _shakeStrength = 0f;
                return;
            }

            float time = Time.unscaledTime * 24f;
            float x = Mathf.PerlinNoise(_shakeSeed, time) * 2f - 1f;
            float y = Mathf.PerlinNoise(_shakeSeed + 73.21f, time) * 2f - 1f;
            _shakeOffset = new Vector3(x, y, 0f) * _shakeStrength;
            _shakeStrength = Mathf.MoveTowards(_shakeStrength, 0f, Time.deltaTime * shakeDamping);
        }

        private void UpdateLookAhead()
        {
            Vector3 targetOffset = Vector3.zero;
            if (targetBody != null)
            {
                float horizontal = Mathf.Clamp(targetBody.velocity.x / 8.5f, -1f, 1f);
                float upward = Mathf.Clamp(targetBody.velocity.y / 12f, -1f, 1f);
                if (Mathf.Abs(horizontal) < 0.08f && targetMover != null)
                {
                    horizontal = targetMover.FacingDirection.x * 0.3f;
                }

                targetOffset.x = horizontal * horizontalLookAhead;
                targetOffset.y = upward > 0f
                    ? upward * verticalLookAhead
                    : upward * fallingLookAhead;
            }

            _lookAheadOffset = Vector3.Lerp(_lookAheadOffset, targetOffset, Time.deltaTime * lookAheadLerp);
        }
    }
}
