// <copyright file="PayslipDeliveryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The hand over of a payslip to an employee.</summary>
public sealed record PayslipDeliveryDto
{
    /// <summary>The payslip is recorded as delivered to the work e-mail address of the employee.</summary>
    public const string Recorded = "recorded";

    /// <summary>The employee has no work e-mail address.</summary>
    public const string NoEmail = "no_email";

    /// <summary>Gets the payslip.</summary>
    public Guid PayslipId { get; init; }

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the name of the employee.</summary>
    public string EmployeeName { get; init; } = string.Empty;

    /// <summary>Gets the e-mail address the payslip is for.</summary>
    public string? Email { get; init; }

    /// <summary>Gets the outcome: <see cref="Recorded"/> or <see cref="NoEmail"/>.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the token of the link the employee opens the payslip with (only when the payslip was recorded as delivered).</summary>
    public string? PortalToken { get; init; }
}
