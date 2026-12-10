// <copyright file="LabelLayoutInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Labels;

/// <summary>
/// An explicit sheet geometry sent with a print request (layout mode "custom"); every measure is in millimetres.
/// </summary>
/// <param name="PageWidthMm">The page width (10 to 1000).</param>
/// <param name="PageHeightMm">The page height (10 to 1500).</param>
/// <param name="MarginTopMm">The top margin (0 to 100).</param>
/// <param name="MarginRightMm">The right margin (0 to 100).</param>
/// <param name="MarginBottomMm">The bottom margin (0 to 100).</param>
/// <param name="MarginLeftMm">The left margin (0 to 100).</param>
/// <param name="Rows">The number of rows (1 to 100).</param>
/// <param name="Cols">The number of columns (1 to 50).</param>
/// <param name="LabelWidthMm">The label width (5 to 500).</param>
/// <param name="LabelHeightMm">The label height (5 to 500).</param>
/// <param name="GapXMm">The horizontal gap (0 to 50).</param>
/// <param name="GapYMm">The vertical gap (0 to 50).</param>
public sealed record LabelLayoutInput(
    decimal? PageWidthMm,
    decimal? PageHeightMm,
    decimal? MarginTopMm,
    decimal? MarginRightMm,
    decimal? MarginBottomMm,
    decimal? MarginLeftMm,
    int? Rows,
    int? Cols,
    decimal? LabelWidthMm,
    decimal? LabelHeightMm,
    decimal? GapXMm,
    decimal? GapYMm)
{
    /// <summary>
    /// Converts the complete input to a sheet geometry; absent measures are zero.
    /// </summary>
    /// <param name="startOffset">The number of cells to skip on the first page.</param>
    /// <returns>The geometry.</returns>
    public LabelSheetConfig ToConfig(int startOffset) => new(
        PageWidthMm ?? 0m,
        PageHeightMm ?? 0m,
        MarginTopMm ?? 0m,
        MarginRightMm ?? 0m,
        MarginBottomMm ?? 0m,
        MarginLeftMm ?? 0m,
        Rows ?? 0,
        Cols ?? 0,
        LabelWidthMm ?? 0m,
        LabelHeightMm ?? 0m,
        GapXMm ?? 0m,
        GapYMm ?? 0m,
        startOffset);
}
