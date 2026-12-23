// <copyright file="PrintJpegScanDecoder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// Decodes the entropy-coded data of one Huffman scan into the coefficients of its components: a sequential scan, or one of the four kinds of a
/// progressive picture (DC or AC, first pass or successive-approximation refinement).
/// </summary>
/// <param name="reader">The bits of the scan.</param>
/// <param name="scan">The header of the scan.</param>
internal sealed class PrintJpegScanDecoder(PrintJpegBitReader reader, PrintJpegScan scan)
{
    private const int MaxDcSize = 15;
    private const int LongZeroRun = 15;

    private static readonly int[] ZigZagOrder =
    [
        0, 1, 8, 16, 9, 2, 3, 10, 17, 24, 32, 25, 18, 11, 4, 5, 12, 19, 26, 33, 40, 48, 41, 34, 27, 20, 13, 6, 7, 14, 21, 28, 35, 42, 49, 56, 57, 50, 43, 36, 29, 22, 15, 23, 30,
        37, 44, 51, 58, 59, 52, 45, 38, 31, 39, 46, 53, 60, 61, 54, 47, 55, 62, 63,
    ];

    private int _bandRun;

    /// <summary>Gets the natural position of every coefficient in zig-zag order.</summary>
    public static IReadOnlyList<int> ZigZag => ZigZagOrder;

    /// <summary>Decodes the scan.</summary>
    /// <param name="frame">The frame.</param>
    /// <param name="restartInterval">The MCUs between two restart markers, or 0.</param>
    /// <returns><see langword="false"/> when the data is damaged or ends too early.</returns>
    public bool Decode(PrintJpegFrame frame, int restartInterval)
    {
        var single = scan.Components.Count == 1 ? scan.Components[0] : null;
        var mcusX = single?.ScanColumns ?? (scan.Components[0].BlocksPerRow / scan.Components[0].Horizontal);
        var mcusY = single?.ScanRows ?? (scan.Components[0].BlockRows / scan.Components[0].Vertical);
        foreach (var component in scan.Components)
        {
            component.Prediction = 0;
        }

        for (var mcu = 0; mcu < mcusX * mcusY; mcu++)
        {
            if (restartInterval > 0 && mcu > 0 && mcu % restartInterval == 0)
            {
                Restart();
            }

            var (column, row) = (mcu % mcusX, mcu / mcusX);
            if (!(single is null ? Interleaved(frame, column, row) : Block(frame, single, column, row)))
            {
                return false;
            }
        }

        return true;
    }

    private void Restart()
    {
        reader.Restart();
        _bandRun = 0;
        foreach (var component in scan.Components)
        {
            component.Prediction = 0;
        }
    }

    private bool Interleaved(PrintJpegFrame frame, int column, int row)
    {
        foreach (var component in scan.Components)
        {
            for (var v = 0; v < component.Vertical; v++)
            {
                for (var h = 0; h < component.Horizontal; h++)
                {
                    if (!Block(frame, component, (column * component.Horizontal) + h, (row * component.Vertical) + v))
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }

    private bool Block(PrintJpegFrame frame, PrintJpegComponent component, int column, int row)
    {
        var block = component.Coefficients.AsSpan(((row * component.BlocksPerRow) + column) * 64, 64);
        if (!frame.Progressive)
        {
            return Dc(component, block) && AcFirst(component, block, 1, 63);
        }

        var succeeded = (scan.Start, scan.High) switch
        {
            (0, 0) => Dc(component, block),
            (0, _) => DcRefine(block),
            (_, 0) => AcFirst(component, block, scan.Start, scan.End),
            _ => AcRefine(component, block),
        };
        return succeeded && !reader.Failed;
    }

    private bool Dc(PrintJpegComponent component, Span<int> block)
    {
        if (scan.DcTables[component.DcTable] is not { } table || table.Symbol(reader) is not (>= 0 and <= MaxDcSize and var size))
        {
            return false;
        }

        component.Prediction += reader.Receive(size);
        block[0] = component.Prediction << scan.Low;
        return !reader.Failed;
    }

    private bool DcRefine(Span<int> block)
    {
        if (reader.Bit() != 0)
        {
            block[0] |= 1 << scan.Low;
        }

        return true;
    }

    private bool AcFirst(PrintJpegComponent component, Span<int> block, int start, int end)
    {
        if (_bandRun > 0)
        {
            _bandRun--;
            return true;
        }

        if (scan.AcTables[component.AcTable] is not { } table)
        {
            return false;
        }

        var index = start;
        while (index <= end)
        {
            var symbol = table.Symbol(reader);
            if (symbol < 0)
            {
                return false;
            }

            var (run, size) = (symbol >> 4, symbol & 15);
            if (size == 0)
            {
                if (run == LongZeroRun)
                {
                    index += 16;
                    continue;
                }

                // End of band; a progressive scan may end the band of several blocks at once.
                _bandRun = run > 0 && scan.Progressive ? (1 << run) + reader.Bits(run) - 1 : 0;
                break;
            }

            index += run;
            if (index > end)
            {
                return false;
            }

            block[ZigZagOrder[index]] = reader.Receive(size) << scan.Low;
            index++;
        }

        return !reader.Failed;
    }

    private bool AcRefine(PrintJpegComponent component, Span<int> block)
    {
        if (scan.AcTables[component.AcTable] is not { } table)
        {
            return false;
        }

        var bit = 1 << scan.Low;
        var index = scan.Start;
        if (_bandRun == 0)
        {
            while (index <= scan.End)
            {
                var symbol = table.Symbol(reader);
                if (symbol < 0 || (symbol & 15) > 1)
                {
                    return false;
                }

                var (run, size) = (symbol >> 4, symbol & 15);
                if (size == 0 && run < LongZeroRun)
                {
                    _bandRun = (1 << run) + reader.Bits(run);
                    break;
                }

                var value = 0;
                if (size != 0)
                {
                    value = reader.Bit() != 0 ? bit : -bit;
                }

                index = Advance(block, index, run, bit, value);
            }
        }

        if (_bandRun > 0)
        {
            for (; index <= scan.End; index++)
            {
                Correct(block, ZigZagOrder[index], bit);
            }

            _bandRun--;
        }

        return true;
    }

    /// <summary>Skips <paramref name="run"/> zero coefficients, refining the others on the way, and stores the new value in the next zero.</summary>
    /// <param name="block">The coefficients of the block.</param>
    /// <param name="index">The zig-zag position to start at.</param>
    /// <param name="run">The zeros to skip.</param>
    /// <param name="bit">The bit of this pass.</param>
    /// <param name="value">The value to store.</param>
    /// <returns>The position after the one that was written.</returns>
    private int Advance(Span<int> block, int index, int run, int bit, int value)
    {
        while (index <= scan.End)
        {
            var position = ZigZagOrder[index++];
            if (block[position] != 0)
            {
                Correct(block, position, bit);
            }
            else if (run == 0)
            {
                block[position] = value;
                break;
            }
            else
            {
                run--;
            }
        }

        return index;
    }

    private void Correct(Span<int> block, int position, int bit)
    {
        var current = block[position];
        if (current != 0 && reader.Bit() != 0 && (current & bit) == 0)
        {
            block[position] = current > 0 ? current + bit : current - bit;
        }
    }
}
