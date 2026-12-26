// <copyright file="WorkflowActionTriggers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Workflows;

/// <summary>The outcomes that make a transition run.</summary>
public static class WorkflowActionTriggers
{
    /// <summary>The instance starts.</summary>
    public const string Start = "start";

    /// <summary>The step was approved.</summary>
    public const string Approved = "approved";

    /// <summary>The step was rejected.</summary>
    public const string Rejected = "rejected";

    /// <summary>The step expired.</summary>
    public const string Timeout = "timeout";

    /// <summary>The condition holds.</summary>
    public const string ConditionTrue = "condition_true";

    /// <summary>The condition does not hold.</summary>
    public const string ConditionFalse = "condition_false";

    /// <summary>Every outcome.</summary>
    public const string Any = "*";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Start, Approved, Rejected, Timeout, ConditionTrue, ConditionFalse, Any];
}
