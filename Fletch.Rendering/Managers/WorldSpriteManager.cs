using Fletch.Core.Collections;
using Fletch.Core.Math.Geometry;
using Fletch.Rendering.Abstractions.Drawing;
using Fletch.Rendering.Components;
using System.Drawing;
using System.Numerics;

namespace Fletch.Rendering.Managers
{
    internal class WorldSpriteManager : IDisposable
    {
        private readonly TrackedSet<WorldTextRenderer> textRenderers = new TrackedSet<WorldTextRenderer>();
        private readonly TrackedSet<SpriteRenderer> spriteRenderers = new TrackedSet<SpriteRenderer>();

        private bool isDisposed = false;

        public WorldSpriteManager() {}  

        public void RegisterRenderer(WorldTextRenderer textRenderer)
        {
            ObjectDisposedException.ThrowIf(isDisposed, this);

            textRenderers.MarkToAdd(textRenderer);
        }

        public void RegisterRenderer(SpriteRenderer spriteRenderer)
        {
            ObjectDisposedException.ThrowIf(isDisposed, this);

            spriteRenderers.MarkToAdd(spriteRenderer);
        }

        public void UnregisterRenderer(WorldTextRenderer textRenderer)
        {
            ObjectDisposedException.ThrowIf(isDisposed, this);

            textRenderers.MarkToRemove(textRenderer);
        }

        public void UnregisterRenderer(SpriteRenderer spriteRenderer)
        {
            ObjectDisposedException.ThrowIf(isDisposed, this);

            spriteRenderers.MarkToRemove(spriteRenderer);
        }

        public void Refresh()
        {
            ObjectDisposedException.ThrowIf(isDisposed, this);

            textRenderers.Refresh();
            spriteRenderers.Refresh();
        }

        public void RenderAll(ISpriteBatcher batcher, RectangleFloat visibleArea)
        {
            ObjectDisposedException.ThrowIf(isDisposed, this);

            RenderSprites(batcher, visibleArea);
            RenderTexts(batcher, visibleArea);
        }

        private void RenderSprites(ISpriteBatcher batcher, RectangleFloat visibleArea)
        {
            ObjectDisposedException.ThrowIf(isDisposed, this);

            foreach (SpriteRenderer sprite in spriteRenderers.Items)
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

                Vector2 drawScale = scale / spritePPU;

                if (!IsVisible(
                    visibleArea,
                    position,
                    size * drawScale,
                    sprite.Origin,
                    rotation))
                    continue;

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
        }


        private void RenderTexts(ISpriteBatcher batcher, RectangleFloat visibleArea)
        {
            ObjectDisposedException.ThrowIf(isDisposed, this);

            foreach (WorldTextRenderer textRenderer in textRenderers.Items)
            {
                if (!textRenderer.IsEnabled ||
                    textRenderer.Font == null ||
                    textRenderer.GameObject == null ||
                    string.IsNullOrEmpty(textRenderer.Text))
                    continue;

                Vector2 drawPosition =
                    textRenderer.RenderPose.Position +
                    textRenderer.PositionOffset;

                float drawRotation =
                    textRenderer.RenderPose.Rotation +
                    textRenderer.RotationOffset.Radians;

                Vector2 worldScale =
                    textRenderer.GameObject.Transform.WorldScale *
                    textRenderer.ScaleOffset;

                Vector2 drawScale =
                    worldScale * (textRenderer.FontSize / textRenderer.Font.NominalSize);

                if (!IsVisible(
                    visibleArea,
                    drawPosition,
                    textRenderer.LocalSize * worldScale,
                    textRenderer.Origin,
                    drawRotation))
                    continue;

                batcher.DrawString(
                    font: textRenderer.Font,
                    text: textRenderer.Text,
                    position: drawPosition,
                    rotation: drawRotation,
                    scale: drawScale,
                    color: textRenderer.Color,
                    origin: textRenderer.Origin,
                    layerDepth: textRenderer.ZHeight
                );
            }
        }

        private static bool IsVisible(
            RectangleFloat visibleArea,
            Vector2 position,
            Vector2 size,
            Vector2 origin,
            float rotation)
        {
            return visibleArea.Intersects(Rectangles.CalculateAABB(position, size, origin, rotation));
        }

        public void Dispose()
        {
            if (isDisposed)
                return;

            isDisposed = true;

            spriteRenderers.Clear();

            textRenderers.Clear();
        }
    }
}