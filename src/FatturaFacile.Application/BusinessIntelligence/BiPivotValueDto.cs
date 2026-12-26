// <copyright file="BiPivotValueDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>A figure of a pivot table.</summary>
/// <param name="Key">The measure key.</param>
/// <param name="Label">The localized name.</param>
/// <param name="Unit">The unit.</param>
/// <param name="Additive">Whether totals can be shown.</param>
public sealed record BiPivotValueDto(string Key, string Label, string Unit, bool Additive);
