// <copyright file="ResolveResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Pricing.Resolution;

/// <summary>
/// The result of a price resolution ("POST /api/v1/pricing/resolve").
/// </summary>
/// <param name="Currency">The currency.</param>
/// <param name="Channel">The sales channel.</param>
/// <param name="Date">The day the prices were resolved for (yyyy-MM-dd).</param>
/// <param name="Lines">The resolved lines.</param>
/// <param name="Gifts">The free gifts of the promotions.</param>
/// <param name="AppliedPromotions">The promotions that applied.</param>
/// <param name="DocumentDiscount">The discount on the whole cart.</param>
/// <param name="Subtotal">The sum of the line net totals.</param>
/// <param name="Total">The subtotal less the document discount.</param>
/// <param name="Margin">The margin verdict.</param>
public sealed record ResolveResultDto(
    string Currency,
    string Channel,
    string Date,
    IReadOnlyList<ResolveLineDto> Lines,
    IReadOnlyList<ResolveGiftDto> Gifts,
    IReadOnlyList<AppliedPromotionDto> AppliedPromotions,
    string DocumentDiscount,
    string Subtotal,
    string Total,
    ResolveMarginDto Margin);
