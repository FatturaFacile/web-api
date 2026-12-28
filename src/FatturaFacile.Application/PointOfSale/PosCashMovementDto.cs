// <copyright file="PosCashMovementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>A drawer movement as returned by the API.</summary>
public sealed record PosCashMovementDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the shift.</summary>
    public Guid PosSessionId { get; init; }

    /// <summary>Gets the client key.</summary>
    public Guid ClientOfflineUuid { get; init; }

    /// <summary>Gets who moved the cash.</summary>
    public Guid? UserId { get; init; }

    /// <summary>Gets the type.</summary>
    public string Type { get; init; } = string.Empty;

    /// <summary>Gets the amount.</summary>
    public decimal Amount { get; init; }

    /// <summary>Gets the reason.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets the reference.</summary>
    public string? Reference { get; init; }

    /// <summary>Gets when the cash moved.</summary>
    public DateTime? OccurredAt { get; init; }
}
