// <copyright file="WorkflowErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows;

/// <summary>The refusals of the workflow endpoints.</summary>
public static class WorkflowErrors
{
    /// <summary>The definition does not exist in the company.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException DefinitionNotFound() => new("workflow_definition_not_found", "The workflow definition does not exist.", parameters: null);

    /// <summary>The node does not belong to the definition.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException NodeNotFound() => new("workflow_node_not_found", "The workflow node does not exist.", parameters: null);

    /// <summary>The transition does not belong to the definition.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException TransitionNotFound() => new("workflow_transition_not_found", "The workflow transition does not exist.", parameters: null);

    /// <summary>The definition changed since the caller read it.</summary>
    /// <returns>The exception (409).</returns>
    public static ConflictException StaleDefinition() => new("workflow_definition_stale", "The workflow definition was changed by someone else. Reload it and try again.");

    /// <summary>The graph of a definition that is not a draft cannot change.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException GraphLocked() =>
        new("workflow_definition_graph_locked", "definition", "Only a draft definition can change its nodes and transitions. Create a new version.");

    /// <summary>Only a published definition can be activated.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException PublishToActivate() =>
        new("workflow_definition_publish_to_activate", "is_active", "Publish the definition to activate it.");

    /// <summary>The code of a definition is fixed.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException CodeImmutable() =>
        new("workflow_definition_code_immutable", "code", "The code of a definition cannot be changed.");

    /// <summary>An instance that does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException InstanceNotFound() => new("workflow_instance_not_found", "The workflow instance does not exist.", parameters: null);

    /// <summary>A step that does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException StepNotFound() => new("workflow_step_not_found", "The approval step does not exist.", parameters: null);

    /// <summary>An instance the caller cannot see or change.</summary>
    /// <returns>The error.</returns>
    public static ForbiddenAccessException InstanceForbidden() => new("workflow_instance_forbidden", "You cannot see or change this approval.");

    /// <summary>A subject type the caller cannot read.</summary>
    /// <returns>The error.</returns>
    public static ForbiddenAccessException SubjectForbidden() => new("workflow_subject_forbidden", "You cannot put this kind of document under approval.");

    /// <summary>A decision by someone else than the assignee.</summary>
    /// <returns>The error.</returns>
    public static ForbiddenAccessException StepNotAssigned() => new("workflow_step_not_assigned", "This approval step is not assigned to you.");

    /// <summary>A decision on the own request.</summary>
    /// <returns>The error.</returns>
    public static ForbiddenAccessException SelfApproval() => new("workflow_self_approval", "You cannot decide on your own request.");

    /// <summary>A change of a closed instance.</summary>
    /// <returns>The error.</returns>
    public static ConflictException InstanceClosed() => new("workflow_instance_closed", "The approval is already closed.");

    /// <summary>A second approval of a pending document.</summary>
    /// <returns>The error.</returns>
    public static ConflictException AlreadyRunning() => new("workflow_instance_already_running", "This document is already waiting for an approval.");

    /// <summary>A second vote of the same member on a node.</summary>
    /// <returns>The error.</returns>
    public static ConflictException DuplicateVote() => new("workflow_duplicate_vote", "You have already voted on this approval step.");

    /// <summary>A document that does not exist.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException SubjectMissing() => new("workflow_subject_not_found", "approvable_id", "The document does not exist.");

    /// <summary>A definition for another subject type.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException SubjectMismatch() => new("workflow_subject_type_mismatch", "approvable_type", "The workflow applies to another kind of document.");

    /// <summary>A code without an active published version.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException DefinitionUnavailable() => new("workflow_definition_unavailable", "workflow_code", "No published and active workflow has this code.");

    /// <summary>A hand-over to a member who cannot take the step.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ReassignmentInvalid() => new("workflow_reassignment_invalid", "reassign_to_user_id", "The step cannot be handed to this member.");

    /// <summary>An abstention in a sequential approval.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException AbstentionNotAllowed() => new("workflow_abstention_not_allowed", "decision", "A sequential approval does not allow abstentions.");

    /// <summary>A cancellation by an administrator without a reason.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException CancelReasonRequired() => new("workflow_cancel_reason_required", "reason", "Give a reason for cancelling a request of another member.");

    /// <summary>Deleting a definition with pending instances.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException PendingInstances() => new("workflow_definition_has_pending_instances", "definition", "The definition has approvals in progress and cannot be deleted.");

    /// <summary>A start that no approver or transition can serve.</summary>
    /// <param name="reason">Why the engine stopped.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException CannotStart(string reason) =>
        new(
            "workflow_cannot_start",
            "workflow_code",
            "The workflow cannot be started for this document.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["reason"] = reason });

    /// <summary>An approval matrix that does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException MatrixNotFound() => new("workflow_matrix_not_found", "The approval matrix does not exist.", parameters: null);

    /// <summary>A code used by another matrix.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException MatrixCodeTaken() => new("workflow_matrix_code_taken", "code", "Another approval matrix has this code.");

    /// <summary>A delegation the caller did not give.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException DelegationNotFound() => new("workflow_delegation_not_found", "The delegation does not exist.", parameters: null);

    /// <summary>A delegation to the caller.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException DelegationToSelf() => new("workflow_delegation_self", "delegate_user_id", "You cannot delegate to yourself.");

    /// <summary>A delegation back to someone who delegates to the caller.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException CircularDelegation() =>
        new("workflow_delegation_circular", "delegate_user_id", "This member already delegates to you.");

    /// <summary>A delegation closing a longer loop.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException DelegationCycle() => new("workflow_delegation_cycle", "delegate_user_id", "The delegation would close a loop.");

    /// <summary>Two delegations of the same period and scope.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException DelegationOverlap() =>
        new("workflow_delegation_overlap", "starts_at", "You already delegate this scope in this period.");

    /// <summary>An escalation rule that does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException EscalationRuleNotFound() =>
        new("workflow_escalation_rule_not_found", "The escalation rule does not exist.", parameters: null);

    /// <summary>A rule that a node still uses.</summary>
    /// <returns>The error.</returns>
    public static ConflictException EscalationRuleInUse() => new("workflow_escalation_rule_in_use", "A workflow node still uses this escalation rule.");

    /// <summary>A calendar that does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException CalendarNotFound() => new("workflow_calendar_not_found", "The business calendar does not exist.", parameters: null);

    /// <summary>A holiday that does not belong to the calendar.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException HolidayNotFound() => new("workflow_holiday_not_found", "The holiday does not exist.", parameters: null);

    /// <summary>An unknown approval link.</summary>
    /// <returns>The error (410).</returns>
    public static GoneException LinkInvalid() => new("workflow_link_invalid", "The approval link is not valid.");

    /// <summary>A consumed approval link.</summary>
    /// <returns>The error (410).</returns>
    public static GoneException LinkUsed() => new("workflow_link_used", "The approval link was already used.");

    /// <summary>An expired approval link.</summary>
    /// <returns>The error (410).</returns>
    public static GoneException LinkExpired() => new("workflow_link_expired", "The approval link has expired.");

    /// <summary>A link of another member than the one signed in.</summary>
    /// <returns>The error (403).</returns>
    public static ForbiddenAccessException LinkOfAnotherUser() =>
        new("workflow_link_wrong_user", "The approval link was issued to another user.");

    /// <summary>A link asked for another decision than the one it carries.</summary>
    /// <returns>The error (403).</returns>
    public static ForbiddenAccessException LinkWrongAction() =>
        new("workflow_link_wrong_action", "The approval link was issued for another decision.");

    /// <summary>A large amount without the approver signed in.</summary>
    /// <returns>The error (403).</returns>
    public static ForbiddenAccessException ReauthRequired() => new("workflow_reauth_required", "Sign in again to approve this amount.");

    /// <summary>A wrong or missing password or code.</summary>
    /// <returns>The error (403).</returns>
    public static ForbiddenAccessException ReauthFailed() => new("workflow_reauth_failed", "The password or verification code is wrong.");

    /// <summary>The SLA report is for owners and administrators.</summary>
    /// <returns>The error (403).</returns>
    public static ForbiddenAccessException SlaForbidden() => new("workflow_sla_forbidden", "Only owners and administrators read the SLA report.");

    /// <summary>A decision on a step that was already decided.</summary>
    /// <param name="last">The latest decision, when there is one.</param>
    /// <returns>The error.</returns>
    public static ConflictException StepDecided(WorkflowApprovalDecision? last) =>
        new(
            "workflow_step_already_decided",
            "The approval step was already decided.",
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["decision"] = last?.Decision,
                ["decided_by"] = last?.UserId,
                ["decided_at"] = last?.DecidedAt,
            });
}
