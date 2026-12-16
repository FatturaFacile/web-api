// <copyright file="ListBudgetPlansQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>Lists the plans, the latest year and version first, a page at a time.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="FiscalYear">The fiscal year filter.</param>
/// <param name="PlanType">The type filter.</param>
/// <param name="Status">The status filter.</param>
public sealed record ListBudgetPlansQuery(GridRequest Grid, string? FiscalYear, string? PlanType, string? Status) : IQuery<GridResult<BudgetPlanDto>>;
