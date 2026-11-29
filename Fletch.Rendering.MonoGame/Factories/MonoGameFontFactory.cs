using Fletch.Core.Diagnostics;
using Fletch.Rendering.Abstractions.Assets;
using Fletch.Rendering.Abstractions.Factories;
using Fletch.Rendering.Abstractions.Resources;
using Fletch.Rendering.Model;
using Fletch.Rendering.MonoGame.Resources;
using FontStashSharp;

namespace Fletch.Rendering.MonoGame.Factories
{
    /// <summary>
    /// A MonoGame-based implementation of <see cref="IFontFactory"/> that loads,
    /// caches, and serves fonts using FontStashSharp.
    /// </summary>
    internal sealed class MonoGameFontFactory : IFontFactory, IDisposable
    {
        private readonly Dictionary<string, FontSystem> systems;

        private readonly Dictionary<(string path, int size), IFont> cache;

        private readonly IFontAssetProvider provider;

        private readonly IFletchContextLogger<MonoGameFontFactory> logger;

        public MonoGameFontFactory(IFontAssetProvider provider, IFletchContextLogger<MonoGameFontFactory> logger)
        {
            this.logger = logger;

            systems = new Dictionary<string, FontSystem>(StringComparer.OrdinalIgnoreCase);

            cache = new Dictionary<(string path, int size), IFont>();

            this.provider = provider;
        }

        /// <inheritdoc/>
        public IFont GetFont(string path, int size = 128)
        {
            (string path, int size) key = (path, size);

            if (cache.TryGetValue(key, out IFont existing))
                return existing;

            if (!systems.TryGetValue(path, out var fontSystem))
            {
                fontSystem = RegisterFamily(path);
            }

            SpriteFontBase spriteFont = fontSystem.GetFont(size);

            MonoGameFont wrapped = new MonoGameFont(spriteFont, $"{path}-{size}");

            cache[key] = wrapped;
            return wrapped;
        }

        /// <inheritdoc/>
        public bool TryGetFont(string path, out IFont? font, int size = 128)
        {
            (string path, int size) key = (path, size);

            if (cache.TryGetValue(key, out font))
                return true;

            if (!systems.TryGetValue(path, out var fontSystem))
            {
                try
                {
                    fontSystem = RegisterFamily(path);

                    SpriteFontBase spriteFont = fontSystem.GetFont(size);

                    font = new MonoGameFont(spriteFont, $"{path}-{size}");
                    cache[key] = font;
                }
                catch (Exception ex)
                {
                    logger.LogError("Failed to load font: ", ex);

                    font = null;
                    return false;
                }
            }

            return true;
        }

        private FontSystem RegisterFamily(string key)
        {
            FontSystem fontSystem = new FontSystem(new FontSystemSettings { });

            FontData? data = provider.GetFontData(key);

            if(data == null)
            {
                NullReferenceException ex = new NullReferenceException(nameof(MonoGameFontFactory));

                logger.LogError("Failed to load FontData from key: ", ex);

                throw ex;
            }

            fontSystem.AddFont(data.Data);

            systems[key] = fontSystem;
            return fontSystem;
        }

        public void Dispose()
        {
            foreach (FontSystem fontSystem in systems.Values)
            {
                fontSystem.Dispose();
            }

            systems.Clear();
            cache.Clear();
        }
    }
}