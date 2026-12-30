// <copyright file="GovernanceErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Governance;

/// <summary>The refusals of the governance endpoints.</summary>
public static class GovernanceErrors
{
    /// <summary>The member may not do this.</summary>
    /// <returns>The exception (403).</returns>
    public static ForbiddenAccessException Forbidden() => new("governance_forbidden", "Your role does not allow this governance operation.");

    /// <summary>The risk does not exist for the company.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException RiskNotFound() => new("governance_risk_not_found", "Risk not found.", parameters: null);

    /// <summary>The control does not exist for the company.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException ControlNotFound() => new("governance_control_not_found", "Control not found.", parameters: null);

    /// <summary>The audit plan does not exist for the company.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException AuditPlanNotFound() => new("governance_audit_plan_not_found", "Audit plan not found.", parameters: null);

    /// <summary>The obligation does not exist for the company.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException ObligationNotFound() => new("governance_obligation_not_found", "Obligation not found.", parameters: null);

    /// <summary>A closed plan cannot change.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException PlanClosed() => new("governance_plan_closed", "status", "The audit plan is closed.");

    /// <summary>The year of a plan with audits cannot change.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException PlanYearLocked() => new("governance_plan_year_locked", "year", "The year of a plan with audits cannot change.");

    /// <summary>The year already has a plan.</summary>
    /// <param name="year">The year.</param>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException PlanYearTaken(int year) => new(
        "governance_plan_year_taken",
        "year",
        "There is already an audit plan for " + year.ToString(CultureInfo.InvariantCulture) + ".",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["year"] = year });

    /// <summary>A plan is approved only with an audit.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException PlanNeedsAudit() => new("governance_plan_audit_required", "status", "A plan is approved only with at least one audit.");

    /// <summary>A plan is closed only when every audit is finished.</summary>
    /// <param name="codes">The unfinished audits.</param>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException PlanAuditsUnfinished(IEnumerable<string> codes)
    {
        var list = string.Join(", ", codes);
        return new(
            "governance_plan_audits_unfinished",
            "status",
            $"Close or cancel these audits first: {list}.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["codes"] = list });
    }

    /// <summary>Only an open obligation can change.</summary>
    /// <param name="status">The status of the obligation.</param>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException ObligationLocked(string status) => new(
        "governance_obligation_locked",
        "status",
        $"The obligation is {status} and cannot change.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>Only an open obligation can be completed.</summary>
    /// <param name="status">The status of the obligation.</param>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException ObligationNotOpen(string status) => new(
        "governance_obligation_not_open",
        "status",
        $"The obligation is {status}: only an open obligation is completed.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>The evidence document of an obligation does not exist.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException UnknownEvidenceDocument() =>
        new("governance_unknown_evidence", "evidence_document_id", "An evidence document does not exist in this company.");

    /// <summary>The target status does not exist.</summary>
    /// <param name="status">The requested status.</param>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException UnknownStatus(string status) => new(
        "governance_unknown_status",
        "status",
        "Unknown status " + status + ".",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>The target status cannot be reached from the current one.</summary>
    /// <param name="from">The current status.</param>
    /// <param name="to">The requested status.</param>
    /// <param name="allowed">The reachable statuses.</param>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException StatusNotAllowed(string from, string to, IEnumerable<string> allowed)
    {
        var list = string.Join(" / ", allowed);
        return new(
            "governance_status_not_allowed",
            "status",
            $"The status cannot change from {from} to {to}: allowed {list}.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = from, ["to"] = to, ["allowed"] = list });
    }

    /// <summary>A closed risk cannot change.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException RiskClosed() => new("governance_risk_closed", "status", "The risk is closed: reopen it to change it.");

    /// <summary>A risk is assessed only with an owner.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException OwnerRequired() => new("governance_risk_owner_required", "owner_id", "A risk needs an owner before it is assessed.");

    /// <summary>A treatment needs an active control.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException ActiveControlRequired() =>
        new("governance_risk_active_control_required", "status", "A risk goes into treatment only when an active control mitigates it: link a control first.");

    /// <summary>An acceptance needs a justification.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException AcceptanceNotesRequired() =>
        new("governance_risk_acceptance_notes_required", "notes", "Accepting a risk needs the justification in the notes.");

    /// <summary>The residual score is above the inherent one.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException ResidualExceedsInherent() =>
        new("governance_risk_residual_exceeds_inherent", "residual_likelihood", "The residual likelihood and impact cannot exceed the inherent ones.");

    /// <summary>An open finding refers to the risk.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException OpenFindings() =>
        new("governance_risk_open_findings", "risk_id", "An open finding refers to this risk: close or reassign the finding first.");

    /// <summary>Only an active control is tested.</summary>
    /// <param name="status">The status of the control.</param>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException TestNeedsActiveControl(string status) => new(
        "governance_control_test_needs_active",
        "control_id",
        $"The control is {status}: only an active control is tested.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>The owner is not a member of the company.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException UnknownOwner() => new("governance_unknown_owner", "owner_id", "The owner is not an active member of the company.");

    /// <summary>A linked control does not exist.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException UnknownControl() => new("governance_unknown_control", "control_ids", "A control does not exist in this company.");

    /// <summary>An evidence document does not exist.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException UnknownEvidence() =>
        new("governance_unknown_evidence", "evidence_document_ids", "An evidence document does not exist in this company.");

    /// <summary>The audit does not exist for the company.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException AuditNotFound() => new("governance_audit_not_found", "Audit not found.", parameters: null);

    /// <summary>The finding does not exist for the company.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException FindingNotFound() => new("governance_finding_not_found", "Finding not found.", parameters: null);

    /// <summary>The action does not exist for the company.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException ActionNotFound() => new("governance_action_not_found", "Action not found.", parameters: null);

    /// <summary>The plan of an audit does not exist.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException UnknownAuditPlan() =>
        new("governance_unknown_audit_plan", "audit_plan_id", "The audit plan does not exist in this company.");

    /// <summary>A closed plan takes no audits.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException AuditPlanTakesNoAudits() =>
        new("governance_plan_closed", "audit_plan_id", "The audit plan is closed.");

    /// <summary>The audit of a finding does not exist.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException UnknownAudit() =>
        new("governance_unknown_audit", "audit_id", "The audit does not exist in this company.");

    /// <summary>The control of a finding does not exist.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException UnknownFindingControl() =>
        new("governance_unknown_control", "control_id", "A control does not exist in this company.");

    /// <summary>The risk of a finding does not exist.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException UnknownRisk() =>
        new("governance_unknown_risk", "risk_id", "The risk does not exist in this company.");

    /// <summary>The dates of an audit are inverted.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException AuditDatesInverted() =>
        new("governance_audit_dates_inverted", "planned_end", "The planned end is before the planned start.");

    /// <summary>A closure needs a conclusion.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException AuditConclusionRequired() =>
        new("governance_audit_conclusion_required", "notes", "An audit is closed with a conclusion.");

    /// <summary>A cancellation needs a reason.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException AuditCancellationReasonRequired() =>
        new("governance_audit_cancellation_reason_required", "notes", "Cancelling an audit needs the reason in the notes.");

    /// <summary>Remediation needs an action.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException FindingActionRequired() =>
        new("governance_finding_action_required", "status", "A finding goes into remediation only with a live action.");

    /// <summary>Reopening needs no live action.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException FindingLiveActions() =>
        new("governance_finding_live_actions", "status", "Cancel or verify the live actions before reopening the finding.");

    /// <summary>An acceptance needs a reason.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException FindingAcceptanceReasonRequired() =>
        new("governance_finding_acceptance_reason_required", "notes", "Accepting the risk needs the reason in the notes.");

    /// <summary>A closure needs notes.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException FindingClosureNotesRequired() =>
        new("governance_finding_closure_notes_required", "notes", "Closing a finding needs the closure notes.");

    /// <summary>The due date is in the past.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException ActionDueDatePast() =>
        new("governance_action_due_date_past", "due_date", "The due date cannot be in the past.");

    /// <summary>A rejection needs a reason.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException ActionRejectionNotesRequired() =>
        new("governance_action_rejection_notes_required", "notes", "Sending an action back needs the reason in the notes.");

    /// <summary>A cancellation needs a reason.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException ActionCancellationNotesRequired() =>
        new("governance_action_cancellation_notes_required", "notes", "Cancelling an action needs the reason in the notes.");

    /// <summary>The verification must be independent.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException ActionSegregationOfDuties() =>
        new("governance_action_segregation_of_duties", "status", "The person who completed an action cannot verify it.");

    /// <summary>A closed or cancelled audit cannot change.</summary>
    /// <param name="status">The current status.</param>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException AuditLocked(string status) => new(
        "governance_audit_locked",
        "status",
        $"The audit is {status} and cannot change.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>A started audit changes only its team and conclusion.</summary>
    /// <param name="status">The current status.</param>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException AuditOnlyTeamAndConclusion(string status) => new(
        "governance_audit_only_team_and_conclusion",
        "status",
        $"The audit is {status}: only the team and the conclusion can change.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>An audit starts only under an approved plan.</summary>
    /// <param name="status">The current status.</param>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException AuditPlanNotApproved(string status) => new(
        "governance_audit_plan_not_approved",
        "status",
        $"The audit plan is {status}: an audit starts only under an approved plan.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>Findings are raised during the fieldwork.</summary>
    /// <param name="status">The current status.</param>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException FindingAuditNotInFieldwork(string status) => new(
        "governance_finding_audit_not_in_fieldwork",
        "audit_id",
        $"The audit is {status}: findings are raised during fieldwork or reporting.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>A closed or accepted finding cannot change.</summary>
    /// <param name="status">The current status.</param>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException FindingLocked(string status) => new(
        "governance_finding_locked",
        "status",
        $"The finding is {status} and cannot change.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>A closed or accepted finding takes no actions.</summary>
    /// <param name="status">The current status.</param>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException ActionFindingClosed(string status) => new(
        "governance_action_finding_closed",
        "finding_id",
        $"The finding is {status}: no action can be added.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>Only an action still to be carried out changes.</summary>
    /// <param name="status">The current status.</param>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException ActionLocked(string status) => new(
        "governance_action_locked",
        "status",
        $"The action is {status} and cannot change.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>An audit starts in the year of its plan.</summary>
    /// <param name="year">The year of the plan.</param>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException AuditOutsidePlanYear(int year) => new(
        "governance_audit_outside_plan_year",
        "planned_start",
        "The audit must start in " + year.ToString(CultureInfo.InvariantCulture) + ", the year of the plan.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["year"] = year });

    /// <summary>A member named in a record is not an active member of the company.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException UnknownMember(string field) =>
        new("governance_unknown_member", field, "The person is not an active member of the company.");

    /// <summary>An audit closes with no untreated serious finding.</summary>
    /// <param name="codes">The codes holding it back.</param>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException AuditUntreatedFindings(IEnumerable<string> codes)
    {
        var list = string.Join(", ", codes);
        return new(
            "governance_audit_untreated_findings",
            "status",
            $"Treat these high or critical findings first: {list}.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["codes"] = list.Length == 0 ? "-" : list });
    }

    /// <summary>A finding resolves when every action is verified.</summary>
    /// <param name="codes">The codes holding it back.</param>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException FindingActionsUnverified(IEnumerable<string> codes)
    {
        var list = string.Join(", ", codes);
        return new(
            "governance_finding_actions_unverified",
            "status",
            $"Every action must be verified first: {list}.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["codes"] = list.Length == 0 ? "-" : list });
    }

    /// <summary>The due date is later than the term of the severity of the finding.</summary>
    /// <param name="severity">The severity.</param>
    /// <param name="days">The term in days.</param>
    /// <param name="limit">The last allowed date.</param>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException ActionTermTooLong(string severity, int days, DateOnly limit)
    {
        var date = limit.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        return new(
            "governance_action_term_too_long",
            "due_date",
            string.Create(CultureInfo.InvariantCulture, $"A {severity} finding allows {days} days: the due date cannot be after {date}."),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["severity"] = severity, ["days"] = days, ["limit"] = date });
    }

    /// <summary>The rule does not exist for the company.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException SodRuleNotFound() => new("governance_sod_rule_not_found", "Segregation of duties rule not found.", parameters: null);

    /// <summary>The exception does not exist for the company.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException SodExceptionNotFound() => new("governance_sod_exception_not_found", "Exception not found.", parameters: null);

    /// <summary>The kind of document does not exist.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException SodUnknownDocument() => new("governance_sod_unknown_document", "Unknown kind of document.", parameters: null);

    /// <summary>The code is used already.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException SodCodeTaken() => new("governance_sod_code_taken", "code", "The code has already been taken.");

    /// <summary>The rule of an exception does not exist.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException SodUnknownRule() => new("governance_sod_unknown_rule", "rule_id", "The rule does not exist in this company.");

    /// <summary>Nobody approves an own exception.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException SodSelfApproval() => new("governance_sod_self_approval", "user_id", "The approver of an exception cannot be the member it is granted to.");

    /// <summary>The expiry is not within one year.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException SodExpiryOutOfRange() => new("governance_sod_expiry_out_of_range", "expires_at", "The expiry must be after today and within one year.");

    /// <summary>The exception is revoked already.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException SodExceptionRevoked() => new("governance_sod_exception_revoked", "status", "The exception is revoked already.");

    /// <summary>An assignment breaks a blocking rule that no exception covers.</summary>
    /// <param name="codes">The broken rules.</param>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException SodConflict(IEnumerable<string> codes)
    {
        var list = string.Join(", ", codes);
        return new(
            "governance_sod_conflict",
            "permissions",
            $"The assignment conflicts with segregation of duties rule {list}.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["codes"] = list });
    }

    /// <summary>The same person prepared and approves a segregated document.</summary>
    /// <param name="documentType">The kind of document.</param>
    /// <returns>The exception (403).</returns>
    public static ForbiddenAccessException SodDocumentConflict(string documentType) =>
        new("governance_sod_document_conflict_" + documentType, "Segregation of duties: the person who prepared the document cannot also approve or release it.");
}
