// <copyright file="EntryStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// The status of a ledger entry.
/// </summary>
public static class EntryStatuses
{
    /// <summary>Longest stored value.</summary>
    public const int MaxLength = 30;

    /// <summary>Nothing was collected on the invoice yet.</summary>
    public const string PendingCollection = "pending_collection";

    /// <summary>Money was collected but no collection is reconciled with the bank.</summary>
    public const string AwaitingReconciliation = "awaiting_reconciliation";

    /// <summary>Only a part of the commission is released.</summary>
    public const string PartiallyEligible = "partially_eligible";

    /// <summary>The whole effective commission can be paid.</summary>
    public const string Eligible = "eligible";

    /// <summary>The whole effective commission was paid.</summary>
    public const string Settled = "settled";

    /// <summary>The commission was cancelled by credit notes or by voiding the invoice.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [PendingCollection, AwaitingReconciliation, PartiallyEligible, Eligible, Settled, Cancelled];

    /// <summary>Gets the statuses of an entry that waits for a collection or its reconciliation.</summary>
    public static IReadOnlyList<string> Waiting { get; } = [PendingCollection, AwaitingReconciliation, PartiallyEligible];
}
