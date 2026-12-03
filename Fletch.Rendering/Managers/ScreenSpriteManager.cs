using Fletch.Core.Math.Geometry;
using Fletch.Engine.Model;
using Fletch.Rendering.Abstractions.Drawing;
using Fletch.Rendering.Components;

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
