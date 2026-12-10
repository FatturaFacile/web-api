// <copyright file="QuoteApprovalTierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// A step of the approval ladder (Laravel "QuoteApprovalTierResource").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Level">The level.</param>
/// <param name="Name">The name.</param>
/// <param name="ApproverRole">The role that decides the level.</param>
/// <param name="MaxLineDiscountPercent">The highest line discount allowed without the level.</param>
/// <param name="MaxGlobalDiscountPercent">The highest global discount allowed without the level.</param>
/// <param name="MinMarginPercent">The lowest margin allowed without the level.</param>
/// <param name="IsActive">Whether the tier takes part in the evaluation.</param>
public sealed record QuoteApprovalTierDto(
    Guid Id,
    int Level,
    string Name,
    string ApproverRole,
    [property: FixedScaleDecimal(2)] decimal? MaxLineDiscountPercent,
    [property: FixedScaleDecimal(2)] decimal? MaxGlobalDiscountPercent,
    [property: FixedScaleDecimal(2)] decimal? MinMarginPercent,
    bool IsActive)
{
    /// <summary>
    /// Builds the DTO of a tier.
    /// </summary>
    /// <param name="tier">The tier.</param>
    /// <returns>The DTO.</returns>
    public static QuoteApprovalTierDto From(QuoteApprovalTier tier)
    {
        ArgumentNullException.ThrowIfNull(tier);
        return new QuoteApprovalTierDto(
            tier.Id,
            tier.Level,
            tier.Name,
            tier.ApproverRole,
            tier.MaxLineDiscountPercent,
            tier.MaxGlobalDiscountPercent,
            tier.MinMarginPercent,
            tier.IsActive);
    }
}
