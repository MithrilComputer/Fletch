using Box2D.NET;
using Fletch.Core.EngineConfig;
using Fletch.Physics.Box2D.Factories;
using Fletch.Physics.Box2D.Helpers;
using Fletch.Physics.Box2D.Model.ResourceHandles;
using Fletch.Physics.Box2D.Registries;
using Fletch.Physics.Model.Info.Collisions;
using Fletch.Physics.Model.Info.IO;
using Fletch.Physics.Model.ResourceHandles;
using System.Diagnostics;
using System.Numerics;

namespace Fletch.Physics.Box2D.Natives
{
    internal class Box2DManager
    {
        private readonly Box2DObjectStateManager objectStateManager;

        private readonly Box2DCollisionEventManager collisionEventManager;

        private readonly ColliderRegistry colliderRegistry;

        public Box2DManager()
        {
            colliderRegistry = new ColliderRegistry();

            objectStateManager = new Box2DObjectStateManager(colliderRegistry);
            collisionEventManager = new Box2DCollisionEventManager(colliderRegistry);

            Warmup();
        }

        private void Warmup()
        {
            long warmupStart = Stopwatch.GetTimestamp();

            B2WorldDef worldDef = B2Types.b2DefaultWorldDef();

            worldDef.gravity = new B2Vec2(0f, -9.81f);
            worldDef.enableSleep = false;
            worldDef.maximumLinearSpeed = 5000f;

            B2WorldId worldId = B2Worlds.b2CreateWorld(in worldDef);

            try
            {
                B2BodyDef groundDef = B2Types.b2DefaultBodyDef();

                groundDef.type = B2BodyType.b2_staticBody;
                groundDef.position = new B2Vec2(0f, 0f);

                B2BodyId groundId = B2Bodies.b2CreateBody(worldId, in groundDef);

                B2ShapeDef groundShapeDef = B2Types.b2DefaultShapeDef();

                B2Shapes.b2CreatePolygonShape(
                    groundId,
                    groundShapeDef,
                    B2Geometries.b2MakeBox(5f, 0.5f));

                B2BodyDef circleDef = B2Types.b2DefaultBodyDef();

                circleDef.type = B2BodyType.b2_dynamicBody;
                circleDef.position = new B2Vec2(0f, 0.85f);
                circleDef.linearVelocity = new B2Vec2(0f, -1f);
                circleDef.isBullet = false;

                B2BodyId circleId = B2Bodies.b2CreateBody(worldId, in circleDef);

                B2ShapeDef circleShapeDef = B2Types.b2DefaultShapeDef();

                circleShapeDef.density = 1f;
                circleShapeDef.enableContactEvents = true;

                B2Circle circle = new B2Circle(
                    new B2Vec2(0f, 0f), 0.5f);

                B2Shapes.b2CreateCircleShape(
                    circleId,
                    circleShapeDef,
                    circle);

                for (int i = 0; i < 60; i++)
                {
                    B2Worlds.b2World_Step(worldId, 1f / 60f, EngineConfig.PhysicsSubStepCount);
                }
            }
            finally
            {
                B2Worlds.b2DestroyWorld(worldId);
            }

            double totalElapsed = Stopwatch.GetElapsedTime(warmupStart).TotalMilliseconds;

            Debug.WriteLine($"Box2D Warmup Completed: {totalElapsed:F3}ms");
        }

        public void Step(IWorldHandle worldHandle, float delta)
        {
            if (worldHandle is not Box2DWorldHandle b2Handle)
                throw new Exception();

            B2Worlds.b2World_Step(b2Handle.Id, delta, EngineConfig.PhysicsSubStepCount);
        }

        public IWorldHandle CreateWorld(Vector2 gravity)
        {
            B2WorldDef worldDef = B2Types.b2DefaultWorldDef();

            worldDef.gravity = new B2Vec2(gravity.X, gravity.Y);

            worldDef.enableSleep = false;

            worldDef.maximumLinearSpeed = 5000f;

            B2WorldId worldId = B2Worlds.b2CreateWorld(in worldDef);

            return new Box2DWorldHandle(worldId);
        }

        public IBodyHandle CreateBody(IWorldHandle worldHandle, BodyWriteState writeState)
        {
            if (worldHandle is not Box2DWorldHandle b2dWorldHandle)
                throw new Exception();

            B2BodyDef newBodyDef = B2Types.b2DefaultBodyDef();

            newBodyDef.type = FletchB2Converter.ConvertToB2(writeState.Mode);

            newBodyDef.position = new B2Vec2(
                writeState.Position.X,
                writeState.Position.Y
            );

            newBodyDef.rotation = new B2Rot(
                MathF.Cos(writeState.Rotation),
                MathF.Sin(writeState.Rotation)
            );

            newBodyDef.linearVelocity = new B2Vec2(
                writeState.LinearVelocity.X,
                writeState.LinearVelocity.Y
            );

            newBodyDef.angularVelocity = writeState.AngularVelocity;

            newBodyDef.gravityScale = writeState.GravityScale;

            newBodyDef.linearDamping = writeState.LinearDamping;

            newBodyDef.angularDamping = writeState.AngularDamping;

            newBodyDef.motionLocks = new B2MotionLocks(
                writeState.LockX,
                writeState.LockY,
                writeState.FixedRotation
            );

            newBodyDef.isEnabled = writeState.Enabled;

            newBodyDef.isBullet = writeState.UseInterpolation;

            B2BodyId newBodyId = B2Bodies.b2CreateBody(b2dWorldHandle.Id, in newBodyDef);

            return new Box2DBodyHandle(newBodyId);
        }

        public IColliderHandle CreateCollider(IBodyHandle body, ColliderWriteState writeState)
        {
            if (body is not Box2DBodyHandle b2BodyHandle)
                throw new Exception();

            B2ShapeDef newShapeDef = ShapeDefinitionFactory.CreateShapeDef(writeState.Material, writeState.IsSensor, writeState.Filter, writeState.Mass);

            B2ShapeId newShapeId = B2Shapes.b2CreatePolygonShape(b2BodyHandle.Id, newShapeDef, B2Geometries.b2MakeBox(100f, 1f));

            objectStateManager.SetShapeData(newShapeId, writeState.Shape, writeState.Rotation, writeState.Offset);

            Box2DColiderHandle colliderHandle = new Box2DColiderHandle(newShapeId);

            colliderRegistry.RegisterCollider(colliderHandle);

            return colliderHandle;
        }

        public void DestroyResource(IWorldHandle world)
        {
            if (world is not Box2DWorldHandle b2WorldHandle)
                throw new Exception();

            B2Worlds.b2DestroyWorld(b2WorldHandle.Id);
        }

        public void DestroyResource(IBodyHandle body)
        {
            if (body is not Box2DBodyHandle b2BodyHandle)
                throw new Exception();

            B2Bodies.b2DestroyBody(b2BodyHandle.Id);
        }

        public void DestroyResource(IColliderHandle colliderHandle)
        {
            if (colliderHandle is not Box2DColiderHandle b2ColliderHandle)
                throw new Exception();

            colliderRegistry.RemoveRegistration(b2ColliderHandle);

            B2Shapes.b2DestroyShape(b2ColliderHandle.Id, true);
        }


        public void SetBodyState(IBodyHandle bodyHandle, in BodyWriteState writeState)
        {
            if (bodyHandle is not Box2DBodyHandle b2BodyHandle)
                throw new Exception();

            objectStateManager.WriteStateToBody(b2BodyHandle.Id, writeState);
        }

        public BodyReadState GetBodyState(IBodyHandle bodyHandle)
        {
            if (bodyHandle is not Box2DBodyHandle b2BodyHandle)
                throw new Exception();

            Vector2 position =
                FletchB2Converter.ConvertToFletch(
                    B2Bodies.b2Body_GetPosition(b2BodyHandle.Id));

            float rotation = FletchB2Converter.B2RotToRad(
                B2Bodies.b2Body_GetRotation(b2BodyHandle.Id));

            Vector2 linearVelocity = FletchB2Converter.ConvertToFletch(
                B2Bodies.b2Body_GetLinearVelocity(b2BodyHandle.Id));

            float angularVelocity = B2Bodies.b2Body_GetAngularVelocity(b2BodyHandle.Id);

            bool isAwake = B2Bodies.b2Body_IsAwake(b2BodyHandle.Id);

            return new BodyReadState(
                position,
                rotation,
                linearVelocity,
                angularVelocity,
                isAwake
                );
        }

        public void SetColliderState(IColliderHandle colliderHandle, ColliderWriteState writeState)
        {
            if (colliderHandle is not Box2DColiderHandle b2colliderHandle)
                throw new Exception();

            objectStateManager.WriteStateToCollider(b2colliderHandle, writeState);
        }

        public IReadOnlyCollection<BackendCollisionEvent> GetCollisionEvents(IWorldHandle worldHandle)
        {
            if (worldHandle is not Box2DWorldHandle b2WorldHandle)
                throw new Exception();

            return collisionEventManager.GetCollisionEvents(b2WorldHandle.Id);
        }
    }
}
