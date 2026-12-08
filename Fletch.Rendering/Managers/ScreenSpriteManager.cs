using Fletch.Core.Collections;
using Fletch.Core.Math.Geometry;
using Fletch.Engine.Components;
using Fletch.Engine.Hierarchy.Objects;
using Fletch.Engine.Systems.Scenes;
using Fletch.Rendering.Abstractions.Drawing;
using Fletch.Rendering.Components;
using System.Collections;
using System.ComponentModel;
using System.Numerics;

namespace Fletch.Rendering.Managers
{
    internal class ScreenSpriteManager : IDisposable
    {
        private readonly TrackedSet<UIComponent> screenRenderers;


        private readonly HashSet<UIObject> renderableObjects;

        private readonly List<UIComponent> orderedRenderers;

        private readonly HashSet<UIObject> requiredObjects;

        private readonly HashSet<UIComponent> registeredRenderers;

        private readonly Stack<UIObject> nodeWork;


        private bool isDisposed = false;

        private bool sceneHierarchyDirty = true;

        private readonly Scene scene;

        public ScreenSpriteManager(Scene scene)
        {
            screenRenderers = new TrackedSet<UIComponent>();

            renderableObjects = new HashSet<UIObject>();
            orderedRenderers = new List<UIComponent>();
            requiredObjects = new HashSet<UIObject>();
            registeredRenderers = new HashSet<UIComponent>();
            nodeWork = new Stack<UIObject>();

            this.scene = scene;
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

        public void SetDirty()
        {
            if (sceneHierarchyDirty)
                return;

            sceneHierarchyDirty = true;
        }

        private void ClearDirty()
        {
            sceneHierarchyDirty = false;
        }

        private void OrderComponentList(IReadOnlyList<UIObject> roots)
        {
            if (!sceneHierarchyDirty)
                return;

            renderableObjects.Clear();
            requiredObjects.Clear();
            registeredRenderers.Clear();
            orderedRenderers.Clear();
            nodeWork.Clear();

            foreach (UIComponent renderer in screenRenderers.Items)
            {
                UIObject? owner = renderer.UIObject;

                if (owner == null)
                    continue;

                registeredRenderers.Add(renderer);
                renderableObjects.Add(owner);
            }

            foreach (UIObject obj in renderableObjects)
            {
                UIObject? current = obj;

                while (current != null)
                {
                    if (!requiredObjects.Add(current))
                        break;

                    current = current.Parent;
                }
            }

            for (int i = roots.Count - 1; i >= 0; i--)
            {
                if (requiredObjects.Contains(roots[i]))
                    nodeWork.Push(roots[i]);
            }

            while (nodeWork.Count > 0)
            {
                UIObject current = nodeWork.Pop();

                if (renderableObjects.Contains(current))
                {
                    foreach (IRenderingComponent component in
                        current.GetComponents<IRenderingComponent>())
                    {
                        UIComponent uiComponent = (UIComponent)component;

                        if (registeredRenderers.Contains(uiComponent))
                            orderedRenderers.Add(uiComponent);
                    }
                }

                for (int i = current.Children.Count - 1; i >= 0; i--)
                {
                    UIObject child = current.Children[i];

                    if (requiredObjects.Contains(child))
                        nodeWork.Push(child);
                }
            }

            ClearDirty();
        }

        public void RenderAll(ISpriteBatcher batcher, RectangleFloat visibleArea)
        {
            ObjectDisposedException.ThrowIf(isDisposed, this);

            OrderComponentList(scene.UIObjectRoots);

            if (orderedRenderers.Count <= 0)
                return;

            foreach (UIComponent renderableComponent in orderedRenderers)
            {
                switch(renderableComponent)
                {
                    case TextRenderer textRenderer:

                        RenderTexts(batcher, visibleArea, textRenderer);

                        break;

                    case ScreenSpriteRenderer spriteRenderer:

                        RenderSprite(batcher, visibleArea, spriteRenderer);

                        break;
                }
            }

        }

        private void RenderSprite(ISpriteBatcher batcher, RectangleFloat visibleArea, ScreenSpriteRenderer sprite)
        {
            ObjectDisposedException.ThrowIf(isDisposed, this);

            if (sprite.VisualResource.Texture == null || sprite.UIObject == null)
                return;
            /*
            batcher.Draw(

            );
            */
        }

        private void RenderTexts(ISpriteBatcher batcher, RectangleFloat visibleArea, TextRenderer renderer)
        {
            ObjectDisposedException.ThrowIf(isDisposed, this);

            if (renderer.UIObject == null)
                return;

            /*
            batcher.Draw(

            );
            */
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
