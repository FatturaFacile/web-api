// <copyright file="QrBillPng.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Buffers.Binary;
using System.IO.Compression;
using FatturaFacile.Application.Common.Models;

namespace FatturaFacile.Application.SwissFiscal;

/// <summary>
/// Draws the QR code of a payment slip, with the Swiss cross in its centre, as a greyscale PNG.
/// </summary>
public static class QrBillPng
{
    private const int TargetSide = 543;
    private const byte White = 255;
    private const byte Black = 0;
    private const double CodeMillimetres = 46d;

    /// <summary>
    /// Renders the image as a data URI.
    /// </summary>
    /// <param name="modules">The modules of the code.</param>
    /// <returns>The "data:image/png;base64," URI.</returns>
    public static string Base64Image(QrCodeMatrix modules) => "data:image/png;base64," + Convert.ToBase64String(Render(modules));

    /// <summary>
    /// Renders the image.
    /// </summary>
    /// <param name="modules">The modules of the code.</param>
    /// <returns>The PNG file.</returns>
    /// <exception cref="ArgumentException">The code has no module.</exception>
    public static byte[] Render(QrCodeMatrix modules)
    {
        ArgumentNullException.ThrowIfNull(modules);
        if (modules.Size < 1)
        {
            throw new ArgumentException("The code has no module.", nameof(modules));
        }

        var scale = Math.Max(1, TargetSide / modules.Size);
        var side = modules.Size * scale;
        var pixels = new byte[side * side];
        for (var y = 0; y < side; y++)
        {
            for (var x = 0; x < side; x++)
            {
                pixels[(y * side) + x] = modules.IsDark(y / scale, x / scale) ? Black : White;
            }
        }

        DrawCross(pixels, side);
        return Encode(pixels, side);
    }

    /// <summary>
    /// The cross measures 7 mm on a 46 mm code: a white margin, a black square and the two white arms.
    /// </summary>
    /// <param name="pixels">The greyscale pixels, row by row.</param>
    /// <param name="side">The side of the image.</param>
    private static void DrawCross(byte[] pixels, int side)
    {
        var millimetre = side / CodeMillimetres;
        var origin = (side - (7 * millimetre)) / 2;
        Fill(0, 0, 7, 7, White);
        Fill(0.5, 0.5, 6, 6, Black);
        Fill(2.92, 1.55, 1.16, 3.9, White);
        Fill(1.55, 2.92, 3.9, 1.16, White);

        void Fill(double left, double top, double width, double height, byte shade)
        {
            var fromX = Pixel(left);
            var toX = Pixel(left + width);
            var toY = Pixel(top + height);
            for (var y = Pixel(top); y < toY; y++)
            {
                pixels.AsSpan((y * side) + fromX, toX - fromX).Fill(shade);
            }
        }

        int Pixel(double offset) => (int)Math.Round(origin + (offset * millimetre), MidpointRounding.AwayFromZero);
    }

    private static byte[] Encode(byte[] pixels, int side)
    {
        using var raw = new MemoryStream();
        using (var compressor = new ZLibStream(raw, CompressionLevel.Optimal, leaveOpen: true))
        {
            for (var y = 0; y < side; y++)
            {
                compressor.WriteByte(0);
                compressor.Write(pixels, y * side, side);
            }
        }

        var header = new byte[13];
        BinaryPrimitives.WriteInt32BigEndian(header, side);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4), side);
        header[8] = 8;

        using var png = new MemoryStream();
        png.Write([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]);
        Chunk(png, "IHDR"u8, header);
        Chunk(png, "IDAT"u8, raw.ToArray());
        Chunk(png, "IEND"u8, []);
        return png.ToArray();
    }

    private static void Chunk(MemoryStream target, ReadOnlySpan<byte> type, byte[] data)
    {
        Span<byte> number = stackalloc byte[4];
        BinaryPrimitives.WriteInt32BigEndian(number, data.Length);
        target.Write(number);
        target.Write(type);
        target.Write(data);
        BinaryPrimitives.WriteUInt32BigEndian(number, ~Checksum(Checksum(uint.MaxValue, type), data));
        target.Write(number);
    }

    private static uint Checksum(uint crc, ReadOnlySpan<byte> data)
    {
        foreach (var value in data)
        {
            crc ^= value;
            for (var bit = 0; bit < 8; bit++)
            {
                crc = (crc & 1) == 0 ? crc >> 1 : (crc >> 1) ^ 0xEDB88320u;
            }
        }

        return crc;
    }
}
