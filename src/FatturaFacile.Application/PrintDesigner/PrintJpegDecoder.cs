// <copyright file="PrintJpegDecoder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Buffers.Binary;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// Decodes Huffman-coded JPEG pictures (baseline, extended and progressive; 8 or 12 bits; gray, YCbCr, RGB, CMYK or YCCK) to 8-bit gray or RGB
/// samples, for the outputs that cannot embed the JPEG stream. Arithmetic-coded, lossless and hierarchical files are not decoded.
/// </summary>
internal static class PrintJpegDecoder
{
    private const int MaxScans = 100;

    /// <summary>Decodes a JPEG picture.</summary>
    /// <param name="bytes">The bytes of the file.</param>
    /// <returns>The picture as samples, or <see langword="null"/> when the file is not a JPEG that can be read.</returns>
    public static PrintDecodedImage? Decode(ReadOnlySpan<byte> bytes)
    {
        var state = new State();
        var data = bytes.ToArray();
        var position = 2;
        while (position + 2 <= data.Length)
        {
            if (data[position] != 0xFF)
            {
                return null;
            }

            var marker = data[position + 1];
            if (marker == 0xFF)
            {
                position++;
                continue;
            }

            if (marker == 0xD9 || position + 4 > data.Length)
            {
                break;
            }

            var length = BinaryPrimitives.ReadUInt16BigEndian(data.AsSpan(position + 2));
            if (length < 2 || position + 2 + length > data.Length)
            {
                break;
            }

            var body = data.AsSpan(position + 4, length - 2);
            position += 2 + length;
            if (marker == 0xDA)
            {
                if (!ReadScan(body, data, position, state))
                {
                    return null;
                }

                position = NextMarker(data, position);
            }
            else if (!ReadSegment(marker, body, state))
            {
                return null;
            }
        }

        return state.Frame is { } frame && Array.TrueForAll(frame.Components, component => component.HasData)
            ? PrintJpegAssembler.Assemble(frame, state.AdobeTransform)
            : null;
    }

    private static int NextMarker(byte[] data, int position)
    {
        // Inside the data of a scan 0xFF is followed by a zero (a stuffed byte) or by a restart marker.
        while (position + 1 < data.Length && !(data[position] == 0xFF && data[position + 1] != 0x00 && data[position + 1] is not (>= 0xD0 and <= 0xD7)))
        {
            position++;
        }

        return position;
    }

    private static bool ReadScan(ReadOnlySpan<byte> body, byte[] data, int position, State state)
    {
        if (state.Frame is not { } frame || ++state.Scans > MaxScans || ReadScanHeader(body, frame, state) is not { } scan)
        {
            return false;
        }

        foreach (var component in scan.Components)
        {
            component.Quantization ??= state.Quantization[component.QuantizationTable];
            if (component.Quantization is null)
            {
                return false;
            }
        }

        if (!new PrintJpegScanDecoder(new PrintJpegBitReader(data, position), scan).Decode(frame, state.RestartInterval))
        {
            return false;
        }

        foreach (var component in scan.Components)
        {
            component.HasData |= !frame.Progressive || scan.Start == 0;
        }

        return true;
    }

    private static bool ReadSegment(byte marker, ReadOnlySpan<byte> body, State state)
    {
        switch (marker)
        {
            case 0xC0:
            case 0xC1:
            case 0xC2:
                return state.Frame is null && ReadFrame(body, marker == 0xC2, state);
            case >= 0xC3 and <= 0xCF when marker is not (0xC4 or 0xC8 or 0xCC):
                return false;
            case 0xDB:
                return ReadQuantization(body, state);
            case 0xC4:
                return ReadHuffman(body, state);
            case 0xDD:
                state.RestartInterval = body.Length >= 2 ? BinaryPrimitives.ReadUInt16BigEndian(body) : 0;
                return true;
            case 0xEE:
                state.AdobeTransform = body.Length >= 12 && body[..5].SequenceEqual("Adobe"u8) ? body[11] : state.AdobeTransform;
                return true;
            default:
                return true;
        }
    }

    private static bool ReadFrame(ReadOnlySpan<byte> body, bool progressive, State state)
    {
        if (body.Length < 6 || body[0] is not (8 or 12))
        {
            return false;
        }

        var height = BinaryPrimitives.ReadUInt16BigEndian(body[1..]);
        var width = BinaryPrimitives.ReadUInt16BigEndian(body[3..]);
        var count = body[5];
        if (count is not (1 or 3 or 4) || body.Length < 6 + (count * 3) || !PrintImageDecoder.HasSize(width, height))
        {
            return false;
        }

        var components = new PrintJpegComponent[count];
        for (var index = 0; index < count; index++)
        {
            var horizontal = body[7 + (index * 3)] >> 4;
            var vertical = body[7 + (index * 3)] & 15;
            if (horizontal is < 1 or > 4 || vertical is < 1 or > 4 || body[8 + (index * 3)] > 3)
            {
                return false;
            }

            // A picture of one component is not interleaved, whatever its sampling factors say.
            components[index] = count == 1
                ? new PrintJpegComponent(body[6], 1, 1, body[8])
                : new PrintJpegComponent(body[6 + (index * 3)], horizontal, vertical, body[8 + (index * 3)]);
        }

        state.Frame = new PrintJpegFrame(width, height, body[0], progressive, components);
        Allocate(state.Frame);
        return true;
    }

    private static void Allocate(PrintJpegFrame frame)
    {
        var (horizontalMax, verticalMax) = (frame.HorizontalMax, frame.VerticalMax);
        var mcusX = (frame.Width + (8 * horizontalMax) - 1) / (8 * horizontalMax);
        var mcusY = (frame.Height + (8 * verticalMax) - 1) / (8 * verticalMax);
        foreach (var component in frame.Components)
        {
            component.BlocksPerRow = mcusX * component.Horizontal;
            component.BlockRows = mcusY * component.Vertical;
            component.ScanColumns = ((((frame.Width * component.Horizontal) + horizontalMax - 1) / horizontalMax) + 7) / 8;
            component.ScanRows = ((((frame.Height * component.Vertical) + verticalMax - 1) / verticalMax) + 7) / 8;
            component.Coefficients = new int[component.BlocksPerRow * component.BlockRows * 64];
        }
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
                table[PrintJpegScanDecoder.ZigZag[index]] = wide ? BinaryPrimitives.ReadUInt16BigEndian(body[(position + (index * 2))..]) : body[position + index];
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

            (kind == 0 ? state.DcTables : state.AcTables)[id] = new PrintJpegHuffmanTable(counts, body.Slice(position, total));
            position += total;
        }

        return true;
    }

    private static PrintJpegScan? ReadScanHeader(ReadOnlySpan<byte> body, PrintJpegFrame frame, State state)
    {
        if (body.Length < 1 || body[0] < 1 || body[0] > frame.Components.Length || body.Length < 1 + (body[0] * 2) + 3)
        {
            return null;
        }

        var components = new PrintJpegComponent[body[0]];
        for (var index = 0; index < components.Length; index++)
        {
            var selector = body[1 + (index * 2)];
            var tables = body[2 + (index * 2)];
            var component = Array.Find(frame.Components, candidate => candidate.Id == selector);
            if (component is null || (tables >> 4) > 3 || (tables & 15) > 3)
            {
                return null;
            }

            component.DcTable = tables >> 4;
            component.AcTable = tables & 15;
            components[index] = component;
        }

        var tail = body[(1 + (components.Length * 2))..];
        var (start, end, high, low) = frame.Progressive ? (tail[0], tail[1], tail[2] >> 4, tail[2] & 15) : (0, 63, 0, 0);
        return IsBand(frame, start, end, components.Length) && low <= 13
            ? new PrintJpegScan(components, start, end, high, low, frame.Progressive, state.DcTables, state.AcTables)
            : null;
    }

    /// <summary>A progressive scan holds either the DC values or a band of AC values of one component.</summary>
    /// <param name="frame">The frame.</param>
    /// <param name="start">The first coefficient.</param>
    /// <param name="end">The last coefficient.</param>
    /// <param name="components">The components of the scan.</param>
    /// <returns>Whether the band is allowed.</returns>
    private static bool IsBand(PrintJpegFrame frame, int start, int end, int components)
    {
        var alternating = end >= start && end <= 63 && components == 1;
        return !frame.Progressive || (start == 0 ? end == 0 : alternating);
    }

    private sealed class State
    {
        public PrintJpegFrame? Frame { get; set; }

        public int[]?[] Quantization { get; } = new int[]?[4];

        public PrintJpegHuffmanTable?[] DcTables { get; } = new PrintJpegHuffmanTable?[4];

        public PrintJpegHuffmanTable?[] AcTables { get; } = new PrintJpegHuffmanTable?[4];

        public int RestartInterval { get; set; }

        public int AdobeTransform { get; set; } = -1;

        public int Scans { get; set; }
    }
}
