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

    /// <summary>The project is not of the company.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ProjectMissing() =>
        new("budget_line_project_missing", "project_id", "The project does not exist in this company.");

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

    /// <summary>Gets the error of a missing driver.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException DriverNotFound() => new("budget_driver_not_found", "The budget driver was not found.", parameters: null);

    /// <summary>Gets the error "budget_revision_baseline_not_approved".</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException RevisionBaselineNotApproved() =>
        new("budget_revision_baseline_not_approved", StatusField, "Only an approved or locked original or revised budget can be revised.");

    /// <summary>Gets the error "budget_revision_already_open".</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException RevisionAlreadyOpen() =>
        new("budget_revision_already_open", StatusField, "A revision of this fiscal year is already in draft or waiting for approval.");

    /// <summary>Gets the error "budget_reforecast_base_not_approved".</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ReforecastBaseNotApproved() =>
        new("budget_reforecast_base_not_approved", StatusField, "Only an approved or locked version can be re-forecast.");

    /// <summary>Gets the error "budget_reforecast_no_lines".</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ReforecastNoLines() =>
        new("budget_reforecast_no_lines", StatusField, "A version without lines cannot be re-forecast.");

    /// <summary>Gets the error "budget_roll_forward_base".</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException RollForwardBase() =>
        new("budget_roll_forward_base", StatusField, "Only an approved or locked rolling forecast can be rolled forward.");

    /// <summary>Gets the error "budget_transfer_same".</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException TransferSame() =>
        new("budget_transfer_same", "to", "The source and the target of a transfer must be different lines.");

    /// <summary>Gets the error "budget_transfer_insufficient".</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException TransferInsufficient() =>
        new("budget_transfer_insufficient", "amount", "The source line does not have enough budget for this transfer.");

    /// <summary>Gets the error of a grid column that does not exist.</summary>
    /// <param name="max">The number of columns.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException GridSlotRange(int max) =>
        new("budget_grid_slot_range", "cells", $"The column of a cell must be between 1 and {Number(max)}.", Values(("max", max)));

    /// <summary>The actual volume does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException ActualVolumeNotFound() => new("budget_actual_volume_not_found", "The actual volume was not found.", parameters: null);

    /// <summary>The amber threshold is above the red one.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException SettingsThresholds() =>
        new("budget_settings_thresholds", "amber_threshold_percent", "The amber threshold cannot be above the red threshold.");

    /// <summary>The version asked to the dashboard does not exist.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException DashboardVersionUnknown() => new("budget_dashboard_version", "version_id", "The selected version is invalid.");

    /// <summary>The uploaded file cannot be read.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ImportUnreadable() => new("budget_import_unreadable", "file", "The file cannot be read.");

    /// <summary>The uploaded file has no rows.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ImportEmpty() => new("budget_import_empty", "file", "The file is empty.");

    /// <summary>The uploaded file is too long.</summary>
    /// <param name="max">The most rows.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ImportTooManyRows(int max) =>
        new("budget_import_too_many_rows", "file", $"The file has more than {Number(max)} rows.", Values(("max", max)));

    /// <summary>Rule violation "budget_override_already_open".</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException OverrideAlreadyOpen() =>
        new("budget_override_already_open", "source_id", "An override for this document is already waiting or approved.");

    /// <summary>Rule violation "budget_override_not_open".</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException OverrideNotOpen() =>
        new("budget_override_not_open", "status", "Only a pending or approved override can be cancelled.");

    /// <summary>Rule violation "budget_override_not_pending".</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException OverrideNotPending() =>
        new("budget_override_not_pending", "status", "The override was already decided.");

    /// <summary>Rule violation "budget_override_four_eyes".</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException OverrideFourEyes() =>
        new("budget_override_four_eyes", "status", "The requester cannot decide their own override.");

    /// <summary>Rule violation "budget_override_expiry_past".</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException OverrideExpiryPast() =>
        new("budget_override_expiry_past", "valid_until", "The expiry date cannot be in the past.");

    /// <summary>Missing record "budget_spend_rule_not_found".</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException RuleNotFound() => new("budget_spend_rule_not_found", "The spend rule was not found.", parameters: null);

    /// <summary>Missing record "budget_override_not_found".</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException OverrideNotFound() => new("budget_override_not_found", "The override request was not found.", parameters: null);

    /// <summary>The budget does not allow the spend.</summary>
    /// <param name="available">The available budget.</param>
    /// <param name="requested">The amount asked.</param>
    /// <param name="currency">The currency.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException SpendBlocked(string available, string requested, string currency) =>
        new("budget_spend_blocked", "budget", $"Budget exceeded: available {available} {currency}, requested {requested} {currency}. Ask for an override.", Values(("available", available), ("requested", requested), ("currency", currency)));

    private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

    private static Dictionary<string, object?> Values(params (string Name, object? Value)[] pairs) =>
        pairs.ToDictionary(v => v.Name, v => v.Value, StringComparer.Ordinal);
}
