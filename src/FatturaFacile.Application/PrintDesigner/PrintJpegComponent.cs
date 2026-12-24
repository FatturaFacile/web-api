// <copyright file="PrintJpegComponent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>One colour component of a JPEG frame and the DCT coefficients collected from its scans.</summary>
/// <param name="id">The identifier the scan headers refer to.</param>
/// <param name="horizontal">The horizontal sampling factor.</param>
/// <param name="vertical">The vertical sampling factor.</param>
/// <param name="quantizationTable">The number of the quantization table.</param>
internal sealed class PrintJpegComponent(int id, int horizontal, int vertical, int quantizationTable)
{
    /// <summary>Gets the identifier.</summary>
    public int Id { get; } = id;

    /// <summary>Gets the horizontal sampling factor.</summary>
    public int Horizontal { get; } = horizontal;

    /// <summary>Gets the vertical sampling factor.</summary>
    public int Vertical { get; } = vertical;

    /// <summary>Gets the number of the quantization table.</summary>
    public int QuantizationTable { get; } = quantizationTable;

    /// <summary>Gets or sets the number of the DC Huffman table of the current scan.</summary>
    public int DcTable { get; set; }

    /// <summary>Gets or sets the number of the AC Huffman table of the current scan.</summary>
    public int AcTable { get; set; }

    /// <summary>Gets or sets the DC value of the previous block of the current scan.</summary>
    public int Prediction { get; set; }

    /// <summary>Gets or sets the blocks stored per row (whole MCUs).</summary>
    public int BlocksPerRow { get; set; }

    /// <summary>Gets or sets the block rows stored (whole MCUs).</summary>
    public int BlockRows { get; set; }

    /// <summary>Gets or sets the blocks per row that a scan of this component alone visits.</summary>
    public int ScanColumns { get; set; }

    /// <summary>Gets or sets the block rows that a scan of this component alone visits.</summary>
    public int ScanRows { get; set; }

    /// <summary>Gets or sets the quantization values in natural order, captured at the first scan of the component.</summary>
    public int[]? Quantization { get; set; }

    /// <summary>Gets or sets the coefficients, 64 per block, in natural order.</summary>
    public int[] Coefficients { get; set; } = [];

    /// <summary>Gets or sets a value indicating whether a scan delivered the DC values.</summary>
    public bool HasData { get; set; }
}
