// <copyright file="PaymentBatchStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// The statuses of a payment batch (Laravel "PaymentBatch" status column).
/// </summary>
public static class PaymentBatchStatuses
{
    /// <summary>The batch is being prepared.</summary>
    public const string Draft = "draft";

    /// <summary>The batch waits for the approval of a second person.</summary>
    public const string PendingApproval = "pending_approval";

    /// <summary>The batch was approved and can be exported.</summary>
    public const string Approved = "approved";

    /// <summary>The pain.001 file was generated and waits for the outcome of the bank.</summary>
    public const string Exported = "exported";

    /// <summary>The bank executed some of the payments, and the others are pending or rejected.</summary>
    public const string PartiallyExecuted = "partially_executed";

    /// <summary>The bank executed every payment.</summary>
    public const string Executed = "executed";

    /// <summary>The batch was rejected by the bank or cancelled.</summary>
    public const string Rejected = "rejected";

    /// <summary>Gets every status, as the list filter accepts them.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, PendingApproval, Approved, Exported, PartiallyExecuted, Executed, Rejected];
}
