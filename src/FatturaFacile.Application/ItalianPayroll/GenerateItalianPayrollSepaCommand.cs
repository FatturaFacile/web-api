// <copyright file="GenerateItalianPayrollSepaCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Writes the SEPA credit transfer file (pain.001) that pays the net salaries of a month.</summary>
public sealed record GenerateItalianPayrollSepaCommand : ICommand<LedgerExportFile>
{
    /// <summary>Gets the period.</summary>
    public Guid PeriodId { get; init; }

    /// <summary>Gets the name of the company that pays.</summary>
    public string? DebtorName { get; init; }

    /// <summary>Gets the IBAN of the account that pays.</summary>
    public string? DebtorIban { get; init; }

    /// <summary>Gets the BIC of the bank of the account that pays (checked, not written to the file).</summary>
    public string? DebtorBic { get; init; }

    /// <summary>Gets the day the transfers are executed.</summary>
    public DateOnly? ExecutionDate { get; init; }
}
