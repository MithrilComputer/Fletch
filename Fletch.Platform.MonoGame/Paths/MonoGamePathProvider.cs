using Fletch.Platform.Abstractions.Paths;

namespace Fletch.Platform.MonoGame.Paths
{
    internal class MonoGamePathProvider : IPathProvider
    {
        /// <inheritdoc/>
        public string AppDataPath { get; }

        /// <inheritdoc/>
        public string CachePath { get; }

        /// <inheritdoc/>
        public string LogsPath { get; }

        /// <inheritdoc/>
        public string AssetFolderDirectory { get; }

        /// <inheritdoc/>
        public string ResolveAssetPath(string path)
        {
            return Path.GetFullPath(path, AssetFolderDirectory);
        }

        public MonoGamePathProvider(string applicationName)
        {
            if (string.IsNullOrWhiteSpace(applicationName))
                throw new ArgumentException("Application name must be provided.", nameof(applicationName));

            string baseAppData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

            AppDataPath = Path.Combine(baseAppData, applicationName);
            CachePath = Path.Combine(AppDataPath, "Cache");
            LogsPath = Path.Combine(AppDataPath, "Logs");

            AssetFolderDirectory = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "Assets"));

            EnsureDirectory(AppDataPath);
            EnsureDirectory(CachePath);
            EnsureDirectory(LogsPath);
            EnsureDirectory(AssetFolderDirectory);
        }

        private static void EnsureDirectory(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
        }
    }
}
