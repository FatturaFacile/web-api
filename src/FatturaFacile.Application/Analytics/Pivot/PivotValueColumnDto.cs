// <copyright file="PivotValueColumnDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Pivot;

/// <summary>A value of the cells of a pivot.</summary>
/// <param name="Key">The key.</param>
/// <param name="Label">The label.</param>
/// <param name="Unit">The unit.</param>
/// <param name="Format">The format.</param>
/// <param name="Calculated">Whether it is calculated.</param>
/// <param name="Formula">The formula of a calculated value.</param>
public sealed record PivotValueColumnDto(string Key, string Label, string Unit, string Format, bool Calculated, string? Formula = null);
