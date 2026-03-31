using UnityEngine;

namespace RogueAction2D.Items
{
    public sealed class ChapterOneItemPickupBurst : MonoBehaviour
    {
        private const float Lifetime = 0.58f;

        private float _dieAt;
        private SpriteRenderer _ringRenderer;
        private SpriteRenderer _glowRenderer;
        private static Sprite _squareSprite;

        public void Configure(Color accent)
        {
            _dieAt = Time.time + Lifetime;

            _glowRenderer = CreatePart("Glow", new Vector3(0f, 0f, 0f), new Vector3(0.4f, 0.4f, 1f), new Color(accent.r, accent.g, accent.b, 0.28f), 18);
            _ringRenderer = CreatePart("Ring", new Vector3(0f, 0f, 0f), new Vector3(0.12f, 0.12f, 1f), new Color(Color.Lerp(accent, Color.white, 0.2f).r, Color.Lerp(accent, Color.white, 0.2f).g, Color.Lerp(accent, Color.white, 0.2f).b, 0.96f), 19);
        }

        private void Update()
        {
            float progress = Mathf.Clamp01(1f - ((_dieAt - Time.time) / Lifetime));
            if (Time.time >= _dieAt)
            {
                Destroy(gameObject);
                return;
            }

            if (_glowRenderer != null)
            {
                _glowRenderer.transform.localScale = Vector3.Lerp(new Vector3(0.4f, 0.4f, 1f), new Vector3(1.2f, 1.2f, 1f), progress);
                Color glow = _glowRenderer.color;
                glow.a = Mathf.Lerp(0.34f, 0f, progress);
                _glowRenderer.color = glow;
            }

            if (_ringRenderer != null)
            {
                _ringRenderer.transform.localScale = Vector3.Lerp(new Vector3(0.12f, 0.12f, 1f), new Vector3(0.78f, 0.78f, 1f), progress);
                Color ring = _ringRenderer.color;
                ring.a = Mathf.Lerp(0.98f, 0f, progress);
                _ringRenderer.color = ring;
            }
        }

        private SpriteRenderer CreatePart(string name, Vector3 localPosition, Vector3 localScale, Color color, int sortingOrder)
        {
            GameObject go = new(name);
            go.transform.SetParent(transform);
            go.transform.localPosition = localPosition;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = localScale;

            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = GetSquareSprite();
            renderer.color = color;
            renderer.sortingOrder = sortingOrder;
            return renderer;
        }

        private static Sprite GetSquareSprite()
        {
            if (_squareSprite != null)
            {
                return _squareSprite;
            }

            Texture2D texture = new(16, 16, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[16 * 16];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = Color.white;
            }

            texture.SetPixels(pixels);
            texture.Apply();
            _squareSprite = Sprite.Create(texture, new Rect(0f, 0f, 16f, 16f), new Vector2(0.5f, 0.5f), 16f);
            return _squareSprite;
        }
    }
}
