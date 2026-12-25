// <copyright file="IntercompanyVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Intercompany;

/// <summary>
/// Codes of the intercompany module.
/// </summary>
public static class IntercompanyVocabulary
{
    /// <summary>A draft mirror, run or netting.</summary>
    public const string Draft = "draft";

    /// <summary>A posted mirror.</summary>
    public const string Confirmed = "confirmed";

    /// <summary>A link with no mirror yet.</summary>
    public const string Pending = "pending";

    /// <summary>A link whose mirror is a draft.</summary>
    public const string Drafted = "drafted";

    /// <summary>A reversed link.</summary>
    public const string Reversed = "reversed";

    /// <summary>A link whose mirror could not be made.</summary>
    public const string Failed = "failed";

    /// <summary>A link that was left out.</summary>
    public const string Skipped = "skipped";

    /// <summary>An invoice.</summary>
    public const string Invoice = "invoice";

    /// <summary>A debit note.</summary>
    public const string DebitNote = "debit_note";

    /// <summary>A credit note.</summary>
    public const string CreditNote = "credit_note";

    /// <summary>Nothing paid.</summary>
    public const string Unpaid = "unpaid";

    /// <summary>The customer side of a party link.</summary>
    public const string Customer = "customer";

    /// <summary>The supplier side of a party link.</summary>
    public const string Supplier = "supplier";

    /// <summary>The Swiss GAAP FER 30 standard.</summary>
    public const string Fer30 = "fer30";

    /// <summary>A mirror was created.</summary>
    public const string MirrorCreated = "mirror_created";

    /// <summary>A mirror was posted.</summary>
    public const string MirrorConfirmed = "mirror_confirmed";

    /// <summary>A mirror was reversed.</summary>
    public const string MirrorReversed = "mirror_reversed";

    /// <summary>A mirror failed.</summary>
    public const string Error = "error";

    /// <summary>Gets the mirror modes: a mirror is left as a draft or posted at once.</summary>
    public static IReadOnlyList<string> MirrorModes { get; } = [Draft, Confirmed];

    /// <summary>Gets the statuses of a transaction link.</summary>
    public static IReadOnlyList<string> LinkStatuses { get; } = [Pending, Drafted, Confirmed, Reversed, Failed, Skipped];

    /// <summary>Gets the document types.</summary>
    public static IReadOnlyList<string> DocumentTypes { get; } = [Invoice, DebitNote, CreditNote];

    /// <summary>Gets the payment statuses.</summary>
    public static IReadOnlyList<string> PaymentStatuses { get; } = [Unpaid, "partial", "paid"];

    /// <summary>Gets the statuses of a netting run.</summary>
    public static IReadOnlyList<string> NettingStatuses { get; } = [Draft, Confirmed, "cancelled"];

    /// <summary>Gets the statuses of a reconciliation item.</summary>
    public static IReadOnlyList<string> MatchStatuses { get; } = ["unmatched", "matched", "disputed", "written_off", "adjusted"];

    /// <summary>Gets the anomaly types of a reconciliation item.</summary>
    public static IReadOnlyList<string> AnomalyTypes { get; } = ["none", "timing", "fx", "amount", "tax", "missing_counterpart"];

    /// <summary>Gets the rate types of a period rate.</summary>
    public static IReadOnlyList<string> RateTypes { get; } = ["closing", "average", "historical"];

    /// <summary>Gets the statuses of a consolidation run workflow.</summary>
    public static IReadOnlyList<string> RunStatuses { get; } = [Draft, "calculating", "review", "locked", "posted"];

    /// <summary>Gets the accounting standards.</summary>
    public static IReadOnlyList<string> Standards { get; } = [Fer30, "ifrs10", "oic17"];

    /// <summary>Gets the roles of a party link.</summary>
    public static IReadOnlyList<string> PartyRoles { get; } = [Customer, Supplier];

    /// <summary>Gets the events of the synchronisation log.</summary>
    public static IReadOnlyList<string> SyncEvents { get; } = [MirrorCreated, MirrorConfirmed, MirrorReversed, "payment_synced", "payment_variance", "netting_applied", Error];
}
