using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Sunnyland.GameFramework;
using Sunnyland.GameStates;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using static Sunnyland.GameFramework.InputManager;

namespace Sunnyland
{
	public class PlayerController
	{
		private RenderableData data;

		private float gravity = 11.66666666f;
		private float maxFallSpeed = 300f;

		private Vector2 velocity;
		private float walkingSpeed = 65f;
		private float jumpSpeed = 200f;

		private bool isGrounded;
		private bool IsFalling => velocity.Y > 0;
		private bool IsAscending=> velocity.Y < 0;

		private bool isDoubleJumping = false;
		private bool hasDoubleJumped = true;
		public Rectangle BoundingBoxForCollision => collisionSystem.GetBoundingBox(id);
		

		private CameraSystem camera;

		public void EndOfDoubleJump()
		{
			isDoubleJumping = false;
			hasDoubleJumped = true;
		}


		private int id;
		public int Id
		{
			get => id;
			set { id = value; }
		}

		private TileMap tilemap;
		private TilemapManager tilemapManager;
		private CollisionSystem collisionSystem;

		public PlayerController(Game game)
		{
			data = game.Services.GetService<RenderSystem>().Data;
			collisionSystem = game.Services.GetService<CollisionSystem>();
			camera = game.Services.GetService<CameraSystem>();
			tilemapManager = game.Services.GetService<TilemapManager>();
			tilemap = tilemapManager.TileMap;
			
		}



		public void Update(GameTime gameTime, InputManager input, AnimationSystem anim, Rectangle winRectangleTrigger, Action resetGameObjects)
		{
			var dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

			ApplyGravity();

			if (velocity.Y > maxFallSpeed)
				velocity.Y = maxFallSpeed;
			Vector2 previousPosition = data.Position[id];

			data.Position[id] += dt * velocity;
			if (PlayingScreen.CurrentGameState != PlayingScreen.GameState.IsPlaying)
				return;

			
			float desiredHorizontalSpeed;


			if (input.Binding[InputAction.MoveLeft].Invoke() && BoundingBoxForCollision.Left > 0)
			{
	
				data.SpriteEffects[id] = SpriteEffects.FlipHorizontally;
				desiredHorizontalSpeed = -walkingSpeed;
			} else if (input.Binding[InputAction.MoveRight].Invoke() && BoundingBoxForCollision.Right < tilemap.Width * tilemap.TileWidth)
			{
				data.SpriteEffects[id] = SpriteEffects.None;
				desiredHorizontalSpeed = walkingSpeed;
			}
			else
			{
				desiredHorizontalSpeed = 0;
				if (isGrounded)
				{
					anim.Play("playerIdle");
					
				}
					
			}

			if (input.Binding[InputAction.Jump].Invoke() && !isGrounded && !isDoubleJumping && !hasDoubleJumped)
			{
				velocity.Y = -jumpSpeed;
				//anim.Play("playerDoubleJump");
				isDoubleJumping = true;
			}

			if (input.Binding[InputAction.Jump].Invoke() && isGrounded)
			{
				 velocity.Y = -jumpSpeed;
				isGrounded = false;
				hasDoubleJumped = false;
			}

			if (input.Binding[InputAction.JumpRelease].Invoke() && velocity.Y < 0)
			{
				velocity.Y = -jumpSpeed/2;
			}



			if (isGrounded)
			{
				if (!hasDoubleJumped)
					hasDoubleJumped = true;

				if (velocity.X == 0)
					anim.Play("playerIdle");
				else
					anim.Play("playerRun");
			} else {
				if (!isDoubleJumping)
				{
					if (IsFalling)
					{
						anim.Play("playerFall");
					}
					else if (IsAscending)
					{
						anim.Play("playerJump");
					}
				}
				else
				{
					anim.Play("playerDoubleJump");
				}

			}


			if (BoundingBoxForCollision.Intersects(winRectangleTrigger) && isGrounded)
			{
				anim.Play("playerWin");
				PlayingScreen.CurrentGameState = PlayingScreen.GameState.Win;
			}



			velocity.X += (desiredHorizontalSpeed - velocity.X);



			HandleTileCollision(previousPosition);



			camera.Location = new Vector2(data.Position[id].X, tilemapManager.TileMap.WorldBounds.Height / 2);

			float smoothing;
			var lookAheadFactor = .275f;
			smoothing = 0.0175f;

			if (data.SpriteEffects[id] == SpriteEffects.FlipHorizontally)
			{
				lookAheadFactor = 1 - lookAheadFactor;
			}

			

			Vector2 lerpedPosition = Vector2.Lerp(camera.LookAhead, new Vector2(lookAheadFactor, camera.LookAhead.Y), smoothing); 

			camera.LookAhead = lerpedPosition.RoundVector2(3);





		}

		private void ApplyGravity()
		{
			velocity.Y += gravity;

		}

		public void UpwardDeathVelocity(float speed)
		{
			velocity = new Vector2(0, -speed);
		}

		private void HandleTileCollision(Vector2 previousPosition)
		{
			isGrounded = false;

			Rectangle bbox = BoundingBoxForCollision;

			Point topLeftTile = tilemapManager.GetTileCoordinates(new Vector2(bbox.Left, bbox.Top)) - new Point(1, 1);
			Point bottomRightTile = tilemapManager.GetTileCoordinates(new Vector2(bbox.Right, bbox.Bottom)) + new Point(1, 1);




			for (int y = topLeftTile.Y; y < bottomRightTile.Y + 1; y++)
			{
				for (int x = topLeftTile.X; x < bottomRightTile.X + 1; x++)
				{
					bool groundCollision = tilemapManager.TileCoordinateHasLayer(new Point(x, y), "Ground");

					if (groundCollision == false)
						continue;



					Rectangle tileBounds =  new Rectangle(x * tilemap.TileWidth, y * tilemap.TileHeight, tilemap.TileWidth, tilemap.TileHeight);

					if (!BoundingBoxForCollision.Intersects(tileBounds))
						continue;

					Rectangle intersection = Utils.CalculateIntersection(BoundingBoxForCollision, tileBounds);
					
					if (intersection.Width == 0 || intersection.Height == 0)
						continue;


					if (intersection.Width < intersection.Height)
					{
						if ((velocity.X >= 0 && (bbox.Center.X < tileBounds.Left)) ||
							(velocity.X <= 0 && bbox.Center.X > tileBounds.Right))
						{
							data.Position[id].X = previousPosition.X;
						}
					} else
					{
						if (velocity.Y >= 0 && bbox.Center.Y < tileBounds.Top)
						{
							isGrounded = true;
							velocity.Y = 0;
							data.Position[id].Y = tileBounds.Top;
						} 
						//else if (velocity.Y <= 0 && bbox.Center.Y > tileBounds.Bottom)
						//{
						//	data.Position[id].Y = previousPosition.Y;
						//	velocity.Y = 0;
						//}
					}


				}
			}
		}


	}
}
