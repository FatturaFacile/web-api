// <copyright file="OpenMyPayslipCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Opens a payslip or an annual certification of the employee of the caller and records who opened it.</summary>
public sealed record OpenMyPayslipCommand : ICommand<LedgerExportFile>, ITransactionalRequest
{
    /// <summary>Gets the distribution.</summary>
    public Guid DistributionId { get; init; }

    /// <summary>Gets the kind of document ("cedolino" or "cu").</summary>
    public string? DocumentKind { get; init; }

    /// <summary>Gets a value indicating whether the employee confirmed with a biometric check.</summary>
    public bool? BiometricConfirmed { get; init; }

    /// <summary>Gets the address of the caller.</summary>
    public string? IpAddress { get; init; }

    /// <summary>Gets the user agent of the caller.</summary>
    public string? UserAgent { get; init; }
}
