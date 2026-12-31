// <copyright file="RetailPromotionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>A POS promotion.</summary>
public sealed record RetailPromotionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the kind.</summary>
    public string Type { get; init; } = string.Empty;

    /// <summary>Gets the percentage or amount off.</summary>
    public decimal Value { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid? ProductId { get; init; }

    /// <summary>Gets the units to buy.</summary>
    public int? BuyQuantity { get; init; }

    /// <summary>Gets the units given away.</summary>
    public int? GetQuantity { get; init; }

    /// <summary>Gets the minimum net subtotal.</summary>
    public decimal? MinSubtotal { get; init; }

    /// <summary>Gets the start of the period.</summary>
    public DateTime? StartsAt { get; init; }

    /// <summary>Gets the end of the period.</summary>
    public DateTime? EndsAt { get; init; }

    /// <summary>Gets the ISO weekdays.</summary>
    public IReadOnlyList<int> Weekdays { get; init; } = [];

    /// <summary>Gets the start of the daily window.</summary>
    public string? TimeFrom { get; init; }

    /// <summary>Gets the end of the daily window.</summary>
    public string? TimeTo { get; init; }

    /// <summary>Gets the priority.</summary>
    public int Priority { get; init; }

    /// <summary>Gets a value indicating whether it can be combined.</summary>
    public bool IsStackable { get; init; }

    /// <summary>Gets a value indicating whether it is in use.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets when it was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets when it was changed.</summary>
    public DateTime? UpdatedAt { get; init; }
}
