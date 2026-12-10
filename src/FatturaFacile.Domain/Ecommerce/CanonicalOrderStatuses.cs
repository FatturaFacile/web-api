// <copyright file="CanonicalOrderStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ecommerce;

/// <summary>
/// The platform independent status of a shop order.
/// </summary>
public static class CanonicalOrderStatuses
{
    /// <summary>Waiting for payment.</summary>
    public const string Pending = "pending";

    /// <summary>Paid, to be fulfilled.</summary>
    public const string Processing = "processing";

    /// <summary>Fulfilled.</summary>
    public const string Completed = "completed";

    /// <summary>Cancelled, refunded or failed.</summary>
    public const string Cancelled = "cancelled";
}
