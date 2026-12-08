using Fletch.Core.Diagnostics;
using Fletch.Core.EngineConfig;
using Fletch.Core.LifeCycle;
using Fletch.Core.Math.Geometry;
using Fletch.Core.Platform;
using Fletch.Core.Time;
using Fletch.Engine.Components;
using Fletch.Engine.Hierarchy.Objects;
using Fletch.Engine.Model;
using Fletch.Engine.Systems;
using Fletch.Engine.Systems.Scenes;
using Fletch.Rendering.Abstractions.Backends;
using Fletch.Rendering.Abstractions.Cameras;
using Fletch.Rendering.Abstractions.Managers;
using Fletch.Rendering.Components;
using Fletch.Rendering.Managers;
using Fletch.Rendering.Model;

namespace Fletch.Rendering.Systems
{
    internal class ScreenRenderingSystem : SceneSubsystem, IRenderable, IDisposable
    {
        private readonly IFletchContextLogger<ScreenRenderingSystem> logger;

        private readonly IRenderingBackend renderingBackend;

        private readonly ICameraManager cameraManager;

        private readonly IRenderSurface screenSurface;

        private ScreenSpriteManager screenSpriteManager;

        public ScreenRenderingSystem(
            IFletchContextLogger<ScreenRenderingSystem> logger,
            IRenderingBackend renderingBackend,
            ICameraManager cameraManager,
            IRenderSurface screenSurface)
        {
            this.logger = logger;
            this.renderingBackend = renderingBackend;
            this.cameraManager = cameraManager;
            this.screenSurface = screenSurface;
        }

        public override void AttachToScene(Scene scene)
        {
            screenSpriteManager = new ScreenSpriteManager(scene);

            base.AttachToScene(scene);

            scene.SystemManager.RegisterSystem(this, SystemExecutionOrder.UIRender, 0);

            scene.AddSystemComponentRegistration(typeof(ScreenSpriteRenderer), OnScreenSpriteRendererChange);
            scene.AddSystemComponentRegistration(typeof(TextRenderer), OnScreenTextRendererChange);

            scene.HierarchyChanged += OnHierarchyChange; //TODO unsubscribe on dispose
        }

        private void OnHierarchyChange(SceneObject obj)
        {
            screenSpriteManager.SetDirty();
        }

        /// <summary>
        /// This is in the UI rendering phase, set in <see cref="AttachToScene(Scene)"/>
        /// </summary>
        public void Render(FrameTime frameTime)
        {
            screenSpriteManager.Refresh();

            if (!screenSurface.IsValid)
                return;

            for (int i = 0; i < cameraManager.Cameras.Length; i++)
            {
                Camera2D frontendCamera = cameraManager.Cameras[i];

                if (!frontendCamera.IsEnabled)
                    continue;

                ICamera? backendCamera = cameraManager.GetBackendCameraFromBinding(frontendCamera);

                if (backendCamera == null)
                {
                    throw new InvalidOperationException(
                        $"Camera2D has no backend binding. " +
                        $"GameObject='{frontendCamera.GameObject?.Name ?? "<null>"}', " +
                        $"IsMain={frontendCamera.IsMainCamera}.");
                }

                backendCamera.SetZoom(frontendCamera.Zoom);
                backendCamera.SetPosition(frontendCamera.Position);

                RectangleFloat visibleArea = backendCamera.GetVisibleArea();

                if (frontendCamera.IsMainCamera || frontendCamera.Viewport.Equals(RectangleInt.Zero))
                {
                    renderingBackend.BeginCamera(
                        backendCamera,
                        new RectangleInt(0, 0, EngineConfig.VirtualResolution.X, EngineConfig.VirtualResolution.Y),
                        SpriteOrderMode.SubmissionOrder,
                        frontendCamera.BlendMode,
                        frontendCamera.SamplerMode
                    );
                }
                else
                {
                    renderingBackend.BeginCamera(
                        backendCamera,
                        frontendCamera.Viewport,
                        SpriteOrderMode.SubmissionOrder,
                        frontendCamera.BlendMode,
                        frontendCamera.SamplerMode
                    );
                }

                screenSpriteManager.RenderAll(renderingBackend.SpriteBatcher, visibleArea);

                renderingBackend.EndCamera();
            }
        }

        private void OnScreenSpriteRendererChange(Component component, ComponentChangeType changeType)
        {
            if (component is not ScreenSpriteRenderer sprite)
            {
                throw new InvalidOperationException($"Expected component of type {typeof(ScreenSpriteRenderer)}, but got {component.GetType()}.");
            }

            switch (changeType)
            {
                case ComponentChangeType.Added:
                    screenSpriteManager.RegisterRenderer(sprite);
                    screenSpriteManager.SetDirty();

                    break;

                case ComponentChangeType.Removed:
                    screenSpriteManager.UnRegisterRenderer(sprite);
                    screenSpriteManager.SetDirty();

                    break;

                case ComponentChangeType.Modified:
                    screenSpriteManager.SetDirty();

                    break;

                default: break;
            }
        }

        private void OnScreenTextRendererChange(Component component, ComponentChangeType changeType)
        {
            if (component is not TextRenderer text)
            {
                throw new InvalidOperationException($"Expected component of type {typeof(TextRenderer)}, but got {component.GetType()}.");
            }

            switch (changeType)
            {
                case ComponentChangeType.Added:
                    screenSpriteManager.RegisterRenderer(text);
                    screenSpriteManager.SetDirty();

                    break;

                case ComponentChangeType.Removed:
                    screenSpriteManager.UnRegisterRenderer(text);
                    screenSpriteManager.SetDirty();

                    break;

                case ComponentChangeType.Modified:
                    screenSpriteManager.SetDirty();
                    break;

                default: break;
            }
        }

        public void Dispose()
        {
            // TODO
        }
    }
}
