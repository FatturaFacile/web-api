// <copyright file="LeasePreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>The measurement a draft would get on activation.</summary>
/// <param name="DiscountRatePercent">The discount rate.</param>
/// <param name="PaymentAmount">The payment.</param>
/// <param name="LeaseLiability">The liability.</param>
/// <param name="RouAsset">The right-of-use asset.</param>
/// <param name="TotalUndiscounted">The undiscounted payments.</param>
/// <param name="EndPeriodNumber">The last month.</param>
/// <param name="Lines">The schedule.</param>
public sealed record LeasePreviewDto(
    string DiscountRatePercent,
    string PaymentAmount,
    string LeaseLiability,
    string RouAsset,
    string TotalUndiscounted,
    int EndPeriodNumber,
    IReadOnlyList<LeaseLineDto> Lines);
