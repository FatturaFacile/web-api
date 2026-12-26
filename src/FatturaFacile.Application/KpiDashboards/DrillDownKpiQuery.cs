// <copyright file="DrillDownKpiQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Lists the source documents behind a figure.</summary>
/// <param name="Kpi">The indicator.</param>
/// <param name="Filter">The filter bar.</param>
/// <param name="Segment">The clicked segment.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
/// <param name="Export">"csv" for a file.</param>
public sealed record DrillDownKpiQuery(string Kpi, KpiFilterInput Filter, KpiSegment Segment, int? Page, int? PerPage, string? Export)
    : IRequest<KpiDrillDownResult>;
