using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sunnyland.GameFramework
{
	public class BitmapFontSystem
	{
		public  AssetCache<Texture2D> textureCache;
		private Dictionary<string, Font> fonts = new Dictionary<string, Font>();

		public BitmapFontSystem(ContentManager content, AssetCache<Texture2D> textureCache, Game game)
		{
			this.textureCache = textureCache;
		}

		//public void AddFont(string key, Font font)
		//{
		//	if (!fonts.ContainsKey(key))
		//	{
		//		fonts.Add(key, font);
		//	} else
		//	{
		//		throw new Exception($"{key} already exists");
		//	}
		//}

		//public Font GetFont(string key)
		//{
		//	if (fonts.TryGetValue(key, out Font font))
		//	{
		//		return font;
		//	} else
		//	{
		//		throw new Exception($"{key} does not exist");
		//	}
		//}

		private Rectangle CharSource(int index, Vector2 size, int textureWidth)
		{
			
			Point point = Utils.IntToPoint(index, textureWidth);

			return new Rectangle(point.X * (int)size.X, point.Y * (int)size.Y, (int)size.X, (int)size.Y);
		}

		//public void Draw(SpriteBatch spriteBatch)
		//{
		//	for (int i = 0;  i < fonts.Count; i++)
		//	{
		//		var font = fonts.Values.ElementAt(i);
		//		DrawFont(spriteBatch, font);
		//	}
		//}

		public void DrawFont(SpriteBatch spriteBatch, Font font)
		{
			for (int j = 0; j < font.Text.Length; j++)
			{
				Vector2 position = font.Position + new Vector2(font.Size.X * j, 0) * font.Scale;

				int asciiToBitmapIndex = font.Text[j] - 32; // Convert ASCII to bitmap index (assuming the font texture starts with space character)

				int textureWidth = textureCache.GetData(font.TextureName).Width / (int)font.Size.X;

				spriteBatch.Draw(textureCache.GetData(font.TextureName), position, CharSource(asciiToBitmapIndex, font.Size, textureWidth), font.Color, 0f, Vector2.Zero, font.Scale, SpriteEffects.None, 0.5f);

			}
		}

	}

	public class Font
	{
		public string Text { get; set; }
		public string TextureName { get; set; }
		public Vector2 Position { get; set; }
		public Vector2 Size { get; set; } = new Vector2(8, 8);

		public int Scale { get; set; } = 1;

		public Color Color { get; set; } = Color.White;

		public Font(string textureName, string text, Vector2 position, Color color = default, int scale = 1)
		{
			Scale = scale;
			Text = text;
			TextureName = textureName;
			Position = position;
			Color = color;
		}
	}
}
