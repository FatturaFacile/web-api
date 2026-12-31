// <copyright file="PivotLayout.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Analytics.Pivot;

/// <summary>The shelves of a pivot.</summary>
/// <param name="Rows">The row groupings.</param>
/// <param name="Columns">The column groupings.</param>
/// <param name="Subtotals">Whether subtotals are shown.</param>
/// <param name="GrandTotals">Whether grand totals are shown.</param>
public sealed record PivotLayout(
    [property: JsonPropertyName("rows")] IReadOnlyList<string> Rows,
    [property: JsonPropertyName("columns")] IReadOnlyList<string> Columns,
    [property: JsonPropertyName("subtotals")] bool Subtotals,
    [property: JsonPropertyName("grand_totals")] bool GrandTotals);
