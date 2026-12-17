// <copyright file="LedgerEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>A work in progress entry.</summary>
public sealed record LedgerEntryDto
{
    /// <summary>Gets the entry.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the type.</summary>
    public string EntryType { get; init; } = string.Empty;

    /// <summary>Gets the posting date.</summary>
    public DateOnly PostingDate { get; init; }

    /// <summary>Gets the source type.</summary>
    public string? SourceType { get; init; }

    /// <summary>Gets the source.</summary>
    public string? SourceId { get; init; }

    /// <summary>Gets the item.</summary>
    public Guid? MfgItemId { get; init; }

    /// <summary>Gets the work center.</summary>
    public Guid? WorkCenterId { get; init; }

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the standard rate.</summary>
    public decimal StandardRate { get; init; }

    /// <summary>Gets the actual rate.</summary>
    public decimal ActualRate { get; init; }

    /// <summary>Gets the standard amount.</summary>
    public decimal StandardAmount { get; init; }

    /// <summary>Gets the actual amount.</summary>
    public decimal ActualAmount { get; init; }

    /// <summary>Gets the change of the balance.</summary>
    public decimal WipDelta { get; init; }

    /// <summary>Gets the balance after.</summary>
    public decimal WipBalanceAfter { get; init; }

    /// <summary>Gets the journal entry.</summary>
    public Guid? JournalEntryId { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the creation moment.</summary>
    public DateTime? CreatedAt { get; init; }
}
