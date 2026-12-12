// <copyright file="FxPositionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.FxRisk;

/// <summary>The exposure to one foreign currency.</summary>
/// <param name="Id">The position.</param>
/// <param name="CompanyId">The company.</param>
/// <param name="Currency">The currency.</param>
/// <param name="AsOfDate">The day.</param>
/// <param name="BaseCurrency">The accounting currency.</param>
/// <param name="TotalCashHoldings">The bank balances.</param>
/// <param name="OpenArExposure">The open receivables.</param>
/// <param name="OpenApExposure">The pending payments.</param>
/// <param name="NetExposure">Cash plus receivables less payments.</param>
/// <param name="LatestSpotRate">The latest rate.</param>
/// <param name="Var95Daily">The one day value at risk at 95%.</param>
public sealed record FxPositionDto(
    Guid Id,
    Guid? CompanyId,
    string Currency,
    DateOnly AsOfDate,
    string BaseCurrency,
    decimal TotalCashHoldings,
    decimal OpenArExposure,
    decimal OpenApExposure,
    decimal NetExposure,
    decimal LatestSpotRate,
    decimal? Var95Daily);
