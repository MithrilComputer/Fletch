using Fletch.Core.Colors;
using Fletch.Core.Math.Geometry;
using Fletch.Engine.Components;
using Fletch.Engine.Hierarchy.Objects;
using Fletch.Rendering.Abstractions.Resources;
using Fletch.Rendering.Model;
using System.Numerics;

namespace Fletch.Rendering.Components
{
    internal class ScreenSpriteRenderer : UIComponent
    {
        public ScreenSpriteRenderer(UIObject uiObject) : base(uiObject) {}

        /// <summary>
        /// The sprite or texture to render.
        /// </summary>
        public VisualResource VisualResource { get; set; } = new VisualResource();

        /// <summary>
        /// Optional source rectangle within the sprite texture.
        /// </summary>
        public RectangleFloat? SourceRectangle { get; set; }

        /// <summary>
        /// Tint color applied to the sprite.
        /// </summary>
        public Color Color { get; set; } = Color.White;

        /// <summary>
        /// Local position offset applied to the sprite, relative to the entity transform.
        /// </summary>
        public Vector2 PositionOffset { get; set; } = Vector2.Zero;

        /// <summary>
        /// Local scale multiplier applied to the sprite.
        /// </summary>
        public Vector2 ScaleOffset { get; set; } = Vector2.One;

        /// <summary>
        /// The Rotation Object That Governs the sprite's rotation offset.
        /// </summary>
        public Rotation RotationOffset { get; set; } = new Rotation();

        /// <summary>
        /// Rotational Origin
        /// </summary>
        public Vector2 Origin { get; set; } = new Vector2(0.5f, 0.5f);

        /// <summary>
        /// The current sprite effect applied to the sprite.
        /// </summary>
        public SpriteEffect Effect { get; set; } = SpriteEffect.None;
    }
}
