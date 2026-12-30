// <copyright file="ListKpiSnapshotsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics;

/// <summary>The stored series of the indicators.</summary>
/// <param name="Kpi">One indicator, or all.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record ListKpiSnapshotsQuery(string? Kpi, string? From, string? To) : IQuery<IReadOnlyList<KpiSnapshotDto>>;
