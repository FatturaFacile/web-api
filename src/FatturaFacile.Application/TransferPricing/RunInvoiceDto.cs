// <copyright file="RunInvoiceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The invoice pair of a run and a recipient.</summary>
public sealed record RunInvoiceDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the run.</summary>
    public Guid RunId { get; init; }

    /// <summary>Gets the agreement.</summary>
    public Guid AgreementId { get; init; }

    /// <summary>Gets the recipient entity.</summary>
    public Guid RecipientTenantId { get; init; }

    /// <summary>Gets the name of the recipient.</summary>
    public string? RecipientName { get; init; }

    /// <summary>Gets the invoice of the provider.</summary>
    public Guid? ActiveInvoiceId { get; init; }

    /// <summary>Gets its number.</summary>
    public string? ActiveInvoiceNumber { get; init; }

    /// <summary>Gets the supplier document of the recipient.</summary>
    public Guid? PassiveInvoiceId { get; init; }

    /// <summary>Gets the intercompany transaction.</summary>
    public Guid? TransactionLinkId { get; init; }

    /// <summary>Gets the credit note.</summary>
    public Guid? CreditNoteId { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the net amount.</summary>
    public string NetAmount { get; init; } = string.Empty;

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the failure message.</summary>
    public string? ErrorMessage { get; init; }
}
