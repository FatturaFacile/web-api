// <copyright file="RetailStockLevelDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The stock of a product across the channels.</summary>
/// <param name="ProductId">The product.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="Name">The name.</param>
/// <param name="OnHand">The quantity in the warehouse.</param>
/// <param name="Reserved">The quantity reserved for orders.</param>
/// <param name="HeldByChannel">The holds by channel.</param>
/// <param name="HeldTotal">All the holds.</param>
/// <param name="Sellable">What can still be sold.</param>
public sealed record RetailStockLevelDto(
    Guid ProductId,
    string Sku,
    string Name,
    decimal OnHand,
    decimal Reserved,
    IReadOnlyDictionary<string, decimal> HeldByChannel,
    decimal HeldTotal,
    decimal Sellable);
