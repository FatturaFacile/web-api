// <copyright file="PurchaseAllocationInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>A quantity of an article to order.</summary>
public sealed class PurchaseAllocationInput
{
    /// <summary>Gets or sets the item id.</summary>
    public Guid? ItemId { get; set; }

    /// <summary>Gets or sets the quantity.</summary>
    public decimal? Quantity { get; set; }
}
