// <copyright file="RfqInclude.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// The parts of an RFQ an endpoint shows (the relations and counts the Laravel handlers eager load).
/// </summary>
[Flags]
public enum RfqInclude
{
    /// <summary>
    /// Only the header.
    /// </summary>
    None = 0,

    /// <summary>
    /// The lines.
    /// </summary>
    Lines = 1,

    /// <summary>
    /// The attachments.
    /// </summary>
    Attachments = 2,

    /// <summary>
    /// The invitations (as "suppliers" and "invitations").
    /// </summary>
    Invitations = 4,

    /// <summary>
    /// The bids with their lines (as "bids" and "quotes").
    /// </summary>
    Bids = 8,

    /// <summary>
    /// The requisition lines converted into the RFQ.
    /// </summary>
    Links = 16,

    /// <summary>
    /// The buyer name.
    /// </summary>
    Buyer = 32,

    /// <summary>
    /// What the create, update and workflow endpoints show: lines, attachments, invitations and buyer.
    /// </summary>
    Standard = Lines | Attachments | Invitations | Buyer,

    /// <summary>
    /// The line and invitation counts.
    /// </summary>
    Counts = 64,

    /// <summary>
    /// What the detail endpoint shows: everything but the bid count.
    /// </summary>
    Detail = Lines | Attachments | Invitations | Bids | Links | Buyer | Counts,

    /// <summary>
    /// The count of the bids received.
    /// </summary>
    BidCount = 128,

    /// <summary>
    /// What the list shows: invitations, buyer and the counts.
    /// </summary>
    Listing = Invitations | Buyer | Counts | BidCount,
}
