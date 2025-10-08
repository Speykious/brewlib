using System;
using System.Runtime.InteropServices;
using System.Drawing.Imaging;
using System.Runtime.CompilerServices;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using Color = System.Drawing.Color;
using Rectangle = System.Drawing.Rectangle;

namespace Brewlib.Util
{
    public static class BitmapHelper
    {
        public static PinnedBitmap Blur(Image<Rgba32> source, int radius, double power)
            => Convolute(source, CalculateGaussianKernel(radius, power));

        public static PinnedBitmap Premultiply(Image<Rgba32> source)
        {
            var result = PinnedBitmap.FromBitmap(source);

            var pixels = source.Width * source.Height;
            for (var index = 0; index < pixels; index++)
            {
                var color = result.Data[index];

                var alpha = (int)color.A;
                var red = (int)color.R;
                var green = (int)color.G;
                var blue = (int)color.B;

                var a = alpha / 255f;
                red = (int)(red * a);
                green = (int)(green * a);
                blue = (int)(blue * a);

                result.Data[index] = new Rgba32(red, green, blue, alpha);
            }

            return result;
        }

        public static double[,] CalculateGaussianKernel(int radius, double weight)
        {
            var length = radius * 2 + 1;
            var kernel = new double[length, length];
            var total = 0.0;

            var scale = 1.0 / (2.0 * Math.PI * Math.Pow(weight, 2));
            for (var y = -radius; y <= radius; y++)
                for (var x = -radius; x <= radius; x++)
                {
                    var distance = (x * x + y * y) / (2 * weight * weight);
                    var value = kernel[y + radius, x + radius] = scale * Math.Exp(-distance);
                    total += value;
                }

            for (var y = 0; y < length; y++)
                for (var x = 0; x < length; x++)
                    kernel[y, x] = kernel[y, x] / total;

            return kernel;
        }

        public static PinnedBitmap Convolute(Image<Rgba32> source, double[,] kernel)
        {
            var kernelHeight = kernel.GetUpperBound(0) + 1;
            var kernelWidth = kernel.GetUpperBound(1) + 1;

            if ((kernelWidth % 2) == 0 || (kernelHeight % 2) == 0)
                throw new InvalidOperationException("Invalid kernel size");

            using (var pinnedSource = PinnedBitmap.FromBitmap(source))
            {
                var width = source.Width;
                var height = source.Height;
                var result = new PinnedBitmap(width, height);

                var index = 0;
                var halfKernelWidth = kernelWidth >> 1;
                var halfKernelHeight = kernelHeight >> 1;

                for (var y = 0; y < height; y++)
                    for (var x = 0; x < width; x++)
                    {
                        var a = 0.0;
                        var r = 0.0;
                        var g = 0.0;
                        var b = 0.0;

                        for (var kernelX = -halfKernelWidth; kernelX <= halfKernelWidth; kernelX++)
                        {
                            var pixelX = kernelX + x;
                            if (pixelX < 0)
                                pixelX = 0;
                            else if (pixelX >= width)
                                pixelX = width - 1;

                            for (var kernelY = -halfKernelHeight; kernelY <= halfKernelHeight; kernelY++)
                            {
                                var pixelY = kernelY + y;
                                if (pixelY < 0)
                                    pixelY = 0;
                                else if (pixelY >= height)
                                    pixelY = height - 1;

                                var col = pinnedSource.Data[pixelY * width + pixelX];
                                var k = kernel[kernelY + halfKernelWidth, kernelX + halfKernelHeight];
                                a += col.A * k;
                                r += col.R * k;
                                g += col.G * k;
                                b += col.B * k;
                            }
                        }

                        var alphaInt = (int)a;
                        var alpha = (byte)((alphaInt > 255) ? 255 : ((alphaInt < 0) ? 0 : alphaInt));
                        if (alpha == 1) alpha = 0;

                        var redInt = (int)r;
                        var red = (byte)((redInt > 255) ? 255 : ((redInt < 0) ? 0 : redInt));

                        var greenInt = (int)g;
                        var green = (byte)((greenInt > 255) ? 255 : ((greenInt < 0) ? 0 : greenInt));

                        var blueInt = (int)b;
                        var blue = (byte)((blueInt > 255) ? 255 : ((blueInt < 0) ? 0 : blueInt));

                        result.Data[index++] = new Rgba32(red, green, blue, alpha);
                    }

                return result;
            }
        }

        public static PinnedBitmap ConvoluteAlpha(Image<Rgba32> source, double[,] kernel, Color color)
        {
            var kernelHeight = kernel.GetUpperBound(0) + 1;
            var kernelWidth = kernel.GetUpperBound(1) + 1;

            if ((kernelWidth % 2) == 0 || (kernelHeight % 2) == 0)
                throw new InvalidOperationException("Invalid kernel size");

            using (var pinnedSource = PinnedBitmap.FromBitmap(source))
            {
                var width = source.Width;
                var height = source.Height;
                var result = new PinnedBitmap(width, height);

                var index = 0;
                var halfKernelWidth = kernelWidth >> 1;
                var halfKernelHeight = kernelHeight >> 1;

                for (var y = 0; y < height; y++)
                    for (var x = 0; x < width; x++)
                    {
                        var a = 0.0;

                        for (var kernelX = -halfKernelWidth; kernelX <= halfKernelWidth; kernelX++)
                        {
                            var pixelX = kernelX + x;
                            if (pixelX < 0)
                                pixelX = 0;
                            else if (pixelX >= width)
                                pixelX = width - 1;

                            for (var kernelY = -halfKernelHeight; kernelY <= halfKernelHeight; kernelY++)
                            {
                                var pixelY = kernelY + y;
                                if (pixelY < 0)
                                    pixelY = 0;
                                else if (pixelY >= height)
                                    pixelY = height - 1;

                                var col = pinnedSource.Data[pixelY * width + pixelX];
                                var k = kernel[kernelY + halfKernelWidth, kernelX + halfKernelHeight];
                                a += (col.A & 0x000000FF) * k;
                            }
                        }

                        var alphaInt = (int)a;
                        var alpha = (byte)((alphaInt > 255) ? 255 : ((alphaInt < 0) ? 0 : alphaInt));

                        result.Data[index++] = new Rgba32(color.R, color.G, color.B, alpha);
                    }

                return result;
            }
        }

        public static Rectangle? FindTransparencyBounds(Image<Rgba32> source)
        {
            int width = source.Size.Width;
            int height = source.Size.Height;
            int stride = width * Unsafe.SizeOf<Rgba32>();

            var buffer = new byte[stride * height];
            source.CopyPixelDataTo(buffer);

            int xMin = int.MaxValue, xMax = int.MinValue, yMin = int.MaxValue, yMax = int.MinValue;
            var foundPixel = false;

            for (var x = 0; x < width; x++)
            {
                var stop = false;
                for (var y = 0; y < height; y++)
                {
                    var alpha = buffer[y * stride + 4 * x + 3];
                    if (alpha != 0)
                    {
                        xMin = x;
                        stop = true;
                        foundPixel = true;
                        break;
                    }
                }
                if (stop) break;
            }

            if (!foundPixel)
                return null;

            for (var y = 0; y < height; y++)
            {
                var stop = false;
                for (var x = xMin; x < width; x++)
                {
                    var alpha = buffer[y * stride + 4 * x + 3];
                    if (alpha != 0)
                    {
                        yMin = y;
                        stop = true;
                        break;
                    }
                }
                if (stop) break;
            }

            for (var x = width - 1; x >= xMin; x--)
            {
                var stop = false;
                for (var y = yMin; y < height; y++)
                {
                    var alpha = buffer[y * stride + 4 * x + 3];
                    if (alpha != 0)
                    {
                        xMax = x;
                        stop = true;
                        break;
                    }
                }
                if (stop) break;
            }

            for (var y = height - 1; y >= yMin; y--)
            {
                var stop = false;
                for (var x = xMin; x <= xMax; x++)
                {
                    var alpha = buffer[y * stride + 4 * x + 3];
                    if (alpha != 0)
                    {
                        yMax = y;
                        stop = true;
                        break;
                    }
                }
                if (stop) break;
            }

            return Rectangle.Intersect(Rectangle.FromLTRB(xMin - 1, yMin - 1, xMax + 2, yMax + 2), new Rectangle(0, 0, source.Width, source.Height));
        }

        public class PinnedBitmap : IDisposable
        {
            private GCHandle handle;

            public readonly Image<Rgba32> Bitmap;
            public readonly Rgba32[] Data;

            public PinnedBitmap(int width, int height)
            {
                Data = new Rgba32[width * height];
                handle = GCHandle.Alloc(Data, GCHandleType.Pinned);
                Bitmap = Image.LoadPixelData<Rgba32>(Data, width, height);
            }

            public static PinnedBitmap FromBitmap(Image<Rgba32> bitmap)
            {
                var result = new PinnedBitmap(bitmap.Width, bitmap.Height);
                bitmap.CopyPixelDataTo(result.Data);
                return result;
            }

            private bool disposed;
            public void Dispose()
            {
                if (disposed) return;
                disposed = true;
                Bitmap.Dispose();
                handle.Free();
            }
        }
    }
}
