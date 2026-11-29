using Fletch.Rendering.Model.TextureData;

namespace Fletch.Rendering.Abstractions.Assets
{
    internal interface ITextureAssetProvider
    {
        /// <summary>
        /// Loads and decodes texture data from an asset file.
        /// </summary>
        /// <param name="path">Path to the texture asset.</param>
        /// <returns>Decoded texture data, or null on failure.</returns>
        TextureData? GetTextureData(string path);
    }
}
