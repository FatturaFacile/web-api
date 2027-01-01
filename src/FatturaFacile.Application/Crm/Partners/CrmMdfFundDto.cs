// <copyright file="CrmMdfFundDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>A market development fund.</summary>
/// <param name="Id">The id.</param>
/// <param name="PartnerId">The partner.</param>
/// <param name="FiscalYear">The year.</param>
/// <param name="AllocatedAmount">The allocated amount.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Summary">The use.</param>
/// <param name="Partner">The partner name.</param>
public sealed record CrmMdfFundDto(
    Guid Id,
    Guid PartnerId,
    int FiscalYear,
    decimal AllocatedAmount,
    string Currency,
    CrmMdfSummaryDto Summary,
    CrmPartnerRefDto? Partner)
{
    /// <summary>Builds the answer of a fund.</summary>
    /// <param name="fund">The fund.</param>
    /// <param name="claims">Its claims.</param>
    /// <param name="partner">Its partner.</param>
    /// <returns>The answer.</returns>
    public static CrmMdfFundDto From(CrmMdfFund fund, IReadOnlyCollection<CrmMdfClaim> claims, CrmPartner? partner)
    {
        ArgumentNullException.ThrowIfNull(fund);
        return new CrmMdfFundDto(
            fund.Id,
            fund.PartnerId,
            fund.FiscalYear,
            fund.AllocatedAmount,
            fund.Currency,
            CrmMdfSummaryDto.Of(fund, claims),
            partner is null ? null : new CrmPartnerRefDto(partner.Id, partner.Name));
    }
}
