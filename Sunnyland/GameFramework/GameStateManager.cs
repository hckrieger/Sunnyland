using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sunnyland.GameFramework
{
	public class GameState
	{


		public virtual void Initialize()
		{

		}

		public virtual void Update(GameState gameState)
		{

		}

		public virtual void Draw(SpriteBatch spriteBatch)
		{

		}
	}

	public class GameStateManager
	{
		private Dictionary<string, GameState> gameStates = new Dictionary<string, GameState>();
		public GameState currentGameState;


		public GameState CurrentGameState
		{
			get
			{
				if (currentGameState != null)
					return currentGameState;

				throw new NullReferenceException("Current Gamestate has not been set");
			}
		}

		public void AddGameState(string name)
		{
			if (!gameStates.ContainsKey(name))
				gameStates.Add(name, new GameState());
			else
				throw new Exception($"Game state '{name}' already exists");
		}

		public void SwitchToGameState(string name)
		{
			if (gameStates.TryGetValue(name, out GameState gameState))
			{
				currentGameState = gameState;
				currentGameState.Initialize();
			} else
			{
				throw new KeyNotFoundException($"Game state '{name}' does not exist");
			}
				
		}


		
	}
}
