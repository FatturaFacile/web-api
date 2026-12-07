// <copyright file="BudgetVarianceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// The variance of a budget against the actual postings over a range of periods (Laravel "LedgerBudgetService::variance").
/// </summary>
/// <param name="BudgetId">The budget.</param>
/// <param name="Name">The name of the budget.</param>
/// <param name="Version">The version of the budget.</param>
/// <param name="FiscalYearId">The fiscal year.</param>
/// <param name="PeriodFrom">The first period.</param>
/// <param name="PeriodTo">The last period.</param>
/// <param name="CostCenterId">The cost center the report is limited to, if any.</param>
/// <param name="Rows">One row per account, by account code.</param>
/// <param name="Totals">The totals.</param>
public sealed record BudgetVarianceDto(
    Guid BudgetId,
    string Name,
    int Version,
    Guid FiscalYearId,
    int PeriodFrom,
    int PeriodTo,
    Guid? CostCenterId,
    IReadOnlyList<BudgetVarianceRowDto> Rows,
    BudgetVarianceTotalsDto Totals);
