// <copyright file="ListConsolidationGroupsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Lists the consolidation groups with their members (Laravel "ConsolidationGroupController@index").
/// </summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListConsolidationGroupsQuery(GridRequest Grid) : IQuery<GridResult<ConsolidationGroupDto>>;
