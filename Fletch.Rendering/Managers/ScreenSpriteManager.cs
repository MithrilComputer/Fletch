using Fletch.Core.Math.Geometry;
using Fletch.Engine.Components;
using Fletch.Engine.Hierarchy.Objects;
using Fletch.Engine.Model;
using Fletch.Rendering.Abstractions.Drawing;
using Fletch.Rendering.Components;
using System.ComponentModel;
using System.Numerics;

namespace Fletch.Rendering.Managers
{
    internal class ScreenSpriteManager : IDisposable
    {
        private readonly TrackedSet<UIComponent> screenRenderers;

        private bool isDisposed = false;

        public ScreenSpriteManager()
        {
            screenRenderers = new TrackedSet<UIComponent>();
        }

        public void RegisterRenderer(UIComponent renderer)
        {
            ObjectDisposedException.ThrowIf(isDisposed, this);

            screenRenderers.MarkToAdd(renderer);
        }

        public void UnRegisterRenderer(UIComponent renderer)
        {
            ObjectDisposedException.ThrowIf(isDisposed, this);

            screenRenderers.MarkToRemove(renderer);
        }

        public void Refresh()
        {
            ObjectDisposedException.ThrowIf(isDisposed, this);

            screenRenderers.Refresh();
        }

        public void RenderAll(ISpriteBatcher batcher, RectangleFloat visibleArea)
        {
            ObjectDisposedException.ThrowIf(isDisposed, this);

            List<UIComponent> renderQueue = new List<UIComponent>();

            foreach (UIComponent component in uiObject.Components)
            {
                if (component is ScreenSpriteRenderer or ScreenTextRenderer)
                    renderQueue.Add(component);
            }

            foreach (UIObject child in uiObject.Children)
            {
                BuildRenderQueue(child);
            }

        }

        private void RenderSprite(ISpriteBatcher batcher, RectangleFloat visibleArea, ScreenSpriteRenderer sprite)
        {
            ObjectDisposedException.ThrowIf(isDisposed, this);

            if (sprite.VisualResource.Texture == null || sprite.UIObject == null)
                return;

            batcher.Draw(

            );
        }

        private void RenderTexts(ISpriteBatcher batcher, RectangleFloat visibleArea)
        {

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
        }
    }
}
