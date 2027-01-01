// <copyright file="SupplierRfqComparisonDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The bids of a request side by side; empty while sealed bids are still closed.</summary>
/// <param name="Rfq">The request.</param>
/// <param name="Lines">The lines with their offers.</param>
/// <param name="Quotes">The submitted bids, cheapest first.</param>
/// <param name="Invitations">The invited suppliers.</param>
/// <param name="RecommendedQuoteId">The cheapest bid covering every line from a supplier without a high risk flag.</param>
/// <param name="AwardedQuoteId">The awarded bid.</param>
public sealed record SupplierRfqComparisonDto(
    SupplierRfqHeaderDto Rfq,
    object? Lines,
    IReadOnlyList<IReadOnlyDictionary<string, object?>> Quotes,
    IReadOnlyList<SupplierRfqInvitationDto> Invitations,
    Guid? RecommendedQuoteId,
    Guid? AwardedQuoteId);
