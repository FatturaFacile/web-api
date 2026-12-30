// <copyright file="WorkflowMatrixApproverTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Workflows;

/// <summary>Who a matrix tier names.</summary>
public static class WorkflowMatrixApproverTypes
{
    /// <summary>A role.</summary>
    public const string Role = "role";

    /// <summary>A member.</summary>
    public const string User = "user";

    /// <summary>The manager of the initiator.</summary>
    public const string ReportingManager = "reporting_manager";

    /// <summary>A nested matrix approver; it names nobody, so the run stops.</summary>
    public const string MatrixApprover = "matrix_approver";

    /// <summary>Gets the values a tier accepts.</summary>
    public static IReadOnlyList<string> All { get; } = [Role, User, ReportingManager, MatrixApprover];

    /// <summary>Gets the values a fallback approver accepts.</summary>
    public static IReadOnlyList<string> Fallback { get; } = [Role, User, ReportingManager];
}
