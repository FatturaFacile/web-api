// <copyright file="LabelSheetConfig.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Inventory.Labels;

/// <summary>
/// The geometry of a sheet of labels, in millimetres.
/// </summary>
/// <param name="PageWidthMm">The page width.</param>
/// <param name="PageHeightMm">The page height.</param>
/// <param name="MarginTopMm">The top margin.</param>
/// <param name="MarginRightMm">The right margin.</param>
/// <param name="MarginBottomMm">The bottom margin.</param>
/// <param name="MarginLeftMm">The left margin.</param>
/// <param name="Rows">The number of rows of labels.</param>
/// <param name="Cols">The number of columns of labels.</param>
/// <param name="LabelWidthMm">The width of a label.</param>
/// <param name="LabelHeightMm">The height of a label.</param>
/// <param name="GapXMm">The horizontal gap between labels.</param>
/// <param name="GapYMm">The vertical gap between labels.</param>
/// <param name="StartOffset">The number of cells skipped on the first page, to continue a partly used sheet.</param>
public sealed record LabelSheetConfig(
    decimal PageWidthMm,
    decimal PageHeightMm,
    decimal MarginTopMm,
    decimal MarginRightMm,
    decimal MarginBottomMm,
    decimal MarginLeftMm,
    int Rows,
    int Cols,
    decimal LabelWidthMm,
    decimal LabelHeightMm,
    decimal GapXMm = 0m,
    decimal GapYMm = 0m,
    int StartOffset = 0)
{
    private const decimal FitToleranceMm = 0.05m;

    /// <summary>
    /// Gets the number of labels on one page.
    /// </summary>
    [JsonIgnore]
    public int LabelsPerPage => Rows * Cols;

    /// <summary>
    /// Gets the width of the grid of labels.
    /// </summary>
    [JsonIgnore]
    public decimal GridWidthMm => (Cols * LabelWidthMm) + ((Cols - 1) * GapXMm);

    /// <summary>
    /// Gets the height of the grid of labels.
    /// </summary>
    [JsonIgnore]
    public decimal GridHeightMm => (Rows * LabelHeightMm) + ((Rows - 1) * GapYMm);

    /// <summary>
    /// Reads a geometry from a JSON object; absent margins and gaps are zero.
    /// </summary>
    /// <param name="geometry">The JSON object.</param>
    /// <param name="startOffset">The number of cells to skip on the first page.</param>
    /// <returns>The geometry.</returns>
    public static LabelSheetConfig FromJson(JsonElement geometry, int startOffset = 0) => new(
        Number(geometry, "page_width_mm"),
        Number(geometry, "page_height_mm"),
        Number(geometry, "margin_top_mm"),
        Number(geometry, "margin_right_mm"),
        Number(geometry, "margin_bottom_mm"),
        Number(geometry, "margin_left_mm"),
        (int)Number(geometry, "rows"),
        (int)Number(geometry, "cols"),
        Number(geometry, "label_width_mm"),
        Number(geometry, "label_height_mm"),
        Number(geometry, "gap_x_mm"),
        Number(geometry, "gap_y_mm"),
        startOffset);

    /// <summary>
    /// Whether the grid of labels fits on the page, margins included.
    /// </summary>
    /// <returns><see langword="true"/> when the layout fits.</returns>
    public bool Fits() =>
        HasLabels()
        && MarginLeftMm + GridWidthMm + MarginRightMm <= PageWidthMm + FitToleranceMm
        && MarginTopMm + GridHeightMm + MarginBottomMm <= PageHeightMm + FitToleranceMm;

    private static decimal Number(JsonElement geometry, string name) =>
        geometry.ValueKind == JsonValueKind.Object && geometry.TryGetProperty(name, out var value) ? NumberOf(value) : 0m;

    private static decimal NumberOf(JsonElement value) =>
        value.ValueKind == JsonValueKind.Number && value.TryGetDecimal(out var number) ? number : 0m;

    private bool HasLabels() => Rows > 0 && Cols > 0 && LabelWidthMm > 0 && LabelHeightMm > 0;
}
