// <copyright file="OpenPurchaseOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.WhereUsed;

/// <summary>An open purchase order line of an affected item.</summary>
public sealed record OpenPurchaseOrderDto
{
    /// <summary>Gets the order.</summary>
    public Guid PurchaseOrderId { get; init; }

    /// <summary>Gets the number.</summary>
    public string OrderNumber { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the item code.</summary>
    public string ItemCode { get; init; } = string.Empty;

    /// <summary>Gets the item name.</summary>
    public string ItemName { get; init; } = string.Empty;

    /// <summary>Gets the quantity still to receive.</summary>
    public decimal OpenQuantity { get; init; }

    /// <summary>Gets the delivery date, or the order date.</summary>
    public DateOnly DeliveryDueDate { get; init; }
}
