// <copyright file="RevenueTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics;

/// <summary>The yearly sums.</summary>
/// <param name="Current">The revenue of the year.</param>
/// <param name="Previous">The revenue of the year before.</param>
/// <param name="ChangePercent">The change in percent.</param>
public sealed record RevenueTotalsDto(string Current, string Previous, string? ChangePercent);
