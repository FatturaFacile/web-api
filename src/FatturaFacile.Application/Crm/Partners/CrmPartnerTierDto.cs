// <copyright file="CrmPartnerTierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>A partner tier.</summary>
/// <param name="Id">The id.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Rank">The rank.</param>
/// <param name="MinAnnualRevenue">The revenue needed.</param>
/// <param name="DiscountPercent">The discount.</param>
/// <param name="MdfPercent">The funds accrued.</param>
public sealed record CrmPartnerTierDto(Guid Id, string Code, string Name, int Rank, decimal MinAnnualRevenue, decimal DiscountPercent, decimal MdfPercent)
{
    /// <summary>Builds the answer of a tier.</summary>
    /// <param name="tier">The tier.</param>
    /// <returns>The answer.</returns>
    public static CrmPartnerTierDto From(CrmPartnerTier tier)
    {
        ArgumentNullException.ThrowIfNull(tier);
        return new CrmPartnerTierDto(tier.Id, tier.Code, tier.Name, tier.Rank, tier.MinAnnualRevenue, tier.DiscountPercent, tier.MdfPercent);
    }
}
