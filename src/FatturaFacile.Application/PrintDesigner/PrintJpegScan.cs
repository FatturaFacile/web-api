// <copyright file="PrintJpegScan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>The header of one scan and the Huffman tables that are valid for it.</summary>
/// <param name="Components">The components of the scan.</param>
/// <param name="Start">The first coefficient of the spectral band.</param>
/// <param name="End">The last coefficient of the spectral band.</param>
/// <param name="High">The previous successive-approximation bit position, 0 for a first pass.</param>
/// <param name="Low">The bit position of this pass.</param>
/// <param name="Progressive">Whether the frame is progressive.</param>
/// <param name="DcTables">The DC tables by number.</param>
/// <param name="AcTables">The AC tables by number.</param>
internal sealed record PrintJpegScan(
    IReadOnlyList<PrintJpegComponent> Components,
    int Start,
    int End,
    int High,
    int Low,
    bool Progressive,
    PrintJpegHuffmanTable?[] DcTables,
    PrintJpegHuffmanTable?[] AcTables);
