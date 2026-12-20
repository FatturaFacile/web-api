// <copyright file="PrintImageDecoder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Buffers.Binary;
using System.IO.Compression;
using System.Runtime.InteropServices;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// Reads the pictures the PDF can draw: baseline or progressive JPEG with one or three components, and non-interlaced 8-bit PNG (gray, RGB,
/// palette, gray with alpha and RGB with alpha). A picture of another kind, a truncated or an oversized one is not drawn.
/// </summary>
public static class PrintImageDecoder
{
    /// <summary>The most pixels a picture may have.</summary>
    public const int MaxPixels = 16_000_000;

    private static readonly byte[] PngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    /// <summary>Reads a picture.</summary>
    /// <param name="content">The bytes of the file.</param>
    /// <returns>The picture, or <see langword="null"/> when the format is not supported.</returns>
    public static PrintDecodedImage? Decode(ReadOnlySpan<byte> content)
    {
        var isJpeg = content.Length > 2 && content[0] == 0xFF && content[1] == 0xD8;
        var isPng = content.Length > PngSignature.Length && content[..PngSignature.Length].SequenceEqual(PngSignature);
        return (isJpeg, isPng) switch
        {
            (true, _) => DecodeJpeg(content),
            (_, true) => DecodePng(content),
            _ => null,
        };
    }

    private static PrintDecodedImage? DecodeJpeg(ReadOnlySpan<byte> bytes)
    {
        var position = 2;
        while (position + 4 <= bytes.Length)
        {
            if (bytes[position] != 0xFF)
            {
                return null;
            }

            var marker = bytes[position + 1];
            if (marker == 0xFF)
            {
                position++;
                continue;
            }

            var length = BinaryPrimitives.ReadUInt16BigEndian(bytes[(position + 2)..]);
            if (marker is 0xC0 or 0xC1 or 0xC2)
            {
                return JpegFrame(bytes, position, length);
            }

            position += 2 + length;
        }

        return null;
    }

    private static PrintDecodedImage? JpegFrame(ReadOnlySpan<byte> bytes, int position, int length)
    {
        if (length < 8 || position + 10 > bytes.Length)
        {
            return null;
        }

        var precision = bytes[position + 4];
        var height = BinaryPrimitives.ReadUInt16BigEndian(bytes[(position + 5)..]);
        var width = BinaryPrimitives.ReadUInt16BigEndian(bytes[(position + 7)..]);
        var components = bytes[position + 9];
        var supported = precision == 8 && components is 1 or 3;
        return supported && HasSize(width, height)
            ? new PrintDecodedImage(width, height, components, IsJpeg: true, bytes.ToArray(), ReadOnlyMemory<byte>.Empty)
            : null;
    }

    private static PrintDecodedImage? DecodePng(ReadOnlySpan<byte> bytes)
    {
        var header = default(PngHeader);
        byte[]? palette = null;
        byte[]? transparency = null;
        using var compressed = new MemoryStream();
        var position = PngSignature.Length;
        var finished = false;
        while (!finished && position + 12 <= bytes.Length)
        {
            var length = BinaryPrimitives.ReadInt32BigEndian(bytes[position..]);
            var start = position + 8;
            if (length < 0 || length > bytes.Length - start - 4)
            {
                return null;
            }

            var body = bytes.Slice(start, length);
            var type = System.Text.Encoding.ASCII.GetString(bytes.Slice(position + 4, 4));
            if (Is(type, "IHDR") && length >= 13)
            {
                header = new PngHeader(BinaryPrimitives.ReadInt32BigEndian(body), BinaryPrimitives.ReadInt32BigEndian(body[4..]), body[8], body[9], body[12]);
            }
            else if (Is(type, "PLTE"))
            {
                palette = body.ToArray();
            }
            else if (Is(type, "tRNS"))
            {
                transparency = body.ToArray();
            }
            else if (Is(type, "IDAT"))
            {
                compressed.Write(body);
            }

            finished = Is(type, "IEND");

            position = start + length + 4;
        }

        var channels = Channels(header);
        return channels is { } count && HasSize(header.Width, header.Height)
            ? Rebuild(header, count, palette, transparency, compressed.ToArray())
            : null;
    }

    private static bool Is(string type, string expected) => string.Equals(type, expected, StringComparison.Ordinal);

    private static bool HasSize(int width, int height) => width > 0 && height > 0 && (long)width * height <= MaxPixels;

    private static int? Channels(PngHeader header) => header.Depth != 8 || header.Interlace != 0
        ? null
        : header.ColorType switch
        {
            0 or 3 => 1,
            2 => 3,
            4 => 2,
            6 => 4,
            _ => null,
        };

    private static PrintDecodedImage? Rebuild(PngHeader header, int channels, byte[]? palette, byte[]? transparency, byte[] compressed)
    {
        var stride = header.Width * channels;
        var expected = (long)header.Height * (stride + 1);
        var raw = Inflate(compressed, expected);
        if (raw is null || (header.ColorType == 3 && (palette is null || palette.Length < 3)))
        {
            return null;
        }

        var pixels = Unfilter(raw, header.Height, stride, channels);
        return header.ColorType switch
        {
            0 => new PrintDecodedImage(header.Width, header.Height, 1, IsJpeg: false, pixels, Alpha: ReadOnlyMemory<byte>.Empty),
            2 => new PrintDecodedImage(header.Width, header.Height, 3, IsJpeg: false, pixels, Alpha: ReadOnlyMemory<byte>.Empty),
            3 => FromPalette(header, pixels, palette!, transparency),
            4 => Split(header, pixels, colourChannels: 1),
            _ => Split(header, pixels, colourChannels: 3),
        };
    }

    private static byte[]? Inflate(byte[] compressed, long expected)
    {
        try
        {
            using var input = new MemoryStream(compressed);
            using var zlib = new ZLibStream(input, CompressionMode.Decompress);
            var result = new byte[expected];
            var read = 0;
            while (read < result.Length)
            {
                var count = zlib.Read(result, read, result.Length - read);
                if (count == 0)
                {
                    return null;
                }

                read += count;
            }

            return result;
        }
        catch (InvalidDataException)
        {
            return null;
        }
    }

    private static byte[] Unfilter(byte[] raw, int height, int stride, int bytesPerPixel)
    {
        var pixels = new byte[height * stride];
        for (var row = 0; row < height; row++)
        {
            var filter = raw[row * (stride + 1)];
            var source = (row * (stride + 1)) + 1;
            var target = row * stride;
            for (var index = 0; index < stride; index++)
            {
                var left = index >= bytesPerPixel ? pixels[target + index - bytesPerPixel] : 0;
                var up = row > 0 ? pixels[target - stride + index] : 0;
                var upLeft = row > 0 && index >= bytesPerPixel ? pixels[target - stride + index - bytesPerPixel] : 0;
                pixels[target + index] = (byte)(raw[source + index] + Predict(filter, left, up, upLeft));
            }
        }

        return pixels;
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
        return distanceLeft <= distanceUp && distanceLeft <= distanceUpLeft ? left : UpOrUpLeft(distanceUp <= distanceUpLeft, up, upLeft);
    }

    private static int UpOrUpLeft(bool up, int upValue, int upLeftValue) => up ? upValue : upLeftValue;

    private static PrintDecodedImage FromPalette(PngHeader header, byte[] indexes, byte[] palette, byte[]? transparency)
    {
        var count = header.Width * header.Height;
        var rgb = new byte[count * 3];
        var alpha = transparency is { Length: > 0 } ? new byte[count] : null;
        for (var pixel = 0; pixel < count; pixel++)
        {
            var entry = indexes[pixel];
            for (var channel = 0; channel < 3; channel++)
            {
                var offset = (entry * 3) + channel;
                rgb[(pixel * 3) + channel] = offset < palette.Length ? palette[offset] : (byte)0;
            }

            if (alpha is not null && transparency is not null)
            {
                alpha[pixel] = entry < transparency.Length ? transparency[entry] : (byte)255;
            }
        }

        return new PrintDecodedImage(header.Width, header.Height, 3, IsJpeg: false, rgb, alpha ?? ReadOnlyMemory<byte>.Empty);
    }

    private static PrintDecodedImage Split(PngHeader header, byte[] pixels, int colourChannels)
    {
        var count = header.Width * header.Height;
        var step = colourChannels + 1;
        var colour = new byte[count * colourChannels];
        var alpha = new byte[count];
        for (var pixel = 0; pixel < count; pixel++)
        {
            Array.Copy(pixels, pixel * step, colour, pixel * colourChannels, colourChannels);
            alpha[pixel] = pixels[(pixel * step) + colourChannels];
        }

        return new PrintDecodedImage(header.Width, header.Height, colourChannels, IsJpeg: false, colour, alpha);
    }

    [StructLayout(LayoutKind.Auto)]
    private readonly record struct PngHeader(int Width, int Height, byte Depth, byte ColorType, byte Interlace);
}
