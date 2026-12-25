// <copyright file="CustomsQuoteDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Quotes;

/// <summary>A quote of a dossier with its lines.</summary>
public sealed record CustomsQuoteDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the dossier.</summary>
    public Guid DossierId { get; init; }

    /// <summary>Gets the number.</summary>
    public string QuoteNumber { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the lines were written by hand.</summary>
    public bool IsSpot { get; init; }

    /// <summary>Gets the tariff grid.</summary>
    public Guid? TariffGridId { get; init; }

    /// <summary>Gets the discount in percent.</summary>
    public decimal DiscountPercent { get; init; }

    /// <summary>Gets the total.</summary>
    public decimal TotalAmount { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the last day the quote holds.</summary>
    public DateOnly? ValidUntil { get; init; }

    /// <summary>Gets when the quote was made.</summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<CustomsQuoteLineDto> Lines { get; init; } = [];
}
