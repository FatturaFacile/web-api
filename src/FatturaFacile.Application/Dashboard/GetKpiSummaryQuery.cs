// <copyright file="GetKpiSummaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Dashboard;

/// <summary>
/// Reads the headline figures of the dashboard ("GET /api/v1/dashboard/kpi-summary").
/// </summary>
public sealed record GetKpiSummaryQuery : IQuery<KpiSummaryDto>;
