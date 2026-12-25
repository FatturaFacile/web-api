// <copyright file="GetDssDrillDownQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Reads the records behind an indicator.</summary>
/// <param name="Filter">The global filter.</param>
/// <param name="Metric">The metric.</param>
/// <param name="EntityType">The kind of entity to narrow to.</param>
/// <param name="EntityId">The entity.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
public sealed record GetDssDrillDownQuery(DssFilterInput Filter, string? Metric, string? EntityType, string? EntityId, int? Page, int? PerPage) : IQuery<DssDrillDownDto>;
