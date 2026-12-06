// <copyright file="DropshipStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The statuses of a dropshipment: the supplier ships straight to the customer of a sales order.
/// </summary>
public static class DropshipStatuses
{
    /// <summary>
    /// The order was placed with the supplier; nothing shipped yet.
    /// </summary>
    public const string Pending = "pending";

    /// <summary>
    /// The custom transport document was issued.
    /// </summary>
    public const string DdtIssued = "ddt_issued";

    /// <summary>
    /// The supplier delivered a part of the order.
    /// </summary>
    public const string PartiallyDelivered = "partially_delivered";

    /// <summary>
    /// The supplier delivered the whole order.
    /// </summary>
    public const string Delivered = "delivered";
}
