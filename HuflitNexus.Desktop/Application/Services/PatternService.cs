using System;
using System.IO;
using Avalonia;
using Avalonia.Media.Imaging;
using SkiaSharp;

namespace HuflitNexus.Desktop.Application.Services
{
    public class PatternService
    {
        public Bitmap GeneratePattern(string seed, string hexColor, int width = 600, int height = 220)
        {
            // Convert Hex to Skia Color
            if (!SKColor.TryParse(hexColor, out var baseColor)) baseColor = SKColors.Blue;

            using (var surface = SKSurface.Create(new SKImageInfo(width, height)))
            {
                var canvas = surface.Canvas;
                canvas.Clear(baseColor);

                var random = new Random(seed.GetHashCode());
                var patternType = random.Next(0, 3); // 0: Circles, 1: Squares, 2: Triangles

                using (var paint = new SKPaint { 
                    Color = SKColors.White.WithAlpha(30), 
                    Style = SKPaintStyle.Fill, 
                    IsAntialias = true 
                })
                {
                    switch (patternType)
                    {
                        case 0: DrawOverlappingCircles(canvas, paint, width, height, random); break;
                        case 1: DrawNestedSquares(canvas, paint, width, height, random); break;
                        default: DrawHexagonGrid(canvas, paint, width, height, random); break;
                    }
                }

                // Convert Skia Image to Avalonia Bitmap
                using (var image = surface.Snapshot())
                using (var data = image.Encode(SKEncodedImageFormat.Png, 100))
                using (var stream = new MemoryStream())
                {
                    data.SaveTo(stream);
                    stream.Position = 0;
                    return new Bitmap(stream);
                }
            }
        }

        private void DrawOverlappingCircles(SKCanvas canvas, SKPaint paint, int w, int h, Random r)
        {
            int size = r.Next(40, 80);
            for (int x = -size; x < w + size; x += size)
                for (int y = -size; y < h + size; y += size)
                    canvas.DrawCircle(x, y, size * 0.8f, paint);
        }

        private void DrawNestedSquares(SKCanvas canvas, SKPaint paint, int w, int h, Random r)
        {
            int size = 50;
            for (int x = 0; x < w; x += size)
                for (int y = 0; y < h; y += size)
                {
                    canvas.DrawRect(new SKRect(x + 5, y + 5, x + size - 5, y + size - 5), paint);
                    canvas.DrawRect(new SKRect(x + 15, y + 15, x + size - 15, y + size - 15), paint);
                }
        }

        private void DrawHexagonGrid(SKCanvas canvas, SKPaint paint, int w, int h, Random r)
        {
            float size = 30f;
            float height = (float)Math.Sqrt(3) * size;
            for (float y = 0; y < h + height; y += height)
                for (float x = 0; x < w + size * 3; x += size * 3)
                {
                    canvas.DrawCircle(x, y, size * 0.5f, paint);
                    canvas.DrawCircle(x + size * 1.5f, y + height / 2, size * 0.5f, paint);
                }
        }
    }
}