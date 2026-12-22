using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Sunnyland.GameFramework
{
	public class CameraSystem
	{
		public float Zoom { get; set; } = 1f;
		public Rectangle WorldBounds { get; set; }

		public Vector2 ClampedWorldPosition(Vector2 position)
		{
				float clampedBufferWidth = ViewportBounds.Width * LookAhead.X;
				float clampedBufferHeight = ViewportBounds.Height * LookAhead.Y;
				float minX = WorldBounds.Left + clampedBufferWidth;
				float maxX = WorldBounds.Right - (1 - LookAhead.X) * ViewportBounds.Width;
				float minY = WorldBounds.Top + clampedBufferHeight;
				float maxY = WorldBounds.Bottom - (1 - LookAhead.Y) * ViewportBounds.Height;
				float clampedX = MathHelper.Clamp(position.X, minX, maxX);
				float clampedY = MathHelper.Clamp(position.Y, minY, maxY);
				return new Vector2(clampedX, clampedY);
			
		}

		private Vector2 location;

		public Vector2 cameraOffset = new Vector2(0, 0);

		public Vector2 Location
		{
			get
			{
				return ClampedWorldPosition(location).RoundVector2();
			}
			set
			{
				location = value.RoundVector2();
			}
		}

		public float Rotation { get; set; } = 0f;

		public Rectangle ViewportBounds { get; set; }


		public Vector2 LookAhead { get; set; } = new Vector2(.5f, .5f);
		public Matrix TransformMatrix
		{
			get {
				return
					Matrix.CreateTranslation(new Vector3(-Location.X, -Location.Y, 0)) *
					Matrix.CreateRotationZ(Rotation) *
					Matrix.CreateScale(Zoom) *
					Matrix.CreateTranslation(new Vector3((ViewportBounds.Width + cameraOffset.X) * LookAhead.X, (ViewportBounds.Height + cameraOffset.Y) * LookAhead.Y, 0));
			}
		}


		public CameraSystem(Rectangle viewport, Rectangle worldBounds, Vector2 cameraOffset = default)
		{
			ViewportBounds = viewport;
			WorldBounds = worldBounds;
			this.cameraOffset = cameraOffset;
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
				var tr = Vector2.Transform(new Vector2(ViewportBounds.X, 0), inverseViewMatrix);
				var bl = Vector2.Transform(new Vector2(0, ViewportBounds.Y), inverseViewMatrix);
				var br = Vector2.Transform(new Vector2(ViewportBounds.Width, ViewportBounds.Height), inverseViewMatrix);
				var min = new Vector2(
					MathHelper.Min(tl.X, MathHelper.Min(tr.X, MathHelper.Min(bl.X, br.X))),
					MathHelper.Min(tl.Y, MathHelper.Min(tr.Y, MathHelper.Min(bl.Y, br.Y))));
				var max = new Vector2(
					MathHelper.Max(tl.X, MathHelper.Max(tr.X, MathHelper.Max(bl.X, br.X))),
					MathHelper.Max(tl.Y, MathHelper.Max(tr.Y, MathHelper.Max(bl.Y, br.Y))));
				return new Rectangle((int)min.X, (int)min.Y, (int)(max.X - min.X), (int)(max.Y - min.Y));
			}
		}

		public void Update(GameTime gameTime)
		{
			// Update logic for the camera system can be added here if needed


		}
	}
}