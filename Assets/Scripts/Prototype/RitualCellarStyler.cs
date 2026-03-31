using UnityEngine;

namespace RogueAction2D.Prototype
{
    public static class RitualCellarStyler
    {
        private static Sprite _sharedSquareSprite;

        public static void EnsureCellarBackdrop()
        {
            GameObject root = GameObject.Find("Ritual Cellar Backdrop");
            if (root == null)
            {
                root = new GameObject("Ritual Cellar Backdrop");
            }

            EnsurePanel(root.transform, "Back Wall", new Vector3(28.4f, 2.2f, 0f), new Vector2(90f, 18f), new Color(0.05f, 0.04f, 0.06f, 1f), -30);
            EnsurePanel(root.transform, "Soot Gradient", new Vector3(28.4f, 4.5f, 0f), new Vector2(90f, 13f), new Color(0.26f, 0.1f, 0.08f, 0.12f), -29);
            EnsurePanel(root.transform, "Ash Fog", new Vector3(31.8f, -1.1f, 0f), new Vector2(86f, 3.2f), new Color(0.2f, 0.08f, 0.08f, 0.12f), -24);
            EnsurePanel(root.transform, "Ceiling Void", new Vector3(28.4f, 8.8f, 0f), new Vector2(90f, 3.4f), new Color(0.02f, 0.02f, 0.03f, 0.58f), -24);
            EnsurePanel(root.transform, "Ritual Glow", new Vector3(58.8f, 4.1f, 0f), new Vector2(15f, 5.2f), new Color(0.9f, 0.18f, 0.12f, 0.08f), -22);
            EnsurePanel(root.transform, "Sacrificial Haze", new Vector3(66.6f, 5.8f, 0f), new Vector2(8.5f, 3.4f), new Color(1f, 0.54f, 0.24f, 0.06f), -22);
            EnsurePanel(root.transform, "Deep Pit Shade", new Vector3(42.4f, -3.8f, 0f), new Vector2(90f, 3.2f), new Color(0f, 0f, 0f, 0.56f), -23);

            EnsureBeam(root.transform, "Ceiling Beam A", new Vector3(-1.8f, 7.95f, 0f), new Vector2(11f, 0.36f), -21);
            EnsureBeam(root.transform, "Ceiling Beam B", new Vector3(16.4f, 8.2f, 0f), new Vector2(12.8f, 0.38f), -21);
            EnsureBeam(root.transform, "Ceiling Beam C", new Vector3(36.2f, 7.7f, 0f), new Vector2(13.4f, 0.36f), -21);
            EnsureBeam(root.transform, "Ceiling Beam D", new Vector3(56.5f, 8.35f, 0f), new Vector2(12.2f, 0.38f), -21);
            EnsureBeam(root.transform, "Ceiling Beam E", new Vector3(70.4f, 7.85f, 0f), new Vector2(9.2f, 0.34f), -21);
        }

        public static void ApplyCellarTerrain(GameObject target, bool isWall)
        {
            if (target == null || !target.TryGetComponent(out SpriteRenderer renderer))
            {
                return;
            }

            Vector2 size = renderer.drawMode == SpriteDrawMode.Sliced ? renderer.size : renderer.bounds.size;
            renderer.color = isWall
                ? new Color(0.14f, 0.1f, 0.1f, 1f)
                : new Color(0.21f, 0.14f, 0.13f, 1f);

            EnsureTerrainPart(target.transform, "FaceShadow", new Vector3(0f, -size.y * 0.08f, 0f), new Vector2(size.x * 0.98f, Mathf.Max(0.14f, size.y * 0.78f)), new Color(0.08f, 0.05f, 0.06f, 0.44f), renderer.sortingOrder + 1);
            EnsureTerrainPart(target.transform, "TopLip", new Vector3(0f, size.y * 0.5f - 0.08f, 0f), new Vector2(size.x * 0.98f, 0.12f), new Color(0.4f, 0.32f, 0.14f, 0.92f), renderer.sortingOrder + 2);
            EnsureTerrainPart(target.transform, "SigilDust", new Vector3(0f, size.y * 0.5f - 0.01f, 0f), new Vector2(size.x * 0.6f, 0.06f), new Color(0.84f, 0.26f, 0.18f, 0.12f), renderer.sortingOrder + 3);

            if (isWall)
            {
                EnsureTerrainPart(target.transform, "WallRune", new Vector3(0.04f, 0.18f, 0f), new Vector2(Mathf.Max(0.18f, size.x * 0.44f), size.y * 0.52f), new Color(0.44f, 0.16f, 0.16f, 0.14f), renderer.sortingOrder + 2);
            }
            else
            {
                EnsureTerrainPart(target.transform, "Undershadow", new Vector3(0f, -(size.y * 0.5f) + 0.03f, 0f), new Vector2(size.x * 0.94f, 0.08f), new Color(0.03f, 0.02f, 0.03f, 0.58f), renderer.sortingOrder + 1);
            }
        }

        public static void EnsureCellarSetpieces()
        {
            GameObject root = GameObject.Find("Ritual Cellar Setpieces");
            if (root == null)
            {
                root = new GameObject("Ritual Cellar Setpieces");
            }

            EnsurePanel(root.transform, "Chain Column A", new Vector3(12.2f, 3.8f, 0f), new Vector2(0.12f, 5.4f), new Color(0.22f, 0.18f, 0.18f, 0.88f), -9);
            EnsurePanel(root.transform, "Chain Column B", new Vector3(34.8f, 4.2f, 0f), new Vector2(0.12f, 6.2f), new Color(0.22f, 0.18f, 0.18f, 0.9f), -9);
            EnsurePanel(root.transform, "Chain Column C", new Vector3(55.6f, 5.6f, 0f), new Vector2(0.12f, 7.2f), new Color(0.22f, 0.18f, 0.18f, 0.9f), -9);
            EnsurePanel(root.transform, "Chain Column D", new Vector3(69.4f, 6.2f, 0f), new Vector2(0.12f, 6.6f), new Color(0.22f, 0.18f, 0.18f, 0.9f), -9);

            EnsurePanel(root.transform, "Ash Altar", new Vector3(45.2f, -1.52f, 0f), new Vector2(3.8f, 0.42f), new Color(0.24f, 0.14f, 0.12f, 0.94f), -8, -2f);
            EnsurePanel(root.transform, "Ash Bowl", new Vector3(45.3f, -1.18f, 0f), new Vector2(0.64f, 0.22f), new Color(0.54f, 0.3f, 0.22f, 0.76f), -7);
            EnsurePanel(root.transform, "Ash Ember", new Vector3(45.32f, -1.1f, 0f), new Vector2(0.22f, 0.1f), new Color(1f, 0.58f, 0.28f, 0.62f), -6);

            EnsurePanel(root.transform, "Ritual Ring", new Vector3(59.6f, -1.96f, 0f), new Vector2(7.4f, 0.14f), new Color(0.86f, 0.18f, 0.16f, 0.22f), -7);
            EnsurePanel(root.transform, "Ritual Mark A", new Vector3(57.2f, -1.74f, 0f), new Vector2(0.56f, 0.08f), new Color(0.96f, 0.62f, 0.24f, 0.28f), -6, 18f);
            EnsurePanel(root.transform, "Ritual Mark B", new Vector3(59.6f, -1.64f, 0f), new Vector2(0.74f, 0.08f), new Color(0.96f, 0.62f, 0.24f, 0.3f), -6);
            EnsurePanel(root.transform, "Ritual Mark C", new Vector3(61.8f, -1.74f, 0f), new Vector2(0.56f, 0.08f), new Color(0.96f, 0.62f, 0.24f, 0.28f), -6, -18f);

            EnsurePanel(root.transform, "Candle A", new Vector3(56.9f, -1.36f, 0f), new Vector2(0.12f, 0.4f), new Color(0.94f, 0.84f, 0.66f, 0.92f), -6);
            EnsurePanel(root.transform, "Flame A", new Vector3(56.9f, -1.05f, 0f), new Vector2(0.1f, 0.14f), new Color(1f, 0.72f, 0.32f, 0.72f), -5);
            EnsurePanel(root.transform, "Candle B", new Vector3(62.1f, -1.38f, 0f), new Vector2(0.12f, 0.4f), new Color(0.94f, 0.84f, 0.66f, 0.92f), -6);
            EnsurePanel(root.transform, "Flame B", new Vector3(62.1f, -1.07f, 0f), new Vector2(0.1f, 0.14f), new Color(1f, 0.72f, 0.32f, 0.72f), -5);

            EnsurePanel(root.transform, "Red Stair", new Vector3(73.2f, -0.9f, 0f), new Vector2(2.4f, 1.4f), new Color(0.18f, 0.08f, 0.08f, 0.94f), -8, -6f);
            EnsurePanel(root.transform, "Red Stair Glow", new Vector3(73.3f, -0.64f, 0f), new Vector2(2.9f, 1.8f), new Color(0.92f, 0.26f, 0.18f, 0.12f), -7);
            EnsurePanel(root.transform, "Door Sigil", new Vector3(73.2f, 0.02f, 0f), new Vector2(0.86f, 0.2f), new Color(1f, 0.62f, 0.34f, 0.34f), -6);
        }

        private static void EnsureBeam(Transform parent, string name, Vector3 position, Vector2 size, int sortingOrder)
        {
            EnsurePanel(parent, name, position, size, new Color(0.08f, 0.06f, 0.06f, 0.9f), sortingOrder, 1.5f);
        }

        private static SpriteRenderer EnsureTerrainPart(Transform parent, string name, Vector3 localPosition, Vector2 size, Color color, int sortingOrder)
        {
            Transform part = parent.Find(name);
            GameObject root = part != null ? part.gameObject : new GameObject(name);
            if (part == null)
            {
                root.transform.SetParent(parent);
            }

            root.transform.localPosition = localPosition;
            root.transform.localRotation = Quaternion.identity;
            root.transform.localScale = Vector3.one;

            SpriteRenderer renderer = root.GetComponent<SpriteRenderer>();
            if (renderer == null)
            {
                renderer = root.AddComponent<SpriteRenderer>();
            }

            renderer.sprite = GetSquareSprite();
            renderer.drawMode = SpriteDrawMode.Sliced;
            renderer.size = size;
            renderer.color = color;
            renderer.sortingOrder = sortingOrder;
            return renderer;
        }

        private static SpriteRenderer EnsurePanel(Transform parent, string name, Vector3 position, Vector2 size, Color color, int sortingOrder, float rotationZ = 0f)
        {
            Transform child = parent.Find(name);
            GameObject root = child != null ? child.gameObject : new GameObject(name);
            if (child == null)
            {
                root.transform.SetParent(parent);
            }

            root.transform.position = position;
            root.transform.rotation = Quaternion.Euler(0f, 0f, rotationZ);
            root.transform.localScale = Vector3.one;

            SpriteRenderer renderer = root.GetComponent<SpriteRenderer>();
            if (renderer == null)
            {
                renderer = root.AddComponent<SpriteRenderer>();
            }

            renderer.sprite = GetSquareSprite();
            renderer.drawMode = SpriteDrawMode.Sliced;
            renderer.size = size;
            renderer.color = color;
            renderer.sortingOrder = sortingOrder;
            return renderer;
        }

        private static Sprite GetSquareSprite()
        {
            if (_sharedSquareSprite != null)
            {
                return _sharedSquareSprite;
            }

            Texture2D texture = new(16, 16, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[16 * 16];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = Color.white;
            }

            texture.SetPixels(pixels);
            texture.Apply();
            _sharedSquareSprite = Sprite.Create(texture, new Rect(0f, 0f, 16f, 16f), new Vector2(0.5f, 0.5f), 16f);
            _sharedSquareSprite.name = "RitualCellarSquare";
            return _sharedSquareSprite;
        }
    }
}
