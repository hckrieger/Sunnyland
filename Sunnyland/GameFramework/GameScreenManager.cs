
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sunnyland.GameFramework
{
	public interface IGameScreen
	{


		public void Initialize()
		{

		}

		public void Update(GameTime gameTime)
		{

		}

		public virtual void Draw(SpriteBatch spriteBatch)
		{

		}
	}

	public class GameScreenManager
	{
		private Dictionary<string, IGameScreen> gameScreens = new Dictionary<string, IGameScreen>();
		public IGameScreen currentScreen;


		public IGameScreen CurrentScreen
		{
			get
			{
				if (currentScreen != null)
					return currentScreen;

				throw new NullReferenceException("Current Gamestate has not been set");
			}
		}

		public void AddScreen(string name, IGameScreen screen)
		{
			if (!gameScreens.ContainsKey(name))
				gameScreens.Add(name, screen);
			else
				throw new Exception($"Game state '{name}' already exists");
		}

		public void SwitchToScreen(string name)
		{
			if (gameScreens.TryGetValue(name, out IGameScreen gameState))
			{
				currentScreen = gameState;
				currentScreen.Initialize();
			} else
			{
				throw new KeyNotFoundException($"Game state '{name}' does not exist");
			}
				
		}

		public IGameScreen GetScreen(string name)
		{
			if (gameScreens.ContainsKey(name))
			{
				return gameScreens[name];
			}

			throw new NullReferenceException($"Game screen {name} doesn't exist");
		}


		
	}
}
