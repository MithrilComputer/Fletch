using Fletch.Core.Diagnostics;
using Fletch.Platform.Abstractions.Paths;
using Fletch.Rendering.Abstractions.Assets;
using Fletch.Rendering.Model;

namespace Fletch.Assets.Fonts.Providers
{
    /// <summary>
    /// Provides access to raw font asset data independently
    /// of the rendering backend.
    /// </summary>
    internal class FontAssetProvider : IFontAssetProvider
    {
        private readonly IPathProvider pathProvider;

        private readonly IFletchContextLogger<FontAssetProvider> logger;

        public FontAssetProvider(IPathProvider pathProvider, IFletchContextLogger<FontAssetProvider> logger)
        {
            this.pathProvider = pathProvider;
            this.logger = logger;
        }

        /// <inheritdoc/>
        public FontData? GetFontData(string key)
        {
            try
            {
                return new FontData(File.ReadAllBytes(pathProvider.ResolveAssetPath(key)));
            }
            catch (Exception ex)
            {
                logger.LogError($"Failed to load font - Key:{key}  Message: {ex.Message} Stack: {ex.StackTrace}");

                return null;
            }
        }
    }
}
