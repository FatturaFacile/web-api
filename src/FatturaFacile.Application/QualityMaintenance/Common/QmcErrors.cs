// <copyright file="QmcErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.QualityMaintenance.Common;

/// <summary>The errors of the quality and maintenance module.</summary>
public static class QmcErrors
{
    /// <summary>The plan does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException PlanNotFound() => new("qmc_plan_not_found", "Inspection plan not found.", parameters: null);

    /// <summary>The inspection does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException InspectionNotFound() => new("qmc_inspection_not_found", "Inspection not found.", parameters: null);

    /// <summary>Another plan uses the code.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException PlanCodeExists() => new("qmc_plan_code_exists", "code", "Another inspection plan already uses this code.");

    /// <summary>Only a draft can be activated.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException PlanNotDraft(string status) =>
        new("qmc_plan_not_draft", "status", $"Only a draft plan can be activated: this one is {status}.", StatusValues(status));

    /// <summary>The operation needs the active revision.</summary>
    /// <param name="field">The field.</param>
    /// <param name="status">The status.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException PlanNotActive(string field, string status) =>
        new("qmc_plan_not_active", field, $"The plan is {status}: an active revision is needed.", StatusValues(status));

    /// <summary>A plan needs characteristics.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException PlanWithoutItems() => new("qmc_plan_without_items", "items", "A plan without characteristics cannot be activated.");

    /// <summary>A used or obsolete plan cannot be edited.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException PlanLocked(string status) =>
        new("qmc_plan_locked", "status", $"The plan is {status} and cannot be changed: issue a new revision.", StatusValues(status));

    /// <summary>A plan with inspections cannot be removed.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException PlanHasInspections() => new("qmc_plan_has_inspections", "plan", "The plan has inspections and cannot be deleted.");

    /// <summary>The inspection is completed.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException InspectionClosed(string status) =>
        new("qmc_inspection_closed", "status", $"The inspection is {status} and cannot be changed.", StatusValues(status));

    /// <summary>The inspection is still open.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException InspectionNotCompleted(string status) =>
        new("qmc_inspection_not_completed", "status", $"The inspection is {status}: complete it first.", StatusValues(status));

    /// <summary>The characteristic is not part of the inspection.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException UnknownCharacteristic(string code) =>
        new("qmc_unknown_characteristic", "results", $"The inspection has no characteristic {code}.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = code });

    /// <summary>Mandatory results are missing.</summary>
    /// <param name="codes">The codes.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException MandatoryResultsMissing(string codes) =>
        new("qmc_mandatory_results_missing", "results", $"Record the mandatory characteristics: {codes}.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["codes"] = codes });

    /// <summary>An override needs notes.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException OverrideNotesRequired() => new("qmc_override_notes_required", "disposition_notes", "Explain why the computed disposition is overridden.");

    /// <summary>The instrument does not exist.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException InstrumentUnknown() => new("qmc_instrument_not_found", "instrument_id", "The instrument does not exist.");

    /// <summary>The instrument cannot be used for measuring.</summary>
    /// <param name="code">The code.</param>
    /// <param name="status">The calibration status.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException InstrumentNotCalibrated(string code, string status) =>
        new("qmc_instrument_not_calibrated", "instrument_id", $"The instrument {code} is {status} and cannot be used.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = code, ["status"] = status });

    /// <summary>Not found.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException EightDNotFound() => new("qmc_eight_d_not_found", "8D report not found.", parameters: null);

    /// <summary>Not found.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException EightDActionNotFound() => new("qmc_eight_d_action_not_found", "8D action not found.", parameters: null);

    /// <summary>NcrDraftOnlyOpen.</summary>
    /// <param name="status">The current status.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NcrDraftOnlyOpen(string status) =>
        new("qmc_ncr_draft_only_open", "status", $"Only an open non-conformity can go back to draft: this one is {status}.", StatusValues(status));

    /// <summary>NcrVerificationNeedsCapa.</summary>
    /// <param name="status">The current status.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NcrVerificationNeedsCapa(string status) =>
        new("qmc_ncr_verification_needs_capa", "status", $"Verification needs CAPA actions: the non-conformity is {status}.", StatusValues(status));

    /// <summary>EightDNotActive.</summary>
    /// <param name="status">The current status.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException EightDNotActive(string status) =>
        new("qmc_eight_d_not_active", "status", $"The 8D report is {status} and cannot be changed.", StatusValues(status));

    /// <summary>EightDNcrRequired.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException EightDNcrRequired() => new("qmc_eight_d_ncr_required", "ncr_ids", "An 8D report opened from a non-conformity needs at least one.");

    /// <summary>EightDNcrNotFound.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException EightDNcrNotFound() => new("qmc_eight_d_ncr_not_found", "ncr_ids", "A non-conformity does not exist.");

    /// <summary>EightDLastDiscipline.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException EightDLastDiscipline() => new("qmc_eight_d_last_discipline", "discipline", "The report is at the last discipline.");

    /// <summary>EightDActionClosed.</summary>
    /// <param name="status">The current status.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException EightDActionClosed(string status) =>
        new("qmc_eight_d_action_closed", "status", $"The action is {status} and cannot be changed.", StatusValues(status));

    /// <summary>EightDActionNeedsOwner.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException EightDActionNeedsOwner() => new("qmc_eight_d_action_needs_owner", "assignee_id", "The action needs an assignee or a team leader.");

    /// <summary>The discipline is not reached yet.</summary>
    /// <param name="discipline">The wanted discipline.</param>
    /// <param name="current">The current one.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException EightDDisciplineNotReached(int discipline, int current) =>
        new("qmc_eight_d_discipline_not_reached", "discipline", string.Create(CultureInfo.InvariantCulture, $"Discipline D{discipline} is not reached yet: the report is at D{current}."), new Dictionary<string, object?>(StringComparer.Ordinal) { ["discipline"] = discipline, ["current"] = current });

    /// <summary>The type does not fit the discipline.</summary>
    /// <param name="type">The type.</param>
    /// <param name="discipline">The discipline.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException EightDActionTypeDiscipline(string type, int discipline) =>
        new("qmc_eight_d_action_type_discipline", "type", string.Create(CultureInfo.InvariantCulture, $"A {type} action does not fit discipline D{discipline}."), new Dictionary<string, object?>(StringComparer.Ordinal) { ["type"] = type, ["discipline"] = discipline });

    /// <summary>The discipline lacks data.</summary>
    /// <param name="discipline">The discipline.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException EightDDisciplineIncomplete(int discipline) =>
        new("qmc_eight_d_discipline_incomplete", "discipline", string.Create(CultureInfo.InvariantCulture, $"Complete discipline D{discipline} first."), new Dictionary<string, object?>(StringComparer.Ordinal) { ["discipline"] = discipline });

    /// <summary>A closed report cannot be reopened.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException EightDClosedCannotReopen() => new("qmc_eight_d_closed_cannot_reopen", "result", "A completed 8D report cannot be reopened.");

    /// <summary>The corrective actions are not validated yet.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException EightDVerifyTooEarly() => new("qmc_eight_d_verify_too_early", "discipline", "Effectiveness is checked from discipline D6.");

    /// <summary>Only a report at D8 can be closed.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException EightDCloseNeedsD8() => new("qmc_eight_d_close_needs_d8", "discipline", "The report must reach D8 to be closed.");

    /// <summary>Actions are still open.</summary>
    /// <param name="count">How many.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException EightDActionsOpen(int count) =>
        new("qmc_eight_d_actions_open", "actions", string.Create(CultureInfo.InvariantCulture, $"{count} actions are still open."), new Dictionary<string, object?>(StringComparer.Ordinal) { ["count"] = count });

    /// <summary>The maintenance plan is not active.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException PlanInactive() => new("qmc_maintenance_plan_inactive", "plan", "An inactive maintenance plan cannot open work orders.");

    /// <summary>A meter cannot go back.</summary>
    /// <param name="field">The field.</param>
    /// <param name="current">The current value.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException MeterLower(string field, string current) =>
        new("qmc_meter_lower", field, $"The value cannot be lower than the current one, {current}.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["current"] = current });

    /// <summary>The task is not part of the work order.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException WorkOrderTaskNotFound() => new("qmc_work_order_task_not_found", "Work order task not found.", parameters: null);

    /// <summary>Only work in progress can wait for parts.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException WorkOrderWaitNeedsInProgress(string status) =>
        new("qmc_work_order_wait_needs_in_progress", "status", $"Only a work order in progress can wait for parts: this one is {status}.", StatusValues(status));

    /// <summary>Only a completed work order can be verified.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException WorkOrderVerifyNeedsCompleted(string status) =>
        new("qmc_work_order_verify_needs_completed", "status", $"Only a completed work order can be verified: this one is {status}.", StatusValues(status));

    /// <summary>Mandatory tasks are left.</summary>
    /// <param name="count">How many.</param>
    /// <param name="titles">Their titles.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException WorkOrderTasksPending(int count, string titles) =>
        new("qmc_work_order_tasks_pending", "tasks", string.Create(CultureInfo.InvariantCulture, $"{count} required tasks are not done: {titles}."), new Dictionary<string, object?>(StringComparer.Ordinal) { ["count"] = count, ["titles"] = titles });

    /// <summary>The condition rule does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException ConditionRuleNotFound() => new("qmc_condition_rule_not_found", "Condition rule not found.", parameters: null);

    /// <summary>The asset of a rule does not exist.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException RuleAssetUnknown() => new("qmc_rule_asset_unknown", "asset_id", "The asset does not exist.");

    /// <summary>The plan does not belong to the asset of the rule.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException RulePlanNotOfAsset() => new("qmc_rule_plan_not_of_asset", "plan_id", "The maintenance plan does not belong to the asset of the rule.");

    /// <summary>The thresholds do not fit the direction.</summary>
    /// <param name="direction">The direction.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ThresholdsIncoherent(string direction) =>
        new("qmc_thresholds_incoherent", "critical_threshold", $"With direction {direction} the warning threshold must be reached before the critical one.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["direction"] = direction });

    /// <summary>An inactive rule takes no readings.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException RuleInactive() => new("qmc_rule_inactive", "rule_id", "The condition rule is not active.");

    private static Dictionary<string, object?> StatusValues(string value) => new(StringComparer.Ordinal) { ["status"] = value };
}
