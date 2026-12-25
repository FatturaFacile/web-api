// <copyright file="IntercompanyTransactionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>An operation between two companies of the group.</summary>
public record IntercompanyTransactionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the selling company.</summary>
    public Guid SellerCompanyId { get; init; }

    /// <summary>Gets the buying company.</summary>
    public Guid BuyerCompanyId { get; init; }

    /// <summary>Gets the reference.</summary>
    public string Reference { get; init; } = string.Empty;

    /// <summary>Gets the type.</summary>
    public string TransactionType { get; init; } = string.Empty;

    /// <summary>Gets the date.</summary>
    public DateOnly TransactionDate { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the net amount.</summary>
    public decimal NetAmount { get; init; }

    /// <summary>Gets the tax amount.</summary>
    public decimal TaxAmount { get; init; }

    /// <summary>Gets the gross amount.</summary>
    public decimal GrossAmount { get; init; }

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the journal entry of the seller.</summary>
    public Guid? SellerJournalEntryId { get; init; }

    /// <summary>Gets the journal entry of the buyer.</summary>
    public Guid? BuyerJournalEntryId { get; init; }

    /// <summary>Gets the date of the cancellation.</summary>
    public DateOnly? CancelledOn { get; init; }

    /// <summary>Gets the creation instant.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the user who recorded the operation.</summary>
    public Guid? CreatedBy { get; init; }
}
