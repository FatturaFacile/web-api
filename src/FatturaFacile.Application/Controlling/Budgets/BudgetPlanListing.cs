// <copyright file="BudgetPlanListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Controlling;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>The columns of the list of plans the grid can sort, filter and group by.</summary>
public static class BudgetPlanListing
{
    /// <summary>Gets the columns of the list.</summary>
    public static GridColumnMap<ControllingBudgetPlan> Columns { get; } = new GridColumnMap<ControllingBudgetPlan>()
        .Add("id", p => p.Id)
        .Add("code", p => p.Code)
        .Add("name", p => p.Name)
        .Add("fiscal_year", p => p.FiscalYear)
        .Add("plan_type", p => p.PlanType)
        .Add("version_number", p => p.VersionNumber)
        .Add("status", p => p.Status)
        .Add("currency_code", p => p.CurrencyCode);
}
