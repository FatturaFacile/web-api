// <copyright file="RetailOverviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The figures of the retail hub.</summary>
/// <param name="SalesToday">Today's takings by channel.</param>
/// <param name="OpenSessions">The open till sessions.</param>
/// <param name="HeldStock">The stock held by channel.</param>
/// <param name="ActivePromotions">The promotions running now.</param>
/// <param name="GiftCardLiability">The balance of the active cards.</param>
/// <param name="OpenConflicts">The till sales a manager has to look at.</param>
public sealed record RetailOverviewDto(
    IReadOnlyList<RetailChannelSalesDto> SalesToday,
    int OpenSessions,
    IReadOnlyList<RetailChannelHoldDto> HeldStock,
    int ActivePromotions,
    decimal GiftCardLiability,
    int OpenConflicts);
