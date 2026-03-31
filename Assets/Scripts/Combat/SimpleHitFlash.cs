using System.Collections;
using UnityEngine;

namespace RogueAction2D.Combat
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class SimpleHitFlash : MonoBehaviour
    {
        [SerializeField] private Health health;
        [SerializeField] private Color flashColor = new(1f, 0.35f, 0.35f, 1f);
        [SerializeField] private float flashDuration = 0.08f;

        private SpriteRenderer _spriteRenderer;
        private Color _originalColor;
        private Coroutine _flashRoutine;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _originalColor = _spriteRenderer.color;
        }

        private void OnEnable()
        {
            if (health != null)
            {
                health.Damaged += HandleDamaged;
            }
        }

        private void OnDisable()
        {
            if (health != null)
            {
                health.Damaged -= HandleDamaged;
            }
        }

        private void HandleDamaged(int _, int __)
        {
            if (_flashRoutine != null)
            {
                StopCoroutine(_flashRoutine);
            }

            _flashRoutine = StartCoroutine(FlashRoutine());
        }

        private IEnumerator FlashRoutine()
        {
            _spriteRenderer.color = flashColor;
            yield return new WaitForSeconds(flashDuration);
            _spriteRenderer.color = _originalColor;
            _flashRoutine = null;
        }
    }
}
