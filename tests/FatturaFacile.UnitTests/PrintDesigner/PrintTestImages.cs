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
                // An unsupported colour type has fewer channels than the sample: what does not fit is left out
                var pixel = sample(x, y);
                pixel.AsSpan(0, Math.Min(pixel.Length, channels)).CopyTo(row.AsSpan(x * channels));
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

    /// <summary>Builds a PNG of any bit depth, optionally Adam7 interlaced, whose scan lines are all unfiltered.</summary>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <param name="colorType">The PNG colour type.</param>
    /// <param name="depth">The bit depth of one sample, 1 to 16.</param>
    /// <param name="interlaced">Whether the pixels are stored in the seven Adam7 passes.</param>
    /// <param name="sample">The samples (not scaled) of the pixel at (x, y).</param>
    /// <param name="chunks">Chunks written between the header and the picture data, such as PLTE and tRNS.</param>
    /// <returns>The file.</returns>
    public static byte[] PngPacked(int width, int height, byte colorType, int depth, bool interlaced, Func<int, int, int[]> sample, params byte[][] chunks)
    {
        using var scanLines = new MemoryStream();
        if (interlaced)
        {
            foreach (var pass in (int[][])[[0, 0, 8, 8], [4, 0, 8, 8], [0, 4, 4, 8], [2, 0, 4, 4], [0, 2, 2, 4], [1, 0, 2, 2], [0, 1, 1, 2]])
            {
                PackRows(scanLines, pass, width, height, depth, sample);
            }
        }
        else
        {
            PackRows(scanLines, [0, 0, 1, 1], width, height, depth, sample);
        }

        using var output = new MemoryStream();
        output.Write(Signature);
        var header = new byte[13];
        BinaryPrimitives.WriteInt32BigEndian(header, width);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4), height);
        header[8] = (byte)depth;
        header[9] = colorType;
        header[12] = (byte)(interlaced ? 1 : 0);
        Chunk(output, "IHDR", header);
        foreach (var chunk in chunks)
        {
            output.Write(chunk);
        }

        Chunk(output, "IDAT", Deflate(scanLines.ToArray()));
        Chunk(output, "IEND", []);
        return output.ToArray();
    }

    /// <summary>Builds a GIF with one frame that covers the whole screen.</summary>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <param name="palette">The colour table: four RGB colours, 12 bytes.</param>
    /// <param name="indexes">The colour index of every pixel in picture order, each 0 to 3.</param>
    /// <param name="transparent">The transparent colour index, if any.</param>
    /// <param name="interlaced">Whether the rows are stored in the four GIF interlace passes.</param>
    /// <returns>The file.</returns>
    public static byte[] Gif(int width, int height, byte[] palette, byte[] indexes, byte? transparent = null, bool interlaced = false)
    {
        using var output = new MemoryStream();
        output.Write("GIF89a"u8);
        output.Write(BitConverter.GetBytes((ushort)width));
        output.Write(BitConverter.GetBytes((ushort)height));
        output.Write([0x91, 0, 0]);
        output.Write(palette);
        if (transparent is { } index)
        {
            output.Write([0x21, 0xF9, 0x04, 0x01, 0, 0, index, 0]);
        }

        output.WriteByte(0x2C);
        output.Write([0, 0, 0, 0]);
        output.Write(BitConverter.GetBytes((ushort)width));
        output.Write(BitConverter.GetBytes((ushort)height));
        output.WriteByte((byte)(interlaced ? 0x40 : 0));
        List<int> rows = [];
        if (interlaced)
        {
            foreach (var (start, step) in new[] { (0, 8), (4, 8), (2, 4), (1, 2) })
            {
                for (var row = start; row < height; row += step)
                {
                    rows.Add(row);
                }
            }
        }
        else
        {
            rows.AddRange(Enumerable.Range(0, height));
        }

        var pixels = rows.SelectMany(row => indexes.Skip(row * width).Take(width)).ToArray();
        var data = Lzw(pixels);
        output.WriteByte(2);
        for (var offset = 0; offset < data.Length; offset += 255)
        {
            var size = Math.Min(255, data.Length - offset);
            output.WriteByte((byte)size);
            output.Write(data, offset, size);
        }

        output.WriteByte(0);
        output.WriteByte(0x3B);
        return output.ToArray();
    }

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

    private static void PackRows(MemoryStream output, int[] pass, int width, int height, int depth, Func<int, int, int[]> sample)
    {
        var (left, top, stepX, stepY) = (pass[0], pass[1], pass[2], pass[3]);
        for (var y = top; y < height; y += stepY)
        {
            if (left >= width)
            {
                break;
            }

            var bits = new List<int>();
            for (var x = left; x < width; x += stepX)
            {
                foreach (var value in sample(x, y))
                {
                    for (var bit = depth - 1; bit >= 0; bit--)
                    {
                        bits.Add((value >> bit) & 1);
                    }
                }
            }

            output.WriteByte(0);
            for (var offset = 0; offset < bits.Count; offset += 8)
            {
                var packed = 0;
                for (var bit = 0; bit < 8; bit++)
                {
                    packed = (packed << 1) | (offset + bit < bits.Count ? bits[offset + bit] : 0);
                }

                output.WriteByte((byte)packed);
            }
        }
    }

    private static byte[] Lzw(byte[] pixels)
    {
        // Two-bit pixels, three-bit codes: a clear code before every pair of pixels keeps the code width constant.
        const int Clear = 4;
        const int End = 5;
        List<byte> bytes = [];
        var buffer = 0;
        var count = 0;
        void Emit(int code)
        {
            buffer |= code << count;
            count += 3;
            while (count >= 8)
            {
                bytes.Add((byte)(buffer & 0xFF));
                buffer >>= 8;
                count -= 8;
            }
        }

        for (var index = 0; index < pixels.Length; index++)
        {
            if (index % 2 == 0)
            {
                Emit(Clear);
            }

            Emit(pixels[index]);
        }

        Emit(End);
        if (count > 0)
        {
            bytes.Add((byte)buffer);
        }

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
