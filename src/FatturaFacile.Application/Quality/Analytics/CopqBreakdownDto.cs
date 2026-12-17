// <copyright file="CopqBreakdownDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Analytics;

/// <summary>The cost of poor quality by kind.</summary>
/// <param name="Scrap">The scrap.</param>
/// <param name="Rework">The rework labour and material.</param>
/// <param name="Administrative">The administration.</param>
/// <param name="Return">The returns.</param>
public sealed record CopqBreakdownDto(decimal Scrap, decimal Rework, decimal Administrative, decimal Return);
