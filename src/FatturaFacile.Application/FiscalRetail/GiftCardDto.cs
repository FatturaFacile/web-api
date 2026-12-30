// <copyright file="GiftCardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>A gift card, voucher or store credit.</summary>
public sealed record GiftCardDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the kind.</summary>
    public string Type { get; init; } = string.Empty;

    /// <summary>Gets the issued amount.</summary>
    public decimal InitialAmount { get; init; }

    /// <summary>Gets what is left.</summary>
    public decimal Balance { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the holder.</summary>
    public Guid? ContactId { get; init; }

    /// <summary>Gets the expiry.</summary>
    public DateTime? ExpiresAt { get; init; }

    /// <summary>Gets the creation instant.</summary>
    public DateTime? CreatedAt { get; init; }
}
