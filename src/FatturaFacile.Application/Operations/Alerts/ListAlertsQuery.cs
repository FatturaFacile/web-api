// <copyright file="ListAlertsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Operations.Alerts;

/// <summary>
/// Lists the alerts newest first with the grid protocol ("GET /api/v1/alerts").
/// </summary>
/// <param name="Grid">The grid parameters.</param>
/// <param name="Search">Text searched in the title and message, when not blank.</param>
/// <param name="Severity">Exact severity filter, when not blank.</param>
/// <param name="PerPage">The raw "per_page" value (default 15, clamped to 5..100 as in Laravel).</param>
public sealed record ListAlertsQuery(GridRequest Grid, string? Search = null, string? Severity = null, string? PerPage = null)
    : IQuery<GridResult<AlertDto>>;
