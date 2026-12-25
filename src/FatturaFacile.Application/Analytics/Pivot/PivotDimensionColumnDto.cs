// <copyright file="PivotDimensionColumnDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Pivot;

/// <summary>A grouping of a pivot.</summary>
/// <param name="Key">The dimension.</param>
/// <param name="Label">The label.</param>
/// <param name="Type">The type.</param>
/// <param name="Granularity">The granularity of a date.</param>
public sealed record PivotDimensionColumnDto(string Key, string Label, string Type, string? Granularity);
