using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Sunnyland.GameFramework
{
	public class CameraSystem
	{
		public float Zoom { get; set; } = 1f;
		private Rectangle worldBounds;
		private Vector2 location;
		public Vector2 Location
		{
			get
			{
				float x = MathHelper.Clamp(location.X, Bounds.Width / 2, worldBounds.Width - Bounds.Width / 2);
				float y = MathHelper.Clamp(location.Y, Bounds.Height / 2, worldBounds.Height - Bounds.Height / 2);
				Vector2 clampedLocation = new Vector2(x, y);
				return clampedLocation;
			}
			set
			{
				location = value;
			}
		}
		public float Rotation { get; set; } = 0f;

		private Rectangle Bounds { get; set; }

		public Matrix TransformMatrix
		{
			get {
				return
					Matrix.CreateTranslation(new Vector3(-(int)Math.Round(Location.X), -(int)Math.Round(Location.Y), 0)) *
					Matrix.CreateRotationZ(Rotation) *
					Matrix.CreateScale(Zoom) *
					Matrix.CreateTranslation(new Vector3(Bounds.Width * 0.5f, Bounds.Height * 0.5f, 0));
			}
		}


		public CameraSystem(Rectangle viewport, Rectangle worldBounds)
		{
			Bounds = viewport;
			this.worldBounds = worldBounds;
		}

		public Vector2 ScreenToWorld(Vector2 screenPosition)
		{
			return Vector2.Transform(screenPosition, Matrix.Invert(TransformMatrix));
		}

		public Vector2 WorldToScreen(Vector2 worldPosition)
		{
			return Vector2.Transform(worldPosition, TransformMatrix);
		}




		public Rectangle VisibleArea
		{
			get
			{
				var inverseViewMatrix = Matrix.Invert(TransformMatrix);
				var tl = Vector2.Transform(Vector2.Zero, inverseViewMatrix);
				var tr = Vector2.Transform(new Vector2(Bounds.X, 0), inverseViewMatrix);
				var bl = Vector2.Transform(new Vector2(0, Bounds.Y), inverseViewMatrix);
				var br = Vector2.Transform(new Vector2(Bounds.Width, Bounds.Height), inverseViewMatrix);
				var min = new Vector2(
					MathHelper.Min(tl.X, MathHelper.Min(tr.X, MathHelper.Min(bl.X, br.X))),
					MathHelper.Min(tl.Y, MathHelper.Min(tr.Y, MathHelper.Min(bl.Y, br.Y))));
				var max = new Vector2(
					MathHelper.Max(tl.X, MathHelper.Max(tr.X, MathHelper.Max(bl.X, br.X))),
					MathHelper.Max(tl.Y, MathHelper.Max(tr.Y, MathHelper.Max(bl.Y, br.Y))));
				return new Rectangle((int)min.X, (int)min.Y, (int)(max.X - min.X), (int)(max.Y - min.Y));
			}
		}
	}
}