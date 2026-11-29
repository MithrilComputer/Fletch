namespace Fletch.Platform.Abstractions.Paths
{
    /// <summary>
    /// Provides platform-specific filesystem paths used by the engine.
    /// </summary>
    public interface IPathProvider
    {
        /// <summary>
        /// Gets the root directory for application data (saves, settings).
        /// </summary>
        string AppDataPath { get; }

        /// <summary>
        /// Gets the directory used for cached data (temporary, regenerable).
        /// </summary>
        string CachePath { get; }

        /// <summary>
        /// Gets the directory used for log files.
        /// </summary>
        string LogsPath { get; }

        /// <summary>
        /// Gets the root directory for game assets.
        /// </summary>
        string AssetFolderDirectory { get; }

        /// <summary>
        /// Resolves an asset-relative path against the application's asset directory.
        /// Fully qualified absolute paths are normalized without changing their base directory.
        /// </summary>
        /// <param name="path">The relative or absolute asset path.</param>
        /// <returns>The normalized absolute path.</returns>
        /// <remarks>
        /// This method does not verify whether the asset exists.
        /// </remarks>
        string ResolveAssetPath(string path);
    }
}
