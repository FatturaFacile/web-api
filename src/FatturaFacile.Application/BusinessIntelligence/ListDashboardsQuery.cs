// <copyright file="ListDashboardsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>The dashboards the caller can open, by name.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Search">A part of the name.</param>
public sealed record ListDashboardsQuery(GridRequest Grid, string? Search) : IQuery<GridResult<DashboardDto>>;
