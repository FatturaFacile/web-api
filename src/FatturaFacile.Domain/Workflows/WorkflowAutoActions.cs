// <copyright file="WorkflowAutoActions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Workflows;

/// <summary>What an escalation rule decides by itself at the time limit.</summary>
public static class WorkflowAutoActions
{
    /// <summary>Nothing: the step times out.</summary>
    public const string Nothing = "none";

    /// <summary>The step is approved.</summary>
    public const string Approve = "auto_approve";

    /// <summary>The step is rejected.</summary>
    public const string Reject = "auto_reject";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Nothing, Approve, Reject];
}
