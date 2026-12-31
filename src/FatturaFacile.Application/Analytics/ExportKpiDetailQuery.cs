// <copyright file="ExportKpiDetailQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics;

/// <summary>The table behind one indicator as CSV.</summary>
/// <param name="Kpi">The indicator.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record ExportKpiDetailQuery(string Kpi, string? From, string? To) : IQuery<AnalyticsExport>;
