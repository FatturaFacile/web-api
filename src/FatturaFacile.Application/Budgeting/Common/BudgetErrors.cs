// <copyright file="BudgetErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Budgeting.Common;

/// <summary>The business errors of the budgeting module (Laravel "budgeting_errors").</summary>
public static class BudgetErrors
{
    private const string StatusField = "status";

    /// <summary>The version does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException VersionNotFound() => new("budget_version_not_found", "The budget version was not found.", parameters: null);

    /// <summary>The line does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException LineNotFound() => new("budget_line_not_found", "The budget line was not found.", parameters: null);

    /// <summary>Only a draft version can be changed.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException NotDraft() =>
        new("budget_version_not_draft", StatusField, "Only a draft version can be changed: it was already submitted, approved or locked.");

    /// <summary>The name is taken in the fiscal year.</summary>
    /// <param name="year">The fiscal year.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException NameTaken(int year) =>
        new("budget_version_name_taken", "name", $"A version with this name already exists for the fiscal year {Number(year)}.", Values(("year", year)));

    /// <summary>A line of the combination and period exists.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException LineDuplicate() =>
        new("budget_line_duplicate", "period", "A line for this account, cost center, project and period already exists.");

    /// <summary>The account is not of the company.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException AccountMissing() =>
        new("budget_line_account_missing", "account_id", "The account does not exist in this company.");

    /// <summary>The cost center is not of the company.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException CostCenterMissing() =>
        new("budget_line_cost_center_missing", "cost_center_id", "The cost center does not exist in this company.");

    /// <summary>The range of periods is not valid.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException SpreadRange() =>
        new("budget_spread_range", "end_period", "The periods must be between 1 and 12 and the end cannot be before the start.");

    /// <summary>The allocation rule is unknown.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException SpreadMethod() => new("budget_spread_method", "spread_method", "The allocation rule is not valid.");

    /// <summary>The version has no seasonal weights.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException NoSeasonalWeights() =>
        new("budget_spread_no_seasonal_weights", "spread_method", "The version has no seasonal weights: set them before using the seasonal rule.");

    /// <summary>The seasonal weights are not twelve.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException WeightsCount() =>
        new("budget_spread_weights_count", "seasonal_weights", "The seasonal weights must be exactly twelve.");

    /// <summary>The seasonal weights cannot allocate anything.</summary>
    /// <param name="field">The field the error is reported on.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException WeightsInvalid(string field) =>
        new("budget_spread_weights_invalid", field, "The seasonal weights cannot be negative and their sum in the periods used must be above zero.");

    /// <summary>The percentages do not match the range.</summary>
    /// <param name="count">The periods of the range.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException PercentagesCount(int count) =>
        new("budget_spread_percentages_count", "percentages", $"Enter exactly {Number(count)} percentages, one per period of the range.", Values(("count", count)));

    /// <summary>The percentages do not add up to 100.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException PercentagesSum() =>
        new("budget_spread_percentages_sum", "percentages", "The percentages cannot be negative and must add up to 100.");

    /// <summary>A version without lines cannot be submitted.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ApprovalEmpty() =>
        new("budget_approval_empty", StatusField, "A version without lines cannot be submitted.");

    /// <summary>A rejection needs its reason.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ReasonRequired() =>
        new("budget_approval_reason_required", "comment", "A comment with the reason is required.");

    /// <summary>The fiscal year already has an approved budget.</summary>
    /// <param name="name">The approved budget.</param>
    /// <param name="year">The fiscal year.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException BudgetExists(string name, int year) =>
        new("budget_approval_budget_exists", StatusField, $"The budget {name} is already approved for the fiscal year {Number(year)}: reject or replace it first.", Values(("name", name), ("year", year)));

    /// <summary>The action is not allowed in the status.</summary>
    /// <param name="status">The current status.</param>
    /// <param name="action">The action.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException InvalidTransition(string status, string action) =>
        new("budget_approval_invalid_transition", StatusField, $"The version is {status}: the action {action} is not allowed.", Values(("status", status), ("action", action)));

    /// <summary>An approved budget is never reopened.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException FormalImmutable() =>
        new("budget_approval_formal_immutable", StatusField, "An approved budget is never reopened: create a revision instead.");

    /// <summary>The revised budget is not approved.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException BaselineNotApproved() =>
        new("budget_approval_baseline_not_approved", StatusField, "A revised budget can be approved only when the budget it revises is approved or locked.");

    private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

    private static Dictionary<string, object?> Values(params (string Name, object? Value)[] pairs) =>
        pairs.ToDictionary(v => v.Name, v => v.Value, StringComparer.Ordinal);
}
