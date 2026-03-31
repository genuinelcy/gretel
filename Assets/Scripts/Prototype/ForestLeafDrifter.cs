using UnityEngine;

namespace RogueAction2D
{
    public class ForestLeafDrifter : MonoBehaviour
    {
        [SerializeField] private Vector2 boundsMin = new(-14f, -2f);
        [SerializeField] private Vector2 boundsMax = new(36f, 9f);
        [SerializeField] private Vector2 driftVelocity = new(-0.18f, -0.32f);
        [SerializeField] private float bobAmplitude = 0.12f;
        [SerializeField] private float bobFrequency = 1.1f;
        [SerializeField] private float rotationSpeed = 24f;
        [SerializeField] private float phaseOffset = 0f;

        private Vector3 _origin;

        private void OnEnable()
        {
            _origin = transform.localPosition;
        }

        public void Configure(
            Vector2 min,
            Vector2 max,
            Vector2 velocity,
            float bobAmp,
            float bobHz,
            float rotateSpeed,
            float phase)
        {
            boundsMin = min;
            boundsMax = max;
            driftVelocity = velocity;
            bobAmplitude = bobAmp;
            bobFrequency = bobHz;
            rotationSpeed = rotateSpeed;
            phaseOffset = phase;
            _origin = transform.localPosition;
        }

        private void Update()
        {
            _origin += (Vector3)(driftVelocity * Time.unscaledDeltaTime);
            if (_origin.y < boundsMin.y)
            {
                float resetX = Mathf.Lerp(boundsMin.x, boundsMax.x, Mathf.Repeat(phaseOffset * 0.37f + Time.unscaledTime * 0.017f, 1f));
                _origin = new Vector3(resetX, boundsMax.y, _origin.z);
            }

            if (_origin.x < boundsMin.x - 1f)
            {
                _origin.x = boundsMax.x + 1f;
            }

            float time = Time.unscaledTime + phaseOffset;
            float bobX = Mathf.Sin(time * bobFrequency) * bobAmplitude;
            float bobY = Mathf.Cos(time * bobFrequency * 0.72f) * bobAmplitude * 0.42f;
            transform.localPosition = _origin + new Vector3(bobX, bobY, 0f);
            transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(time * 0.8f) * rotationSpeed);
        }
    }
}
