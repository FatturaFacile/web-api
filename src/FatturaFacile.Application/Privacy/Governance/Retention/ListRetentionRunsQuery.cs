// <copyright file="ListRetentionRunsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Governance.Retention;

/// <summary>
/// Lists the retention purge runs, newest first ("GET /api/v1/privacy/retention-rules/runs").
/// </summary>
/// <param name="Grid">The grid parameters.</param>
public sealed record ListRetentionRunsQuery(GridRequest Grid) : IQuery<GridResult<RetentionRunLogDto>>;
