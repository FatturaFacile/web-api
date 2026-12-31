// <copyright file="RetailXReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PointOfSale;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>A reading of an open session.</summary>
/// <param name="Kind">Always x.</param>
/// <param name="SessionId">The session.</param>
/// <param name="BusinessDate">The business day.</param>
/// <param name="Totals">Sales, VAT, tenders and drawer.</param>
/// <param name="ReturnsCount">The returns settled in the session.</param>
/// <param name="ReturnsGross">Their value.</param>
/// <param name="NetGross">The sales less the returns.</param>
public sealed record RetailXReportDto(
    string Kind,
    Guid SessionId,
    DateOnly BusinessDate,
    PosFiguresDto Totals,
    int ReturnsCount,
    decimal ReturnsGross,
    decimal NetGross);
