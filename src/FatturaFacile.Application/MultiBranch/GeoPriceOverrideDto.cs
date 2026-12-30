// <copyright file="GeoPriceOverrideDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiBranch;

/// <summary>A specific item price of a geographic price list.</summary>
public sealed record GeoPriceOverrideDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid ProductId { get; init; }

    /// <summary>Gets the unit price.</summary>
    public decimal OverrideUnitPrice { get; init; }

    /// <summary>Gets the quantity the price applies from.</summary>
    public decimal MinQuantity { get; init; }
}
