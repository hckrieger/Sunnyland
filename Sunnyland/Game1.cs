using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Sunnyland.GameFramework;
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
		private RenderTarget2D renderTarget;
		private Texture2D texture;

		private InputManager inputManager;

		private TilemapManager tilemapManager;

		public Dictionary<string, List<TileObject>> ObjectData = new Dictionary<string, List<TileObject>>();
		private RenderSystem renderSystem;

		private AssetCache<Texture2D> textureCache;

		private PlayerController playerController;
		private Rectangle winRectangleTrigger;
		private AnimationSystem animationSystem;
		private CollisionSystem collisionSystem;

		private BitmapFontSystem bitmapFontSystem;

		private Dictionary<string, List<TileObject>> gameObjects = new Dictionary<string, List<TileObject>>();

		private CameraSystem cameraSystem;

		private int score = 0;

		public int Score
		{
			get => score;
			set
			{
				score = value;

				if (bitmapFontSystem != null && bitmapFontSystem.GetFont("scoreFont") != null)
					bitmapFontSystem.GetFont("scoreFont").Text = $"Score:{score.ToString()}";
			}
		}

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
			IsMouseVisible = true;


			
		}

		private void SetRenderTarget()
		{
			if (renderTarget != null)
				renderTarget.Dispose();
	
			renderTarget = new RenderTarget2D(_graphics.GraphicsDevice, displayManager.InternalResolution.X, displayManager.InternalResolution.Y);
			
		}

		private void SetWindowSize(int width, int height, int scale=1)
		{
			

			if (displayManager != null)
			{
				displayManager.InternalResolution = new Point(width, height);
				displayManager.WindowSize = new Point(width * scale, height * scale);
			}
			SetRenderTarget();
		}


		private void ResetGameObjectsFromTilemap()
		{
			gameObjects.Clear();
			renderSystem.Index = 0;
			Score = 0;
			cameraSystem.Location = Vector2.Zero;
			foreach (var layer in tilemapManager.TileMap.Layers)
			{
				if (layer.Type != "objectgroup" || !layer.Visible)
					continue;
				if (!gameObjects.ContainsKey(layer.Name))
				{
					gameObjects.Add(layer.Name, new List<TileObject>());
					foreach (var obj in layer.Objects)
						gameObjects[layer.Name].Add(obj);


				}
			}

			int l = 0;
			foreach (KeyValuePair<string, List<TileObject>> kvp in gameObjects)
			{
				foreach (var obj in kvp.Value)
				{

					string texturePath = Utils.GetValue<string>(obj.Properties, "texture path");
					int xOrigin = Utils.GetValue<int>(obj.Properties, "x origin");
					int yOrigin = Utils.GetValue<int>(obj.Properties, "y origin");
					int sourceIndex = Utils.GetValue<int>(obj.Properties, "source index");
					int cellWidth = Utils.GetValue<int>(obj.Properties, "cell width");
					int cellHeight = Utils.GetValue<int>(obj.Properties, "cell height");

					Point cellSize = new Point(cellWidth, cellHeight);
					RenderableDataInstance instanceData = default;

					if (texturePath != null)
					{

						textureCache.Add(obj.Name, texturePath);
						instanceData = new RenderableDataInstance
						{
							Position = new Vector2(obj.X, obj.Y),
							TextureName = obj.Name,
							Origin = new Vector2(xOrigin, yOrigin),
							SourceRectangle = Utils.GetRectangleSource(sourceIndex, textureCache.GetData(obj.Name).Bounds.Width, cellSize)
						};

						Debug.WriteLine(++l);
					}


					var id = (instanceData.TextureName != null) ? renderSystem.AddRenderableObjectData(instanceData) : -1;
					switch (obj.Name)
					{
						case "Player":


							Rectangle BoundingBox = new Rectangle(11, 13, 12, 20);
							collisionSystem.InitializeCollision("Player", id, BoundingBox);
							playerController = new PlayerController(id, this);
							Animation idleAnimation = new Animation(obj.Name, cellSize, .21f, [0, 1, 2, 3], id, true);
							animationSystem.InitializeAnimation("playerIdle", idleAnimation);
							Animation runAnimation = new Animation(obj.Name, cellSize, .08f, [6, 7, 8, 9, 10, 11], id, true);
							animationSystem.InitializeAnimation("playerRun", runAnimation);
							animationSystem.Play("playerIdle");
							Animation jumpAnimation = new Animation(obj.Name, cellSize, 1f, [30], id, true);
							animationSystem.InitializeAnimation("playerJump", jumpAnimation);
							Animation fallAnimation = new Animation(obj.Name, cellSize, 1f, [31], id, true);
							animationSystem.InitializeAnimation("playerFall", fallAnimation);

							Animation doubleJumpAnimation = new Animation(obj.Name, cellSize, .08f, [54, 55, 56, 57], id, false)
							{
								EndOfAnimationAction = () => playerController.EndOfDoubleJump()
							};



							animationSystem.InitializeAnimation("playerDoubleJump", doubleJumpAnimation);

							Animation winAnimation = new Animation(obj.Name, cellSize, 1f, [66], id);
							animationSystem.InitializeAnimation("playerWin", winAnimation);

							break;
						case "Gem":
							Animation gemAnimation = new Animation(obj.Name, cellSize, .18f, [0, 1, 2, 3], id, true);
							animationSystem.InitializeAnimation("gem", gemAnimation);
							animationSystem.Play("gem");
							Rectangle gemRect = new Rectangle(1, 1, 13, 11);
							collisionSystem.InitializeCollision("Gem", id, gemRect);
							break;
						case "Cherry":
							Animation cherryAnimation = new Animation(obj.Name, cellSize, .25f, [0, 1, 2, 3, 4, 3, 2, 1], id, true);
							animationSystem.InitializeAnimation("cherry", cherryAnimation);
							animationSystem.Play("cherry");
							Rectangle cherryRect = new Rectangle(5, 5, 11, 11);
							collisionSystem.InitializeCollision("cherry", id, cherryRect);

							break;
						case "End Area":
							winRectangleTrigger = new Rectangle((int)obj.X, (int)obj.Y, (int)obj.Width, (int)obj.Height);
							break;
					}

				}
			}
		}

		protected override void Initialize()
		{
			// TODO: Add your initialization logic here
			displayManager = new DisplayManager(_graphics)
			{
				IsFullScreen = true
			};

			SetWindowSize(288, 180, 4);
			CurrentGameState = GameState.IsPlaying;

			tilemapManager = new TilemapManager("Data/tilemaps/level.json", Content);
			textureCache = new AssetCache<Texture2D>(Content.Load<Texture2D>);
			Services.AddService(typeof(AssetCache<Texture2D>), textureCache);

			renderSystem = new RenderSystem(36, this);
			inputManager = new InputManager(displayManager, InputManager.BindingType.Platformer);
			collisionSystem = new CollisionSystem(renderSystem);
			bitmapFontSystem = new BitmapFontSystem(Content, this);

			cameraSystem = new CameraSystem(new Rectangle(0, 0, displayManager.InternalResolution.X, displayManager.InternalResolution.Y), tilemapManager.TileMap.WorldBounds, new Vector2(0, 20));

			Services.AddService(typeof(TilemapManager), tilemapManager);	
			Services.AddService(typeof(RenderSystem), renderSystem);
			
			Services.AddService(typeof(InputManager), inputManager);
			Services.AddService(typeof(CollisionSystem), collisionSystem);
			Services.AddService(typeof(CameraSystem), cameraSystem);


			animationSystem = new AnimationSystem(this);


			


			textureCache.Add("fontBasic", "fonts/all_8x8");

			

			

			Font scoreFont = new Font("fontBasic", "Score:0", new Vector2(10, 10), Color.Black);

			bitmapFontSystem.AddFont("scoreFont", scoreFont);

			//Font levelFont = new Font("fontBasic", "Level:1", new Vector2(10, 20), Color.Black);

			//bitmapFontSystem.AddFont("levelFont", levelFont);

			ResetGameObjectsFromTilemap();

			base.Initialize();
		}
		

	
		

		protected override void LoadContent()
		{
			_spriteBatch = new SpriteBatch(GraphicsDevice);

			// TODO: use this.Content to load your game content here
			texture = Content.Load<Texture2D>("environment/background/back");
		}

		protected override void Update(GameTime gameTime)
		{
			if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
				Exit();

			inputManager.Update();

			playerController.Update(gameTime, inputManager, animationSystem, winRectangleTrigger);
			


			animationSystem.Update(gameTime);

			if (CurrentGameState == GameState.Win && inputManager.Binding[InputAction.Attack].Invoke())
			{
				ResetGameObjectsFromTilemap();
				
				Score = 0;
				CurrentGameState = GameState.IsPlaying;
			}

			base.Update(gameTime);



			collisionSystem.CheckOneToManyCollision("Player", "Gem", args =>
			{
				renderSystem.Data.IsActive[args.ManyId] = false;
				Score += 100;
			});

	
			collisionSystem.CheckOneToManyCollision("Player", "cherry", args =>
			{
				renderSystem.Data.IsActive[args.ManyId] = false;
				Score += 50;
			});

		

			var worldPosition = cameraSystem.ScreenToWorld(playerController.Position);
			var screenPosition = cameraSystem.WorldToScreen(worldPosition);

		}

		protected override void Draw(GameTime gameTime)
		{
			GraphicsDevice.Clear(Color.CornflowerBlue);

			// TODO: Add your drawing code here

			//Draw layers to the render target	
			_graphics.GraphicsDevice.SetRenderTarget(renderTarget);
				//Background layer
				_spriteBatch.Begin(blendState: BlendState.AlphaBlend);
					_spriteBatch.Draw(texture, new Rectangle(0, 0, 288, 180), Color.White);
				_spriteBatch.End();

				//Gameplayer layer 
		
				_spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: cameraSystem.TransformMatrix);
					tilemapManager.Draw(_spriteBatch);
					renderSystem.Draw(_spriteBatch, Content);
				_spriteBatch.End();

				//Rendering UI layer
				_spriteBatch.Begin(samplerState: SamplerState.PointClamp);
					bitmapFontSystem.Draw(_spriteBatch);
				_spriteBatch.End();
			_graphics.GraphicsDevice.SetRenderTarget(null);


			//Rendering to the screen
			_spriteBatch.Begin(samplerState: SamplerState.PointClamp);
				_spriteBatch.Draw(renderTarget, displayManager.Viewport, Color.White);
			_spriteBatch.End();

			base.Draw(gameTime);
		}
	}
}
