using Fletch.Core.Time;
using Fletch.Engine.Components;
using Fletch.Engine.Hierarchy.Objects;
using Fletch.Hosting.Abstractions.Contexts;
using Fletch.Physics.Components;
using Fletch.Platform.Abstractions.Paths;
using Fletch.Rendering.Abstractions.Resources;
using Fletch.Rendering.API;
using Fletch.Rendering.Components;
using Fletch.Core.Math.Geometry;
using System;
using System.IO;

namespace Fletch.Sandbox.Scripts
{
    internal class CharaterAnimation : Script
    {
        private float flapTime = 0.09f;

        private float timeKeep = 0f;

        private const float pointPower = 8f;

        private ITexture preFlapTexture;

        private ITexture postFlapTexture;


        private bool hasFlapped = false;


        private SpriteRenderer renderer;


        private readonly RenderingResources render;

        private RigidBody playerRigidBody;

        private readonly IPathProvider pathProvider;


        public CharaterAnimation(GameObject gameObject, IGameContext context) : base(gameObject)
        {
            render = context.Rendering;
            pathProvider = context.PathProvider;
        }

        public override void OnStart()
        {
            renderer = GameObject.GetComponent<SpriteRenderer>();

            playerRigidBody = GameObject.GetComponent<RigidBody>();

            preFlapTexture = render.TextureFactory.Load(Path.Combine(pathProvider.AssetFolderDirectory, "PlayerTwo.png"));

            postFlapTexture = render.TextureFactory.Load(Path.Combine(pathProvider.AssetFolderDirectory, "PlayerOne.png"));

            renderer.VisualResource.Texture = preFlapTexture;

            renderer.SourceRectangle = new RectangleFloat(0, 0, 1f, 1f);
        }

        public override void Update(FrameTime deltaTime)
        {
            playerRigidBody.Rotation = PointAngle();

            if (hasFlapped)
            {
                timeKeep += deltaTime.Delta;

                if (timeKeep >= flapTime)
                {
                    renderer.VisualResource.Texture = preFlapTexture;
                    hasFlapped = false;
                    timeKeep = 0f;
                }
            }
        }

        private float PointAngle()
        {
            float verticalVelocity = playerRigidBody.LinearVelocity.Y;

            return MathF.Atan2(verticalVelocity, pointPower);
        }

        public void OnJump()
        {
            if (hasFlapped)
                return;

            renderer.VisualResource.Texture = postFlapTexture;

            hasFlapped = true;
        }
    }
}
