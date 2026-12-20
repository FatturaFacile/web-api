// <copyright file="CreatePagoPaDebtPositionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Creates a debt position for a debtor, or for an invoice: what is not given is read from the invoice and its customer.</summary>
public sealed record CreatePagoPaDebtPositionCommand : ICommand<PagoPaDebtPositionDto>, ITransactionalRequest
{
    /// <summary>Gets the configuration of the creditor.</summary>
    public Guid? ConfigId { get; init; }

    /// <summary>Gets the invoice the position pays.</summary>
    public Guid? InvoiceId { get; init; }

    /// <summary>Gets the customer who owes it.</summary>
    public Guid? CustomerId { get; init; }

    /// <summary>Gets the fiscal code of the debtor.</summary>
    public string? DebtorFiscalCode { get; init; }

    /// <summary>Gets the name of the debtor.</summary>
    public string? DebtorFullName { get; init; }

    /// <summary>Gets the amount, in cents.</summary>
    public decimal? AmountCents { get; init; }

    /// <summary>Gets the reason of the payment.</summary>
    public string? Causale { get; init; }

    /// <summary>Gets the due date.</summary>
    public DateOnly? DueDate { get; init; }

    /// <summary>Gets the last day the notice can be paid.</summary>
    public DateOnly? ValidityDate { get; init; }

    /// <summary>Gets the installments of the plan.</summary>
    public IReadOnlyList<PagoPaInstallmentInput>? Installments { get; init; }

    /// <summary>Gets the split rules.</summary>
    public IReadOnlyList<PagoPaSplitInput>? Splits { get; init; }
}
