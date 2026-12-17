using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sunnyland.GameFramework
{
	public class BitmapFontSystem
	{
		public  AssetCache<Texture2D> textureCache;
		private Dictionary<string, Font> fonts = new Dictionary<string, Font>();

		public BitmapFontSystem(ContentManager content, Game game)
		{
			textureCache = game.Services.GetService<AssetCache<Texture2D>>();
		}

		public void AddFont(string key, Font font)
		{
			if (!fonts.ContainsKey(key))
			{
				fonts.Add(key, font);
			} else
			{
				throw new Exception($"{key} already exists");
			}
		}

		public Font GetFont(string key)
		{
			if (fonts.TryGetValue(key, out Font font))
			{
				return font;
			} else
			{
				throw new Exception($"{key} does not exist");
			}
		}

		private Rectangle CharSource(char index, Vector2 size)
		{
			Point point = Utils.IntToPoint(index, (int)size.X);

			return new Rectangle(point.X, point.Y, (int)size.X, (int)size.Y);
		}

		public void Draw(SpriteBatch spriteBatch)
		{
			for (int i = 0; i < fonts.Count; i++)
			{
				var font = fonts.Values.ElementAt(i);
				for (int j = 0; j < font.Text.Length; j++)
				{
					Vector2 position = font.Position + new Vector2(font.Size.X * j, font.Size.Y);

					spriteBatch.Draw(textureCache.GetData(font.TextureName), position, CharSource(font.Text[j], font.Size), font.Color, 0f, Vector2.Zero, font.Size, SpriteEffects.None, 0.5f);

				}
			}
		}

	}

	public class Font
	{
		public string Text { get; set; }
		public string TextureName { get; set; }
		public Vector2 Position { get; set; }
		public Vector2 Size { get; set; } = new Vector2(8, 8);

		public Color Color { get; set; } = Color.White;

		public Font(string textureName, string text, Vector2 position, Vector2 size, Color color = default)
		{
			Text = text;
			TextureName = textureName;
			Position = position;
			Size = size;
			Color = color;
		}
	}
}
