// <copyright file="PrintImageDecoder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Buffers.Binary;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// Reads the pictures the renderers can draw: 8-bit baseline or progressive JPEG with one or three components (kept as the JPEG stream for the PDF),
/// 12-bit and CMYK JPEG (decoded to samples), PNG of every colour type, depth and interlacing, the first image of a GIF, and SVG drawings
/// (rasterised). A picture of another kind, a truncated or an oversized one is not drawn.
/// </summary>
public static class PrintImageDecoder
{
    /// <summary>The most pixels a picture may have.</summary>
    public const int MaxPixels = 16_000_000;

    /// <summary>Reads a picture.</summary>
    /// <param name="content">The bytes of the file.</param>
    /// <returns>The picture, or <see langword="null"/> when the format is not supported or the file is damaged.</returns>
    public static PrintDecodedImage? Decode(ReadOnlySpan<byte> content)
    {
        var jpeg = content.Length > 2 && content[0] == 0xFF && content[1] == 0xD8;
        return (jpeg, PrintPngDecoder.Matches(content), PrintGifDecoder.Matches(content), PrintSvgRasterizer.Matches(content)) switch
        {
            (true, _, _, _) => DecodeJpeg(content),
            (_, true, _, _) => PrintPngDecoder.Decode(content),
            (_, _, true, _) => PrintGifDecoder.Decode(content),
            (_, _, _, true) => PrintSvgRasterizer.Rasterize(content),
            _ => null,
        };
    }

    /// <summary>Reads a picture as samples: a JPEG is decoded, not kept as a stream (for the outputs that need the pixels).</summary>
    /// <param name="content">The bytes of the file.</param>
    /// <returns>The picture, or <see langword="null"/> when the format is not supported, the file is damaged or it is a JPEG that cannot be decoded.</returns>
    public static PrintDecodedImage? DecodePixels(ReadOnlySpan<byte> content) =>
        Decode(content) is { IsJpeg: true } ? PrintJpegDecoder.Decode(content) : Decode(content);

    /// <summary>Gets a value indicating whether a picture of this size may be read.</summary>
    /// <param name="width">The width in pixels.</param>
    /// <param name="height">The height in pixels.</param>
    /// <returns><see langword="true"/> when both sides are positive and the picture has at most <see cref="MaxPixels"/> pixels.</returns>
    internal static bool HasSize(int width, int height) => width > 0 && height > 0 && (long)width * height <= MaxPixels;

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
        if (!HasSize(width, height))
        {
            return null;
        }

        // A PDF takes 8-bit gray and colour streams as they are; the other kinds are converted here.
        return precision == 8 && components is 1 or 3
            ? new PrintDecodedImage(width, height, components, IsJpeg: true, bytes.ToArray(), ReadOnlyMemory<byte>.Empty)
            : PrintJpegDecoder.Decode(bytes);
    }
}
