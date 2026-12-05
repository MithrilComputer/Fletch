using Fletch.Core.Math.Geometry;
using Fletch.Rendering.Abstractions.Drawing;
using Fletch.Rendering.Abstractions.Resources;
using Fletch.Rendering.Model;
using FontStashSharp;
using Microsoft.Xna.Framework.Graphics;
using System.Numerics;
using FletchColor = Fletch.Core.Colors.Color;
using FletchSpriteEffect = Fletch.Rendering.Model.SpriteEffect;
using SystemVector = System.Numerics.Vector2;
using XnaColor = Microsoft.Xna.Framework.Color;
using XnaMatrix = Microsoft.Xna.Framework.Matrix;
using XnaRectangle = Microsoft.Xna.Framework.Rectangle;
using XnaSpriteEffect = Microsoft.Xna.Framework.Graphics.SpriteEffects;
using XnaVector = Microsoft.Xna.Framework.Vector2;

namespace Fletch.Rendering.MonoGame.Drawing
{
    internal sealed class MonoGameSpriteBatcher : ISpriteBatcher, IDisposable
    {
        private readonly SpriteBatch spriteBatch;

        /// <inheritdoc/>
        public bool IsBatchOpen { get; private set; }

        public MonoGameSpriteBatcher(GraphicsDevice graphicsDevice)
        {
            spriteBatch = new SpriteBatch(graphicsDevice);
        }

        /// <inheritdoc/>
        public void BeginBatch(
            Matrix3x2 transformMatrix,
            SpriteOrderMode sortMode = SpriteOrderMode.FrontToBack,
            BlendMode blendMode = BlendMode.Alpha,
            SamplerMode samplerMode = SamplerMode.Linear)
        {
            if (IsBatchOpen)
                throw new InvalidOperationException("Begin called while a batch is already open. Call End() first.");

            BlendState blendState = ConvertFromFletchType(blendMode);

            SamplerState samplerState = ConvertFromFletchType(samplerMode);

            SpriteSortMode sortState = ConvertFromFletchType(sortMode);

            XnaMatrix transform = new XnaMatrix(
                transformMatrix.M11, transformMatrix.M12, 0, 0,
                transformMatrix.M21, transformMatrix.M22, 0, 0,
                0, 0, 1, 0,
                transformMatrix.M31, transformMatrix.M32, 0, 1);

            spriteBatch.Begin(
                sortMode: sortState,
                blendState: blendState,
                samplerState: samplerState,
                depthStencilState: DepthStencilState.None,
                rasterizerState: RasterizerState.CullNone,
                effect: null,
                transformMatrix: transform
                );

            IsBatchOpen = true;
        }

        /// <inheritdoc/>
        public void EndBatch()
        {
            if (!IsBatchOpen)
                throw new InvalidOperationException("End called while no batch is open. Call Begin() first.");
            spriteBatch.End();
            IsBatchOpen = false;
        }

        /// <inheritdoc/>
#pragma warning disable S107 // Method has many parameters by design
        public void Draw(
            ITexture texture,
            SystemVector position,
            RectangleFloat? sourceRectangle,
            FletchColor color,
            float rotation,
            SystemVector origin,
            SystemVector scale,
            byte layerDepth,
            FletchSpriteEffect spriteEffect = FletchSpriteEffect.None)
        {
            if (!IsBatchOpen)
                throw new InvalidOperationException("Draw called before Begin.");

            if (texture is null)
                throw new ArgumentNullException(nameof(texture));

            if (texture is not Resources.MonoGameTexture mgTexture)
                throw new InvalidOperationException("ITexture is not a MonoGame texture instance for this backend.");

            if (texture.Height == 0 || texture.Width == 0)
                return;

            Texture2D xnaTexture = mgTexture.Texture;

            RectangleFloat uvRect = sourceRectangle ?? new RectangleFloat(0, 0, 1f, 1f);

            RectangleFloat rect = new RectangleFloat(
                uvRect.Left * texture.Width,
                uvRect.Top * texture.Height,
                uvRect.Width * texture.Width,
                uvRect.Height * texture.Height
            );

            XnaRectangle xnaRectangle = ConvertFromFletchType(rect);
            XnaColor xnaColor = ConvertFromFletchType(color);
            XnaSpriteEffect effects = ConvertFromFletchType(spriteEffect) ^ XnaSpriteEffect.FlipVertically;

            var originPixels = new XnaVector(
                origin.X * xnaRectangle.Width,
                origin.Y * xnaRectangle.Height
            );
            
            float layerDepthNormalized = Math.Clamp(layerDepth / 255f, 0f, 1f);

            spriteBatch.Draw(
                texture: xnaTexture,
                position: new XnaVector(position.X, position.Y),
                sourceRectangle: xnaRectangle,
                color: xnaColor,
                rotation: rotation,
                origin: new XnaVector(originPixels.X, originPixels.Y),
                scale: new XnaVector(scale.X, scale.Y),
                effects: effects,
                layerDepth: layerDepthNormalized
                );
        }

        /// <inheritdoc/>
        public void Draw(ITexture texture,
            SystemVector position,
            FletchColor color,
            byte layerDepth,
            FletchSpriteEffect spriteEffect = FletchSpriteEffect.None)
        {
            Draw(texture,
                position,
                sourceRectangle: null,
                color: color,
                rotation: 0f,
                origin: SystemVector.Zero,
                scale: new SystemVector(1f, 1f),
                layerDepth: layerDepth,
                spriteEffect: spriteEffect);
        }

        /// <inheritdoc/>
        public void Draw(
            ITexture texture,
            SystemVector position,
            RectangleFloat sourceRectangle,
            FletchColor color,
            byte layerDepth = 0,
            FletchSpriteEffect spriteEffect = FletchSpriteEffect.None)
        {
            Draw(texture,
                position,
                sourceRectangle,
                color,
                rotation: 0f,
                origin: SystemVector.Zero,
                scale: new SystemVector(1f, 1f),
                layerDepth: layerDepth,
                spriteEffect: spriteEffect);
        }

        /// <inheritdoc/>
        public void Draw(
            ITexture texture,
            RectangleFloat destinationRectangle,
            RectangleFloat sourceRectangle,
            FletchColor color,
            byte layerDepth = 0,
            FletchSpriteEffect spriteEffect = FletchSpriteEffect.None)
        {
            Draw(texture,
                position: new SystemVector(destinationRectangle.X, destinationRectangle.Y),
                sourceRectangle: sourceRectangle,
                color: color,
                rotation: 0f,
                origin: SystemVector.Zero,
                scale: new SystemVector(
                    destinationRectangle.Width / sourceRectangle.Width,
                    destinationRectangle.Height / sourceRectangle.Height),
                layerDepth: layerDepth,
                spriteEffect: spriteEffect);
        }

        /// <inheritdoc/>
        public void DrawToRect(
            ITexture texture,
            RectangleFloat destinationRectangle,
            FletchColor color,
            RectangleFloat? sourceRectangle = null,
            byte layerDepth = 0,
            FletchSpriteEffect spriteEffect = FletchSpriteEffect.None)
        {
            if (!IsBatchOpen)
                throw new InvalidOperationException("Draw called before Begin.");

            if (texture is not Resources.MonoGameTexture mgTexture)
                throw new InvalidOperationException("ITexture is not a MonoGame texture instance for this backend.");

            XnaRectangle xnaDestination = ConvertFromFletchType(destinationRectangle);
            XnaRectangle? xnaSource = sourceRectangle.HasValue ? ConvertFromFletchType(sourceRectangle.Value) : (XnaRectangle?)null;

            XnaSpriteEffect flipState = ConvertFromFletchType(spriteEffect);

            spriteBatch.Draw(
                mgTexture.Texture,
                destinationRectangle: xnaDestination,
                sourceRectangle: xnaSource,
                color: ConvertFromFletchType(color),
                rotation: 0f,
                origin: XnaVector.Zero,
                effects: flipState,
                layerDepth: layerDepth
            );
        }

        /// <inheritdoc/>
        public void DrawString(
            IFont font,
            string text,
            Vector2 position,
            float rotation,
            Vector2 scale,
            FletchColor color,
            Vector2 origin,
            byte layerDepth)
        {
            if (!IsBatchOpen)
                throw new InvalidOperationException("DrawString called before Begin.");

            if (font is not Resources.MonoGameFont monoGameFont)
                throw new InvalidOperationException(
                    "IFont is not a MonoGame font instance for this backend.");

            float layerDepthNormalized = Math.Clamp(layerDepth / 255f, 0f, 1f);

            Vector2 textSize = font.MeasureString(text);

            XnaVector originPixels = new XnaVector(
                origin.X * textSize.X,
                origin.Y * textSize.Y
            );

            spriteBatch.DrawString(
                monoGameFont.SpriteFontBase,
                text,
                new XnaVector(position.X, position.Y),
                ConvertFromFletchType(color),
                rotation: rotation,
                origin: originPixels,
                scale: new XnaVector(scale.X, -scale.Y),
                layerDepth: layerDepthNormalized
            );
        }

        private static SpriteSortMode ConvertFromFletchType(SpriteOrderMode sortMode)
        {
            return sortMode switch
            {
                SpriteOrderMode.SubmissionOrder => SpriteSortMode.Deferred,
                SpriteOrderMode.FrontToBack => SpriteSortMode.FrontToBack,
                SpriteOrderMode.BackToFront => SpriteSortMode.BackToFront,
                _ => SpriteSortMode.Deferred,
            };
        }

        private static BlendState ConvertFromFletchType(BlendMode blendMode)
        {
            return blendMode switch
            {
                BlendMode.Alpha => BlendState.AlphaBlend,
                BlendMode.Additive => BlendState.Additive,
                BlendMode.Opaque => BlendState.Opaque,
                _ => BlendState.AlphaBlend,
            };
        }

        private static SamplerState ConvertFromFletchType(SamplerMode samplerMode)
        {
            return samplerMode switch
            {
                SamplerMode.Linear => SamplerState.LinearClamp,
                SamplerMode.Point => SamplerState.PointClamp,
                _ => SamplerState.LinearClamp,
            };
        }

        private static XnaRectangle ConvertFromFletchType(RectangleFloat rectangle)
        {
            return new XnaRectangle(
                (int)MathF.Round(rectangle.X),
                (int)MathF.Round(rectangle.Y),
                (int)MathF.Round(rectangle.Width),
                (int)MathF.Round(rectangle.Height));
        }

        private static XnaColor ConvertFromFletchType(FletchColor fletchColor)
        {
            return new XnaColor(fletchColor.R, fletchColor.G, fletchColor.B, fletchColor.A);
        }

        private static XnaSpriteEffect ConvertFromFletchType(FletchSpriteEffect fletchSpriteEffect)
        {
            return fletchSpriteEffect switch
            {
                FletchSpriteEffect.None => XnaSpriteEffect.None,
                FletchSpriteEffect.FlipHorizontally => XnaSpriteEffect.FlipHorizontally,
                FletchSpriteEffect.FlipVertically => XnaSpriteEffect.FlipVertically,
                _ => XnaSpriteEffect.None,
            };
        }

        public void Dispose()
        {
            if (IsBatchOpen)
                spriteBatch.End();

            spriteBatch.Dispose();
        }
    }
}
