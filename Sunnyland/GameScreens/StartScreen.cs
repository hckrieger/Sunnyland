using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Sunnyland.GameFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Sunnyland.GameScreens
{
	public class StartScreen : IGameScreen
	{
		private ContentManager Content;

		private BitmapFontSystem bitmapFontSystem;
		private GameScreenManager gameScreenManager;
		private InputManager inputManager;
		Font titleFont;

		public StartScreen(Game game, ContentManager Content)
		{
			bitmapFontSystem = game.Services.GetService<BitmapFontSystem>();
			gameScreenManager = game.Services.GetService<GameScreenManager>();
			inputManager = game.Services.GetService<InputManager>();
		}

		public void Initialize()
		{
			titleFont = new Font("fontBasic", "Sunnyland", new Vector2(12, 12), Color.Orange, 3);


		}

		public void Update(GameTime gameTime)
		{
			if (inputManager.Binding[InputManager.InputAction.Jump].Invoke())
			{
				gameScreenManager.SwitchToScreen(Game1.PLAYING_SCREEN);
			}
		}

		public void Draw(SpriteBatch spriteBatch)
		{
			spriteBatch.Begin(samplerState: SamplerState.PointClamp);
			bitmapFontSystem.DrawFont(spriteBatch, titleFont);
			spriteBatch.End();

		}
	}
}
