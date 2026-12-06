// <copyright file="ListThreeWayMatchesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.ThreeWayMatching;

/// <summary>
/// Lists the three-way match logs, the latest evaluation first (Laravel "ThreeWayMatchController::index").
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="MatchStatus">Filters by status.</param>
public sealed record ListThreeWayMatchesQuery(GridRequest Grid, string? MatchStatus = null) : IQuery<GridResult<ThreeWayMatchLogDto>>;
