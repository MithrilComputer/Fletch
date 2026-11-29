using Fletch.Core.Colors;
using Fletch.Rendering.Abstractions.Resources;

namespace Fletch.Rendering.Abstractions.Factories
{
    public interface ITextureFactory
    {
        /// <summary>
        /// Loads a texture from an asset file.
        /// </summary>
        /// <param name="path">Path to the texture asset.</param>
        /// <returns>The loaded texture.</returns>
        ITexture Load(string path);

        /// <summary>
        /// Creates a texture filled with a solid color.
        /// </summary>
        /// <param name="width">Width in pixels.</param>
        /// <param name="height">Height in pixels.</param>
        /// <param name="color">Fill color.</param>
        /// <returns>The created texture.</returns>
        ITexture CreateSolidColor(int width, int height, Color color);

        /// <summary>
        /// Gets a single-pixel texture.
        /// </summary>
        ITexture SinglePixelTexture { get; }
    }
}
