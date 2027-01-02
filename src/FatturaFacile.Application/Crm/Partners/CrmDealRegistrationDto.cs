// <copyright file="CrmDealRegistrationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>A deal registration.</summary>
/// <param name="Id">The id.</param>
/// <param name="PartnerId">The partner.</param>
/// <param name="OpportunityId">The opportunity.</param>
/// <param name="CustomerName">The customer.</param>
/// <param name="ExpectedAmount">The expected amount.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Status">The status.</param>
/// <param name="ConflictsWithId">The registration already protecting the customer.</param>
/// <param name="RegisteredOn">The registration day.</param>
/// <param name="ExpiresOn">The last protected day.</param>
/// <param name="DecisionReason">The reason of a rejection.</param>
/// <param name="DecidedAt">When it was decided.</param>
/// <param name="Partner">The partner name.</param>
public sealed record CrmDealRegistrationDto(
    Guid Id,
    Guid PartnerId,
    Guid? OpportunityId,
    string CustomerName,
    decimal ExpectedAmount,
    string Currency,
    string Status,
    Guid? ConflictsWithId,
    DateOnly RegisteredOn,
    DateOnly ExpiresOn,
    string? DecisionReason,
    DateTime? DecidedAt,
    CrmPartnerRefDto? Partner)
{
    /// <summary>Builds the answer of a registration.</summary>
    /// <param name="deal">The registration.</param>
    /// <param name="partner">Its partner.</param>
    /// <returns>The answer.</returns>
    public static CrmDealRegistrationDto From(CrmDealRegistration deal, CrmPartner? partner)
    {
        ArgumentNullException.ThrowIfNull(deal);
        return new CrmDealRegistrationDto(
            deal.Id,
            deal.PartnerId,
            deal.OpportunityId,
            deal.CustomerName,
            deal.ExpectedAmount,
            deal.Currency,
            deal.Status,
            deal.ConflictsWithId,
            deal.RegisteredOn,
            deal.ExpiresOn,
            deal.DecisionReason,
            deal.DecidedAt,
            partner is null ? null : new CrmPartnerRefDto(partner.Id, partner.Name));
    }
}
