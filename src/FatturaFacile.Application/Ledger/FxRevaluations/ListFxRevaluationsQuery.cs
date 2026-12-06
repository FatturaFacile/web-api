// <copyright file="ListFxRevaluationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.FxRevaluations;

/// <summary>
/// Lists the revaluations already run, newest first (Laravel "OpenItemFxRevaluationController@index").
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="RevaluationDate">The date filter.</param>
public sealed record ListFxRevaluationsQuery(GridRequest Grid, DateOnly? RevaluationDate) : IQuery<GridResult<FxRevaluationDto>>;
