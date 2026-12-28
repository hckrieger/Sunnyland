using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Sunnyland.GameFramework;
using Sunnyland.GameScreens;
using Sunnyland.GameStates;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using static Sunnyland.GameFramework.InputManager;

namespace Sunnyland
{
	public class Game1 : Game
	{
		private GraphicsDeviceManager _graphics;
		private SpriteBatch _spriteBatch;


		private DisplayManager displayManager;
		
		private InputManager inputManager;
		private RenderSystem renderSystem;
		private AssetCache<Texture2D> textureCache;
		private BitmapFontSystem bitmapFontSystem;
		private GameScreenManager gameScreenManager = new GameScreenManager();

		public const string PLAYING_SCREEN = "PlayingScreen";
		public const string START_SCREEN = "StartScreen";

		public enum GameState
		{
			IsPlaying,
			Win,

		}

		public static GameState CurrentGameState { get; set; }


		public Game1()
		{
			_graphics = new GraphicsDeviceManager(this);
			Content.RootDirectory = "Content";
			IsMouseVisible = false;
			
		}

		protected override void Initialize()
		{
			// TODO: Add your initialization logic here
			displayManager = new DisplayManager(_graphics)
			{
				IsFullScreen = false
			};

			displayManager.SetWindowSize(288, 180, 4);
			CurrentGameState = GameState.IsPlaying;
			textureCache = new AssetCache<Texture2D>(Content.Load<Texture2D>);
			renderSystem = new RenderSystem(36, textureCache, this);
			inputManager = new InputManager(displayManager, BindingType.Platformer);
			bitmapFontSystem = new BitmapFontSystem(Content, textureCache, this);
			textureCache.Add("fontBasic", "fonts/all_8x8");

			Services.AddService(typeof(AssetCache<Texture2D>), textureCache);
			Services.AddService(typeof(InputManager), inputManager);
			Services.AddService(typeof(RenderSystem), renderSystem);
			Services.AddService(typeof(BitmapFontSystem), bitmapFontSystem);
			Services.AddService(typeof(DisplayManager), displayManager);
			Services.AddService(typeof(GameScreenManager), gameScreenManager);

			gameScreenManager.AddScreen(START_SCREEN, new StartScreen(this, Content));
			gameScreenManager.AddScreen(PLAYING_SCREEN, new PlayingScreen(this, Content));
			gameScreenManager.SwitchToScreen(PLAYING_SCREEN);

			base.Initialize();
		}
		

	
		

		protected override void LoadContent()
		{
			_spriteBatch = new SpriteBatch(GraphicsDevice);
		}

		protected override void Update(GameTime gameTime)
		{
			if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
				Exit();

			inputManager.Update();

			gameScreenManager.CurrentScreen.Update(gameTime);


			base.Update(gameTime);

		}

		protected override void Draw(GameTime gameTime)
		{
			GraphicsDevice.Clear(Color.CornflowerBlue);

			

			//Draw layers to the render target	
			_graphics.GraphicsDevice.SetRenderTarget(displayManager.RenderTarget);
				gameScreenManager.CurrentScreen.Draw(_spriteBatch);
			_graphics.GraphicsDevice.SetRenderTarget(null);


			//Rendering to the screen
			_spriteBatch.Begin(samplerState: SamplerState.PointClamp);
				_spriteBatch.Draw(displayManager.RenderTarget, displayManager.Viewport, Color.White);
			_spriteBatch.End();

			base.Draw(gameTime);
		}
	}
}
