// <copyright file="BiPivotDimensionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>A dimension on a side of a pivot table.</summary>
/// <param name="Key">The dimension key.</param>
/// <param name="Label">The localized name.</param>
public sealed record BiPivotDimensionDto(string Key, string Label);
