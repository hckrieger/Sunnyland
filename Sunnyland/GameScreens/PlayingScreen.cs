using Accessibility;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Sunnyland.GameFramework;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using static Sunnyland.Game1;
using static Sunnyland.GameFramework.InputManager;

namespace Sunnyland.GameStates
{
	public class PlayingScreen : IGameScreen
	{
		//Systems and managers required for playing screen
		private TilemapManager tilemapManager;
		private PlayerController playerController;
		private AnimationSystem animationSystem;
		private CollisionSystem collisionSystem;
		private CameraSystem cameraSystem;
		private BitmapFontSystem bitmapFontSystem;
		private AssetCache<Texture2D> textureCache;
		private RenderSystem renderSystem;
		private DisplayManager displayManager;
		private InputManager inputManager;
		private ContentManager Content;

		
		private Dictionary<string, List<TileObject>> gameObjects = new Dictionary<string, List<TileObject>>(); //Game object list in playing scene

		private Texture2D backgroundTexture;
		private Rectangle winRectangleTrigger;

		private event Action deathSequence;

		public enum GameState
		{
			IsPlaying,
			Win,
			Death

		}
		public static GameState CurrentGameState { get; set; }

		Font scoreFont;

		private int score = 0;

		public int Score
		{
			get => score;
			set
			{
				score = value;

				if (scoreFont != null)
					scoreFont.Text = $"Score:{score.ToString()}";
			}
		}

		public PlayingScreen(Game game, ContentManager content)
		{
			Content = content;
			bitmapFontSystem = game.Services.GetService<BitmapFontSystem>();
			textureCache = game.Services.GetService<AssetCache<Texture2D>>();
			renderSystem = game.Services.GetService<RenderSystem>();
			displayManager = game.Services.GetService<DisplayManager>();
			animationSystem = new AnimationSystem(game);
			inputManager = game.Services.GetService<InputManager>();
			tilemapManager = new TilemapManager("Data/tilemaps/level.json", Content);
			collisionSystem = new CollisionSystem(renderSystem, tilemapManager);
			cameraSystem = new CameraSystem(new Rectangle(0, 0, displayManager.InternalResolution.X, displayManager.InternalResolution.Y), tilemapManager.TileMap.WorldBounds, new Vector2(0, 8));

			game.Services.AddService(tilemapManager);
			game.Services.AddService(collisionSystem);
			game.Services.AddService(cameraSystem);


			playerController = new PlayerController(game);
			deathSequence += () => playerController.UpwardDeathVelocity(300);
		}

		public void Initialize()
		{

			CurrentGameState = GameState.IsPlaying;

			scoreFont = new Font("fontBasic", "Score:0", new Vector2(10, 10), Color.Black);

			
			

			backgroundTexture = Content.Load<Texture2D>("environment/background/back");
			ResetGameObjectsFromTilemap();

			
		}

		public void Update(GameTime gameTime)
		{

			playerController.Update(gameTime, inputManager, animationSystem, winRectangleTrigger, ResetGameObjectsFromTilemap);

			float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

			animationSystem.Update(gameTime);

			if (CurrentGameState == GameState.Win && inputManager.Binding[InputAction.Attack].Invoke())
			{
				ResetGameObjectsFromTilemap();

				Score = 0;
				CurrentGameState = GameState.IsPlaying;
			}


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

			collisionSystem.CollidesWithTile("Player", "Spikes", () =>
			{
				if (CurrentGameState != GameState.Death)
					animationSystem.Play("playerDeath");
				else
					return;

				CurrentGameState = GameState.Death;
				//	playerController.UpwardDeathVelocity(1000, dt);
				//ResetGameObjectsFromTilemap();
				deathSequence.Invoke();

			}, new Rectangle(0, 14, 16, 2));

			if (renderSystem.Data.Position[playerController.Id].Y > cameraSystem.VisibleArea.Bottom + 100)
			{
				CurrentGameState = GameState.IsPlaying;
				ResetGameObjectsFromTilemap();
			}
		}



		public void Draw(SpriteBatch spriteBatch)
		{
			//Background layer
			spriteBatch.Begin(blendState: BlendState.AlphaBlend);
			spriteBatch.Draw(backgroundTexture, new Rectangle(0, 0, 288, 180), Color.White);
			spriteBatch.End();

			//Gameplayer layer 
			spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: cameraSystem.TransformMatrix);
			tilemapManager.Draw(spriteBatch);
			renderSystem.Draw(spriteBatch, Content);
			spriteBatch.End();

			//Rendering UI layer
			spriteBatch.Begin(samplerState: SamplerState.PointClamp);
			bitmapFontSystem.DrawFont(spriteBatch, scoreFont);
			spriteBatch.End();

		}


		private void ResetGameObjectsFromTilemap()
		{
			gameObjects.Clear();
			renderSystem.Index = 0;
			Score = 0;
			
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

					}


					var id = (instanceData.TextureName != null) ? renderSystem.AddRenderableObjectData(instanceData) : -1;
					switch (obj.Name)
					{
						case "Player":


							Rectangle BoundingBox = new Rectangle(11, 13, 12, 20);
							collisionSystem.InitializeCollision("Player", id, BoundingBox);
							playerController.Id = id;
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
							Animation deathAnimation = new Animation(obj.Name, cellSize, .5f, [24, 25], id, false);
							animationSystem.InitializeAnimation("playerDeath", deathAnimation);
							cameraSystem.Location = instanceData.Position;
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
	}
}
