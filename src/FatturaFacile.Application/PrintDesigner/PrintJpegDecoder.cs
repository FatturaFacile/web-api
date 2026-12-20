// <copyright file="PrintJpegDecoder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Buffers.Binary;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// Decodes baseline (sequential Huffman) JPEG pictures with one or three components to 8-bit samples, for the outputs that cannot embed the JPEG
/// stream (the ZPL bitmap). Progressive, arithmetic-coded, 12-bit and CMYK files are not decoded.
/// </summary>
internal static class PrintJpegDecoder
{
    private static readonly int[] ZigZag =
    [
        0, 1, 8, 16, 9, 2, 3, 10, 17, 24, 32, 25, 18, 11, 4, 5, 12, 19, 26, 33, 40, 48, 41, 34, 27, 20, 13, 6, 7, 14, 21, 28, 35, 42, 49, 56, 57, 50, 43, 36, 29, 22, 15, 23, 30,
        37, 44, 51, 58, 59, 52, 45, 38, 31, 39, 46, 53, 60, 61, 54, 47, 55, 62, 63,
    ];

    private static readonly float[] Cosines = BuildCosines();

    /// <summary>Decodes a JPEG picture.</summary>
    /// <param name="bytes">The bytes of the file.</param>
    /// <returns>The picture as samples, or <see langword="null"/> when the file is not a baseline JPEG that can be read.</returns>
    public static PrintDecodedImage? Decode(ReadOnlySpan<byte> bytes)
    {
        var state = new State();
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
            if (length < 2 || position + 2 + length > bytes.Length)
            {
                return null;
            }

            var body = bytes.Slice(position + 4, length - 2);
            if (marker == 0xDA)
            {
                return state.Frame is null || !ReadScanHeader(body, state) ? null : DecodeScan(bytes[(position + 2 + length)..], state);
            }

            if (!ReadSegment(marker, body, state))
            {
                return null;
            }

            position += 2 + length;
        }

        return null;
    }

    private static bool ReadSegment(byte marker, ReadOnlySpan<byte> body, State state)
    {
        switch (marker)
        {
            case 0xC0:
            case 0xC1:
                return ReadFrame(body, state);
            case >= 0xC2 and <= 0xCF when marker is not (0xC4 or 0xC8 or 0xCC):
                return false;
            case 0xDB:
                return ReadQuantization(body, state);
            case 0xC4:
                return ReadHuffman(body, state);
            case 0xDD:
                state.RestartInterval = body.Length >= 2 ? BinaryPrimitives.ReadUInt16BigEndian(body) : 0;
                return true;
            case 0xEE:
                state.AdobeTransform = body.Length >= 12 && body[..5].SequenceEqual("Adobe"u8) ? body[11] : -1;
                return true;
            default:
                return true;
        }
    }

    private static bool ReadFrame(ReadOnlySpan<byte> body, State state)
    {
        if (body.Length < 6 || body[0] != 8)
        {
            return false;
        }

        var height = BinaryPrimitives.ReadUInt16BigEndian(body[1..]);
        var width = BinaryPrimitives.ReadUInt16BigEndian(body[3..]);
        var count = body[5];
        if (count is not (1 or 3) || body.Length < 6 + (count * 3) || !PrintImageDecoder.HasSize(width, height))
        {
            return false;
        }

        var components = new Component[count];
        for (var index = 0; index < count; index++)
        {
            var horizontal = body[7 + (index * 3)] >> 4;
            var vertical = body[7 + (index * 3)] & 15;
            if (horizontal is < 1 or > 4 || vertical is < 1 or > 4 || body[8 + (index * 3)] > 3)
            {
                return false;
            }

            components[index] = new Component(body[6 + (index * 3)], horizontal, vertical, body[8 + (index * 3)]);
        }

        state.Frame = new FrameInfo(width, height, components);
        return true;
    }

    private static bool ReadQuantization(ReadOnlySpan<byte> body, State state)
    {
        var position = 0;
        while (position < body.Length)
        {
            var wide = (body[position] >> 4) != 0;
            var id = body[position] & 15;
            position++;
            if (id > 3 || position + (wide ? 128 : 64) > body.Length)
            {
                return false;
            }

            var table = new int[64];
            for (var index = 0; index < 64; index++)
            {
                table[ZigZag[index]] = wide ? BinaryPrimitives.ReadUInt16BigEndian(body[(position + (index * 2))..]) : body[position + index];
            }

            state.Quantization[id] = table;
            position += wide ? 128 : 64;
        }

        return true;
    }

    private static bool ReadHuffman(ReadOnlySpan<byte> body, State state)
    {
        var position = 0;
        while (position + 17 <= body.Length)
        {
            var kind = body[position] >> 4;
            var id = body[position] & 15;
            var counts = body.Slice(position + 1, 16);
            var total = 0;
            foreach (var count in counts)
            {
                total += count;
            }

            position += 17;
            if (kind > 1 || id > 3 || position + total > body.Length)
            {
                return false;
            }

            (kind == 0 ? state.DcTables : state.AcTables)[id] = new HuffmanTable(counts, body.Slice(position, total));
            position += total;
        }

        return true;
    }

    private static bool ReadScanHeader(ReadOnlySpan<byte> body, State state)
    {
        var frame = state.Frame!;
        if (body.Length < 1 || body[0] != frame.Components.Length || body.Length < 1 + (body[0] * 2) + 3)
        {
            return false;
        }

        for (var index = 0; index < frame.Components.Length; index++)
        {
            var selector = body[1 + (index * 2)];
            var tables = body[2 + (index * 2)];
            var component = Array.FindIndex(frame.Components, candidate => candidate.Id == selector);
            if (component < 0)
            {
                return false;
            }

            frame.Components[component].DcTable = tables >> 4;
            frame.Components[component].AcTable = tables & 15;
        }

        return true;
    }

    private static PrintDecodedImage? DecodeScan(ReadOnlySpan<byte> data, State state)
    {
        var frame = state.Frame!;
        var horizontalMax = frame.Components.Max(component => component.Horizontal);
        var verticalMax = frame.Components.Max(component => component.Vertical);
        var mcusX = (frame.Width + (8 * horizontalMax) - 1) / (8 * horizontalMax);
        var mcusY = (frame.Height + (8 * verticalMax) - 1) / (8 * verticalMax);
        var planes = frame.Components.Select(component => new Plane(mcusX * component.Horizontal * 8, mcusY * component.Vertical * 8)).ToArray();
        var reader = new BitReader(data);
        var predictions = new int[frame.Components.Length];
        var block = new float[64];
        var coefficients = new int[64];
        for (var mcu = 0; mcu < mcusX * mcusY; mcu++)
        {
            if (state.RestartInterval > 0 && mcu > 0 && mcu % state.RestartInterval == 0)
            {
                reader.Restart();
                Array.Clear(predictions);
            }

            for (var index = 0; index < frame.Components.Length; index++)
            {
                var component = frame.Components[index];
                if (state.Quantization[component.QuantizationTable] is not { } quantization
                    || state.DcTables[component.DcTable] is not { } dc
                    || state.AcTables[component.AcTable] is not { } ac)
                {
                    return null;
                }

                for (var v = 0; v < component.Vertical; v++)
                {
                    for (var h = 0; h < component.Horizontal; h++)
                    {
                        if (!ReadBlock(reader, dc, ac, coefficients, ref predictions[index]))
                        {
                            return null;
                        }

                        Inverse(coefficients, quantization, block);
                        var (mcuColumn, mcuRow) = (mcu % mcusX, mcu / mcusX);
                        var blockX = ((mcuColumn * component.Horizontal) + h) * 8;
                        var blockY = ((mcuRow * component.Vertical) + v) * 8;
                        planes[index].Store(block, blockX, blockY);
                    }
                }
            }
        }

        return Assemble(frame, planes, horizontalMax, verticalMax, state.AdobeTransform);
    }

    private static bool ReadBlock(BitReader reader, HuffmanTable dc, HuffmanTable ac, int[] coefficients, ref int prediction)
    {
        Array.Clear(coefficients);
        var size = dc.Symbol(reader);
        if (size is < 0 or > 11)
        {
            return false;
        }

        prediction += reader.Receive(size);
        coefficients[0] = prediction;
        var index = 1;
        while (index < 64)
        {
            var symbol = ac.Symbol(reader);
            if (symbol < 0)
            {
                return false;
            }

            var run = symbol >> 4;
            var length = symbol & 15;
            if (length == 0)
            {
                if (run != 15)
                {
                    break;
                }

                index += 16;
                continue;
            }

            index += run;
            if (index > 63)
            {
                return false;
            }

            coefficients[ZigZag[index]] = reader.Receive(length);
            index++;
        }

        return !reader.Failed;
    }

    private static void Inverse(int[] coefficients, int[] quantization, float[] output)
    {
        var temporary = new float[64];
        for (var row = 0; row < 8; row++)
        {
            for (var x = 0; x < 8; x++)
            {
                var sum = 0f;
                for (var u = 0; u < 8; u++)
                {
                    sum += Cosines[(x * 8) + u] * coefficients[(row * 8) + u] * quantization[(row * 8) + u];
                }

                temporary[(row * 8) + x] = sum;
            }
        }

        for (var column = 0; column < 8; column++)
        {
            for (var y = 0; y < 8; y++)
            {
                var sum = 0f;
                for (var v = 0; v < 8; v++)
                {
                    sum += Cosines[(y * 8) + v] * temporary[(v * 8) + column];
                }

                output[(y * 8) + column] = (sum / 4f) + 128f;
            }
        }
    }

    private static float[] BuildCosines()
    {
        var table = new float[64];
        for (var x = 0; x < 8; x++)
        {
            for (var u = 0; u < 8; u++)
            {
                var scale = u == 0 ? (float)(1d / Math.Sqrt(2d)) : 1f;
                table[(x * 8) + u] = scale * (float)Math.Cos(((2 * x) + 1) * u * Math.PI / 16d);
            }
        }

        return table;
    }

    private static PrintDecodedImage Assemble(FrameInfo frame, Plane[] planes, int horizontalMax, int verticalMax, int adobeTransform)
    {
        var count = frame.Components.Length;
        var samples = new byte[frame.Width * frame.Height * count];
        var convert = count == 3 && adobeTransform != 0;
        for (var y = 0; y < frame.Height; y++)
        {
            for (var x = 0; x < frame.Width; x++)
            {
                var offset = ((y * frame.Width) + x) * count;
                for (var index = 0; index < count; index++)
                {
                    var component = frame.Components[index];
                    var sampleX = x * component.Horizontal / horizontalMax;
                    var sampleY = y * component.Vertical / verticalMax;
                    samples[offset + index] = planes[index].Samples[(sampleY * planes[index].Width) + sampleX];
                }

                if (convert)
                {
                    Rgb(samples, offset);
                }
            }
        }

        return new PrintDecodedImage(frame.Width, frame.Height, count, IsJpeg: false, samples, ReadOnlyMemory<byte>.Empty);
    }

    private static void Rgb(byte[] samples, int offset)
    {
        var y = (float)samples[offset];
        var cb = samples[offset + 1] - 128f;
        var cr = samples[offset + 2] - 128f;
        samples[offset] = Clamp(y + (1.402f * cr));
        samples[offset + 1] = Clamp(y - (0.344136f * cb) - (0.714136f * cr));
        samples[offset + 2] = Clamp(y + (1.772f * cb));
    }

    private static byte Clamp(float value) => (byte)Math.Clamp((int)MathF.Round(value, MidpointRounding.AwayFromZero), 0, 255);

    private sealed class State
    {
        public FrameInfo? Frame { get; set; }

        public int[]?[] Quantization { get; } = new int[]?[4];

        public HuffmanTable?[] DcTables { get; } = new HuffmanTable?[4];

        public HuffmanTable?[] AcTables { get; } = new HuffmanTable?[4];

        public int RestartInterval { get; set; }

        public int AdobeTransform { get; set; } = -1;
    }

    private sealed record FrameInfo(int Width, int Height, Component[] Components);

    private sealed class Component(int id, int horizontal, int vertical, int quantizationTable)
    {
        public int Id { get; } = id;

        public int Horizontal { get; } = horizontal;

        public int Vertical { get; } = vertical;

        public int QuantizationTable { get; } = quantizationTable;

        public int DcTable { get; set; }

        public int AcTable { get; set; }
    }

    private sealed class Plane(int width, int height)
    {
        public int Width { get; } = width;

        public byte[] Samples { get; } = new byte[width * height];

        public void Store(float[] block, int x, int y)
        {
            for (var row = 0; row < 8; row++)
            {
                for (var column = 0; column < 8; column++)
                {
                    Samples[((y + row) * Width) + x + column] = Clamp(block[(row * 8) + column]);
                }
            }
        }
    }

    private sealed class HuffmanTable
    {
        private readonly int[] _maxCode = new int[18];
        private readonly int[] _valuePointer = new int[17];
        private readonly int[] _minCode = new int[17];
        private readonly byte[] _symbols;

        public HuffmanTable(ReadOnlySpan<byte> counts, ReadOnlySpan<byte> symbols)
        {
            _symbols = symbols.ToArray();
            var code = 0;
            var pointer = 0;
            for (var length = 1; length <= 16; length++)
            {
                _valuePointer[length] = pointer;
                _minCode[length] = code;
                code += counts[length - 1];
                pointer += counts[length - 1];
                _maxCode[length] = counts[length - 1] == 0 ? -1 : code - 1;
                code <<= 1;
            }
        }

        public int Symbol(BitReader reader)
        {
            var code = 0;
            for (var length = 1; length <= 16; length++)
            {
                code = (code << 1) | reader.Bit();
                if (_maxCode[length] >= 0 && code <= _maxCode[length] && code >= _minCode[length])
                {
                    return _symbols[_valuePointer[length] + code - _minCode[length]];
                }
            }

            return -1;
        }
    }

    private sealed class BitReader(ReadOnlySpan<byte> data)
    {
        private readonly byte[] _data = data.ToArray();
        private int _position;
        private int _buffer;
        private int _count;

        public bool Failed { get; private set; }

        public int Bit()
        {
            if (_count == 0)
            {
                Fill();
            }

            _count--;
            return (_buffer >> _count) & 1;
        }

        public int Receive(int length)
        {
            if (length == 0)
            {
                return 0;
            }

            var value = 0;
            for (var index = 0; index < length; index++)
            {
                value = (value << 1) | Bit();
            }

            return value < (1 << (length - 1)) ? value - (1 << length) + 1 : value;
        }

        public void Restart()
        {
            _count = 0;
            while (_position + 1 < _data.Length && !(_data[_position] == 0xFF && _data[_position + 1] is >= 0xD0 and <= 0xD7))
            {
                _position++;
            }

            _position = Math.Min(_data.Length, _position + 2);
        }

        private void Fill()
        {
            if (_position >= _data.Length)
            {
                Failed = true;
                _buffer = 0;
                _count = 8;
                return;
            }

            var value = _data[_position++];
            if (value == 0xFF)
            {
                if (_position < _data.Length && _data[_position] == 0x00)
                {
                    _position++;
                }
                else
                {
                    // A marker inside the entropy-coded data ends it: feed zero bits.
                    _position--;
                    Failed = true;
                    value = 0;
                }
            }

            _buffer = value;
            _count = 8;
        }
    }
}
