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
	public class RenderSystem
	{
		private int capacity;
		private RenderableData renderableData;
		public RenderableData Data => renderableData;

		AssetCache<Texture2D> textureCache;

		private int index = 0;
		public int Index
		{
			get => index;
			set
			{
				if (value < 0 || value >= capacity)
					throw new ArgumentOutOfRangeException(nameof(value), $"Index must be between 0 and {capacity - 1}.");
				index = value;
			}
		}


		public RenderSystem(int capacity, AssetCache<Texture2D> textureCache, Game game)
		{
			this.capacity = capacity;
			this.textureCache = textureCache;
			renderableData = new RenderableData(capacity);

		}



		public int AddRenderableObjectData(RenderableDataInstance renderableObject)
		{
			
			renderableData.Position[index] = renderableObject.Position;
			renderableData.TextureName[index] = renderableObject.TextureName;
			renderableData.SourceRectangle[index] = renderableObject.SourceRectangle;
			renderableData.Color[index] = renderableObject.Color;
			renderableData.Rotation[index] = renderableObject.Rotation;
			renderableData.Origin[index] = renderableObject.Origin;
			renderableData.Scale[index] = renderableObject.Scale;
			renderableData.SpriteEffects[index] = renderableObject.SpriteEffects;
			renderableData.LayerDepth[index] = renderableObject.LayerDepth;
			renderableData.IsActive[index] = renderableObject.IsActive;
			return index++;
		}


		public void Draw(SpriteBatch spriteBatch, ContentManager Content)
		{
			for (int i = 0; i < capacity; i++)
			{
				if (renderableData.TextureName[i] != null && renderableData.IsActive[i])
				{
					
					var texture = textureCache.GetData(renderableData.TextureName[i]);
					spriteBatch.Draw(texture, Vector2.Round(renderableData.Position[i]), renderableData.SourceRectangle[i], renderableData.Color[i], renderableData.Rotation[i], renderableData.Origin[i], renderableData.Scale[i], renderableData.SpriteEffects[i], renderableData.LayerDepth[i]);
				}
			}
		}
	}

	public struct RenderableData(int capacity)
	{
		public Vector2[] Position = new Vector2[capacity];
		public string[] TextureName = new string[capacity];
		public Rectangle[] SourceRectangle = new Rectangle[capacity];
		public Color[] Color = new Color[capacity];
		public float[] Rotation = new float[capacity];
		public Vector2[] Origin = new Vector2[capacity];
		public Vector2[] Scale = new Vector2[capacity];
		public SpriteEffects[] SpriteEffects = new SpriteEffects[capacity];
		public float[] LayerDepth = new float[capacity];
		public bool[] IsActive = new bool[capacity];
	}

	public struct RenderableDataInstance()
	{
		public string ObjectName = string.Empty;
		public Vector2 Position = Vector2.Zero;
		public string TextureName = "";
		public Rectangle SourceRectangle = Rectangle.Empty;
		public Color Color = Color.White;
		public float Rotation = 0f;
		public Vector2 Origin = Vector2.Zero;
		public Vector2 Scale = Vector2.One;
		public SpriteEffects SpriteEffects = SpriteEffects.None;
		public float LayerDepth = .5f;

		public bool IsActive = true;

	}
}
