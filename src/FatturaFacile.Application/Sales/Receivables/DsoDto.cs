// <copyright file="DsoDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The days sales outstanding.
/// </summary>
/// <param name="AsOf">The day of the calculation.</param>
/// <param name="PeriodDays">The length of the sales period.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Receivables">The open receivables.</param>
/// <param name="CreditSales">The net invoiced sales of the period.</param>
/// <param name="Dso">The days sales outstanding; empty when there are receivables but no sales.</param>
public sealed record DsoDto(
    DateOnly AsOf,
    int PeriodDays,
    string Currency,
    [property: FixedScaleDecimal(2)] decimal Receivables,
    [property: FixedScaleDecimal(2)] decimal CreditSales,
    string? Dso);
