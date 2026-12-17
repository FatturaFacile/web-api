// <copyright file="CopqGroupDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Analytics;

/// <summary>The cost of poor quality of one group.</summary>
/// <param name="Key">The group.</param>
/// <param name="Count">The number of NCRs.</param>
/// <param name="TotalCopq">The cost.</param>
public sealed record CopqGroupDto(string Key, int Count, decimal TotalCopq);
