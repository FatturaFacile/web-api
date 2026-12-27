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
}
