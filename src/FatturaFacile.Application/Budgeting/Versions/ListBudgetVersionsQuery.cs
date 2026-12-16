// <copyright file="ListBudgetVersionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Versions;

/// <summary>Lists the versions, the latest fiscal year first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filter">The filters.</param>
public sealed record ListBudgetVersionsQuery(GridRequest Grid, BudgetVersionFilter Filter) : IQuery<GridResult<BudgetVersionDto>>;
