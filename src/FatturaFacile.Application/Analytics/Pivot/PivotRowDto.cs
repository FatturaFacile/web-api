// <copyright file="PivotRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Pivot;

/// <summary>A row of a pivot.</summary>
/// <param name="Type">"data", "subtotal" or "grand_total".</param>
/// <param name="Level">The number of row groupings the row is about.</param>
/// <param name="Keys">Their values.</param>
/// <param name="Label">The label.</param>
/// <param name="Cells">One cell per column header.</param>
/// <param name="Total">The total of the row.</param>
public sealed record PivotRowDto(
    string Type,
    int Level,
    IReadOnlyList<string?> Keys,
    string Label,
    IReadOnlyList<PivotCellDto?> Cells,
    PivotCellDto? Total)
{
    /// <summary>An ordinary row.</summary>
    public const string Data = "data";

    /// <summary>A subtotal.</summary>
    public const string Subtotal = "subtotal";

    /// <summary>The grand total.</summary>
    public const string GrandTotal = "grand_total";
}
