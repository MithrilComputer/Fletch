using Fletch.Rendering.Abstractions.Resources;

namespace Fletch.Rendering.Abstractions.Factories
{
    public interface IFontFactory
    {
        /// <summary>
        /// Retrieves or creates a font of the specified path and size.
        /// </summary>
        /// <param name="path">The font asset path.</param>
        /// <param name="size">The font size.</param>
        /// <returns>The requested font.</returns>
        IFont GetFont(string path, int size = 128);

        /// <summary>
        /// Attempts to retrieve or create a font.
        /// </summary>
        /// <param name="path">The font asset path.</param>
        /// <param name="font">The resulting font, or null on failure.</param>
        /// <param name="size">The font size.</param>
        /// <returns>True if successful; otherwise false.</returns>
        bool TryGetFont(string path, out IFont? font, int size = 128);
    }
}
