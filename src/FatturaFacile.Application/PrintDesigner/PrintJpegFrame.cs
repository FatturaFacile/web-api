// <copyright file="PrintJpegFrame.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>The frame header of a JPEG picture.</summary>
/// <param name="Width">The width in pixels.</param>
/// <param name="Height">The height in pixels.</param>
/// <param name="Precision">The bits of a sample: 8 or 12.</param>
/// <param name="Progressive">Whether the coefficients are delivered over several scans.</param>
/// <param name="Components">The colour components.</param>
internal sealed record PrintJpegFrame(int Width, int Height, int Precision, bool Progressive, PrintJpegComponent[] Components)
{
    /// <summary>Gets the largest horizontal sampling factor.</summary>
    public int HorizontalMax => Components.Max(component => component.Horizontal);

    /// <summary>Gets the largest vertical sampling factor.</summary>
    public int VerticalMax => Components.Max(component => component.Vertical);
}
