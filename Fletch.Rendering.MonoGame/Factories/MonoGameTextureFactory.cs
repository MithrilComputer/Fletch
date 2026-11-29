using Fletch.Core.Diagnostics;
using Fletch.Rendering.Abstractions.Assets;
using Fletch.Rendering.Abstractions.Factories;
using Fletch.Rendering.Abstractions.Resources;
using Fletch.Rendering.Model.TextureData;
using Fletch.Rendering.MonoGame.Resources;
using Microsoft.Xna.Framework.Graphics;
using FletchColor = Fletch.Core.Colors.Color;
using XnaColor = Microsoft.Xna.Framework.Color;

namespace Fletch.Rendering.MonoGame.Factories
{
    /// <summary>
    /// <para>
    /// Loads textures directly from image files on disk (PNG, JPG, etc.)
    /// without using the MonoGame content pipeline.
    /// </para>
    /// <para>
    /// This factory:
    /// - caches textures so the same file is only loaded once
    /// - owns and disposes of all cached textures
    /// - creates solid-color textures on demand
    /// - provides a reusable single-pixel white texture
    /// </para>
    /// </summary>
    internal sealed class MonoGameTextureFactory : ITextureFactory, IDisposable
    {
        /// <summary>
        /// Graphics device required to allocate GPU textures.
        /// The factory does NOT own this and must NOT dispose it.
        /// Ill kill you if you dispose >;3
        /// </summary>
        private readonly GraphicsDevice graphicsDevice;

        private readonly Dictionary<string, ITexture> textureCache = new Dictionary<string, ITexture>();

        private readonly IFletchContextLogger<MonoGameTextureFactory> logger;

        private readonly ITextureAssetProvider textureAssetProvider;

        private bool isDisposed;

        /// <inheritdoc/>
        public ITexture SinglePixelTexture { get; }

        /// <summary>
        /// Creates the texture factory and immediately constructs the 1x1 white pixel texture.
        /// </summary>
        public MonoGameTextureFactory(GraphicsDevice graphicsDevice, IFletchContextLogger<MonoGameTextureFactory> logger, ITextureAssetProvider textureAssetProvider)
        {
            this.graphicsDevice = graphicsDevice;

            this.logger = logger;
            this.textureAssetProvider = textureAssetProvider;

            Texture2D pixelTexture = new Texture2D(graphicsDevice, 1, 1);
            pixelTexture.SetData([XnaColor.White]);
            SinglePixelTexture = new MonoGameTexture(pixelTexture);
        }

        /// <inheritdoc/>
        public ITexture CreateSolidColor(int width, int height, FletchColor color)
        {
            Texture2D texture = new Texture2D(graphicsDevice, width, height);

            XnaColor xnaColor = new XnaColor(color.R, color.G, color.B, color.A);

            XnaColor[] data = new XnaColor[width * height];

            for (int i = 0; i < data.Length; i++)
            {
                data[i] = xnaColor;
            }

            texture.SetData(data);

            return new MonoGameTexture(texture);
        }

        /// <inheritdoc/>
        public ITexture Load(string path)
        {
            if (textureCache.TryGetValue(path, out ITexture? cachedTexture))
                return cachedTexture;

            Texture2D texture = LoadTextureFromFile(path);

            ITexture fletchTexture = new MonoGameTexture(texture);
            textureCache[path] = fletchTexture;

            return fletchTexture;
        }

        private Texture2D LoadTextureFromFile(string path)
        {
            TextureData? data = textureAssetProvider.GetTextureData(path);

            if(data == null)
                throw new NullReferenceException();

            Texture2D texture = new Texture2D(graphicsDevice, data.Value.Width, data.Value.Height, false, SurfaceFormat.Color);

            texture.SetData(data.Value.Data);

            return texture;
        }

        public void Dispose()
        {
            if (isDisposed)
                return;

            foreach (ITexture texture in textureCache.Values)
            {
                (texture as IDisposable)?.Dispose();
            }

            textureCache.Clear();

            (SinglePixelTexture as IDisposable)?.Dispose();

            isDisposed = true;
        }
    }
}
