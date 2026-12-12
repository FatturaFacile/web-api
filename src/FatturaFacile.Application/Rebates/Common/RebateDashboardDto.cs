// <copyright file="RebateDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Rebates.Common;

/// <summary>
/// The totals of the rebates module (Laravel "RebateDashboardService::summary").
/// </summary>
/// <param name="Agreements">The agreements by status.</param>
/// <param name="AccruedOpen">The rebate accrued and not settled.</param>
/// <param name="Settled">The rebate settled.</param>
/// <param name="Promotions">The promotions by state.</param>
/// <param name="EndingAgreements">The active agreements ending within thirty days.</param>
public sealed record RebateDashboardDto(
    RebateAgreementCountsDto Agreements,
    RebateDirectionTotalsDto AccruedOpen,
    RebateDirectionTotalsDto Settled,
    RebatePromotionCountsDto Promotions,
    IReadOnlyList<RebateEndingAgreementDto> EndingAgreements);
