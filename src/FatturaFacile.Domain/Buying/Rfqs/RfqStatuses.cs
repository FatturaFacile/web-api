// <copyright file="RfqStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Buying.Rfqs;

/// <summary>
/// The statuses of a request for quotation (Laravel "RfqStatus") and the operations each one allows.
/// </summary>
public static class RfqStatuses
{
    /// <summary>The RFQ is being written.</summary>
    public const string Draft = "draft";

    /// <summary>The RFQ is published.</summary>
    public const string Published = "published";

    /// <summary>Suppliers can bid.</summary>
    public const string BiddingOpen = "bidding_open";

    /// <summary>The legacy "issued" state.</summary>
    public const string Issued = "issued";

    /// <summary>The bids are being compared.</summary>
    public const string UnderEvaluation = "under_evaluation";

    /// <summary>The RFQ was awarded.</summary>
    public const string Awarded = "awarded";

    /// <summary>The RFQ was cancelled.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>The deadline passed.</summary>
    public const string Expired = "expired";

    /// <summary>Determines whether suppliers can bid in the status.</summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> when open.</returns>
    public static bool IsOpenForBidding(string status) => StatusMatch.In(status, Published, BiddingOpen, Issued);

    /// <summary>Determines whether the RFQ can be edited.</summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> when editable.</returns>
    public static bool CanBeEdited(string status) => StatusMatch.Is(status, Draft);

    /// <summary>Determines whether the RFQ can be published.</summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> when publishable.</returns>
    public static bool CanBePublished(string status) => StatusMatch.Is(status, Draft);

    /// <summary>Determines whether the RFQ can be awarded.</summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> when awardable.</returns>
    public static bool CanBeAwarded(string status) => StatusMatch.In(status, Published, BiddingOpen, Issued, UnderEvaluation);

    /// <summary>Determines whether the RFQ can be cancelled.</summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> when cancellable.</returns>
    public static bool CanBeCancelled(string status) => StatusMatch.In(status, Draft, Published, BiddingOpen, Issued, UnderEvaluation, Expired);

    /// <summary>Determines whether the deadline can be extended.</summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> when extendable.</returns>
    public static bool CanExtendDeadline(string status) => CanBeCancelled(status);
}
