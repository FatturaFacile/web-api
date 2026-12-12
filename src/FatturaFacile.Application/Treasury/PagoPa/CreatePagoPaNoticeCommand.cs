// <copyright file="CreatePagoPaNoticeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.PagoPa;

/// <summary>
/// Issues a pagoPA notice for a receivable, with a fresh IUV and the notice code derived from it. Every field is optional on the wire so
/// the validator can answer like the Laravel form request.
/// </summary>
public sealed record CreatePagoPaNoticeCommand : ICommand<PagoPaNoticeDto>, ITransactionalRequest
{
    /// <summary>Gets the invoice the notice is issued for, if any.</summary>
    public Optional<Guid?> InvoiceId { get; init; }

    /// <summary>Gets the type of the other record the notice is issued for, if any.</summary>
    public Optional<string?> ReferenceType { get; init; }

    /// <summary>Gets the other record the notice is issued for, if any.</summary>
    public Optional<Guid?> ReferenceId { get; init; }

    /// <summary>Gets the debtor.</summary>
    public Optional<string?> DebtorName { get; init; }

    /// <summary>Gets the fiscal code of the debtor, if known.</summary>
    public Optional<string?> DebtorFiscalCode { get; init; }

    /// <summary>Gets the amount to pay.</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the currency, "EUR" when left out.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the due date.</summary>
    public Optional<DateOnly?> DueDate { get; init; }

    /// <summary>Gets the reason of the payment.</summary>
    public Optional<string?> Causale { get; init; }

    /// <summary>Gets the fiscal code of the creditor.</summary>
    public Optional<string?> CreditorFiscalCode { get; init; }
}
