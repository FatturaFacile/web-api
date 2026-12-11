// <copyright file="DeliveryToleranceScopes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.GoodsReceiving;

/// <summary>
/// The level a delivery tolerance applies to.
/// </summary>
public static class DeliveryToleranceScopes
{
    /// <summary>The company default.</summary>
    public const string Tenant = "tenant";

    /// <summary>One supplier.</summary>
    public const string Supplier = "supplier";

    /// <summary>One stock item.</summary>
    public const string Item = "item";

    /// <summary>One purchase order line.</summary>
    public const string PurchaseOrderLine = "purchase_order_line";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Tenant, Supplier, Item, PurchaseOrderLine];

    /// <summary>
    /// Determines whether a value is known.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when known.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
