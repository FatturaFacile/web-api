// <copyright file="KpiReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics;

/// <summary>Indicators of a period.</summary>
/// <param name="From">The first day, "yyyy-MM-dd".</param>
/// <param name="To">The last day, "yyyy-MM-dd".</param>
/// <param name="Compare">The comparison.</param>
/// <param name="Source">"live" (default) or "snapshot".</param>
/// <param name="Kpis">The indicators; empty for all.</param>
public sealed record KpiReportQuery(string? From, string? To, string? Compare, string? Source, IReadOnlyList<string> Kpis) : IQuery<KpiReportDto>;
