using Fletch.Core.Diagnostics;
using Fletch.Core.LifeCycle;
using Fletch.Core.Platform;
using Fletch.Core.Time;
using Fletch.Engine.Components;
using Fletch.Engine.Model;
using Fletch.Engine.Systems;
using Fletch.Engine.Systems.Scenes;
using Fletch.Rendering.Abstractions.Backends;
using Fletch.Rendering.Abstractions.Managers;
using Fletch.Rendering.Components;
using Fletch.Rendering.Managers;

namespace Fletch.Rendering.Systems
{
    internal class ScreenRenderingSystem : SceneSubsystem, IRenderable
    {
        private readonly IFletchContextLogger<WorldRenderingSystem> logger;

        private readonly IRenderingBackend renderingBackend;

        private readonly ICameraManager cameraManager;

        private readonly IRenderSurface screenSurface;

        private readonly ScreenSpriteManager spriteManager;

        public ScreenRenderingSystem(
            IFletchContextLogger<WorldRenderingSystem> logger,
            IRenderingBackend renderingBackend,
            ICameraManager cameraManager,
            IRenderSurface screenSurface)
        {
            this.logger = logger;
            this.renderingBackend = renderingBackend;
            this.cameraManager = cameraManager;
            this.screenSurface = screenSurface;

            spriteManager = new ScreenSpriteManager();
        }

        public override void AttachToScene(Scene scene)
        {
            base.AttachToScene(scene);

            scene.SystemManager.RegisterSystem(this, SystemExecutionOrder.UIRender, 0);

            scene.AddSystemComponentRegistration(typeof(ScreenSpriteRenderer), OnScreenSpriteRendererChange);
            scene.AddSystemComponentRegistration(typeof(TextRenderer), OnScreenTextRendererChange);
        }

        /// <summary>
        /// This is in the UI rendering phase, set in <see cref="AttachToScene(Scene)"/>
        /// </summary>
        public void Render(FrameTime frameTime)
        {
            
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

                    break;

                case ComponentChangeType.Removed:

                    break;

                case ComponentChangeType.Modified:
                    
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


                    break;

                case ComponentChangeType.Removed:

                    break;

                case ComponentChangeType.Modified:

                    break;

                default: break;
            }
        }
    }
}
