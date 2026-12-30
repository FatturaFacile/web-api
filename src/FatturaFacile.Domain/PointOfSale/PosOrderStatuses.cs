// <copyright file="PosOrderStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PointOfSale;

/// <summary>Statuses of a till order. Draft and parked carts hold no stock and no payment; paid and invoiced orders are final.</summary>
public static class PosOrderStatuses
{
    /// <summary>Cart being edited.</summary>
    public const string Draft = "draft";

    /// <summary>Cart put aside.</summary>
    public const string Parked = "parked";

    /// <summary>Paid.</summary>
    public const string Paid = "paid";

    /// <summary>Paid and invoiced.</summary>
    public const string Invoiced = "invoiced";

    /// <summary>Tells whether an order is final.</summary>
    /// <param name="status">The status.</param>
    /// <returns>True for paid and invoiced.</returns>
    public static bool IsSettled(string status) => string.Equals(status, Paid, StringComparison.Ordinal) || string.Equals(status, Invoiced, StringComparison.Ordinal);
}
