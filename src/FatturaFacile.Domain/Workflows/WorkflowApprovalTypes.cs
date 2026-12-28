// <copyright file="WorkflowApprovalTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Workflows;

/// <summary>The voting rules of an approval node.</summary>
public static class WorkflowApprovalTypes
{
    /// <summary>One approval is enough.</summary>
    public const string OneApprover = "single";

    /// <summary>Every approver.</summary>
    public const string AndParallel = "and_parallel";

    /// <summary>Any approver.</summary>
    public const string OrParallel = "or_parallel";

    /// <summary>More than half.</summary>
    public const string Majority = "majority";

    /// <summary>A qualified majority.</summary>
    public const string Supermajority = "supermajority";

    /// <summary>All, without exception.</summary>
    public const string Unanimous = "unanimous";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [OneApprover, AndParallel, OrParallel, Majority, Supermajority, Unanimous];
}
