// <copyright file="PagoPaDebtPositionDraft.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPa;

/// <summary>What a debt position is made from; what is missing is read from the invoice and its customer.</summary>
public sealed record PagoPaDebtPositionDraft
{
    /// <summary>Gets the invoice the position pays.</summary>
    public Guid? InvoiceId { get; init; }

    /// <summary>Gets the customer who owes it.</summary>
    public Guid? CustomerId { get; init; }

    /// <summary>Gets the fiscal code of the debtor.</summary>
    public string? DebtorFiscalCode { get; init; }

    /// <summary>Gets the name of the debtor.</summary>
    public string? DebtorFullName { get; init; }

    /// <summary>Gets the amount, in cents.</summary>
    public long? AmountCents { get; init; }

    /// <summary>Gets the reason of the payment.</summary>
    public string? Causale { get; init; }

    /// <summary>Gets the due date.</summary>
    public DateOnly? DueDate { get; init; }

    /// <summary>Gets the last day the notice can be paid.</summary>
    public DateOnly? ValidityDate { get; init; }

    /// <summary>Gets the installments of the plan; none for a single payment.</summary>
    public IReadOnlyList<PagoPaInstallmentDraft> Installments { get; init; } = [];

    /// <summary>Gets the split rules; none to use those of the configuration.</summary>
    public IReadOnlyList<PagoPaSplitRule> Splits { get; init; } = [];
}
