using Fletch.Core.Diagnostics;
using Fletch.Rendering.Abstractions.Assets;
using Fletch.Rendering.Model.TextureData;

namespace Fletch.Assets.Textures.Providers
{
    internal class TextureAssetProvider : ITextureAssetProvider
    {
        private readonly IFletchContextLogger<TextureAssetProvider> logger;

        public TextureAssetProvider(IFletchContextLogger<TextureAssetProvider> logger)
        {
            this.logger = logger;
        }

        public TextureData? GetTextureData(string path)
        {
            
        }
    }
}
