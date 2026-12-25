// <copyright file="DssDrillLinksDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Where the analysis continues.</summary>
/// <param name="KpiDashboards">The dashboards.</param>
/// <param name="ReportBuilder">The report builder.</param>
public sealed record DssDrillLinksDto(string KpiDashboards, string ReportBuilder);
