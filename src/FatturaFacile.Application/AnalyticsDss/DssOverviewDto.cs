// <copyright file="DssOverviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The executive overview.</summary>
/// <param name="Meta">The filter.</param>
/// <param name="Scorecard">The scorecard.</param>
/// <param name="Alerts">The alerts.</param>
/// <param name="WorkingCapital">The cash conversion cycle.</param>
/// <param name="Operations">The operational figures.</param>
public sealed record DssOverviewDto(
    DssMetaDto Meta,
    DssScorecardDto Scorecard,
    IReadOnlyList<DssAlertDto> Alerts,
    DssWorkingCapitalDto WorkingCapital,
    DssOperationsDto Operations);
