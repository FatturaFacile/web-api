// <copyright file="ListOptOutsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiGovernance.OptOuts;

/// <summary>
/// Lists the opt-out registry of the company, the newest first (Laravel "OptOutController@index").
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filter">The filters.</param>
public sealed record ListOptOutsQuery(GridRequest Grid, OptOutFilter Filter) : IQuery<GridResult<OptOutDto>>;
