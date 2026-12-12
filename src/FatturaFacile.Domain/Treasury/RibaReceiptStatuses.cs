// <copyright file="RibaReceiptStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// The statuses of a Ri.Ba. receipt (Laravel "RibaReceipt" status column).
/// </summary>
public static class RibaReceiptStatuses
{
    /// <summary>The receipt is in a batch that was not exported yet.</summary>
    public const string Pending = "pending";

    /// <summary>The file with the receipt was exported for the bank: the outcome is awaited.</summary>
    public const string Presented = "presented";

    /// <summary>The debtor paid.</summary>
    public const string Paid = "paid";

    /// <summary>The debtor did not pay (insoluto).</summary>
    public const string Unpaid = "unpaid";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Pending, Presented, Paid, Unpaid];
}
