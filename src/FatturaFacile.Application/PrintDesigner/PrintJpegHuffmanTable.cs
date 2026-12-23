// <copyright file="PrintJpegHuffmanTable.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>A canonical Huffman table of a JPEG file.</summary>
internal sealed class PrintJpegHuffmanTable
{
    private const int MaxLength = 16;

    private readonly int[] _maxCode = new int[MaxLength + 1];
    private readonly int[] _minCode = new int[MaxLength + 1];
    private readonly int[] _valuePointer = new int[MaxLength + 1];
    private readonly byte[] _symbols;

    /// <summary>Initializes a new instance of the <see cref="PrintJpegHuffmanTable"/> class.</summary>
    /// <param name="counts">The number of codes of every length from 1 to 16.</param>
    /// <param name="symbols">The symbols in code order.</param>
    public PrintJpegHuffmanTable(ReadOnlySpan<byte> counts, ReadOnlySpan<byte> symbols)
    {
        _symbols = symbols.ToArray();
        var code = 0;
        var pointer = 0;
        for (var length = 1; length <= MaxLength; length++)
        {
            _valuePointer[length] = pointer;
            _minCode[length] = code;
            code += counts[length - 1];
            pointer += counts[length - 1];
            _maxCode[length] = counts[length - 1] == 0 ? -1 : code - 1;
            code <<= 1;
        }
    }

    /// <summary>Reads the next symbol.</summary>
    /// <param name="reader">The entropy-coded data.</param>
    /// <returns>The symbol, or -1 when the bits are no code of the table.</returns>
    public int Symbol(PrintJpegBitReader reader)
    {
        var code = 0;
        for (var length = 1; length <= MaxLength; length++)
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
