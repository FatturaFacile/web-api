// <copyright file="InvitationStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Buying.Rfqs;

/// <summary>
/// The statuses of a supplier invitation to an RFQ and of the bids it produces.
/// </summary>
public static class InvitationStatuses
{
    /// <summary>Not yet sent.</summary>
    public const string Pending = "pending";

    /// <summary>The invitation was sent.</summary>
    public const string Sent = "sent";

    /// <summary>The legacy "invited" state.</summary>
    public const string Invited = "invited";

    /// <summary>The supplier opened the portal.</summary>
    public const string Viewed = "viewed";

    /// <summary>The supplier declined.</summary>
    public const string Declined = "declined";

    /// <summary>The supplier submitted a bid.</summary>
    public const string BidSubmitted = "bid_submitted";

    /// <summary>The legacy "responded" state.</summary>
    public const string Responded = "responded";

    /// <summary>The supplier won every quoted line.</summary>
    public const string AwardedFull = "awarded_full";

    /// <summary>The supplier won part of the lines.</summary>
    public const string AwardedPartial = "awarded_partial";

    /// <summary>The supplier lost.</summary>
    public const string NotAwarded = "not_awarded";

    /// <summary>The bid is a draft.</summary>
    public const string BidDraft = "draft";

    /// <summary>The bid is submitted.</summary>
    public const string BidSubmittedStatus = "submitted";

    /// <summary>The bid was revised after submission.</summary>
    public const string BidRevised = "revised";

    /// <summary>The legacy "received" bid state.</summary>
    public const string BidReceived = "received";

    /// <summary>The bid won.</summary>
    public const string BidAwarded = "awarded";

    /// <summary>The bid lost.</summary>
    public const string BidRejected = "rejected";

    /// <summary>Determines whether the supplier can still submit a bid.</summary>
    /// <param name="status">The invitation status.</param>
    /// <returns><see langword="true"/> when allowed.</returns>
    public static bool CanSubmitBid(string status) => !StatusMatch.In(status, Declined, AwardedFull, AwardedPartial, NotAwarded);

    /// <summary>Determines whether the supplier can decline.</summary>
    /// <param name="status">The invitation status.</param>
    /// <returns><see langword="true"/> when allowed.</returns>
    public static bool CanDecline(string status) => StatusMatch.In(status, Pending, Sent, Invited, Viewed);

    /// <summary>Determines whether a bid in the status takes part in the evaluation.</summary>
    /// <param name="status">The bid status.</param>
    /// <returns><see langword="true"/> when evaluatable.</returns>
    public static bool IsEvaluatableBid(string status) => StatusMatch.In(status, BidSubmittedStatus, BidRevised, BidReceived, BidAwarded, BidRejected);
}
