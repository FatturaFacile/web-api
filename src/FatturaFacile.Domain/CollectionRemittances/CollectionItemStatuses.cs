// <copyright file="CollectionItemStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CollectionRemittances;

/// <summary>The statuses of a remitted receivable.</summary>
public static class CollectionItemStatuses
{
    /// <summary>In a remittance not yet sent.</summary>
    public const string Pending = "PENDING";

    /// <summary>Presented to the bank.</summary>
    public const string Presented = "PRESENTED";

    /// <summary>Collected.</summary>
    public const string Collected = "COLLECTED";

    /// <summary>Returned unpaid.</summary>
    public const string UnpaidReturned = "UNPAID_RETURNED";

    /// <summary>Recalled.</summary>
    public const string Recalled = "RECALLED";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Pending, Presented, Collected, UnpaidReturned, Recalled];
}
