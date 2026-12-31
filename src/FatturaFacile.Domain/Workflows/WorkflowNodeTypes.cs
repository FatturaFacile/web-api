// <copyright file="WorkflowNodeTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Workflows;

/// <summary>The kinds of node of a workflow graph.</summary>
public static class WorkflowNodeTypes
{
    /// <summary>The single entry point.</summary>
    public const string Start = "start";

    /// <summary>A step somebody decides.</summary>
    public const string Approval = "approval";

    /// <summary>A branch on the data of the document.</summary>
    public const string Condition = "condition";

    /// <summary>Accepted spelling of a condition node.</summary>
    public const string Conditional = "conditional";

    /// <summary>Opens parallel branches.</summary>
    public const string ParallelSplit = "parallel_split";

    /// <summary>Waits for the parallel branches.</summary>
    public const string ParallelJoin = "parallel_join";

    /// <summary>Informs somebody.</summary>
    public const string Notification = "notification";

    /// <summary>An exit point.</summary>
    public const string End = "end";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Start, Approval, Condition, Conditional, ParallelSplit, ParallelJoin, Notification, End];
}
