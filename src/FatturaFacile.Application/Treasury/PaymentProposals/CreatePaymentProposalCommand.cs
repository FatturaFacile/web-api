// <copyright file="CreatePaymentProposalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.PaymentProposals;

/// <summary>
/// Prepares a payment proposal ("POST /api/v1/treasury/payment-proposals"): the open supplier invoices that fall due by "due_until" (or
/// whose early payment discount is open on the execution day) in the currency of the bank account.
/// </summary>
public sealed record CreatePaymentProposalCommand : ICommand<PaymentProposalResult>, ITransactionalRequest
{
    /// <summary>Gets the bank account the payments leave.</summary>
    public Optional<Guid?> BankAccountId { get; init; }

    /// <summary>Gets the day the bank executes the payments, not before today.</summary>
    public Optional<DateOnly?> ExecutionDate { get; init; }

    /// <summary>Gets the last due date the proposal covers.</summary>
    public Optional<DateOnly?> DueUntil { get; init; }

    /// <summary>Gets a value indicating whether the invoices with an open early payment discount are proposed; true when not sent.</summary>
    public Optional<bool?> IncludeDiscounts { get; init; }

    /// <summary>Gets the payment file format: sepa_pain_001_it or iso_pain_001_ch.</summary>
    public Optional<string?> Format { get; init; }

    /// <summary>Gets the suppliers to keep (at most 500), as sent; every supplier when not sent.</summary>
    public Optional<IReadOnlyList<string>?> SupplierIds { get; init; }
}
