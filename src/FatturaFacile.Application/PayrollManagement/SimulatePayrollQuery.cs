// <copyright file="SimulatePayrollQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Calculates the payslips of the current month without storing them: of one employee or of everybody.</summary>
public sealed record SimulatePayrollQuery : IQuery<IReadOnlyList<PayrollSimulatedPayslipDto>>
{
    /// <summary>Gets the employee; every employee when missing.</summary>
    public Optional<Guid?> EmployeeId { get; init; }
}
