using UnityEngine;

namespace RogueAction2D.Prototype
{
    public static class CottageInteriorStyler
    {
        private static Sprite _sharedSquareSprite;

        public static void EnsureInteriorBackdrop()
        {
            GameObject root = GameObject.Find("Cottage Backdrop");
            if (root == null)
            {
                root = new GameObject("Cottage Backdrop");
            }

            EnsurePanel(root.transform, "Back Wall", new Vector3(24.8f, 2.1f, 0f), new Vector2(76f, 16f), new Color(0.11f, 0.08f, 0.08f, 1f), -30);
            EnsurePanel(root.transform, "Wall Gradient", new Vector3(24.8f, 4.1f, 0f), new Vector2(76f, 12f), new Color(0.22f, 0.13f, 0.11f, 0.16f), -29);
            EnsurePanel(root.transform, "Floor Shadow", new Vector3(24.8f, -3.55f, 0f), new Vector2(76f, 2.4f), new Color(0.02f, 0.02f, 0.03f, 0.72f), -24);
            EnsurePanel(root.transform, "Ceiling Shade", new Vector3(24.8f, 9.1f, 0f), new Vector2(76f, 3f), new Color(0.03f, 0.03f, 0.04f, 0.54f), -24);
            EnsurePanel(root.transform, "Moon Window Glow", new Vector3(28.5f, 5.85f, 0f), new Vector2(2.8f, 1.8f), new Color(0.72f, 0.8f, 0.92f, 0.18f), -23);
            EnsurePanel(root.transform, "Ember Haze", new Vector3(18.8f, 0.45f, 0f), new Vector2(4.5f, 3.2f), new Color(0.92f, 0.36f, 0.18f, 0.08f), -22);
            EnsurePanel(root.transform, "Sugar Steam", new Vector3(18.8f, 1.45f, 0f), new Vector2(3.2f, 2.2f), new Color(0.98f, 0.85f, 0.76f, 0.07f), -22);
            EnsurePanel(root.transform, "Hearth Fog", new Vector3(49.8f, 0.65f, 0f), new Vector2(9.2f, 4.2f), new Color(0.92f, 0.22f, 0.14f, 0.07f), -22);
            EnsurePanel(root.transform, "Grate Glow Wash", new Vector3(58.9f, 4.9f, 0f), new Vector2(5.2f, 2.6f), new Color(1f, 0.74f, 0.52f, 0.08f), -22);
            EnsurePanel(root.transform, "Stitch Shadow", new Vector3(8.8f, 4.5f, 0f), new Vector2(5.2f, 2.4f), new Color(0.2f, 0.1f, 0.11f, 0.1f), -23);
            EnsurePanel(root.transform, "Candied Smoke", new Vector3(45.8f, 3.2f, 0f), new Vector2(8.8f, 3.4f), new Color(0.98f, 0.64f, 0.42f, 0.05f), -22);
            EnsurePanel(root.transform, "Prayer Shadow", new Vector3(60.4f, 6.2f, 0f), new Vector2(3.6f, 1.8f), new Color(0.22f, 0.09f, 0.08f, 0.1f), -23, 5f);

            EnsureBeam(root.transform, "Rafter A", new Vector3(-4.8f, 7.85f, 0f), new Vector2(7.8f, 0.34f), -21);
            EnsureBeam(root.transform, "Rafter B", new Vector3(6.8f, 8.15f, 0f), new Vector2(10.8f, 0.38f), -21);
            EnsureBeam(root.transform, "Rafter C", new Vector3(20.8f, 7.65f, 0f), new Vector2(11.4f, 0.36f), -21);
            EnsureBeam(root.transform, "Rafter D", new Vector3(36.8f, 8.3f, 0f), new Vector2(9.6f, 0.34f), -21);
            EnsureBeam(root.transform, "Rafter E", new Vector3(49.2f, 7.95f, 0f), new Vector2(11.6f, 0.36f), -21);
            EnsureBeam(root.transform, "Rafter F", new Vector3(60.1f, 8.1f, 0f), new Vector2(6.8f, 0.34f), -21);
        }

        public static void ApplyCottageTerrain(GameObject target, bool isWall)
        {
            if (target == null || !target.TryGetComponent(out SpriteRenderer renderer))
            {
                return;
            }

            Vector2 size = renderer.drawMode == SpriteDrawMode.Sliced ? renderer.size : renderer.bounds.size;
            renderer.color = isWall
                ? new Color(0.15f, 0.11f, 0.11f, 1f)
                : new Color(0.24f, 0.17f, 0.15f, 1f);

            EnsureTerrainPart(target.transform, "FaceShadow", new Vector3(0f, -size.y * 0.08f, 0f), new Vector2(size.x * 0.98f, Mathf.Max(0.12f, size.y * 0.74f)), new Color(0.12f, 0.08f, 0.08f, 0.38f), renderer.sortingOrder + 1);
            EnsureTerrainPart(target.transform, "TopLip", new Vector3(0f, (size.y * 0.5f) - 0.08f, 0f), new Vector2(size.x * 0.98f, 0.12f), new Color(0.42f, 0.29f, 0.18f, 0.94f), renderer.sortingOrder + 2);
            EnsureTerrainPart(target.transform, "CandyDust", new Vector3(0f, (size.y * 0.5f) - 0.02f, 0f), new Vector2(size.x * 0.7f, 0.06f), new Color(0.88f, 0.72f, 0.58f, 0.16f), renderer.sortingOrder + 3);

            if (isWall)
            {
                EnsureTerrainPart(target.transform, "WallStain", new Vector3(0f, 0f, 0f), new Vector2(Mathf.Max(0.18f, size.x * 0.5f), size.y * 0.84f), new Color(0.28f, 0.16f, 0.14f, 0.22f), renderer.sortingOrder + 1);
            }
            else
            {
                EnsureTerrainPart(target.transform, "Undershadow", new Vector3(0f, -(size.y * 0.5f) + 0.03f, 0f), new Vector2(size.x * 0.94f, 0.08f), new Color(0.04f, 0.03f, 0.03f, 0.52f), renderer.sortingOrder + 1);
            }
        }

        public static void EnsureInteriorSetpieces()
        {
            GameObject root = GameObject.Find("Cottage Setpieces");
            if (root == null)
            {
                root = new GameObject("Cottage Setpieces");
            }

            EnsurePanel(root.transform, "Entry Door", new Vector3(-9.85f, -0.45f, 0f), new Vector2(1.5f, 2.3f), new Color(0.18f, 0.11f, 0.1f, 0.95f), -10, 2f);
            EnsurePanel(root.transform, "Door Crack Glow", new Vector3(-9.64f, -0.32f, 0f), new Vector2(0.18f, 1.75f), new Color(0.94f, 0.64f, 0.42f, 0.22f), -9);

            EnsurePanel(root.transform, "Crooked Table", new Vector3(-1.3f, -1.15f, 0f), new Vector2(2.7f, 0.45f), new Color(0.31f, 0.19f, 0.14f, 0.94f), -8, -2f);
            EnsurePanel(root.transform, "Table Leg Left", new Vector3(-2.1f, -1.62f, 0f), new Vector2(0.18f, 0.65f), new Color(0.24f, 0.14f, 0.11f, 0.9f), -8, -4f);
            EnsurePanel(root.transform, "Table Leg Right", new Vector3(-0.42f, -1.62f, 0f), new Vector2(0.18f, 0.65f), new Color(0.24f, 0.14f, 0.11f, 0.9f), -8, 4f);
            EnsurePanel(root.transform, "Candy Bowl Glow", new Vector3(-1.15f, -0.82f, 0f), new Vector2(0.56f, 0.18f), new Color(0.94f, 0.58f, 0.42f, 0.32f), -7);
            EnsurePanel(root.transform, "Table Plate A", new Vector3(-1.95f, -0.82f, 0f), new Vector2(0.42f, 0.08f), new Color(0.82f, 0.68f, 0.52f, 0.34f), -7, -4f);
            EnsurePanel(root.transform, "Table Plate B", new Vector3(-0.55f, -0.84f, 0f), new Vector2(0.48f, 0.08f), new Color(0.82f, 0.68f, 0.52f, 0.34f), -7, 5f);
            EnsurePanel(root.transform, "Spilled Jam", new Vector3(-1.3f, -1.28f, 0f), new Vector2(1.1f, 0.14f), new Color(0.56f, 0.14f, 0.14f, 0.26f), -7, -8f);

            EnsurePanel(root.transform, "Pantry Cabinet", new Vector3(5.7f, -0.4f, 0f), new Vector2(2.3f, 3.6f), new Color(0.19f, 0.12f, 0.11f, 0.94f), -11, 1f);
            EnsurePanel(root.transform, "Candy Jar Top", new Vector3(5.2f, 1.08f, 0f), new Vector2(0.42f, 0.56f), new Color(0.82f, 0.44f, 0.34f, 0.72f), -7);
            EnsurePanel(root.transform, "Candy Jar Mid", new Vector3(5.92f, 1.16f, 0f), new Vector2(0.46f, 0.62f), new Color(0.72f, 0.64f, 0.34f, 0.66f), -7);
            EnsurePanel(root.transform, "Candy Jar Low", new Vector3(6.62f, 1.02f, 0f), new Vector2(0.42f, 0.52f), new Color(0.54f, 0.72f, 0.38f, 0.62f), -7);
            EnsurePanel(root.transform, "Stitched Doll Body", new Vector3(8.4f, 1.02f, 0f), new Vector2(0.34f, 0.48f), new Color(0.46f, 0.3f, 0.24f, 0.72f), -8, 9f);
            EnsurePanel(root.transform, "Stitched Doll Head", new Vector3(8.4f, 1.38f, 0f), new Vector2(0.24f, 0.24f), new Color(0.54f, 0.36f, 0.28f, 0.76f), -7);
            EnsurePanel(root.transform, "Doll Eye", new Vector3(8.46f, 1.4f, 0f), new Vector2(0.05f, 0.03f), new Color(0.16f, 0.08f, 0.08f, 0.82f), -6);
            EnsurePanel(root.transform, "Thread Spool", new Vector3(7.64f, -1.18f, 0f), new Vector2(0.22f, 0.24f), new Color(0.62f, 0.2f, 0.22f, 0.68f), -7);

            EnsurePanel(root.transform, "Oven Arch", new Vector3(18.65f, -0.18f, 0f), new Vector2(3.2f, 3.2f), new Color(0.25f, 0.16f, 0.16f, 0.96f), -11);
            EnsurePanel(root.transform, "Oven Mouth", new Vector3(18.72f, -0.86f, 0f), new Vector2(1.72f, 1.26f), new Color(0.08f, 0.04f, 0.04f, 0.94f), -9);
            EnsurePanel(root.transform, "Oven Fire", new Vector3(18.74f, -0.84f, 0f), new Vector2(1.14f, 0.74f), new Color(0.98f, 0.42f, 0.22f, 0.48f), -8);
            EnsurePanel(root.transform, "Oven Ember", new Vector3(18.74f, -0.94f, 0f), new Vector2(0.62f, 0.18f), new Color(1f, 0.74f, 0.42f, 0.58f), -7);
            EnsurePanel(root.transform, "Oven Peel", new Vector3(16.7f, -0.82f, 0f), new Vector2(0.12f, 1.68f), new Color(0.42f, 0.28f, 0.16f, 0.78f), -8, 18f);
            EnsurePanel(root.transform, "Oven Peel Head", new Vector3(17.08f, -0.18f, 0f), new Vector2(0.46f, 0.3f), new Color(0.54f, 0.36f, 0.2f, 0.76f), -7, 10f);
            EnsurePanel(root.transform, "Sugar Sack", new Vector3(20.9f, -1.02f, 0f), new Vector2(0.82f, 1.08f), new Color(0.72f, 0.62f, 0.52f, 0.5f), -8, -5f);

            EnsurePanel(root.transform, "Hanging Cage", new Vector3(23.6f, 5.85f, 0f), new Vector2(1.2f, 1.4f), new Color(0.2f, 0.16f, 0.14f, 0.92f), -8);
            EnsurePanel(root.transform, "Cage Lantern", new Vector3(24.6f, 5.95f, 0f), new Vector2(0.34f, 0.46f), new Color(0.98f, 0.74f, 0.38f, 0.42f), -7);
            EnsurePanel(root.transform, "Chain", new Vector3(23.6f, 7.05f, 0f), new Vector2(0.08f, 1.2f), new Color(0.2f, 0.18f, 0.18f, 0.92f), -9);
            EnsurePanel(root.transform, "Bone Spoon A", new Vector3(25.9f, 5.72f, 0f), new Vector2(0.14f, 0.54f), new Color(0.84f, 0.78f, 0.68f, 0.54f), -7, 22f);
            EnsurePanel(root.transform, "Bone Spoon B", new Vector3(26.36f, 5.56f, 0f), new Vector2(0.12f, 0.46f), new Color(0.82f, 0.76f, 0.66f, 0.46f), -7, 10f);

            EnsurePanel(root.transform, "Inner Door", new Vector3(37.15f, 5.04f, 0f), new Vector2(1.52f, 2.32f), new Color(0.19f, 0.11f, 0.1f, 0.96f), -9, 2f);
            EnsurePanel(root.transform, "Inner Door Glow", new Vector3(37.12f, 5.02f, 0f), new Vector2(1.74f, 2.54f), new Color(0.98f, 0.48f, 0.28f, 0.16f), -8);
            EnsurePanel(root.transform, "Ribbon Clue", new Vector3(35.85f, 5.84f, 0f), new Vector2(0.34f, 0.14f), new Color(0.74f, 0.14f, 0.18f, 0.82f), -7, -18f);
            EnsurePanel(root.transform, "Sugar Garland A", new Vector3(34.8f, 7.05f, 0f), new Vector2(2.6f, 0.08f), new Color(0.9f, 0.72f, 0.66f, 0.3f), -8, 8f);
            EnsurePanel(root.transform, "Sugar Garland B", new Vector3(39.1f, 6.9f, 0f), new Vector2(2.8f, 0.08f), new Color(0.84f, 0.54f, 0.48f, 0.28f), -8, -10f);

            EnsurePanel(root.transform, "Spice Rack", new Vector3(40.9f, 2.9f, 0f), new Vector2(2.8f, 1.1f), new Color(0.22f, 0.14f, 0.12f, 0.94f), -9);
            EnsurePanel(root.transform, "Spice Jar A", new Vector3(40.1f, 3.18f, 0f), new Vector2(0.22f, 0.32f), new Color(0.74f, 0.44f, 0.22f, 0.72f), -7);
            EnsurePanel(root.transform, "Spice Jar B", new Vector3(40.92f, 3.24f, 0f), new Vector2(0.22f, 0.32f), new Color(0.6f, 0.74f, 0.26f, 0.72f), -7);
            EnsurePanel(root.transform, "Spice Jar C", new Vector3(41.72f, 3.2f, 0f), new Vector2(0.22f, 0.32f), new Color(0.86f, 0.36f, 0.28f, 0.72f), -7);
            EnsurePanel(root.transform, "Recipe Board", new Vector3(43.6f, 3.1f, 0f), new Vector2(1.4f, 0.9f), new Color(0.38f, 0.26f, 0.18f, 0.68f), -8, -6f);
            EnsurePanel(root.transform, "Recipe Mark A", new Vector3(43.3f, 3.24f, 0f), new Vector2(0.34f, 0.04f), new Color(0.82f, 0.72f, 0.58f, 0.44f), -7);
            EnsurePanel(root.transform, "Recipe Mark B", new Vector3(43.72f, 2.98f, 0f), new Vector2(0.4f, 0.04f), new Color(0.82f, 0.72f, 0.58f, 0.44f), -7);

            EnsurePanel(root.transform, "Matron Hearth", new Vector3(49.8f, -0.2f, 0f), new Vector2(6.6f, 4.2f), new Color(0.19f, 0.1f, 0.09f, 0.97f), -11);
            EnsurePanel(root.transform, "Matron Hearth Mouth", new Vector3(49.8f, -1.02f, 0f), new Vector2(2.8f, 1.45f), new Color(0.07f, 0.03f, 0.03f, 0.96f), -9);
            EnsurePanel(root.transform, "Matron Hearth Glow", new Vector3(49.8f, -0.92f, 0f), new Vector2(2.1f, 0.9f), new Color(1f, 0.45f, 0.24f, 0.42f), -8);
            EnsurePanel(root.transform, "Matron Hearth Ember", new Vector3(49.8f, -1.08f, 0f), new Vector2(1.1f, 0.18f), new Color(1f, 0.74f, 0.42f, 0.58f), -7);
            EnsurePanel(root.transform, "Hook Rail", new Vector3(50.4f, 6.8f, 0f), new Vector2(6.1f, 0.14f), new Color(0.18f, 0.14f, 0.14f, 0.92f), -9);
            EnsurePanel(root.transform, "Hook A", new Vector3(48.5f, 6.25f, 0f), new Vector2(0.08f, 0.76f), new Color(0.22f, 0.16f, 0.15f, 0.92f), -8);
            EnsurePanel(root.transform, "Hook B", new Vector3(50.2f, 6.08f, 0f), new Vector2(0.08f, 0.94f), new Color(0.22f, 0.16f, 0.15f, 0.92f), -8);
            EnsurePanel(root.transform, "Hook C", new Vector3(52f, 6.32f, 0f), new Vector2(0.08f, 0.68f), new Color(0.22f, 0.16f, 0.15f, 0.92f), -8);
            EnsurePanel(root.transform, "Hearth Sigil", new Vector3(49.8f, -1.8f, 0f), new Vector2(3.4f, 0.18f), new Color(0.76f, 0.22f, 0.14f, 0.18f), -7);
            EnsurePanel(root.transform, "Offering Bowl", new Vector3(47.1f, -0.92f, 0f), new Vector2(0.54f, 0.22f), new Color(0.58f, 0.38f, 0.26f, 0.72f), -7);
            EnsurePanel(root.transform, "Ash Heap", new Vector3(52.66f, -1.1f, 0f), new Vector2(0.82f, 0.22f), new Color(0.24f, 0.18f, 0.18f, 0.46f), -7, -4f);

            EnsurePanel(root.transform, "Hansel Grate", new Vector3(59.3f, 4.95f, 0f), new Vector2(2.4f, 2.1f), new Color(0.14f, 0.14f, 0.16f, 0.96f), -9);
            EnsurePanel(root.transform, "Hansel Grate Glow", new Vector3(59.3f, 4.95f, 0f), new Vector2(2.7f, 2.35f), new Color(1f, 0.74f, 0.42f, 0.12f), -8);
            EnsurePanel(root.transform, "Hansel Candle", new Vector3(57.8f, 4.1f, 0f), new Vector2(0.14f, 0.42f), new Color(0.92f, 0.82f, 0.66f, 0.9f), -7);
            EnsurePanel(root.transform, "Hansel Candle Flame", new Vector3(57.8f, 4.42f, 0f), new Vector2(0.12f, 0.14f), new Color(1f, 0.74f, 0.38f, 0.72f), -6);
            EnsurePanel(root.transform, "Hansel Plate", new Vector3(58.4f, 4.46f, 0f), new Vector2(0.54f, 0.08f), new Color(0.82f, 0.68f, 0.52f, 0.32f), -7);
            EnsurePanel(root.transform, "Hansel Breadcrumb", new Vector3(58.84f, 4.22f, 0f), new Vector2(0.12f, 0.06f), new Color(0.82f, 0.66f, 0.46f, 0.42f), -6);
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
            _sharedSquareSprite.name = "CottageInteriorSquare";
            return _sharedSquareSprite;
        }
    }
}
