// <copyright file="BudgetFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AiGovernance;

namespace FatturaFacile.Application.AiGovernance.Budgets;

/// <summary>
/// The fields of a budget (Laravel "SaveBudgetRequest"). A field that is absent stays unchanged; an explicit null clears the
/// user, the department and the limits.
/// </summary>
public abstract record BudgetFields
{
    /// <summary>Gets the user the budget applies to; a member of the company.</summary>
    public Optional<Guid?> UserId { get; init; }

    /// <summary>Gets the department the budget applies to.</summary>
    public Optional<Guid?> DepartmentId { get; init; }

    /// <summary>Gets the feature the budget applies to, see <see cref="FeatureCodes.BudgetValues"/>.</summary>
    public Optional<string?> FeatureCode { get; init; }

    /// <summary>Gets the currency of the cost limit: CHF or EUR.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the token limit per month, a whole number.</summary>
    public Optional<decimal?> MonthlyTokenLimit { get; init; }

    /// <summary>Gets the cost limit per month.</summary>
    public Optional<decimal?> MonthlyCostLimit { get; init; }

    /// <summary>Gets the percentage of the limit at which an alert is sent, 1 to 100.</summary>
    public Optional<int?> AlertThresholdPercent { get; init; }

    /// <summary>Gets a value indicating whether a used up budget blocks the calls.</summary>
    public Optional<bool?> HardCapEnabled { get; init; }

    /// <summary>Applies the fields that were sent to a budget.</summary>
    /// <param name="budget">The budget.</param>
    public void ApplyTo(AiTokenBudget budget)
    {
        ArgumentNullException.ThrowIfNull(budget);
        if (UserId.HasValue)
        {
            budget.UserId = UserId.Value;
        }

        if (DepartmentId.HasValue)
        {
            budget.DepartmentId = DepartmentId.Value;
        }

        budget.FeatureCode = FeatureCode.Value ?? budget.FeatureCode;
        budget.Currency = Currency.Value ?? budget.Currency;
        budget.AlertThresholdPercent = AlertThresholdPercent.Value ?? budget.AlertThresholdPercent;
        budget.HardCapEnabled = HardCapEnabled.Value ?? budget.HardCapEnabled;
        if (MonthlyTokenLimit.HasValue)
        {
            budget.MonthlyTokenLimit = MonthlyTokenLimit.Value is { } tokens ? (long)tokens : null;
        }

        if (MonthlyCostLimit.HasValue)
        {
            budget.MonthlyCostLimit = MonthlyCostLimit.Value is { } cost ? Math.Round(cost, 4, MidpointRounding.AwayFromZero) : null;
        }
    }
}
