// <copyright file="RetailZReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PointOfSale;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The sealed Z report of a closed session with its returns and reconciliation.</summary>
/// <param name="Kind">Always z.</param>
/// <param name="BusinessDate">The business day.</param>
/// <param name="Report">The report as sealed at closing.</param>
/// <param name="ReturnsCount">The returns settled in the session.</param>
/// <param name="ReturnsGross">Their value.</param>
/// <param name="Reconciliation">The comparison with the fiscal documents.</param>
public sealed record RetailZReportDto(
    string Kind,
    DateOnly BusinessDate,
    PosZReportDto Report,
    int ReturnsCount,
    decimal ReturnsGross,
    RetailReconciliationDto Reconciliation);
