// <copyright file="PivotSeriesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Pivot;

/// <summary>A series of a chart.</summary>
/// <param name="Name">The name.</param>
/// <param name="Data">The values by category.</param>
public sealed record PivotSeriesDto(string Name, IReadOnlyList<object?> Data);
