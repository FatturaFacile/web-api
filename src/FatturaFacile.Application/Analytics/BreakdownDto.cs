// <copyright file="BreakdownDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics;

/// <summary>A breakdown of two years.</summary>
/// <param name="Dimension">The dimension.</param>
/// <param name="Year">The year.</param>
/// <param name="PreviousYear">The year before.</param>
/// <param name="Rows">The groups, largest first.</param>
public sealed record BreakdownDto(string Dimension, int Year, int PreviousYear, IReadOnlyList<BreakdownRowDto> Rows);
