// <copyright file="BudgetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;

namespace FatturaFacile.Application.AiGovernance.Budgets;

/// <summary>
/// A budget with its consumption of the billing period (Laravel "BudgetResource").
/// </summary>
/// <param name="Id">The budget.</param>
/// <param name="Level">"user", "department", "feature" or "tenant".</param>
/// <param name="UserId">The user the budget applies to.</param>
/// <param name="DepartmentId">The department the budget applies to.</param>
/// <param name="FeatureCode">The feature, "all" for every feature.</param>
/// <param name="PeriodType">The period type.</param>
/// <param name="Currency">The currency of the cost limit.</param>
/// <param name="MonthlyTokenLimit">The token limit per month.</param>
/// <param name="MonthlyCostLimit">The cost limit per month.</param>
/// <param name="AlertThresholdPercent">The percentage of the limit at which an alert is sent.</param>
/// <param name="HardCapEnabled">True when a used up budget blocks the calls.</param>
/// <param name="LastAlertSentAt">When the last alert was sent.</param>
/// <param name="Usage">The consumption of the billing period.</param>
public sealed record BudgetDto(
    Guid Id,
    string Level,
    Guid? UserId,
    Guid? DepartmentId,
    string FeatureCode,
    string PeriodType,
    string Currency,
    long? MonthlyTokenLimit,
    decimal? MonthlyCostLimit,
    int AlertThresholdPercent,
    bool HardCapEnabled,
    DateTime? LastAlertSentAt,
    BudgetUsageDto Usage)
{
    /// <summary>Presents a budget.</summary>
    /// <param name="budget">The budget.</param>
    /// <param name="usage">Its consumption.</param>
    /// <returns>The DTO.</returns>
    public static BudgetDto From(AiTokenBudget budget, BudgetUsageDto usage)
    {
        ArgumentNullException.ThrowIfNull(budget);
        ArgumentNullException.ThrowIfNull(usage);
        return new BudgetDto(
            budget.Id,
            budget.Level,
            budget.UserId,
            budget.DepartmentId,
            budget.FeatureCode,
            budget.PeriodType,
            budget.Currency,
            budget.MonthlyTokenLimit,
            budget.MonthlyCostLimit,
            budget.AlertThresholdPercent,
            budget.HardCapEnabled,
            budget.LastAlertSentAt,
            usage);
    }
}
