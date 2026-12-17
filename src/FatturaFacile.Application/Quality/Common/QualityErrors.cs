// <copyright file="QualityErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Quality.Common;

/// <summary>The errors of the quality module.</summary>
public static class QualityErrors
{
    /// <summary>The non-conformity does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException NotFound() => new("quality_nonconformity_not_found", "Non-conformity not found.", parameters: null);

    /// <summary>A closed or cancelled non-conformity cannot change.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException Locked(string status) =>
        new("quality_nc_locked", "status", $"The non-conformity is {status} and cannot be changed.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>The operation needs another status.</summary>
    /// <param name="status">The status.</param>
    /// <param name="expected">The expected.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException StatusExpected(string status, string expected) =>
        new("quality_nc_status_expected", "status", $"The non-conformity is {status}: expected {expected}.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status, ["expected"] = expected });

    /// <summary>The workflow does not allow the move.</summary>
    /// <param name="from">The from.</param>
    /// <param name="to">The to.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException TransitionNotAllowed(string from, string to) =>
        new("quality_nc_transition_not_allowed", "to", $"A non-conformity in {from} cannot move to {to}.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = from, ["to"] = to });

    /// <summary>Verification needs every action implemented.</summary>
    /// <param name="numbers">The numbers.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ActionsNotImplemented(string numbers) =>
        new("quality_nc_actions_not_implemented", "to", $"Actions must be completed before verification: {numbers}.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["numbers"] = numbers });

    /// <summary>Closing needs every action settled.</summary>
    /// <param name="numbers">The numbers.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ActionsUnsettled(string numbers) =>
        new("quality_nc_actions_unsettled", "status", $"Every corrective and preventive action must be verified or cancelled before closing: {numbers}.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["numbers"] = numbers });

    /// <summary>A serious non-conformity needs a root cause.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException RootCauseRequired() =>
        new("quality_nc_root_cause_required", "root_cause", "A major or critical non-conformity needs a root cause before it is closed.");

    /// <summary>A serious non-conformity needs a verified corrective action.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException VerifiedActionRequired() =>
        new("quality_nc_verified_action_required", "status", "A major or critical non-conformity needs at least one verified corrective action before it is closed.");

    /// <summary>There is no containment to complete.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ContainmentMissing() =>
        new("quality_nc_containment_missing", "containment_action", "Enter the containment type or action before completing it.");

    /// <summary>A manufacturing reference needs the source manufacturing.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException MfgReferenceSource() =>
        new("quality_nc_mfg_reference_source", "mfg_non_conformance_id", "A manufacturing reference is accepted only for the source manufacturing.");

    /// <summary>The manufacturing non-conformance does not exist.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException MfgReferenceNotFound() =>
        new("quality_nc_mfg_not_found", "mfg_non_conformance_id", "The manufacturing non-conformance does not exist in this company.");

    /// <summary>The action does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException ActionNotFound() => new("quality_capa_not_found", "Action not found.", parameters: null);

    /// <summary>The analysis does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException AnalysisNotFound() => new("quality_analysis_not_found", "Analysis not found.", parameters: null);

    /// <summary>An action cannot be raised on a closed non-conformity.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ActionNonconformityClosed(string status) =>
        new("quality_capa_nc_closed", "nonconformity_id", $"The non-conformity is {status}: no action can be added.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>The action can no longer change.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ActionLocked(string status) =>
        new("quality_capa_locked", "status", $"The action is {status} and cannot be changed.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>The action is not in the status the move needs.</summary>
    /// <param name="status">The status.</param>
    /// <param name="expected">The expected.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ActionStatusExpected(string status, string expected) =>
        new("quality_capa_status_expected", "status", $"The action is {status}: expected {expected}.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status, ["expected"] = expected });

    /// <summary>The analysis belongs to another non-conformity.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException AnalysisMismatch() =>
        new("quality_capa_analysis_mismatch", "root_cause_analysis_id", "The root cause analysis belongs to another non-conformity.");

    /// <summary>A conclusion needs a root cause.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ConclusionRequired() =>
        new("quality_rca_root_cause_required", "root_cause", "Enter the root cause to conclude the analysis.");

    /// <summary>The analysis is used by an action.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException AnalysisInUse() =>
        new("quality_rca_in_use", "id", "The analysis is referenced by a corrective or preventive action.");

    /// <summary>Evidence not found.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException EvidenceNotFound() => new("quality_evidence_not_found", "Evidence not found.", parameters: null);

    /// <summary>Audit not found.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException AuditNotFound() => new("quality_audit_not_found", "Audit not found.", parameters: null);

    /// <summary>Checklist item not found.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException AuditItemNotFound() => new("quality_audit_item_not_found", "Checklist item not found.", parameters: null);

    /// <summary>Only a planned audit can be changed.</summary>
    /// <param name="status">The current status.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException AuditOnlyPlanned(string status) =>
        new("quality_audit_only_planned", "status", $"Only a planned audit can be changed: this one is {status}.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>The audit is not in the expected status.</summary>
    /// <param name="status">The current status.</param>
    /// <param name="expected">The expected statuses.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException AuditStatusExpected(string status, string expected) =>
        new("quality_audit_status_expected", "status", $"The audit is {status}: expected {expected}.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status, ["expected"] = expected });

    /// <summary>The checklist has items without a result.</summary>
    /// <param name="count">The number of items.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException AuditChecklistPending(int count) =>
        new("quality_audit_checklist_pending", "status", $"{count.ToString(System.Globalization.CultureInfo.InvariantCulture)} checklist items still have no result.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["count"] = count });

    /// <summary>Results are recorded only while the audit runs.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException AuditResultsNotOpen() =>
        new("quality_audit_results_in_progress_only", "status", "Results can be recorded only while the audit is in progress.");

    /// <summary>Findings are raised only while the audit runs.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException AuditFindingsNotOpen() =>
        new("quality_audit_findings_in_progress_only", "status", "Findings can be raised only while the audit is in progress.");

    /// <summary>The complaint does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException ComplaintNotFound() => new("quality_complaint_not_found", "Complaint not found.", parameters: null);

    /// <summary>The complaint is not in the expected state.</summary>
    /// <param name="status">The current state.</param>
    /// <param name="expected">The allowed states.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ComplaintStatusExpected(string status, string expected) =>
        new("quality_complaint_status_expected", "status", $"The complaint is {status}: expected {expected}.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status, ["expected"] = expected });

    /// <summary>The complaint already has a non-conformity.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ComplaintAlreadyLinked() =>
        new("quality_complaint_already_linked", "nonconformity_id", "The complaint already has a non-conformity.");

    /// <summary>The action belongs to another non-conformity than the linked one.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ComplaintActionOfOtherNonconformity() =>
        new("quality_complaint_capa_other_nonconformity", "capa_action_id", "The action belongs to another non-conformity.");

    /// <summary>A root cause is needed to close the complaint.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ComplaintRootCauseRequired() =>
        new("quality_complaint_root_cause_required", "root_cause", "Record the root cause before closing the complaint.");

    /// <summary>The linked non-conformity is still open.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ComplaintNonconformityOpen() =>
        new("quality_complaint_nonconformity_open", "nonconformity_id", "Close or cancel the linked non-conformity before closing the complaint.");

    /// <summary>Instrument not found.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException InstrumentNotFound() => new("quality_instrument_not_found", "Instrument not found.", parameters: null);

    /// <summary>Calibration not found.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException CalibrationNotFound() => new("quality_calibration_not_found", "Calibration not found.", parameters: null);

    /// <summary>Characteristic not found.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException CharacteristicNotFound() => new("quality_characteristic_not_found", "Characteristic not found.", parameters: null);

    /// <summary>Another instrument already uses this code.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException InstrumentCodeExists() =>
        new("quality_instrument_code_exists", "code", "Another instrument already uses this code.");

    /// <summary>A retired instrument cannot be calibrated.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException InstrumentRetired() =>
        new("quality_instrument_retired", "instrument_id", "A retired instrument cannot be calibrated.");

    /// <summary>The error found exceeds the tolerance: the result cannot be a pass.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ErrorExceedsTolerance() =>
        new("quality_instrument_error_exceeds_tolerance", "result", "The error found exceeds the tolerance: the result cannot be a pass.");

    /// <summary>The error plus the uncertainty exceeds the tolerance: the guard band rule does not allow a pass.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException GuardBandExceeded() =>
        new("quality_instrument_guard_band_exceeded", "result", "The error plus the uncertainty exceeds the tolerance: the guard band rule does not allow a pass.");

    /// <summary>Another characteristic already uses this code.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException CharacteristicCodeExists() =>
        new("quality_spc_code_exists", "code", "Another characteristic already uses this code.");

    /// <summary>The upper specification limit must be greater than the lower one.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException SpecLimitsOrder() =>
        new("quality_spc_limits_order", "upper_spec_limit", "The upper specification limit must be greater than the lower one.");

    /// <summary>The subgroup size cannot change once samples exist.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException SubgroupLocked() =>
        new("quality_spc_subgroup_locked", "subgroup_size", "The subgroup size cannot change once samples exist.");

    /// <summary>The procedure does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException ProcedureNotFound() => new("quality_procedure_not_found", "Procedure not found.", parameters: null);

    /// <summary>The sample does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException SampleNotFound() => new("quality_sample_not_found", "Sample not found.", parameters: null);

    /// <summary>A procedure with this code already exists.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ProcedureCodeExists() =>
        new("quality_procedure_code_exists", "code", "A procedure with this code already exists.");

    /// <summary>A procedure in status the current one cannot be changed.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ProcedureNotEditable(string status) =>
        new("quality_procedure_not_editable", "status", $"A procedure in status {status} cannot be changed.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>A procedure in status the current one cannot be submitted.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ProcedureSubmitStatus(string status) =>
        new("quality_procedure_submit_status", "status", $"A procedure in status {status} cannot be submitted.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>Enter the text of the procedure before submitting it.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ProcedureTextRequired() =>
        new("quality_procedure_text_required", "description", "Enter the text of the procedure before submitting it.");

    /// <summary>A procedure in status the current one is not waiting for approval.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ProcedureNotPending(string status) =>
        new("quality_procedure_not_pending", "status", $"A procedure in status {status} is not waiting for approval.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>The author cannot approve their own procedure.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ProcedureAuthorCannotApprove() =>
        new("quality_procedure_author_cannot_approve", "approved_by", "The author cannot approve their own procedure.");

    /// <summary>Only an approved procedure can be made obsolete.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ProcedureObsoleteOnlyApproved() =>
        new("quality_procedure_obsolete_only_approved", "status", "Only an approved procedure can be made obsolete.");

    /// <summary>Only an approved procedure can be revised.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ProcedureReviseOnlyApproved() =>
        new("quality_procedure_revise_only_approved", "status", "Only an approved procedure can be revised.");

    /// <summary>The characteristic is archived.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException CharacteristicArchived() =>
        new("quality_spc_archived", "characteristic_id", "The characteristic is archived.");

    /// <summary>A sample needs exactly the subgroup size of measurements.</summary>
    /// <param name="size">The size.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException SubgroupSize(int size) =>
        new("quality_spc_subgroup_size", "measurements", string.Create(CultureInfo.InvariantCulture, $"A sample needs exactly {size} measurements."), new Dictionary<string, object?>(StringComparer.Ordinal) { ["size"] = size });
}
