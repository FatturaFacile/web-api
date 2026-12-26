// <copyright file="WorkflowDecisionTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Workflows;

/// <summary>The decisions an approver can record.</summary>
public static class WorkflowDecisionTypes
{
    /// <summary>Approve the step.</summary>
    public const string Approved = "approved";

    /// <summary>Reject the step.</summary>
    public const string Rejected = "rejected";

    /// <summary>Do not take part in the vote.</summary>
    public const string Abstained = "abstained";

    /// <summary>Send the request back to its initiator.</summary>
    public const string RequestChanges = "request_changes";

    /// <summary>Hand the step over to another member.</summary>
    public const string Reassign = "reassign";

    /// <summary>Gets all canonical values.</summary>
    public static IReadOnlyList<string> All { get; } = [Approved, Rejected, Abstained, RequestChanges, Reassign];
}
