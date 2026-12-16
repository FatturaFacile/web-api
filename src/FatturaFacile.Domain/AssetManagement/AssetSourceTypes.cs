// <copyright file="AssetSourceTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AssetManagement;

/// <summary>The purchase documents an asset is registered from.</summary>
public static class AssetSourceTypes
{
    /// <summary>A line of a supplier invoice.</summary>
    public const string PassiveInvoiceLine = "passive_invoice_line";

    /// <summary>An item of a purchase order.</summary>
    public const string PurchaseOrderItem = "purchase_order_item";
}
