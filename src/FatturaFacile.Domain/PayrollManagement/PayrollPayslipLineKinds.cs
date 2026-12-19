// <copyright file="PayrollPayslipLineKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>The kinds of line of a payslip.</summary>
public static class PayrollPayslipLineKinds
{
    /// <summary>A payment to the employee.</summary>
    public const string Earning = "earning";

    /// <summary>A deduction from the pay of the employee.</summary>
    public const string Deduction = "deduction";

    /// <summary>A contribution paid by the employer.</summary>
    public const string Employer = "employer";

    /// <summary>A figure that is shown without changing the pay.</summary>
    public const string Info = "info";

    /// <summary>Gets every kind.</summary>
    public static IReadOnlyList<string> All { get; } = [Earning, Deduction, Employer, Info];
}
