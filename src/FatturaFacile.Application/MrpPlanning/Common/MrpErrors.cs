// <copyright file="MrpErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.MrpPlanning.Common;

/// <summary>The refusals of the MRP module.</summary>
public static class MrpErrors
{
    /// <summary>The run does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException RunNotFound() => new("mrp_run_not_found", "MRP run not found.", parameters: null);

    /// <summary>No run has completed yet.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException NoCompletedRun() => new("mrp_no_completed_run", "There is no completed MRP run yet.", parameters: null);

    /// <summary>A proposal does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException ProposalNotFound() => new("mrp_proposal_not_found", "One or more proposals were not found.", parameters: null);

    /// <summary>The schedule block does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException BlockNotFound() => new("mrp_block_not_found", "Schedule block not found.", parameters: null);

    /// <summary>Only a completed run can be leveled.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException RunNotCompleted() => new("mrp_run_not_completed", "Only a completed run can be leveled.");

    /// <summary>The block belongs to a released or dismissed proposal.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException BlockClosed() => new("mrp_block_closed", "Only blocks of proposed or firm proposals can be rescheduled.");

    /// <summary>The target is not an alternative work center.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException NotAlternative() => new("mrp_work_center_not_alternative", "The work centre is not an alternative of the routing work centre.");

    /// <summary>The proposal cannot take the action.</summary>
    /// <param name="action">The action.</param>
    /// <param name="status">The proposal status.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException ActionNotAllowed(string action, string status) => new(
        "mrp_action_not_allowed",
        $"A {status} proposal cannot take the action {action}.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["action"] = action, ["status"] = status });

    /// <summary>Purchase proposals need the requesting user.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException RequesterRequired() => new("mrp_requester_required", "Releasing purchase proposals needs the requesting user.");
}
