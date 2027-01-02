// <copyright file="CrmDiscountThresholdDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>A discount approval threshold.</summary>
/// <param name="Id">The id.</param>
/// <param name="FromDiscountPercent">The total discount from which the approval is needed.</param>
/// <param name="ApproverRole">The approving role.</param>
public sealed record CrmDiscountThresholdDto(Guid Id, decimal FromDiscountPercent, string ApproverRole)
{
    /// <summary>Builds the answer of a threshold.</summary>
    /// <param name="threshold">The threshold.</param>
    /// <returns>The answer.</returns>
    public static CrmDiscountThresholdDto From(CrmDiscountThreshold threshold)
    {
        ArgumentNullException.ThrowIfNull(threshold);
        return new CrmDiscountThresholdDto(threshold.Id, threshold.FromDiscountPercent, threshold.ApproverRole);
    }
}
