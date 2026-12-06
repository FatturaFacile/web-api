// <copyright file="RfqPortalRfqDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// The RFQ part of the bidding portal view.
/// </summary>
/// <param name="Id">The RFQ.</param>
/// <param name="RfqNumber">The RFQ number.</param>
/// <param name="Title">The title.</param>
/// <param name="Description">The description.</param>
/// <param name="Status">The status.</param>
/// <param name="CurrencyCode">The currency.</param>
/// <param name="Incoterms">The incoterms.</param>
/// <param name="SubmissionDeadline">The submission deadline (UTC).</param>
/// <param name="ExpectedDeliveryDate">The day the buyer expects delivery.</param>
/// <param name="SealedBidding">Whether bids stay sealed until the deadline.</param>
/// <param name="Lines">The lines to quote.</param>
/// <param name="Attachments">The attachments the suppliers can download.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response resource.")]
public sealed record RfqPortalRfqDto(
    Guid Id,
    string RfqNumber,
    string Title,
    string? Description,
    string Status,
    string CurrencyCode,
    string? Incoterms,
    DateTime SubmissionDeadline,
    DateOnly? ExpectedDeliveryDate,
    bool SealedBidding,
    IReadOnlyList<RfqPortalLineDto> Lines,
    IReadOnlyList<RfqPortalAttachmentDto> Attachments);
