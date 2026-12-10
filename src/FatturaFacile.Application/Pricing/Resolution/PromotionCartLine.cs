// <copyright file="PromotionCartLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Pricing.Resolution;

/// <summary>
/// A priced line of the cart the promotions are evaluated on.
/// </summary>
/// <param name="productId">The product.</param>
/// <param name="quantity">The quantity.</param>
/// <param name="lineTotal">The net unit price times the quantity.</param>
/// <param name="netUnitPrice">The net unit price.</param>
public sealed class PromotionCartLine(Guid productId, decimal quantity, decimal lineTotal, decimal netUnitPrice)
{
    /// <summary>Gets the product.</summary>
    public Guid ProductId { get; } = productId;

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; } = quantity;

    /// <summary>Gets the net unit price times the quantity.</summary>
    public decimal LineTotal { get; } = lineTotal;

    /// <summary>Gets the net unit price.</summary>
    public decimal NetUnitPrice { get; } = netUnitPrice;

    /// <summary>Gets or sets the part of the promotions charged to the line.</summary>
    public decimal PromotionDiscount { get; set; }
}
