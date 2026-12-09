using Fletch.Core.Math.Geometry;
using System.Numerics;

namespace Fletch.Engine.Hierarchy.Transforms
{
    public class Transform
    {
        public Transform? Parent { get; private set; }

        public Vector2 LocalPosition { get; set; } = Vector2.Zero;
        public Vector2 LocalScale { get; set; } = Vector2.One;
        public Rotation LocalRotation { get; private set; }

        public Vector2 WorldPosition => Parent == null ? LocalPosition : Vector2.Transform(LocalPosition, Parent.WorldMatrix);
        public Vector2 WorldScale => Parent == null ? LocalScale : Parent.WorldScale * LocalScale;
        public Rotation WorldRotation => Parent == null ? LocalRotation : new Rotation(Parent.WorldRotation.Degrees + LocalRotation.Degrees);

        public Matrix3x2 LocalMatrix =>
            Matrix3x2.CreateScale(LocalScale) *
            Matrix3x2.CreateRotation(LocalRotation.Radians) *
            Matrix3x2.CreateTranslation(LocalPosition);

        public Matrix3x2 WorldMatrix =>
            Parent == null ? LocalMatrix : LocalMatrix * Parent.WorldMatrix;

        internal Transform(Transform? parent)
        {
            Parent = parent;
            LocalRotation = new Rotation();
        }

        internal void SetParent(Transform? parent)
        {
            Parent = parent;
        }
    }
}
