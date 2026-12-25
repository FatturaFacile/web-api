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

    /// <summary>A cancelled netting.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>A partly paid document.</summary>
    public const string Partial = "partial";

    /// <summary>A paid document.</summary>
    public const string Paid = "paid";

    /// <summary>A payment was carried to a mirror.</summary>
    public const string PaymentSynced = "payment_synced";

    /// <summary>A payment left a variance.</summary>
    public const string PaymentVariance = "payment_variance";

    /// <summary>A netting settled a document.</summary>
    public const string NettingApplied = "netting_applied";

    /// <summary>The first side of a netting.</summary>
    public const string SideA = "a";

    /// <summary>The second side of a netting.</summary>
    public const string SideB = "b";

    /// <summary>A netting that leaves nothing to pay.</summary>
    public const string Balanced = "balanced";

    /// <summary>The first entity still pays.</summary>
    public const string APaysB = "a_pays_b";

    /// <summary>The second entity still pays.</summary>
    public const string BPaysA = "b_pays_a";

    /// <summary>An open reconciliation batch.</summary>
    public const string Open = "open";

    /// <summary>An item without a match.</summary>
    public const string Unmatched = "unmatched";

    /// <summary>A matched item.</summary>
    public const string Matched = "matched";

    /// <summary>A disputed item.</summary>
    public const string Disputed = "disputed";

    /// <summary>A written off item.</summary>
    public const string WrittenOff = "written_off";

    /// <summary>An adjusted item.</summary>
    public const string Adjusted = "adjusted";

    /// <summary>No anomaly.</summary>
    public const string NoAnomaly = "none";

    /// <summary>A difference of time.</summary>
    public const string TimingAnomaly = "timing";

    /// <summary>A difference of exchange.</summary>
    public const string FxAnomaly = "fx";

    /// <summary>A difference of amount.</summary>
    public const string AmountAnomaly = "amount";

    /// <summary>A difference of tax.</summary>
    public const string TaxAnomaly = "tax";

    /// <summary>A document with no counterpart.</summary>
    public const string MissingCounterpartAnomaly = "missing_counterpart";

    /// <summary>A pair found by its mirror or number.</summary>
    public const string ExactMatch = "exact";

    /// <summary>A pair found within the tolerances.</summary>
    public const string ToleranceMatch = "tolerance";

    /// <summary>A pair made by hand.</summary>
    public const string ManualMatch = "manual";

    /// <summary>A consolidation run that is being calculated.</summary>
    public const string Calculating = "calculating";

    /// <summary>A consolidation run under review.</summary>
    public const string Review = "review";

    /// <summary>A locked consolidation run.</summary>
    public const string Locked = "locked";

    /// <summary>A published consolidation run.</summary>
    public const string Posted = "posted";

    /// <summary>A manual adjustment that counts.</summary>
    public const string Active = "active";

    /// <summary>A voided manual adjustment.</summary>
    public const string Voided = "void";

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
    public static IReadOnlyList<string> RunStatuses { get; } = [Draft, Calculating, Review, Locked, Posted];

    /// <summary>Gets the accounting standards.</summary>
    public static IReadOnlyList<string> Standards { get; } = [Fer30, "ifrs10", "oic17"];

    /// <summary>Gets the roles of a party link.</summary>
    public static IReadOnlyList<string> PartyRoles { get; } = [Customer, Supplier];

    /// <summary>Gets the events of the synchronisation log.</summary>
    public static IReadOnlyList<string> SyncEvents { get; } = [MirrorCreated, MirrorConfirmed, MirrorReversed, "payment_synced", "payment_variance", "netting_applied", Error];
}
