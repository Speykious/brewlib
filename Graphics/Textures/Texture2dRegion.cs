using OpenTK;
using System;
using System.Drawing;
using OpenTK.Mathematics;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace BrewLib.Graphics.Textures
{
    public class Texture2dRegion : Texture
    {
        private string description;
        public string Description => texture != this ? $"{description} (from {texture.Description})" : description;

        private Texture2d texture;
        public BindableTexture BindableTexture => texture;

        private Box2 bounds;
        public Box2 Bounds => bounds;
        public float X => bounds.Min.X;
        public float Y => bounds.Min.Y;
        public float Width => bounds.Size.X;
        public float Height => bounds.Size.Y;
        public Vector2 Size => bounds.Size;
        public Box2 UvBounds => new Box2(bounds.Min.X / texture.Width, bounds.Min.Y / texture.Height, bounds.Max.X / texture.Width, bounds.Max.Y / texture.Height);
        public Vector2 UvRatio => new Vector2(1f / texture.Width, 1f / texture.Height);

        public Texture2dRegion(Texture2d texture, Box2 bounds, string description)
        {
            this.texture = texture ?? this as Texture2d;
            this.bounds = bounds;
            this.description = description;
        }

        public virtual void Update(Image<Rgba32> bitmap, int x, int y, TextureOptions textureOptions)
        {
            if (texture == null)
                throw new InvalidOperationException();

            if (x < 0 || y < 0)
                throw new ArgumentOutOfRangeException();

            var updateX = (int)bounds.Min.X + x;
            var updateY = (int)bounds.Min.Y + y;

            if (updateX + bitmap.Width > bounds.Max.X || updateY + bitmap.Height > bounds.Max.Y)
                throw new ArgumentOutOfRangeException();

            texture.Update(bitmap, updateX, updateY, textureOptions);
        }

        public override string ToString()
            => $"Texture2dRegion#{texture.TextureId} {Description} ({Width}x{Height})";

        #region IDisposable Support

        private bool disposedValue = false;
        public bool Disposed => disposedValue;

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                }
                texture = null;
                disposedValue = true;
            }
        }

        ~Texture2dRegion()
        {
            Dispose(false);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        #endregion
    }
}
