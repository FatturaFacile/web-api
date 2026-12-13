// <copyright file="ListEligibleRemittanceInstallmentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollectionRemittances.Eligible;

/// <summary>Lists the open receivables, validated for a remittance type when a type and an account are given.</summary>
public sealed record ListEligibleRemittanceInstallmentsQuery : IQuery<IReadOnlyList<EligibleRemittanceInstallmentDto>>
{
    /// <summary>Gets the remittance type to validate for.</summary>
    public string? BatchType { get; init; }

    /// <summary>Gets the bank account.</summary>
    public string? BankAccountId { get; init; }

    /// <summary>Gets the first due date (yyyy-MM-dd).</summary>
    public string? DueFrom { get; init; }

    /// <summary>Gets the last due date (yyyy-MM-dd).</summary>
    public string? DueTo { get; init; }

    /// <summary>Gets the payment method of the invoices.</summary>
    public string? PaymentMethod { get; init; }

    /// <summary>Gets the customer.</summary>
    public string? CustomerId { get; init; }

    /// <summary>Gets the currency; the currency of the account by default.</summary>
    public string? Currency { get; init; }
}
