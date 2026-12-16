// <copyright file="ListBudgetLinesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Lines;

/// <summary>Lists the lines of a version by account and period.</summary>
/// <param name="VersionId">The version.</param>
/// <param name="Grid">The grid request.</param>
/// <param name="Filter">The filters.</param>
public sealed record ListBudgetLinesQuery(Guid VersionId, GridRequest Grid, BudgetLineFilter Filter) : IQuery<GridResult<BudgetLineDto>>;
