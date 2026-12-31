// <copyright file="WorkflowTaskStates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>The state filter of the inbox.</summary>
public static class WorkflowTaskStates
{
    /// <summary>Past the due time.</summary>
    public const string Overdue = "overdue";

    /// <summary>Received through a delegation.</summary>
    public const string Delegated = "delegated";

    /// <summary>Escalated.</summary>
    public const string Escalated = "escalated";

    /// <summary>Gets all values.</summary>
    public static IReadOnlyList<string> All { get; } = [Overdue, Delegated, Escalated];
}
