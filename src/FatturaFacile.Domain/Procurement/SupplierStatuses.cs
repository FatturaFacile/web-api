// <copyright file="SupplierStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The life-cycle statuses of a supplier record (the column is free text in Laravel; these are the values the module writes).
/// </summary>
public static class SupplierStatuses
{
    /// <summary>
    /// A supplier that may be used (the status of every supplier registered through the API).
    /// </summary>
    public const string Active = "active";

    /// <summary>
    /// A supplier suspended by the buyer.
    /// </summary>
    public const string Suspended = "suspended";

    /// <summary>
    /// A supplier blocked by the buyer.
    /// </summary>
    public const string Blocked = "blocked";

    /// <summary>
    /// Determines whether a status stops the open purchasing of the supplier.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> for suspended and blocked.</returns>
    public static bool StopsPurchasing(string? status) =>
        string.Equals(status, Suspended, StringComparison.Ordinal) || string.Equals(status, Blocked, StringComparison.Ordinal);
}
