using Fletch.Rendering.Model;

namespace Fletch.Rendering.Abstractions.Assets
{
    /// <summary>
    /// Provides access to raw font asset data independently
    /// of the rendering backend.
    /// </summary>
    internal interface IFontAssetProvider
    {
        /// <summary>
        /// Retrieves the raw font data associated with the specified asset key.
        /// </summary>
        /// <param name="key">
        /// The unique key identifying the font asset.
        /// </param>
        /// <returns>
        /// The requested font data, or null if the asset could not be retrieved.
        /// </returns>
        FontData? GetFontData(string key);
    }
}
