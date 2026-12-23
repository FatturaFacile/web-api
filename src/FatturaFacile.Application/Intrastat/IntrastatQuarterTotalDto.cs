// <copyright file="IntrastatQuarterTotalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intrastat;

/// <summary>The intra-community operations of a category in a quarter, as measured on the invoices.</summary>
/// <param name="Year">The year.</param>
/// <param name="Quarter">The quarter.</param>
/// <param name="TotalEur">The total in euro.</param>
public sealed record IntrastatQuarterTotalDto(int Year, int Quarter, long TotalEur);
