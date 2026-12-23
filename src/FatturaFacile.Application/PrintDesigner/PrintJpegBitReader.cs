// <copyright file="PrintJpegBitReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Reads the bits of the entropy-coded data of a JPEG scan (byte stuffing and restart markers).</summary>
/// <param name="data">The file.</param>
/// <param name="start">The position of the first byte of the scan data.</param>
internal sealed class PrintJpegBitReader(byte[] data, int start)
{
    private int _position = start;
    private int _buffer;
    private int _count;

    /// <summary>Gets a value indicating whether more bits were asked for than the scan holds.</summary>
    public bool Failed { get; private set; }

    /// <summary>Reads one bit.</summary>
    /// <returns>0 or 1.</returns>
    public int Bit()
    {
        if (_count == 0)
        {
            Fill();
        }

        _count--;
        return (_buffer >> _count) & 1;
    }

    /// <summary>Reads an unsigned number.</summary>
    /// <param name="length">The number of bits.</param>
    /// <returns>The number.</returns>
    public int Bits(int length)
    {
        var value = 0;
        for (var index = 0; index < length; index++)
        {
            value = (value << 1) | Bit();
        }

        return value;
    }

    /// <summary>Reads a signed coefficient of a magnitude category.</summary>
    /// <param name="length">The category, the number of bits.</param>
    /// <returns>The value.</returns>
    public int Receive(int length)
    {
        if (length == 0)
        {
            return 0;
        }

        var value = Bits(length);
        return value < (1 << (length - 1)) ? value - (1 << length) + 1 : value;
    }

    /// <summary>Drops the remaining bits and moves past the next restart marker.</summary>
    public void Restart()
    {
        _count = 0;
        while (_position + 1 < data.Length && !(data[_position] == 0xFF && data[_position + 1] is >= 0xD0 and <= 0xD7))
        {
            _position++;
        }

        _position = Math.Min(data.Length, _position + 2);
    }

    private void Fill()
    {
        _count = 8;
        if (_position >= data.Length)
        {
            Failed = true;
            _buffer = 0;
            return;
        }

        int value = data[_position++];
        if (value == 0xFF)
        {
            if (_position < data.Length && data[_position] == 0x00)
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
    }
}
