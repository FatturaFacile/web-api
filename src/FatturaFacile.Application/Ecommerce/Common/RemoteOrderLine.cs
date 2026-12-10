// <copyright file="RemoteOrderLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ecommerce.Common;

/// <summary>
/// A line of a shop order. A shipping line has a shipping method (possibly empty) and no product.
/// </summary>
/// <param name="RemoteProductId">The product in the shop.</param>
/// <param name="RemoteVariantId">The variant in the shop.</param>
/// <param name="Sku">The stock keeping unit.</param>
/// <param name="Name">The name; empty for a shipping line.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The unit price excluding tax.</param>
/// <param name="TaxRate">The tax rate in percent.</param>
/// <param name="ShippingMethod">The shipping method, or null when the line is not a shipping line.</param>
public sealed record RemoteOrderLine(
    string? RemoteProductId,
    string? RemoteVariantId,
    string? Sku,
    string Name,
    decimal Quantity,
    decimal UnitPrice,
    decimal TaxRate,
    string? ShippingMethod = null);
