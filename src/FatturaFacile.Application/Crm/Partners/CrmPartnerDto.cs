// <copyright file="CrmPartnerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>A partner.</summary>
/// <param name="Id">The id.</param>
/// <param name="AccountId">The account.</param>
/// <param name="TierId">The tier.</param>
/// <param name="Name">The name.</param>
/// <param name="PartnerType">The type.</param>
/// <param name="Status">The status.</param>
/// <param name="ContactEmail">The contact address.</param>
/// <param name="JoinedOn">When the partner joined.</param>
/// <param name="ClosedRevenue">The revenue won in the last twelve months.</param>
/// <param name="Tier">The tier details.</param>
public sealed record CrmPartnerDto(
    Guid Id,
    Guid? AccountId,
    Guid? TierId,
    string Name,
    string PartnerType,
    string Status,
    string? ContactEmail,
    DateOnly? JoinedOn,
    decimal ClosedRevenue,
    CrmPartnerTierDto? Tier)
{
    /// <summary>Builds the answer of a partner.</summary>
    /// <param name="partner">The partner.</param>
    /// <param name="tier">Its tier.</param>
    /// <returns>The answer.</returns>
    public static CrmPartnerDto From(CrmPartner partner, CrmPartnerTier? tier)
    {
        ArgumentNullException.ThrowIfNull(partner);
        return new CrmPartnerDto(
            partner.Id,
            partner.AccountId,
            partner.TierId,
            partner.Name,
            partner.PartnerType,
            partner.Status,
            partner.ContactEmail,
            partner.JoinedOn,
            partner.ClosedRevenue,
            tier is null ? null : CrmPartnerTierDto.From(tier));
    }
}
