// <copyright file="PreviewPayrollQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Calculates the payslip of an employee for a month without storing it.</summary>
public sealed record PreviewPayrollQuery : IQuery<PayrollSimulatedPayslipDto>
{
    /// <summary>Gets the employee.</summary>
    public Optional<Guid?> EmployeeId { get; init; }

    /// <summary>Gets a day of the month to calculate; the current month when missing.</summary>
    public Optional<DateOnly?> TargetMonth { get; init; }
}
