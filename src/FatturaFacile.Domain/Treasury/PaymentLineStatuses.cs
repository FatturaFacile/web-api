// <copyright file="PaymentLineStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// The statuses of a payment line (Laravel "PaymentLine" status column).
/// </summary>
public static class PaymentLineStatuses
{
    /// <summary>The payment waits for the outcome of the bank.</summary>
    public const string Pending = "pending";

    /// <summary>The bank executed the payment.</summary>
    public const string Executed = "executed";

    /// <summary>The bank rejected the payment.</summary>
    public const string Rejected = "rejected";

    /// <summary>The payment was cancelled with its batch.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>The line of the bank statement that matches the payment was found (a Ri.Ba. collection or a credit transfer).</summary>
    public const string Cleared = "cleared";
}
