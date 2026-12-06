// <copyright file="SalesKpisDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Kpis;

/// <summary>
/// The sales indicators of a period ("GET /api/v1/sales/kpis"), read from the sales documents.
/// </summary>
/// <param name="Period">The period, both dates included.</param>
/// <param name="OrderBacklog">The open orders and the value still to deliver.</param>
/// <param name="FillRate">The share of the orders of the period delivered.</param>
/// <param name="QuoteConversion">The conversion of the quotes of the period.</param>
/// <param name="Returns">The returns of the period.</param>
public sealed record SalesKpisDto(
    SalesKpiPeriodDto Period,
    OrderBacklogDto OrderBacklog,
    FillRateDto FillRate,
    QuoteConversionDto QuoteConversion,
    ReturnKpisDto Returns);
