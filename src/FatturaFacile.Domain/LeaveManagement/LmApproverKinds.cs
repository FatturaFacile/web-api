// <copyright file="LmApproverKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.LeaveManagement;

/// <summary>Who decides an approval step.</summary>
public static class LmApproverKinds
{
    /// <summary>The line manager of the employee.</summary>
    public const string LineManager = "line_manager";

    /// <summary>Any member with a role.</summary>
    public const string Role = "role";

    /// <summary>One named user.</summary>
    public const string User = "user";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [LineManager, Role, User];
}
