using BrewLib.Graphics.Cameras;
using BrewLib.Graphics.Renderers;
using BrewLib.Graphics.Textures;
using BrewLib.Util;
using OpenTK;
using OpenTK.Graphics;
using System;
using OpenTK.Mathematics;

namespace BrewLib.Graphics.Drawables
{
    public class Sprite : Drawable
    {
        public Texture2dRegion Texture;
        public readonly RenderStates RenderStates = new RenderStates();
        public float Rotation;
        public Color4 Color = Color4.White;
        public ScaleMode ScaleMode = ScaleMode.None;

        public Vector2 MinSize => Vector2.Zero;
        public Vector2 PreferredSize => Texture?.Size ?? Vector2.Zero;

        public void Draw(DrawContext drawContext, Camera camera, Box2 bounds, float opacity)
        {
            if (Texture == null) return;

            var renderer = DrawState.Prepare(drawContext.Get<QuadRenderer>(), camera, RenderStates);
            var color = Color.WithOpacity(opacity);

            var textureX0 = 0.0f;
            var textureY0 = 0.0f;
            var textureX1 = Texture.Width;
            var textureY1 = Texture.Height;

            var scaleH = bounds.Size.X / Texture.Width;
            var scaleV = bounds.Size.Y / Texture.Height;

            float scale;
            switch (ScaleMode)
            {
                case ScaleMode.Fill:
                    if (scaleH > scaleV)
                    {
                        scale = scaleH;
                        textureY0 = (Texture.Height - bounds.Size.Y / scale) * 0.5f;
                        textureY1 = Texture.Height - textureY0;
                    }
                    else
                    {
                        scale = scaleV;
                        textureX0 = (Texture.Width - bounds.Size.X / scale) * 0.5f;
                        textureX1 = Texture.Width - textureX0;
                    }
                    break;
                case ScaleMode.Fit:
                case ScaleMode.RepeatFit:
                    scale = Math.Min(scaleH, scaleV);
                    break;
                default:
                    scale = 1f;
                    break;
            }

            switch (ScaleMode)
            {
                case ScaleMode.Repeat:
                case ScaleMode.RepeatFit:
                    for (var y = bounds.Min.Y; y < bounds.Max.Y; y += Texture.Height * scale)
                        for (var x = bounds.Min.X; x < bounds.Max.X; x += Texture.Width * scale)
                        {
                            var textureX = Math.Min((bounds.Max.X - x) / scale, Texture.Width);
                            var textureY = Math.Min((bounds.Max.Y - y) / scale, Texture.Height);
                            renderer.Draw(Texture, x, y, 0, 0,
                                scale, scale, 0, color, 0, 0, textureX, textureY);
                        }
                    break;
                default:
                    renderer.Draw(Texture, (bounds.Min.X + bounds.Max.X) * 0.5f, (bounds.Min.Y + bounds.Max.Y) * 0.5f,
                        (textureX1 - textureX0) * 0.5f, (textureY1 - textureY0) * 0.5f,
                        scale, scale, Rotation, color, textureX0, textureY0, textureX1, textureY1);
                    break;
            }
        }

        #region IDisposable Support

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
            }
            Texture = null;
        }

        public void Dispose()
        {
            Dispose(true);
        }

        #endregion
    }
}
