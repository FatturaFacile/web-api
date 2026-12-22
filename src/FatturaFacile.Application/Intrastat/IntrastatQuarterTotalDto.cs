// <copyright file="IntrastatQuarterTotalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intrastat;

/// <summary>What was declared to INTRASTAT for the sales of a quarter.</summary>
/// <param name="Year">The year.</param>
/// <param name="Quarter">The quarter.</param>
/// <param name="TotalEur">The total of the goods and services, less the corrections with a negative sign, in euro.</param>
public sealed record IntrastatQuarterTotalDto(int Year, int Quarter, long TotalEur);
