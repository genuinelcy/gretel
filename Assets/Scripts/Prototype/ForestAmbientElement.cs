using UnityEngine;

namespace RogueAction2D
{
    public class ForestAmbientElement : MonoBehaviour
    {
        [SerializeField] private Vector3 swayAmplitude = new(0.05f, 0.03f, 0f);
        [SerializeField] private float swayFrequency = 0.9f;
        [SerializeField] private Vector3 scaleAmplitude = new(0.03f, 0.03f, 0f);
        [SerializeField] private float scaleFrequency = 1.1f;
        [SerializeField] private bool pulseAlpha = false;
        [SerializeField] private float alphaAmplitude = 0.12f;
        [SerializeField] private float alphaFrequency = 1.6f;
        [SerializeField] private float phaseOffset = 0f;

        private Vector3 _originLocalPosition;
        private Vector3 _originLocalScale;
        private SpriteRenderer _spriteRenderer;
        private Color _baseColor;

        private void Awake()
        {
            CaptureOrigin();
        }

        private void OnEnable()
        {
            CaptureOrigin();
        }

        public void Configure(
            Vector3 sway,
            float swayHz,
            Vector3 scalePulse,
            float scaleHz,
            bool shouldPulseAlpha = false,
            float alphaPulseAmount = 0.12f,
            float alphaPulseHz = 1.6f,
            float phase = 0f)
        {
            swayAmplitude = sway;
            swayFrequency = swayHz;
            scaleAmplitude = scalePulse;
            scaleFrequency = scaleHz;
            pulseAlpha = shouldPulseAlpha;
            alphaAmplitude = alphaPulseAmount;
            alphaFrequency = alphaPulseHz;
            phaseOffset = phase;
            CaptureOrigin();
        }

        private void Update()
        {
            float time = Time.unscaledTime + phaseOffset;
            float swayX = Mathf.Sin(time * swayFrequency) * swayAmplitude.x;
            float swayY = Mathf.Cos(time * swayFrequency * 0.83f) * swayAmplitude.y;
            transform.localPosition = _originLocalPosition + new Vector3(swayX, swayY, 0f);

            float scalePulse = Mathf.Sin(time * scaleFrequency) * 0.5f + 0.5f;
            transform.localScale = new Vector3(
                _originLocalScale.x + scaleAmplitude.x * scalePulse,
                _originLocalScale.y + scaleAmplitude.y * scalePulse,
                _originLocalScale.z);

            if (pulseAlpha && _spriteRenderer != null)
            {
                float alphaPulse = Mathf.Sin(time * alphaFrequency) * 0.5f + 0.5f;
                Color color = _baseColor;
                color.a = Mathf.Clamp01(_baseColor.a - alphaAmplitude * 0.5f + alphaAmplitude * alphaPulse);
                _spriteRenderer.color = color;
            }
        }

        private void CaptureOrigin()
        {
            _originLocalPosition = transform.localPosition;
            _originLocalScale = transform.localScale;
            _spriteRenderer = GetComponent<SpriteRenderer>();
            if (_spriteRenderer != null)
            {
                _baseColor = _spriteRenderer.color;
            }
        }
    }
}
