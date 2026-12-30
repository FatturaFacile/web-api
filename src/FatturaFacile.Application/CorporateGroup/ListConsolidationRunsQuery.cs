// <copyright file="ListConsolidationRunsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Lists the consolidation runs whose companies the user reaches.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListConsolidationRunsQuery(GridRequest Grid) : IQuery<GridResult<ConsolidationRunDto>>;
