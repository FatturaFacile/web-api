// <copyright file="PrintTestImages.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Buffers.Binary;
using System.IO.Compression;

namespace FatturaFacile.UnitTests.PrintDesigner;

/// <summary>Builds small PNG and JPEG files for the tests of the picture decoder and of the PDF renderer.</summary>
internal static class PrintTestImages
{
    private static readonly byte[] Signature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    /// <summary>Builds a PNG; every pixel is the same samples (a scan line of <paramref name="width"/> pixels), filtered with one filter type.</summary>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <param name="colorType">The PNG colour type.</param>
    /// <param name="sample">The samples of the pixel at (x, y).</param>
    /// <param name="filter">The filter type of every scan line, 0 to 4.</param>
    /// <param name="palette">The PLTE chunk and the tRNS chunk, if any.</param>
    /// <param name="format">The bit depth and the interlace method written in the header, 8 and 0 when omitted.</param>
    /// <returns>The file.</returns>
    public static byte[] Png(int width, int height, byte colorType, Func<int, int, byte[]> sample, byte filter = 0, (byte[] Palette, byte[]? Transparency)? palette = null, (byte Depth, byte Interlace)? format = null)
    {
        var channels = colorType switch
        {
            2 => 3,
            4 => 2,
            6 => 4,
            _ => 1,
        };
        var stride = width * channels;
        var previous = new byte[stride];
        using var scanLines = new MemoryStream();
        for (var y = 0; y < height; y++)
        {
            var row = new byte[stride];
            for (var x = 0; x < width; x++)
            {
                sample(x, y).CopyTo(row, x * channels);
            }

            scanLines.WriteByte(filter);
            for (var index = 0; index < stride; index++)
            {
                var left = index >= channels ? row[index - channels] : 0;
                var up = previous[index];
                var upLeft = index >= channels ? previous[index - channels] : 0;
                scanLines.WriteByte((byte)(row[index] - Predict(filter, left, up, upLeft)));
            }

            previous = row;
        }

        using var output = new MemoryStream();
        output.Write(Signature);
        var header = new byte[13];
        BinaryPrimitives.WriteInt32BigEndian(header, width);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4), height);
        header[8] = format?.Depth ?? 8;
        header[9] = colorType;
        header[12] = format?.Interlace ?? 0;
        Chunk(output, "IHDR", header);
        if (palette is { } colors)
        {
            Chunk(output, "PLTE", colors.Palette);
            if (colors.Transparency is not null)
            {
                Chunk(output, "tRNS", colors.Transparency);
            }
        }

        Chunk(output, "IDAT", Deflate(scanLines.ToArray()));
        Chunk(output, "IEND", []);
        return output.ToArray();
    }

    /// <summary>Wraps a chunk body in a PNG chunk.</summary>
    /// <param name="type">The four-letter type.</param>
    /// <param name="body">The body.</param>
    /// <returns>The bytes of the chunk.</returns>
    public static byte[] RawChunk(string type, byte[] body)
    {
        using var output = new MemoryStream();
        Chunk(output, type, body);
        return output.ToArray();
    }

    /// <summary>Gets the signature of a PNG file.</summary>
    /// <returns>The eight bytes.</returns>
    public static byte[] PngSignature() => [.. Signature];

    /// <summary>Builds the head of a JPEG file: SOI, one application segment and a frame header.</summary>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <param name="components">The number of components.</param>
    /// <param name="precision">The bits per sample.</param>
    /// <param name="marker">The frame marker: 0xC0 baseline, 0xC2 progressive.</param>
    /// <returns>The file.</returns>
    public static byte[] Jpeg(int width, int height, int components = 3, byte precision = 8, byte marker = 0xC0)
    {
        List<byte> bytes = [0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x04, 0x4A, 0x46, 0xFF, marker, 0x00, (byte)(8 + (components * 3)), precision, (byte)(height >> 8), (byte)height, (byte)(width >> 8), (byte)width, (byte)components];
        for (var index = 0; index < components; index++)
        {
            bytes.AddRange([(byte)(index + 1), 0x11, 0x00]);
        }

        bytes.AddRange([0xFF, 0xD9]);
        return [.. bytes];
    }

    private static int Predict(byte filter, int left, int up, int upLeft) => filter switch
    {
        1 => left,
        2 => up,
        3 => (left + up) / 2,
        4 => Paeth(left, up, upLeft),
        _ => 0,
    };

    private static int Paeth(int left, int up, int upLeft)
    {
        var estimate = left + up - upLeft;
        var distanceLeft = Math.Abs(estimate - left);
        var distanceUp = Math.Abs(estimate - up);
        var distanceUpLeft = Math.Abs(estimate - upLeft);
        var nearest = distanceUp <= distanceUpLeft ? up : upLeft;
        return distanceLeft <= distanceUp && distanceLeft <= distanceUpLeft ? left : nearest;
    }

    private static byte[] Deflate(byte[] data)
    {
        using var output = new MemoryStream();
        using (var zlib = new ZLibStream(output, CompressionLevel.Fastest, leaveOpen: true))
        {
            zlib.Write(data);
        }

        return output.ToArray();
    }

    private static void Chunk(Stream output, string type, byte[] body)
    {
        var length = new byte[4];
        BinaryPrimitives.WriteInt32BigEndian(length, body.Length);
        output.Write(length);
        output.Write(System.Text.Encoding.ASCII.GetBytes(type));
        output.Write(body);
        output.Write(new byte[4]);
    }
}
