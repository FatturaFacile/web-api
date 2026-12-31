// <copyright file="BiPivotLayout.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Where the dimensions and figures of a pivot go.</summary>
/// <param name="Rows">The dimensions down the left.</param>
/// <param name="Columns">The dimensions across the top.</param>
/// <param name="Values">The measures of every cell.</param>
public sealed record BiPivotLayout(
    [property: JsonPropertyName("rows")] IReadOnlyList<string> Rows,
    [property: JsonPropertyName("columns")] IReadOnlyList<string> Columns,
    [property: JsonPropertyName("values")] IReadOnlyList<string> Values);
