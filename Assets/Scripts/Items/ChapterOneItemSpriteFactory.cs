using UnityEngine;

namespace RogueAction2D.Items
{
    internal static class ChapterOneItemSpriteFactory
    {
        private static Sprite _glowSprite;
        private static Sprite _pedestalSprite;
        private static Sprite _crumbVialSprite;
        private static Sprite _sugarAppleSliceSprite;
        private static Sprite _ironThimbleSprite;
        private static Sprite _threadBundleSprite;
        private static Sprite _kitchenForkCharmSprite;
        private static Sprite _licoriceKnotSprite;
        private static Sprite _hanselsRibbonSprite;
        private static Sprite _silverTineSprite;
        private static Sprite _crimsonCloakScrapSprite;
        private static Sprite _cageKeyShardSprite;
        private static Sprite _tornSleeveScrapSprite;
        private static Sprite _ninetyNinthPlateShardSprite;
        private static Sprite _sparkSprite;
        private static Sprite _threadTailSprite;
        private static Sprite _leafSprite;
        private static Sprite _shardSparkSprite;

        internal static Sprite GlowSprite => _glowSprite ??= CreateEllipseSprite(36, 26, 0.92f, 0.62f);
        internal static Sprite PedestalSprite => _pedestalSprite ??= CreatePedestalSprite();
        internal static Sprite SparkSprite => _sparkSprite ??= CreateSparkSprite();
        internal static Sprite ThreadTailSprite => _threadTailSprite ??= CreateThreadTailSprite();
        internal static Sprite LeafSprite => _leafSprite ??= CreateLeafSprite();
        internal static Sprite ShardSparkSprite => _shardSparkSprite ??= CreateShardSparkSprite();

        internal static Sprite GetBodySprite(ChapterOneItemId itemId)
        {
            return itemId switch
            {
                ChapterOneItemId.CrumbVial => _crumbVialSprite ??= CreateCrumbVialSprite(),
                ChapterOneItemId.SugarAppleSlice => _sugarAppleSliceSprite ??= CreateSugarAppleSliceSprite(),
                ChapterOneItemId.IronThimble => _ironThimbleSprite ??= CreateIronThimbleSprite(),
                ChapterOneItemId.ThreadBundle => _threadBundleSprite ??= CreateThreadBundleSprite(),
                ChapterOneItemId.KitchenForkCharm => _kitchenForkCharmSprite ??= CreateKitchenForkCharmSprite(),
                ChapterOneItemId.LicoriceKnot => _licoriceKnotSprite ??= CreateLicoriceKnotSprite(),
                ChapterOneItemId.HanselsRibbon => _hanselsRibbonSprite ??= CreateHanselsRibbonSprite(),
                ChapterOneItemId.SilverTine => _silverTineSprite ??= CreateSilverTineSprite(),
                ChapterOneItemId.CrimsonCloakScrap => _crimsonCloakScrapSprite ??= CreateCrimsonCloakScrapSprite(),
                ChapterOneItemId.CageKeyShard => _cageKeyShardSprite ??= CreateCageKeyShardSprite(),
                ChapterOneItemId.TornSleeveScrap => _tornSleeveScrapSprite ??= CreateTornSleeveScrapSprite(),
                ChapterOneItemId.NinetyNinthPlateShard => _ninetyNinthPlateShardSprite ??= CreateNinetyNinthPlateShardSprite(),
                _ => _sparkSprite ??= CreateSparkSprite(),
            };
        }

        internal static Sprite GetDetailSprite(ChapterOneItemId itemId)
        {
            return itemId switch
            {
                ChapterOneItemId.CrumbVial => SparkSprite,
                ChapterOneItemId.SugarAppleSlice => LeafSprite,
                ChapterOneItemId.ThreadBundle => ThreadTailSprite,
                ChapterOneItemId.KitchenForkCharm => SparkSprite,
                ChapterOneItemId.HanselsRibbon => LeafSprite,
                ChapterOneItemId.CageKeyShard => ShardSparkSprite,
                ChapterOneItemId.NinetyNinthPlateShard => ShardSparkSprite,
                _ => null,
            };
        }

        private static Sprite CreateCrumbVialSprite()
        {
            const int width = 28;
            const int height = 40;
            Texture2D texture = new(width, height, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Vector2 p = PixelToNormalized(x, y, width, height);
                    bool bottle = RoundedRect(p + new Vector2(0f, -0.12f), new Vector2(0.34f, 0.42f), 0.12f);
                    bool neck = RoundedRect(p - new Vector2(0f, 0.44f), new Vector2(0.12f, 0.16f), 0.06f);
                    bool cork = RoundedRect(p - new Vector2(0f, 0.74f), new Vector2(0.18f, 0.06f), 0.04f);
                    pixels[y * width + x] = (bottle || neck || cork) ? Color.white : Color.clear;
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.08f), width);
        }

        private static Sprite CreateSugarAppleSliceSprite()
        {
            const int width = 34;
            const int height = 34;
            Texture2D texture = new(width, height, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Vector2 p = PixelToNormalized(x, y, width, height);
                    bool wedge = p.y > -0.46f && p.x > -0.58f && p.x < 0.54f && p.y < (0.52f - Mathf.Abs(p.x) * 0.58f);
                    bool glaze = Ellipse(p, new Vector2(0f, -0.02f), new Vector2(0.48f, 0.36f));
                    bool stem = RoundedRect(p - new Vector2(0.02f, 0.58f), new Vector2(0.05f, 0.12f), 0.04f);
                    pixels[y * width + x] = ((wedge && glaze) || stem) ? Color.white : Color.clear;
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.12f), width);
        }

        private static Sprite CreateIronThimbleSprite()
        {
            const int width = 30;
            const int height = 32;
            Texture2D texture = new(width, height, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Vector2 p = PixelToNormalized(x, y, width, height);
                    bool dome = p.y > -0.62f && Ellipse(p, new Vector2(0f, 0.12f), new Vector2(0.44f, 0.58f));
                    bool lip = RoundedRect(p - new Vector2(0f, -0.54f), new Vector2(0.42f, 0.08f), 0.06f);
                    pixels[y * width + x] = (dome || lip) ? Color.white : Color.clear;
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.08f), width);
        }

        private static Sprite CreateThreadBundleSprite()
        {
            const int width = 34;
            const int height = 34;
            Texture2D texture = new(width, height, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Vector2 p = PixelToNormalized(x, y, width, height);
                    bool spoolTop = RoundedRect(p - new Vector2(0f, 0.4f), new Vector2(0.42f, 0.08f), 0.06f);
                    bool spoolCore = RoundedRect(p + new Vector2(0f, -0.02f), new Vector2(0.26f, 0.42f), 0.08f);
                    bool spoolBottom = RoundedRect(p - new Vector2(0f, -0.44f), new Vector2(0.42f, 0.08f), 0.06f);
                    bool thread = RoundedRect(Rotate(p - new Vector2(0.34f, 0.02f), 24f), new Vector2(0.06f, 0.32f), 0.04f);
                    pixels[y * width + x] = (spoolTop || spoolCore || spoolBottom || thread) ? Color.white : Color.clear;
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.46f, 0.08f), width);
        }

        private static Sprite CreateKitchenForkCharmSprite()
        {
            const int width = 34;
            const int height = 40;
            Texture2D texture = new(width, height, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Vector2 p = Rotate(PixelToNormalized(x, y, width, height), -26f);
                    bool handle = RoundedRect(p + new Vector2(0f, -0.18f), new Vector2(0.1f, 0.5f), 0.08f);
                    bool tineA = RoundedRect(p - new Vector2(-0.14f, 0.58f), new Vector2(0.04f, 0.2f), 0.03f);
                    bool tineB = RoundedRect(p - new Vector2(0f, 0.6f), new Vector2(0.04f, 0.22f), 0.03f);
                    bool tineC = RoundedRect(p - new Vector2(0.14f, 0.58f), new Vector2(0.04f, 0.2f), 0.03f);
                    bool cap = RoundedRect(p - new Vector2(0f, 0.36f), new Vector2(0.16f, 0.06f), 0.04f);
                    pixels[y * width + x] = (handle || tineA || tineB || tineC || cap) ? Color.white : Color.clear;
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.44f, 0.08f), width);
        }

        private static Sprite CreateLicoriceKnotSprite()
        {
            const int width = 34;
            const int height = 34;
            Texture2D texture = new(width, height, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Vector2 p = PixelToNormalized(x, y, width, height);
                    bool loopA = Ellipse(p, new Vector2(-0.2f, 0.08f), new Vector2(0.22f, 0.28f));
                    bool loopB = Ellipse(p, new Vector2(0.2f, 0.08f), new Vector2(0.22f, 0.28f));
                    bool center = RoundedRect(p, new Vector2(0.16f, 0.12f), 0.06f);
                    bool tailA = RoundedRect(Rotate(p - new Vector2(-0.22f, -0.28f), -28f), new Vector2(0.06f, 0.2f), 0.04f);
                    bool tailB = RoundedRect(Rotate(p - new Vector2(0.22f, -0.28f), 28f), new Vector2(0.06f, 0.2f), 0.04f);
                    pixels[y * width + x] = ((loopA && !Ellipse(p, new Vector2(-0.2f, 0.08f), new Vector2(0.1f, 0.14f)))
                        || (loopB && !Ellipse(p, new Vector2(0.2f, 0.08f), new Vector2(0.1f, 0.14f)))
                        || center || tailA || tailB) ? Color.white : Color.clear;
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.14f), width);
        }

        private static Sprite CreateHanselsRibbonSprite()
        {
            const int width = 38;
            const int height = 34;
            Texture2D texture = new(width, height, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Vector2 p = PixelToNormalized(x, y, width, height);
                    bool bowA = Ellipse(p, new Vector2(-0.18f, 0.12f), new Vector2(0.2f, 0.18f));
                    bool bowB = Ellipse(p, new Vector2(0.18f, 0.12f), new Vector2(0.2f, 0.18f));
                    bool knot = Ellipse(p, new Vector2(0f, 0.1f), new Vector2(0.12f, 0.12f));
                    bool tailA = RoundedRect(Rotate(p - new Vector2(-0.12f, -0.26f), -18f), new Vector2(0.08f, 0.24f), 0.04f);
                    bool tailB = RoundedRect(Rotate(p - new Vector2(0.12f, -0.26f), 18f), new Vector2(0.08f, 0.24f), 0.04f);
                    pixels[y * width + x] = (bowA || bowB || knot || tailA || tailB) ? Color.white : Color.clear;
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.18f), width);
        }

        private static Sprite CreateSilverTineSprite()
        {
            const int width = 34;
            const int height = 38;
            Texture2D texture = new(width, height, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Vector2 p = Rotate(PixelToNormalized(x, y, width, height), -12f);
                    bool tineA = RoundedRect(p - new Vector2(-0.16f, 0.42f), new Vector2(0.04f, 0.26f), 0.03f);
                    bool tineB = RoundedRect(p - new Vector2(0f, 0.46f), new Vector2(0.04f, 0.3f), 0.03f);
                    bool tineC = RoundedRect(p - new Vector2(0.16f, 0.42f), new Vector2(0.04f, 0.26f), 0.03f);
                    bool neck = RoundedRect(p - new Vector2(0f, 0.18f), new Vector2(0.18f, 0.06f), 0.04f);
                    bool handle = RoundedRect(p + new Vector2(0f, -0.22f), new Vector2(0.08f, 0.42f), 0.06f);
                    pixels[y * width + x] = (tineA || tineB || tineC || neck || handle) ? Color.white : Color.clear;
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.08f), width);
        }

        private static Sprite CreateCrimsonCloakScrapSprite()
        {
            const int width = 34;
            const int height = 38;
            Texture2D texture = new(width, height, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Vector2 p = PixelToNormalized(x, y, width, height);
                    bool cloth = p.x > -0.48f && p.x < 0.52f && p.y > -0.7f && p.y < (0.58f - Mathf.Abs(p.x + 0.08f) * 0.72f);
                    bool tear = p.x > 0.14f && p.y < -0.04f && p.y < (-0.26f + (p.x - 0.14f) * 1.2f);
                    pixels[y * width + x] = (cloth && !tear) ? Color.white : Color.clear;
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.44f, 0.08f), width);
        }

        private static Sprite CreateCageKeyShardSprite()
        {
            const int width = 36;
            const int height = 34;
            Texture2D texture = new(width, height, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Vector2 p = Rotate(PixelToNormalized(x, y, width, height), -24f);
                    bool ring = Ellipse(p, new Vector2(-0.26f, 0.16f), new Vector2(0.16f, 0.16f));
                    bool ringHole = Ellipse(p, new Vector2(-0.26f, 0.16f), new Vector2(0.08f, 0.08f));
                    bool shaft = RoundedRect(p - new Vector2(0.02f, 0.02f), new Vector2(0.34f, 0.06f), 0.04f);
                    bool toothA = RoundedRect(p - new Vector2(0.28f, -0.08f), new Vector2(0.06f, 0.1f), 0.03f);
                    bool toothB = RoundedRect(p - new Vector2(0.18f, -0.16f), new Vector2(0.05f, 0.08f), 0.03f);
                    pixels[y * width + x] = ((ring && !ringHole) || shaft || toothA || toothB) ? Color.white : Color.clear;
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.36f, 0.14f), width);
        }

        private static Sprite CreateTornSleeveScrapSprite()
        {
            const int width = 34;
            const int height = 32;
            Texture2D texture = new(width, height, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Vector2 p = Rotate(PixelToNormalized(x, y, width, height), -8f);
                    bool cloth = RoundedRect(p + new Vector2(0f, 0.02f), new Vector2(0.42f, 0.32f), 0.08f);
                    bool hole = Ellipse(p, new Vector2(-0.14f, 0.1f), new Vector2(0.08f, 0.08f));
                    bool tearA = p.x > 0.18f && p.y < -0.02f && p.y < (-0.1f + (p.x - 0.18f) * 0.8f);
                    bool tearB = p.x < -0.26f && p.y < 0.14f && p.y < (0.02f - (p.x + 0.26f) * 0.9f);
                    pixels[y * width + x] = (cloth && !hole && !tearA && !tearB) ? Color.white : Color.clear;
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.48f, 0.18f), width);
        }

        private static Sprite CreateNinetyNinthPlateShardSprite()
        {
            const int width = 34;
            const int height = 34;
            Texture2D texture = new(width, height, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Vector2 p = Rotate(PixelToNormalized(x, y, width, height), -18f);
                    bool arcOuter = Ellipse(p, new Vector2(0f, 0f), new Vector2(0.48f, 0.48f));
                    bool arcInner = Ellipse(p, new Vector2(0.06f, -0.08f), new Vector2(0.3f, 0.3f));
                    bool shardMask = p.x > -0.42f && p.y > -0.18f && p.y < (0.46f - p.x * 0.5f);
                    pixels[y * width + x] = ((arcOuter && !arcInner) && shardMask) ? Color.white : Color.clear;
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.42f, 0.1f), width);
        }

        private static Sprite CreatePedestalSprite()
        {
            const int width = 26;
            const int height = 16;
            Texture2D texture = new(width, height, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Vector2 p = PixelToNormalized(x, y, width, height);
                    bool bowl = RoundedRect(p + new Vector2(0f, 0.1f), new Vector2(0.46f, 0.2f), 0.1f);
                    bool stem = RoundedRect(p - new Vector2(0f, -0.32f), new Vector2(0.08f, 0.18f), 0.05f);
                    bool foot = RoundedRect(p - new Vector2(0f, -0.64f), new Vector2(0.26f, 0.08f), 0.05f);
                    pixels[y * width + x] = (bowl || stem || foot) ? Color.white : Color.clear;
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.04f), width);
        }

        private static Sprite CreateSparkSprite()
        {
            const int width = 18;
            const int height = 18;
            Texture2D texture = new(width, height, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Vector2 p = PixelToNormalized(x, y, width, height);
                    bool vertical = RoundedRect(p, new Vector2(0.08f, 0.42f), 0.04f);
                    bool horizontal = RoundedRect(p, new Vector2(0.42f, 0.08f), 0.04f);
                    pixels[y * width + x] = (vertical || horizontal) ? Color.white : Color.clear;
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), width);
        }

        private static Sprite CreateThreadTailSprite()
        {
            const int width = 18;
            const int height = 24;
            Texture2D texture = new(width, height, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Vector2 p = Rotate(PixelToNormalized(x, y, width, height), 18f);
                    bool lineA = RoundedRect(p + new Vector2(0f, 0.08f), new Vector2(0.04f, 0.54f), 0.03f);
                    bool lineB = RoundedRect(Rotate(PixelToNormalized(x, y, width, height) - new Vector2(-0.14f, -0.12f), -26f), new Vector2(0.03f, 0.22f), 0.02f);
                    pixels[y * width + x] = (lineA || lineB) ? Color.white : Color.clear;
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.4f, 0.9f), width);
        }

        private static Sprite CreateLeafSprite()
        {
            const int width = 18;
            const int height = 18;
            Texture2D texture = new(width, height, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Vector2 p = Rotate(PixelToNormalized(x, y, width, height), -18f);
                    bool leaf = Ellipse(p, new Vector2(0f, 0f), new Vector2(0.42f, 0.26f));
                    bool stem = RoundedRect(Rotate(PixelToNormalized(x, y, width, height) - new Vector2(0.18f, -0.24f), -44f), new Vector2(0.03f, 0.18f), 0.02f);
                    pixels[y * width + x] = (leaf || stem) ? Color.white : Color.clear;
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.3f, 0.3f), width);
        }

        private static Sprite CreateShardSparkSprite()
        {
            const int width = 20;
            const int height = 20;
            Texture2D texture = new(width, height, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Vector2 p = PixelToNormalized(x, y, width, height);
                    bool shardA = RoundedRect(Rotate(p - new Vector2(-0.16f, 0.04f), -24f), new Vector2(0.08f, 0.24f), 0.03f);
                    bool shardB = RoundedRect(Rotate(p - new Vector2(0.14f, -0.08f), 18f), new Vector2(0.06f, 0.18f), 0.03f);
                    pixels[y * width + x] = (shardA || shardB) ? Color.white : Color.clear;
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), width);
        }

        private static Sprite CreateEllipseSprite(int width, int height, float radiusX, float radiusY)
        {
            Texture2D texture = new(width, height, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Vector2 p = PixelToNormalized(x, y, width, height);
                    float ellipse = ((p.x * p.x) / (radiusX * radiusX)) + ((p.y * p.y) / (radiusY * radiusY));
                    pixels[y * width + x] = ellipse <= 1f ? Color.white : Color.clear;
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), width);
        }

        private static Vector2 PixelToNormalized(int x, int y, int width, int height)
        {
            float nx = ((x + 0.5f) / width) * 2f - 1f;
            float ny = ((y + 0.5f) / height) * 2f - 1f;
            return new Vector2(nx, ny);
        }

        private static bool RoundedRect(Vector2 p, Vector2 halfSize, float radius)
        {
            Vector2 q = new(Mathf.Abs(p.x) - halfSize.x + radius, Mathf.Abs(p.y) - halfSize.y + radius);
            return Mathf.Max(q.x, q.y) <= 0f || new Vector2(Mathf.Max(q.x, 0f), Mathf.Max(q.y, 0f)).sqrMagnitude <= radius * radius;
        }

        private static bool Ellipse(Vector2 p, Vector2 center, Vector2 radii)
        {
            float dx = (p.x - center.x) / radii.x;
            float dy = (p.y - center.y) / radii.y;
            return (dx * dx) + (dy * dy) <= 1f;
        }

        private static Vector2 Rotate(Vector2 p, float degrees)
        {
            float radians = degrees * Mathf.Deg2Rad;
            float sin = Mathf.Sin(radians);
            float cos = Mathf.Cos(radians);
            return new Vector2((p.x * cos) - (p.y * sin), (p.x * sin) + (p.y * cos));
        }
    }
}
