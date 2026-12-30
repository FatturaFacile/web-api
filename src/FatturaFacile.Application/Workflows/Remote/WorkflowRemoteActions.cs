// <copyright file="WorkflowRemoteActions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Remote;

/// <summary>The decisions an approval link can carry.</summary>
public static class WorkflowRemoteActions
{
    /// <summary>Approve.</summary>
    public const string Approve = "approve";

    /// <summary>Reject.</summary>
    public const string Reject = "reject";

    /// <summary>Gets every action.</summary>
    public static IReadOnlyList<string> All { get; } = [Approve, Reject];
}
