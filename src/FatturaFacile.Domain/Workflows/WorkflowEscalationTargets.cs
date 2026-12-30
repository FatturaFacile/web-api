// <copyright file="WorkflowEscalationTargets.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Workflows;

/// <summary>Who a step is escalated to.</summary>
public static class WorkflowEscalationTargets
{
    /// <summary>The manager of the current assignee, or of the initiator for a role step.</summary>
    public const string ReportingManager = "reporting_manager";

    /// <summary>The members of a role.</summary>
    public const string SpecificRole = "specific_role";

    /// <summary>One member.</summary>
    public const string SpecificUser = "specific_user";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [ReportingManager, SpecificRole, SpecificUser];
}
