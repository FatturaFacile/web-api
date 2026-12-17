// <copyright file="QmcErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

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

    private static Dictionary<string, object?> StatusValues(string value) => new(StringComparer.Ordinal) { ["status"] = value };
}
