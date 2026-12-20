// <copyright file="PrintGifDecoder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Buffers.Binary;
using System.Runtime.InteropServices;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Reads the first image of a GIF (87a or 89a): the colour tables, the transparent colour, interlacing and the LZW data.</summary>
internal static class PrintGifDecoder
{
    private const int MaxCodeBits = 12;
    private const int HeaderLength = 13;

    /// <summary>Gets a value indicating whether the bytes start with a GIF signature.</summary>
    /// <param name="content">The bytes of the file.</param>
    /// <returns><see langword="true"/> for a GIF file.</returns>
    public static bool Matches(ReadOnlySpan<byte> content) =>
        content.Length >= 6 && (content[..6].SequenceEqual("GIF87a"u8) || content[..6].SequenceEqual("GIF89a"u8));

    /// <summary>Reads the first image of a GIF.</summary>
    /// <param name="bytes">The bytes of the file.</param>
    /// <returns>The picture on the logical screen, or <see langword="null"/> when the file is damaged or oversized.</returns>
    public static PrintDecodedImage? Decode(ReadOnlySpan<byte> bytes)
    {
        if (bytes.Length < HeaderLength)
        {
            return null;
        }

        var width = BinaryPrimitives.ReadUInt16LittleEndian(bytes[6..]);
        var height = BinaryPrimitives.ReadUInt16LittleEndian(bytes[8..]);
        var flags = bytes[10];
        if (!PrintImageDecoder.HasSize(width, height))
        {
            return null;
        }

        var position = HeaderLength;
        byte[]? globalTable = null;
        if ((flags & 0x80) != 0)
        {
            var size = 3 * (1 << ((flags & 7) + 1));
            if (position + size > bytes.Length)
            {
                return null;
            }

            globalTable = bytes.Slice(position, size).ToArray();
            position += size;
        }

        var transparent = -1;
        while (position < bytes.Length)
        {
            var block = bytes[position++];
            if (block == 0x2C)
            {
                return ReadFrame(bytes, position, new Screen(width, height, globalTable, transparent));
            }

            if (block != 0x21 || position >= bytes.Length)
            {
                return null;
            }

            var label = bytes[position++];
            if (label == 0xF9 && position + 5 < bytes.Length && bytes[position] >= 4)
            {
                transparent = (bytes[position + 1] & 1) != 0 ? bytes[position + 4] : -1;
            }

            position = SkipBlocks(bytes, position);
            if (position < 0)
            {
                return null;
            }
        }

        return null;
    }

    private static int SkipBlocks(ReadOnlySpan<byte> bytes, int position)
    {
        var current = position;
        while (current < bytes.Length)
        {
            var size = bytes[current++];
            if (size == 0)
            {
                return current;
            }

            current += size;
        }

        return -1;
    }

    private static PrintDecodedImage? ReadFrame(ReadOnlySpan<byte> bytes, int position, Screen screen)
    {
        if (position + 9 > bytes.Length)
        {
            return null;
        }

        var left = BinaryPrimitives.ReadUInt16LittleEndian(bytes[position..]);
        var top = BinaryPrimitives.ReadUInt16LittleEndian(bytes[(position + 2)..]);
        var width = BinaryPrimitives.ReadUInt16LittleEndian(bytes[(position + 4)..]);
        var height = BinaryPrimitives.ReadUInt16LittleEndian(bytes[(position + 6)..]);
        var flags = bytes[position + 8];
        position += 9;
        var table = screen.Table;
        if ((flags & 0x80) != 0)
        {
            var size = 3 * (1 << ((flags & 7) + 1));
            if (position + size > bytes.Length)
            {
                return null;
            }

            table = bytes.Slice(position, size).ToArray();
            position += size;
        }

        if (table is null || position >= bytes.Length || !PrintImageDecoder.HasSize(width, height))
        {
            return null;
        }

        var minimumCodeSize = bytes[position++];
        var data = Gather(bytes, position);
        var indexes = data is null ? null : Lzw(data, minimumCodeSize, width * height);
        return indexes is null ? null : Compose(screen, table, indexes, new Frame(left, top, width, height, (flags & 0x40) != 0));
    }

    private static byte[]? Gather(ReadOnlySpan<byte> bytes, int position)
    {
        using var data = new MemoryStream();
        var current = position;
        while (current < bytes.Length)
        {
            var size = bytes[current++];
            if (size == 0)
            {
                return data.ToArray();
            }

            if (current + size > bytes.Length)
            {
                return null;
            }

            data.Write(bytes.Slice(current, size));
            current += size;
        }

        return null;
    }

    private static byte[]? Lzw(byte[] data, int minimumCodeSize, int pixels)
    {
        if (minimumCodeSize is < 1 or > 8)
        {
            return null;
        }

        var clear = 1 << minimumCodeSize;
        var end = clear + 1;
        var prefix = new int[1 << MaxCodeBits];
        var suffix = new byte[1 << MaxCodeBits];
        var stack = new byte[(1 << MaxCodeBits) + 1];
        for (var code = 0; code < clear; code++)
        {
            suffix[code] = (byte)code;
        }

        var output = new byte[pixels];
        var count = 0;
        var codeSize = minimumCodeSize + 1;
        var next = end + 1;
        var previous = -1;
        var first = (byte)0;
        var bits = 0;
        var accumulator = 0;
        var index = 0;
        while (count < pixels)
        {
            while (bits < codeSize && index < data.Length)
            {
                accumulator |= data[index++] << bits;
                bits += 8;
            }

            if (bits < codeSize)
            {
                return null;
            }

            var code = accumulator & ((1 << codeSize) - 1);
            accumulator >>= codeSize;
            bits -= codeSize;
            if (code == clear)
            {
                codeSize = minimumCodeSize + 1;
                next = end + 1;
                previous = -1;
                continue;
            }

            if (code == end)
            {
                break;
            }

            if (previous < 0)
            {
                if (code >= clear)
                {
                    return null;
                }

                output[count++] = (byte)code;
                previous = code;
                first = (byte)code;
                continue;
            }

            var current = code;
            var depth = 0;
            if (code >= next)
            {
                if (code > next)
                {
                    return null;
                }

                stack[depth++] = first;
                current = previous;
            }

            while (current >= clear)
            {
                stack[depth++] = suffix[current];
                current = prefix[current];
            }

            first = suffix[current];
            stack[depth++] = first;
            while (depth > 0 && count < pixels)
            {
                output[count++] = stack[--depth];
            }

            if (next < (1 << MaxCodeBits))
            {
                prefix[next] = previous;
                suffix[next] = first;
                next++;
                if (next == (1 << codeSize) && codeSize < MaxCodeBits)
                {
                    codeSize++;
                }
            }

            previous = code;
        }

        return count == pixels ? output : null;
    }

    private static PrintDecodedImage Compose(Screen screen, byte[] table, byte[] indexes, Frame frame)
    {
        var colour = new byte[screen.Width * screen.Height * 3];
        var alpha = new byte[screen.Width * screen.Height];
        var entries = table.Length / 3;
        for (var row = 0; row < frame.Height; row++)
        {
            var y = frame.Top + SourceRow(row, frame);
            if (y >= screen.Height)
            {
                continue;
            }

            for (var column = 0; column < frame.Width && frame.Left + column < screen.Width; column++)
            {
                var entry = indexes[(row * frame.Width) + column];
                if (entry == screen.Transparent || entry >= entries)
                {
                    continue;
                }

                var pixel = (y * screen.Width) + frame.Left + column;
                Array.Copy(table, entry * 3, colour, pixel * 3, 3);
                alpha[pixel] = 255;
            }
        }

        return new PrintDecodedImage(screen.Width, screen.Height, 3, IsJpeg: false, colour, alpha);
    }

    /// <summary>Gets the row of the picture that the n-th stored row of an interlaced frame belongs to.</summary>
    /// <param name="stored">The index of the stored row.</param>
    /// <param name="frame">The frame.</param>
    /// <returns>The row of the picture.</returns>
    private static int SourceRow(int stored, Frame frame)
    {
        if (!frame.Interlaced)
        {
            return stored;
        }

        var passes = new (int Start, int Step)[] { (0, 8), (4, 8), (2, 4), (1, 2) };
        var remaining = stored;
        foreach (var (start, step) in passes)
        {
            var rows = start >= frame.Height ? 0 : ((frame.Height - start + step - 1) / step);
            if (remaining < rows)
            {
                return start + (remaining * step);
            }

            remaining -= rows;
        }

        return stored;
    }

    [StructLayout(LayoutKind.Auto)]
    private readonly record struct Screen(int Width, int Height, byte[]? Table, int Transparent);

    [StructLayout(LayoutKind.Auto)]
    private readonly record struct Frame(int Left, int Top, int Width, int Height, bool Interlaced);
}
