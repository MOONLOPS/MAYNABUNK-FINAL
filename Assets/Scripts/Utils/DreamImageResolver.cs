using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Maynabunk.Utils
{
    public static class DreamImageResolver
    {
        private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();
        private static Sprite _fallbackSprite;

        public static void SetFallbackSprite(Sprite fallback)
        {
            _fallbackSprite = fallback;
        }

        public static Sprite Resolve(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                return _fallbackSprite;

            if (Cache.TryGetValue(imagePath, out Sprite cached) && cached != null)
                return cached;

            if (!File.Exists(imagePath))
                return _fallbackSprite;

            try
            {
                byte[] bytes = File.ReadAllBytes(imagePath);
                var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                if (tex.LoadImage(bytes))
                {
                    Sprite spr = Sprite.Create(
                        tex,
                        new Rect(0, 0, tex.width, tex.height),
                        new Vector2(0.5f, 0.5f),
                        100f);
                    Cache[imagePath] = spr;
                    return spr;
                }
                Object.Destroy(tex);
            }
            catch
            {
                // Ignore invalid image file and fall back cleanly.
            }

            return _fallbackSprite;
        }
    }
}
