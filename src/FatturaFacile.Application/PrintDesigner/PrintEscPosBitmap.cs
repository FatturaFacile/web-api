// <copyright file="PrintEscPosBitmap.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Turns dots into ESC/POS raster bit images (GS v 0, one bit per dot, 8 dots per millimetre), and draws the Swiss cross on a QR code.</summary>
internal static class PrintEscPosBitmap
{
    /// <summary>The printable dots of 80 mm paper.</summary>
    public const int PaperDots = 576;

    private const int BandRows = 256;

    /// <summary>Writes a picture, in bands so that the printer buffer is not exceeded.</summary>
    /// <param name="left">The blank dots at the left of every row.</param>
    /// <param name="width">The width of the picture in dots; with the blank ones at most <see cref="PaperDots"/>.</param>
    /// <param name="height">The height in dots.</param>
    /// <param name="black">One flag per dot of the picture, row by row.</param>
    /// <returns>The commands.</returns>
    public static byte[] Raster(int left, int width, int height, bool[] black)
    {
        ArgumentNullException.ThrowIfNull(black);
        var bytesPerRow = (left + width + 7) / 8;
        var bytes = new List<byte>();
        for (var top = 0; top < height; top += BandRows)
        {
            var rows = Math.Min(BandRows, height - top);
            bytes.AddRange([0x1D, (byte)'v', (byte)'0', 0, (byte)(bytesPerRow % 256), (byte)(bytesPerRow / 256), (byte)(rows % 256), (byte)(rows / 256)]);
            var data = new byte[bytesPerRow * rows];
            for (var row = 0; row < rows; row++)
            {
                for (var x = 0; x < width; x++)
                {
                    if (black[((top + row) * width) + x])
                    {
                        var dot = left + x;
                        data[(row * bytesPerRow) + (dot / 8)] |= (byte)(0x80 >> (dot % 8));
                    }
                }
            }

            bytes.AddRange(data);
        }

        return [.. bytes];
    }

    /// <summary>
    /// Draws the Swiss cross in the middle of a QR code of the payment part: a 7 x 7 mm mark for a 46 mm code (white border, black field, white cross).
    /// </summary>
    /// <param name="black">The dots of the code, changed in place.</param>
    /// <param name="side">The side of the code in dots.</param>
    public static void SwissCross(bool[] black, int side)
    {
        ArgumentNullException.ThrowIfNull(black);
        var unit = side / 46d;
        var origin = 19.5d * unit;
        Fill(0d, 0d, 7d, 7d, dark: false);
        Fill(0.5d, 0.5d, 6d, 6d, dark: true);
        Fill(2.92d, 1.55d, 1.16d, 3.9d, dark: false);
        Fill(1.55d, 2.92d, 3.9d, 1.16d, dark: false);

        void Fill(double x, double y, double width, double height, bool dark)
        {
            for (var row = Dot(y); row < Dot(y + height); row++)
            {
                for (var column = Dot(x); column < Dot(x + width); column++)
                {
                    black[(row * side) + column] = dark;
                }
            }
        }

        int Dot(double millimetres) => (int)Math.Round(origin + (millimetres * unit), MidpointRounding.AwayFromZero);
    }
}
