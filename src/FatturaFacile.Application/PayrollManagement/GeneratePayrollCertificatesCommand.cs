// <copyright file="GeneratePayrollCertificatesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Generates the salary certificates of a year from the closed payroll runs, replacing the ones of the year.</summary>
public sealed record GeneratePayrollCertificatesCommand : ICommand<PayrollCertificatesGeneratedDto>, ITransactionalRequest
{
    /// <summary>Gets the calendar year.</summary>
    public Optional<int?> Year { get; init; }
}
