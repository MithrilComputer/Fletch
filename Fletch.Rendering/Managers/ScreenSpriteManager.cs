using Fletch.Core.Math.Geometry;
using Fletch.Engine.Model;
using Fletch.Rendering.Abstractions.Drawing;
using Fletch.Rendering.Components;
using System.Numerics;

namespace Fletch.Rendering.Managers
{
    internal class ScreenSpriteManager : IDisposable
    {
        private readonly TrackedSet<ScreenSpriteRenderer> spriteRenderers;

        private readonly TrackedSet<TextRenderer> textRenderers;

        private bool isDisposed = false;

        public ScreenSpriteManager()
        {
            spriteRenderers = new TrackedSet<ScreenSpriteRenderer>();
            textRenderers = new TrackedSet<TextRenderer>();
        }

        public void RegisterRenderer(ScreenSpriteRenderer renderer)
        {
            ObjectDisposedException.ThrowIf(isDisposed, this);

            spriteRenderers.MarkToAdd(renderer);
        }

        public void RegisterRenderer(TextRenderer renderer)
        {
            ObjectDisposedException.ThrowIf(isDisposed, this);

            textRenderers.MarkToAdd(renderer);
        }

        public void UnRegisterRenderer(ScreenSpriteRenderer renderer)
        {
            ObjectDisposedException.ThrowIf(isDisposed, this);

            spriteRenderers.MarkToRemove(renderer);
        }

        public void UnRegisterRenderer(TextRenderer renderer)
        {
            ObjectDisposedException.ThrowIf(isDisposed, this);

            textRenderers.MarkToRemove(renderer);
        }

        public void Refresh()
        {
            ObjectDisposedException.ThrowIf(isDisposed, this);

            spriteRenderers.Refresh();
            textRenderers.Refresh();
        }

        public void RenderAll(ISpriteBatcher batcher, RectangleFloat visibleArea)
        {
            ObjectDisposedException.ThrowIf(isDisposed, this);

            RenderSprites(batcher, visibleArea);
            RenderTexts(batcher, visibleArea);
        }

        private void RenderSprites(ISpriteBatcher batcher, RectangleFloat visibleArea)
        {
            /*
            ObjectDisposedException.ThrowIf(isDisposed, this);

            foreach (ScreenSpriteRenderer sprite in spriteRenderers.Items)
            {
                if (!sprite.IsEnabled || sprite.VisualResource.Texture == null || sprite.GameObject == null)
                    continue;

                float spritePPU = sprite.VisualResource.PixelPerWorldUnit;

                Vector2 scale =
                    sprite.GameObject.Transform.WorldScale *
                    sprite.ScaleOffset;

                Vector2 position =
                    sprite.RenderPose.Position + sprite.PositionOffset;

                float rotation =
                    sprite.RenderPose.Rotation + sprite.RotationOffset.Radians;

                Vector2 size = new Vector2(
                    sprite.SourceRectangle?.Width ?? sprite.VisualResource.Texture.Width,
                    sprite.SourceRectangle?.Height ?? sprite.VisualResource.Texture.Height
                );

                if (!IsVisible(
                    visibleArea,
                    size,
                    spritePPU,
                    position,
                    scale,
                    sprite.Origin,
                    rotation))
                    continue;

                Vector2 drawScale = scale / spritePPU;

                float worldUnitsPerPixelForThisSprite = 1.0f / spritePPU;

                Vector2 drawPosition = sprite.RenderPose.Position + sprite.PositionOffset;
                float drawRotation = sprite.RenderPose.Rotation + sprite.RotationOffset.Radians;

                batcher.Draw(
                    texture: sprite.VisualResource.Texture,
                    sourceRectangle: sprite.SourceRectangle,
                    position: drawPosition,
                    rotation: drawRotation,
                    scale: drawScale,
                    color: sprite.Color,
                    origin: sprite.Origin,
                    layerDepth: sprite.ZHeight,
                    spriteEffect: sprite.Effect
                );
            }
            */
        }

        private void RenderTexts(ISpriteBatcher batcher, RectangleFloat visibleArea)
        {

        }

        public void Dispose()
        {
            if (isDisposed)
                return;

            isDisposed = true;
        }
    }
}
