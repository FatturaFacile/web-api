// <copyright file="PrintZplBitmap.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Common.Models;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Turns pictures and QR matrices into ZPL graphic fields (^GF, one bit per dot, hexadecimal data).</summary>
internal static class PrintZplBitmap
{
    /// <summary>The most bytes of bitmap data written for one graphic field.</summary>
    public const int MaxBytes = 400_000;

    private const int Threshold = 128;
    private const int White = 255;

    /// <summary>Writes a graphic field.</summary>
    /// <param name="origin">The field origin command (^FO).</param>
    /// <param name="width">The width in dots.</param>
    /// <param name="height">The height in dots.</param>
    /// <param name="black">One flag per dot, row by row: whether the dot is printed.</param>
    /// <returns>The commands, or an empty text when the bitmap is empty or larger than <see cref="MaxBytes"/>.</returns>
    public static string Graphic(string origin, int width, int height, bool[] black)
    {
        ArgumentNullException.ThrowIfNull(origin);
        ArgumentNullException.ThrowIfNull(black);
        var bytesPerRow = (width + 7) / 8;
        var total = bytesPerRow * height;
        if (width <= 0 || height <= 0 || total > MaxBytes)
        {
            return string.Empty;
        }

        var text = new StringBuilder(total * 2);
        for (var row = 0; row < height; row++)
        {
            for (var column = 0; column < bytesPerRow; column++)
            {
                var value = 0;
                for (var bit = 0; bit < 8; bit++)
                {
                    var x = (column * 8) + bit;
                    value = (value << 1) | (x < width && black[(row * width) + x] ? 1 : 0);
                }

                _ = text.Append(value.ToString("X2", CultureInfo.InvariantCulture));
            }
        }

        return string.Create(CultureInfo.InvariantCulture, $"{origin}^GFA,{total},{total},{bytesPerRow},{text}^FS\n");
    }

    /// <summary>Reduces a picture to dots: the mean of the source pixels under a dot, on white paper, below mid gray is printed.</summary>
    /// <param name="image">The picture as samples.</param>
    /// <param name="width">The width in dots.</param>
    /// <param name="height">The height in dots.</param>
    /// <returns>One flag per dot, row by row.</returns>
    public static bool[] Dots(PrintDecodedImage image, int width, int height)
    {
        ArgumentNullException.ThrowIfNull(image);
        var black = new bool[width * height];
        var samples = image.Data.Span;
        var alpha = image.Alpha.Span;
        for (var y = 0; y < height; y++)
        {
            var top = y * image.Height / height;
            var bottom = Math.Max(top + 1, (y + 1) * image.Height / height);
            for (var x = 0; x < width; x++)
            {
                var left = x * image.Width / width;
                var right = Math.Max(left + 1, (x + 1) * image.Width / width);
                var sum = 0L;
                var count = 0;
                for (var sourceY = top; sourceY < Math.Min(bottom, image.Height); sourceY++)
                {
                    for (var sourceX = left; sourceX < Math.Min(right, image.Width); sourceX++)
                    {
                        sum += OnWhite(samples, alpha, image.Components, (sourceY * image.Width) + sourceX);
                        count++;
                    }
                }

                black[(y * width) + x] = count > 0 && sum / count < Threshold;
            }
        }

        return black;
    }

    /// <summary>Scales a QR matrix to a square of dots; a module covers the dots that fall in its share of the side.</summary>
    /// <param name="matrix">The matrix.</param>
    /// <param name="side">The side in dots.</param>
    /// <returns>One flag per dot, row by row.</returns>
    public static bool[] Dots(QrCodeMatrix matrix, int side)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        var black = new bool[side * side];
        for (var y = 0; y < side; y++)
        {
            for (var x = 0; x < side; x++)
            {
                black[(y * side) + x] = matrix.IsDark(y * matrix.Size / side, x * matrix.Size / side);
            }
        }

        return black;
    }

    private static int OnWhite(ReadOnlySpan<byte> samples, ReadOnlySpan<byte> alpha, int components, int pixel)
    {
        var luminance = components == 1
            ? samples[pixel]
            : ((299 * samples[pixel * 3]) + (587 * samples[(pixel * 3) + 1]) + (114 * samples[(pixel * 3) + 2])) / 1000;
        var opacity = alpha.IsEmpty ? White : alpha[pixel];
        return ((luminance * opacity) + (White * (White - opacity))) / White;
    }
}
