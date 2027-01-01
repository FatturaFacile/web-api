// <copyright file="CostCenterBudgetCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// The budget figures of one cost center of a requisition (Laravel "CostCenterBudgetLineCheck").
/// </summary>
/// <param name="CostCenterId">The cost center, or "__UNASSIGNED__" for the lines without one.</param>
/// <param name="CostCenterCode">The code, when the cost center is known.</param>
/// <param name="CostCenterName">The name, when the cost center is known.</param>
/// <param name="BudgetCurrency">The currency of the budget.</param>
/// <param name="RequisitionCurrency">The currency of the requisition.</param>
/// <param name="ExchangeRateApplied">The rate from the requisition currency to the budget currency.</param>
/// <param name="FiscalYear">The fiscal year.</param>
/// <param name="HasConfiguredBudget">Whether a budget exists for the cost center.</param>
/// <param name="AllocatedBudget">The allocated budget, in the budget currency.</param>
/// <param name="ActualSpent">The spent amount, in the budget currency.</param>
/// <param name="CommittedAmount">The committed amount, in the budget currency.</param>
/// <param name="ResidualAvailable">The residual budget, in the budget currency.</param>
/// <param name="RequestedAmountOriginal">The requested amount, in the requisition currency.</param>
/// <param name="RequestedAmount">The requested amount, in the budget currency.</param>
/// <param name="ProjectedResidual">The residual budget after the requisition, in the budget currency.</param>
/// <param name="IsOverBudget">Whether the requisition exceeds the budget.</param>
/// <param name="OverageAmount">The exceeding amount, in the budget currency.</param>
/// <param name="Source">Where the budget comes from: "mod_053_budgeting", "mod_064_controlling", "mod_022_gl_budget" or "none".</param>
public sealed record CostCenterBudgetCheck(
    [property: JsonPropertyName("cost_center_id")] string CostCenterId,
    [property: JsonPropertyName("cost_center_code")] string? CostCenterCode,
    [property: JsonPropertyName("cost_center_name")] string? CostCenterName,
    [property: JsonPropertyName("budget_currency")] string BudgetCurrency,
    [property: JsonPropertyName("pr_currency")] string RequisitionCurrency,
    [property: JsonPropertyName("exchange_rate_applied")] decimal ExchangeRateApplied,
    [property: JsonPropertyName("fiscal_year")] int FiscalYear,
    [property: JsonPropertyName("has_configured_budget")] bool HasConfiguredBudget,
    [property: JsonPropertyName("allocated_budget")] decimal AllocatedBudget,
    [property: JsonPropertyName("actual_spent")] decimal ActualSpent,
    [property: JsonPropertyName("committed_amount")] decimal CommittedAmount,
    [property: JsonPropertyName("residual_available")] decimal ResidualAvailable,
    [property: JsonPropertyName("requested_amount_original")] decimal RequestedAmountOriginal,
    [property: JsonPropertyName("requested_amount")] decimal RequestedAmount,
    [property: JsonPropertyName("projected_residual")] decimal ProjectedResidual,
    [property: JsonPropertyName("is_over_budget")] bool IsOverBudget,
    [property: JsonPropertyName("overage_amount")] decimal OverageAmount,
    [property: JsonPropertyName("source")] string Source);
