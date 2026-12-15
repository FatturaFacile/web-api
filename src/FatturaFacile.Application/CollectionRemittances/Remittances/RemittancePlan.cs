// <copyright file="RemittancePlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.CollectionRemittances;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>A remittance computed and not yet written.</summary>
public sealed record RemittancePlan
{
    /// <summary>Gets the country of the company.</summary>
    public required string Country { get; init; }

    /// <summary>Gets the legal name of the company.</summary>
    public required string CompanyName { get; init; }

    /// <summary>Gets the bank account.</summary>
    public required BankAccount Account { get; init; }

    /// <summary>Gets the accounting mode.</summary>
    public required string AccountingMode { get; init; }

    /// <summary>Gets the receivables.</summary>
    public required IReadOnlyList<PlannedEntry> Entries { get; init; }

    /// <summary>Gets the credit line drawn.</summary>
    public BankCreditLine? CreditLine { get; init; }

    /// <summary>Gets the total.</summary>
    public required decimal TotalAmount { get; init; }

    /// <summary>Gets the advance percentage.</summary>
    public required decimal AdvancePercentage { get; init; }

    /// <summary>Gets the advance.</summary>
    public required decimal AdvanceAmount { get; init; }

    /// <summary>Gets the estimated interest.</summary>
    public required decimal Interest { get; init; }

    /// <summary>Gets the commission.</summary>
    public required decimal Commission { get; init; }

    /// <summary>Gets what the receivables miss, by installment.</summary>
    public required IReadOnlyDictionary<string, IReadOnlyList<string>> Errors { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency => Account.Currency;
}
