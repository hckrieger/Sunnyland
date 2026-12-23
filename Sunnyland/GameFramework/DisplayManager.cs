using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Sunnyland.GameFramework
{
	
	public class DisplayManager
	{
		private GraphicsDeviceManager graphics;
		public RenderTarget2D RenderTarget { get; set; }
		public Point InternalResolution { get; set; }

		private Point windowSize;
		public Point WindowSize
		{
			get => windowSize;
			set
			{
				windowSize = value;
				SetScreenSize();
			}
		}


		public Rectangle Viewport { get; set; }

		public bool IsFullScreen
		{
			set
			{
				graphics.IsFullScreen = value;
				graphics.ApplyChanges();
				SetScreenSize();
			}

			get
			{
				return graphics.IsFullScreen;
			}
		}

		private void SetScreenSize()
		{
			if (graphics.IsFullScreen)
			{
				graphics.PreferredBackBufferWidth = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width;
				graphics.PreferredBackBufferHeight = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height;
			} else
			{
				graphics.PreferredBackBufferWidth = WindowSize.X;
				graphics.PreferredBackBufferHeight = WindowSize.Y;
			}
			SetBackBufferSize();
			graphics.ApplyChanges();
		}

		public void SetBackBufferSize()
		{
			int x, y, width, height;
			float windowAspectRatio = (float)graphics.PreferredBackBufferWidth / graphics.PreferredBackBufferHeight;
			float internalAspectRatio = (float)InternalResolution.X / InternalResolution.Y;
			if (internalAspectRatio < windowAspectRatio)
			{
				height = graphics.PreferredBackBufferHeight;
				width = (int)(height * internalAspectRatio);
				y = 0;
				x = (graphics.PreferredBackBufferWidth - width) / 2;
			}
			else
			{
				width = graphics.PreferredBackBufferWidth;
				height = (int)(width / internalAspectRatio);
				x = 0;
				y = (graphics.PreferredBackBufferHeight - height) / 2;
			}

			Viewport = new Rectangle(x, y, width, height);

		}

		public void SetWindowSize(int width, int height, int scale = 1)
		{


			InternalResolution = new Point(width, height);
			WindowSize = new Point(width * scale, height * scale);

			if (RenderTarget != null)
				RenderTarget.Dispose();

			RenderTarget = new RenderTarget2D(graphics.GraphicsDevice, InternalResolution.X, InternalResolution.Y);
		}

		public Vector2 ScreenToViewport(Vector2 position)
		{
			float scale = (float)Viewport.Width / InternalResolution.X;

			float x = (position.X - Viewport.X) / scale;
			float y = (position.Y - Viewport.Y) / scale;

			return new Vector2(x, y).RoundVector2();
		}


		public DisplayManager(GraphicsDeviceManager graphicsDevice)
		{
			this.graphics = graphicsDevice;
			graphicsDevice.HardwareModeSwitch = false;
			graphicsDevice.ApplyChanges();
		}
	}
}
