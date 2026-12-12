// <copyright file="RebatePromotionCountsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Rebates.Common;

/// <summary>
/// The promotions counted by state.
/// </summary>
/// <param name="Active">The promotions running today.</param>
/// <param name="Scheduled">The promotions starting later.</param>
/// <param name="Expired">The promotions that ended.</param>
public sealed record RebatePromotionCountsDto(
    int Active,
    int Scheduled,
    int Expired);
