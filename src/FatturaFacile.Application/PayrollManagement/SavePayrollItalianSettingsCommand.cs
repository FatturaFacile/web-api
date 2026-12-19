// <copyright file="SavePayrollItalianSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Changes the Italian payroll settings of the company; the fields that are absent stay as they are.</summary>
public sealed record SavePayrollItalianSettingsCommand : ICommand<PayrollItalianSettingsDto>, ITransactionalRequest
{
    /// <summary>Gets the INPS company number.</summary>
    public Optional<string?> InpsCompanyNumber { get; init; }

    /// <summary>Gets the INPS office code.</summary>
    public Optional<string?> InpsOfficeCode { get; init; }

    /// <summary>Gets the INAIL code.</summary>
    public Optional<string?> InailCode { get; init; }

    /// <summary>Gets the INPS rate of the employee.</summary>
    public Optional<decimal?> EmployeeInpsRatePercent { get; init; }

    /// <summary>Gets the INPS rate of the employer.</summary>
    public Optional<decimal?> EmployerInpsRatePercent { get; init; }
}
