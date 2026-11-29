using Fletch.Core.Diagnostics;
using Fletch.Platform.Abstractions.Paths;
using Fletch.Rendering.Abstractions.Assets;
using Fletch.Rendering.Model.TextureData;
using StbImageSharp;

namespace Fletch.Assets.Textures.Providers
{
    internal class TextureAssetProvider : ITextureAssetProvider
    {
        private readonly IFletchContextLogger<TextureAssetProvider> logger;

        private readonly IPathProvider pathProvider;

        public TextureAssetProvider(IFletchContextLogger<TextureAssetProvider> logger, IPathProvider pathProvider)
        {
            this.logger = logger;
            this.pathProvider = pathProvider;
        }

        /// <inheritdoc/>
        public TextureData? GetTextureData(string path)
        {
            try
            {
                using Stream stream = File.OpenRead(pathProvider.ResolveAssetPath(path));

                ImageResult image = ImageResult.FromStream(stream, ColorComponents.RedGreenBlueAlpha);

                return new TextureData(image.Width, image.Height, image.Data);
            }
            catch (Exception ex)
            {
                logger.LogError("Failed to load Texture Data: ", ex);
            }

            return null;
        }
    }
}
