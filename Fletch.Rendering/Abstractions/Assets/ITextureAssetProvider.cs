using Fletch.Rendering.Model.TextureData;

namespace Fletch.Rendering.Abstractions.Assets
{
    internal interface ITextureAssetProvider
    {
        TextureData? GetTextureData(string path);
    }
}
