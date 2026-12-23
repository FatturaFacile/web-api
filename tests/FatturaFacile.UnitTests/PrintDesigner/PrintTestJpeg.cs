// <copyright file="PrintTestJpeg.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.UnitTests.PrintDesigner;

/// <summary>
/// Writes Huffman-coded JPEG files from DCT coefficients, baseline or progressive (spectral selection and successive approximation), with quantization
/// values of one and a single Huffman table in which every symbol is its own 8-bit code.
/// </summary>
internal static class PrintTestJpeg
{
    private const int AllAc = 63;

    private static readonly int[] ZigZag =
    [
        0, 1, 8, 16, 9, 2, 3, 10, 17, 24, 32, 25, 18, 11, 4, 5, 12, 19, 26, 33, 40, 48, 41, 34, 27, 20, 13, 6, 7, 14, 21, 28, 35, 42, 49, 56, 57, 50, 43, 36, 29, 22, 15, 23, 30,
        37, 44, 51, 58, 59, 52, 45, 38, 31, 39, 46, 53, 60, 61, 54, 47, 55, 62, 63,
    ];

    /// <summary>Builds a file.</summary>
    /// <param name="size">The width and height in pixels.</param>
    /// <param name="sampling">The sampling factor of every component (both directions).</param>
    /// <param name="coefficient">The coefficient of a component, block column, block row and zig-zag index.</param>
    /// <param name="progressive">Whether the coefficients are spread over several scans.</param>
    /// <param name="precision">The bits of a sample.</param>
    /// <param name="adobeTransform">The transform of an Adobe marker, or <see langword="null"/> for none.</param>
    /// <param name="restartInterval">The MCUs between restart markers, or 0.</param>
    /// <returns>The file.</returns>
    public static byte[] Build(
        (int Width, int Height) size,
        int[] sampling,
        Func<int, int, int, int, int> coefficient,
        bool progressive = false,
        byte precision = 8,
        byte? adobeTransform = null,
        int restartInterval = 0)
    {
        var file = new List<byte> { 0xFF, 0xD8 };
        if (adobeTransform is { } transform)
        {
            Segment(file, 0xEE, [.. "Adobe"u8, 0, 100, 0, 0, 0, 0, transform]);
        }

        Segment(file, 0xDB, [0, .. Enumerable.Repeat((byte)1, 64)]);
        var frame = new List<byte> { precision, (byte)(size.Height >> 8), (byte)size.Height, (byte)(size.Width >> 8), (byte)size.Width, (byte)sampling.Length };
        for (var index = 0; index < sampling.Length; index++)
        {
            frame.AddRange([(byte)(index + 1), (byte)(sampling[index] * 17), 0]);
        }

        Segment(file, progressive ? (byte)0xC2 : (byte)0xC1, [.. frame]);
        byte[] counts = [0, 0, 0, 0, 0, 0, 0, 255, 0, 0, 0, 0, 0, 0, 0, 0];
        byte[] symbols = [.. Enumerable.Range(0, 255).Select(value => (byte)value)];
        Segment(file, 0xC4, [0x00, .. counts, .. symbols]);
        Segment(file, 0xC4, [0x10, .. counts, .. symbols]);
        if (restartInterval > 0)
        {
            Segment(file, 0xDD, [(byte)(restartInterval >> 8), (byte)restartInterval]);
        }

        var writer = new Writer(file, size, sampling, coefficient, restartInterval);
        var all = Enumerable.Range(0, sampling.Length).ToArray();
        if (!progressive)
        {
            writer.Scan(all, 0, AllAc, 0, 0, sequential: true);
        }
        else
        {
            writer.Scan(all, 0, 0, 0, 1, sequential: false);
            foreach (var component in all)
            {
                writer.Scan([component], 1, 5, 0, 1, sequential: false);
                writer.Scan([component], 6, AllAc, 0, 1, sequential: false);
            }

            writer.Scan(all, 0, 0, 1, 0, sequential: false);
            foreach (var component in all)
            {
                writer.Scan([component], 1, AllAc, 1, 0, sequential: false);
            }
        }

        file.AddRange([0xFF, 0xD9]);
        return [.. file];
    }

    private static void Segment(List<byte> file, byte marker, byte[] body)
    {
        file.AddRange([0xFF, marker, (byte)((body.Length + 2) >> 8), (byte)(body.Length + 2)]);
        file.AddRange(body);
    }

    private sealed class Writer(List<byte> file, (int Width, int Height) size, int[] sampling, Func<int, int, int, int, int> coefficient, int restartInterval)
    {
        private readonly List<int> _corrections = [];
        private int _buffer;
        private int _count;
        private int _bandRun;

        public void Scan(int[] components, int start, int end, int high, int low, bool sequential)
        {
            List<byte> header = [(byte)components.Length];
            foreach (var component in components)
            {
                header.AddRange([(byte)(component + 1), 0]);
            }

            header.AddRange([(byte)start, (byte)end, (byte)((high << 4) | low)]);
            Segment(file, 0xDA, [.. header]);
            var max = sampling.Max();
            var single = components.Length == 1;
            var columns = single ? Blocks(size.Width, sampling[components[0]], max) : Mcus(size.Width, max);
            var rows = single ? Blocks(size.Height, sampling[components[0]], max) : Mcus(size.Height, max);
            var predictions = new int[sampling.Length];
            var markers = 0;
            for (var mcu = 0; mcu < columns * rows; mcu++)
            {
                if (restartInterval > 0 && mcu > 0 && mcu % restartInterval == 0)
                {
                    BandRun();
                    Flush();
                    file.AddRange([0xFF, (byte)(0xD0 + (markers++ % 8))]);
                    Array.Clear(predictions);
                }

                foreach (var component in components)
                {
                    var factor = single ? 1 : sampling[component];
                    for (var v = 0; v < factor; v++)
                    {
                        for (var h = 0; h < factor; h++)
                        {
                            var column = ((mcu % columns) * factor) + h;
                            var row = ((mcu / columns) * factor) + v;
                            int At(int index) => coefficient(component, column, row, index);
                            if (sequential)
                            {
                                Difference(At(0), ref predictions[component]);
                                First(At, 1, end, 0, eachBlock: true);
                            }
                            else if (start == 0 && high == 0)
                            {
                                Difference(At(0) >> low, ref predictions[component]);
                            }
                            else if (start == 0)
                            {
                                Put((At(0) >> low) & 1, 1);
                            }
                            else if (high == 0)
                            {
                                First(At, start, end, low, eachBlock: false);
                            }
                            else
                            {
                                Refine(At, start, end, low);
                            }
                        }
                    }
                }
            }

            BandRun();
            Flush();
        }

        private static int Mcus(int length, int max) => (length + (8 * max) - 1) / (8 * max);

        private static int Blocks(int length, int factor, int max) => ((((length * factor) + max - 1) / max) + 7) / 8;

        private static int Category(int value)
        {
            var size = 0;
            for (var magnitude = Math.Abs(value); magnitude > 0; magnitude >>= 1)
            {
                size++;
            }

            return size;
        }

        private void Signed(int value, int size) => Put(value >= 0 ? value : value + (1 << size) - 1, size);

        private void Difference(int value, ref int prediction)
        {
            var difference = value - prediction;
            prediction = value;
            Put(Category(difference), 8);
            Signed(difference, Category(difference));
        }

        private void First(Func<int, int> at, int start, int end, int low, bool eachBlock)
        {
            var run = 0;
            for (var index = start; index <= end; index++)
            {
                var value = Math.Sign(at(index)) * (Math.Abs(at(index)) >> low);
                if (value == 0)
                {
                    run++;
                    continue;
                }

                BandRun();
                for (; run > 15; run -= 16)
                {
                    Put(0xF0, 8);
                }

                Put((run << 4) | Category(value), 8);
                Signed(value, Category(value));
                run = 0;
            }

            if (run > 0)
            {
                if (eachBlock)
                {
                    Put(0, 8);
                }
                else
                {
                    _bandRun++;
                }
            }
        }

        private void Refine(Func<int, int> at, int start, int end, int low)
        {
            var magnitudes = Enumerable.Range(0, 64).Select(index => Math.Abs(at(index)) >> low).ToArray();
            var last = Enumerable.Range(start, end - start + 1).LastOrDefault(index => magnitudes[index] == 1);
            var pending = new List<int>();
            var run = 0;
            for (var index = start; index <= end; index++)
            {
                if (magnitudes[index] == 0)
                {
                    run++;
                    continue;
                }

                for (; run > 15 && index <= last; run -= 16)
                {
                    BandRun();
                    Put(0xF0, 8);
                    Bits(pending);
                }

                if (magnitudes[index] > 1)
                {
                    pending.Add(magnitudes[index] & 1);
                    continue;
                }

                BandRun();
                Put((run << 4) | 1, 8);
                Put(at(index) > 0 ? 1 : 0, 1);
                Bits(pending);
                run = 0;
            }

            if (run > 0 || pending.Count > 0)
            {
                _bandRun++;
                _corrections.AddRange(pending);
            }
        }

        private void BandRun()
        {
            if (_bandRun == 0)
            {
                return;
            }

            var bits = Category(_bandRun) - 1;
            Put(bits << 4, 8);
            Put(_bandRun - (1 << bits), bits);
            _bandRun = 0;
            Bits(_corrections);
        }

        private void Bits(List<int> bits)
        {
            foreach (var bit in bits)
            {
                Put(bit, 1);
            }

            bits.Clear();
        }

        private void Put(int value, int length)
        {
            for (var index = length - 1; index >= 0; index--)
            {
                _buffer = (_buffer << 1) | ((value >> index) & 1);
                if (++_count < 8)
                {
                    continue;
                }

                file.Add((byte)_buffer);
                if ((byte)_buffer == 0xFF)
                {
                    file.Add(0);
                }

                _buffer = 0;
                _count = 0;
            }
        }

        private void Flush()
        {
            if (_count > 0)
            {
                Put((1 << (8 - _count)) - 1, 8 - _count);
            }
        }
    }
}
