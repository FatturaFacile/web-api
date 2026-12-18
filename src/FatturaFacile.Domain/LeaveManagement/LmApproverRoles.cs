// <copyright file="LmApproverRoles.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.LeaveManagement;

/// <summary>The roles a leave approval step can name.</summary>
public static class LmApproverRoles
{
    /// <summary>The owner.</summary>
    public const string Owner = "owner";

    /// <summary>An administrator.</summary>
    public const string Admin = "admin";

    /// <summary>Human resources.</summary>
    public const string Hr = "hr";

    /// <summary>Payroll.</summary>
    public const string Payroll = "payroll";

    /// <summary>A department manager.</summary>
    public const string DepartmentManager = "department_manager";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Owner, Admin, Hr, Payroll, DepartmentManager];
}
