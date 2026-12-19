// <copyright file="ShortTimeEmployeeInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The hours of an employee in a month, as sent with a short-time work claim.</summary>
/// <param name="EmployeeId">The employee.</param>
/// <param name="TargetHours">The hours the employee had to work.</param>
/// <param name="WorkedHours">The hours the employee worked.</param>
/// <param name="AbsenceHours">The hours of paid absence.</param>
/// <param name="OvertimeHours">The overtime hours.</param>
/// <param name="RegularAllowances">The allowances that are part of the regular salary.</param>
/// <param name="Consented">Whether the employee consented to the short-time work.</param>
public sealed record ShortTimeEmployeeInput(
    Guid? EmployeeId,
    decimal? TargetHours,
    decimal? WorkedHours,
    decimal? AbsenceHours,
    decimal? OvertimeHours,
    decimal? RegularAllowances,
    bool? Consented);
