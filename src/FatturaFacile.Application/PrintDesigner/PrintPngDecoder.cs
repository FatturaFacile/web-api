// <copyright file="PrintPngDecoder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Buffers.Binary;
using System.IO.Compression;
using System.Runtime.InteropServices;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// Reads PNG pictures of every kind the format allows: gray, RGB, palette, gray with alpha and RGB with alpha, at 1, 2, 4, 8 or 16 bits per sample,
/// with or without Adam7 interlacing and with the transparency chunk. The samples are reduced to 8 bits.
/// </summary>
internal static class PrintPngDecoder
{
    private static readonly byte[] Signature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    private static readonly Dictionary<byte, int> Depths = new()
    {
        [0] = Mask(1, 2, 4, 8, 16),
        [2] = Mask(8, 16),
        [3] = Mask(1, 2, 4, 8),
        [4] = Mask(8, 16),
        [6] = Mask(8, 16),
    };

    private static readonly (int X, int Y, int StepX, int StepY)[] Passes =
    [
        (0, 0, 1, 1),
        (0, 0, 8, 8),
        (4, 0, 8, 8),
        (0, 4, 4, 8),
        (2, 0, 4, 4),
        (0, 2, 2, 4),
        (1, 0, 2, 2),
        (0, 1, 1, 2),
    ];

    /// <summary>Gets a value indicating whether the bytes start with the PNG signature.</summary>
    /// <param name="content">The bytes of the file.</param>
    /// <returns><see langword="true"/> for a PNG file.</returns>
    public static bool Matches(ReadOnlySpan<byte> content) => content.Length > Signature.Length && content[..Signature.Length].SequenceEqual(Signature);

    /// <summary>Reads a PNG picture.</summary>
    /// <param name="bytes">The bytes of the file.</param>
    /// <returns>The picture, or <see langword="null"/> when the file is damaged or oversized.</returns>
    public static PrintDecodedImage? Decode(ReadOnlySpan<byte> bytes)
    {
        var header = default(PngHeader);
        byte[]? palette = null;
        byte[]? transparency = null;
        using var compressed = new MemoryStream();
        var position = Signature.Length;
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

        return Supported(header) && Channels(header) is { } channels ? Rebuild(header, channels, palette, transparency, compressed.ToArray()) : null;
    }

    private static bool Supported(PngHeader header) => PrintImageDecoder.HasSize(header.Width, header.Height) && header.Interlace is 0 or 1;

    private static bool Is(string type, string expected) => string.Equals(type, expected, StringComparison.Ordinal);

    private static int? Channels(PngHeader header)
    {
        var allowed = Depths.TryGetValue(header.ColorType, out var mask) && header.Depth <= 16 && ((mask >> header.Depth) & 1) == 1;
        return !allowed
            ? null
            : header.ColorType switch
            {
                0 or 3 => 1,
                2 => 3,
                4 => 2,
                _ => 4,
            };
    }

    private static int Mask(params int[] depths) => depths.Aggregate(0, (mask, depth) => mask | (1 << depth));

    private static PrintDecodedImage? Rebuild(PngHeader header, int channels, byte[]? palette, byte[]? transparency, byte[] compressed)
    {
        if (header.ColorType == 3 && (palette is null || palette.Length < 3))
        {
            return null;
        }

        var bitsPerPixel = channels * header.Depth;
        var passes = Layout(header, bitsPerPixel);
        var raw = Inflate(compressed, passes.Sum(pass => pass.Bytes));
        if (raw is null)
        {
            return null;
        }

        var target = new Target(header, palette, transparency);
        var offset = 0L;
        foreach (var pass in passes)
        {
            Place(raw.AsSpan((int)offset, (int)pass.Bytes), pass, Math.Max(1, bitsPerPixel / 8), channels, target);
            offset += pass.Bytes;
        }

        return target.ToImage();
    }

    private static List<PassLayout> Layout(PngHeader header, int bitsPerPixel)
    {
        var layout = new List<PassLayout>();
        foreach (var (x, y, stepX, stepY) in header.Interlace == 0 ? Passes[..1] : Passes[1..])
        {
            var width = (header.Width - x + stepX - 1) / stepX;
            var height = (header.Height - y + stepY - 1) / stepY;
            if (width > 0 && height > 0)
            {
                var stride = ((width * bitsPerPixel) + 7) / 8;
                layout.Add(new PassLayout(x, y, stepX, stepY, width, height, stride, (long)height * (stride + 1)));
            }
        }

        return layout;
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

    private static void Place(ReadOnlySpan<byte> data, PassLayout pass, int bytesPerPixel, int channels, Target target)
    {
        var rows = Unfilter(data, pass.Height, pass.Stride, bytesPerPixel);
        for (var row = 0; row < pass.Height; row++)
        {
            var line = rows.AsSpan(row * pass.Stride, pass.Stride);
            for (var column = 0; column < pass.Width; column++)
            {
                target.Store(pass.X + (column * pass.StepX), pass.Y + (row * pass.StepY), line, column * channels, channels);
            }
        }
    }

    private static byte[] Unfilter(ReadOnlySpan<byte> raw, int height, int stride, int bytesPerPixel)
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
        var nearest = distanceUp <= distanceUpLeft ? up : upLeft;
        return distanceLeft <= distanceUp && distanceLeft <= distanceUpLeft ? left : nearest;
    }

    [StructLayout(LayoutKind.Auto)]
    private readonly record struct PngHeader(int Width, int Height, byte Depth, byte ColorType, byte Interlace);

    [StructLayout(LayoutKind.Auto)]
    private readonly record struct PassLayout(int X, int Y, int StepX, int StepY, int Width, int Height, int Stride, long Bytes);

    /// <summary>The picture being built: 8-bit colour samples and, when the file has transparency, the opacity of every pixel.</summary>
    private sealed class Target
    {
        private readonly PngHeader _header;
        private readonly byte[]? _palette;
        private readonly byte[]? _transparency;
        private readonly int _components;
        private readonly byte[] _colour;
        private readonly byte[]? _alpha;

        public Target(PngHeader header, byte[]? palette, byte[]? transparency)
        {
            _header = header;
            _palette = palette;
            _transparency = transparency is { Length: > 0 } ? transparency : null;
            _components = header.ColorType is 0 or 4 ? 1 : 3;
            _colour = new byte[header.Width * header.Height * _components];
            var hasAlpha = header.ColorType is 4 or 6 || _transparency is not null;
            _alpha = hasAlpha ? new byte[header.Width * header.Height] : null;
            if (_alpha is not null && header.ColorType is not (4 or 6))
            {
                Array.Fill(_alpha, (byte)255);
            }
        }

        public PrintDecodedImage ToImage() =>
            new(_header.Width, _header.Height, _components, IsJpeg: false, _colour, _alpha ?? ReadOnlyMemory<byte>.Empty);

        public void Store(int x, int y, ReadOnlySpan<byte> line, int firstSample, int channels)
        {
            var pixel = (y * _header.Width) + x;
            var samples = new int[channels];
            for (var channel = 0; channel < channels; channel++)
            {
                samples[channel] = Sample(line, firstSample + channel);
            }

            switch (_header.ColorType)
            {
                case 3:
                    StorePalette(pixel, samples[0]);
                    break;
                case 0:
                    _colour[pixel] = Reduce(samples[0], gray: true);
                    KeyedAlpha(pixel, samples);
                    break;
                case 2:
                    for (var channel = 0; channel < 3; channel++)
                    {
                        _colour[(pixel * 3) + channel] = Reduce(samples[channel], gray: false);
                    }

                    KeyedAlpha(pixel, samples);
                    break;
                case 4:
                    _colour[pixel] = Reduce(samples[0], gray: false);
                    _alpha![pixel] = Reduce(samples[1], gray: false);
                    break;
                default:
                    for (var channel = 0; channel < 3; channel++)
                    {
                        _colour[(pixel * 3) + channel] = Reduce(samples[channel], gray: false);
                    }

                    _alpha![pixel] = Reduce(samples[3], gray: false);
                    break;
            }
        }

        private int Sample(ReadOnlySpan<byte> line, int index)
        {
            switch (_header.Depth)
            {
                case 8:
                    return line[index];
                case 16:
                    return (line[index * 2] << 8) | line[(index * 2) + 1];
                default:
                    var bit = index * _header.Depth;
                    var shift = 8 - _header.Depth - (bit & 7);
                    return (line[bit >> 3] >> shift) & ((1 << _header.Depth) - 1);
            }
        }

        private byte Reduce(int sample, bool gray)
        {
            var scaled = gray && _header.Depth < 8 ? sample * 255 / ((1 << _header.Depth) - 1) : sample;
            return (byte)(_header.Depth == 16 ? sample >> 8 : scaled);
        }

        private void StorePalette(int pixel, int entry)
        {
            for (var channel = 0; channel < 3; channel++)
            {
                var offset = (entry * 3) + channel;
                _colour[(pixel * 3) + channel] = _palette is not null && offset < _palette.Length ? _palette[offset] : (byte)0;
            }

            if (_alpha is not null && _transparency is not null)
            {
                _alpha[pixel] = entry < _transparency.Length ? _transparency[entry] : (byte)255;
            }
        }

        private void KeyedAlpha(int pixel, int[] samples)
        {
            if (_alpha is null || _transparency is null || _transparency.Length < samples.Length * 2)
            {
                return;
            }

            var mask = (1 << _header.Depth) - 1;
            var keyed = true;
            for (var channel = 0; channel < samples.Length; channel++)
            {
                var key = BinaryPrimitives.ReadUInt16BigEndian(_transparency.AsSpan(channel * 2)) & mask;
                keyed &= key == samples[channel];
            }

            _alpha[pixel] = keyed ? (byte)0 : (byte)255;
        }
    }
}
