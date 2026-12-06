// <copyright file="RfqPortalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// The RFQ as an invited supplier sees it in the bidding portal (Laravel "ExternalRfqPortalResource").
/// </summary>
/// <param name="Rfq">The RFQ.</param>
/// <param name="BuyerCompany">The buying company.</param>
/// <param name="Invitation">The invitation of the supplier.</param>
/// <param name="Bid">The bid of the supplier, if any.</param>
/// <param name="PreferredLocale">The language of the portal.</param>
/// <param name="IsOpen">Whether the RFQ is still open for bidding.</param>
/// <param name="CanSubmit">Whether the supplier can still submit a bid.</param>
public sealed record RfqPortalDto(
    RfqPortalRfqDto Rfq,
    RfqPortalBuyerDto BuyerCompany,
    RfqPortalInvitationDto Invitation,
    RfqBidDto? Bid,
    string PreferredLocale,
    bool IsOpen,
    bool CanSubmit);
