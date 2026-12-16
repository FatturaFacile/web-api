// <copyright file="ListRunsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>Lists the apportionment runs, the latest period first, a page at a time, without their trace.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filter">The filters.</param>
public sealed record ListRunsQuery(GridRequest Grid, RunFilter Filter) : IQuery<GridResult<RunDto>>;
