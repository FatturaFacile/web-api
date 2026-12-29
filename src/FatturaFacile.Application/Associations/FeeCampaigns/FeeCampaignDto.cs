// <copyright file="FeeCampaignDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>A yearly fee campaign.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="FiscalYear">The year.</param>
/// <param name="CampaignName">The name.</param>
/// <param name="BillingDate">The billing day.</param>
/// <param name="DueDate">The due day.</param>
/// <param name="Jurisdiction">The jurisdiction.</param>
/// <param name="PaymentChannel">The payment channel.</param>
/// <param name="IncludeOpenAmountDonationSlip">Whether the notices carry a donation slip.</param>
/// <param name="MembershipTypeIds">The membership types charged; every type when null.</param>
/// <param name="Status">The status.</param>
/// <param name="MembersCount">The members in the run.</param>
/// <param name="ProcessedCount">The members handled.</param>
/// <param name="GeneratedInvoicesCount">The fees charged.</param>
/// <param name="TotalBilledAmount">The billed total.</param>
/// <param name="TotalCollectedAmount">The collected total.</param>
/// <param name="StartedAt">The start of the run.</param>
/// <param name="FinishedAt">The end of the run.</param>
/// <param name="CreatedAt">The creation instant.</param>
public sealed record FeeCampaignDto(
    Guid Id,
    int FiscalYear,
    string CampaignName,
    DateOnly BillingDate,
    DateOnly DueDate,
    string Jurisdiction,
    string PaymentChannel,
    bool IncludeOpenAmountDonationSlip,
    IReadOnlyList<Guid>? MembershipTypeIds,
    string Status,
    int MembersCount,
    int ProcessedCount,
    int GeneratedInvoicesCount,
    decimal TotalBilledAmount,
    decimal TotalCollectedAmount,
    DateTime? StartedAt,
    DateTime? FinishedAt,
    DateTime? CreatedAt)
{
    /// <summary>Maps a campaign.</summary>
    /// <param name="campaign">The campaign.</param>
    /// <returns>The result.</returns>
    public static FeeCampaignDto From(AssociationFeeCampaign campaign)
    {
        ArgumentNullException.ThrowIfNull(campaign);
        return new FeeCampaignDto(
            campaign.Id,
            campaign.FiscalYear,
            campaign.CampaignName,
            campaign.BillingDate,
            campaign.DueDate,
            campaign.Jurisdiction,
            campaign.PaymentChannel,
            campaign.IncludeOpenAmountDonationSlip,
            TypeIds(campaign),
            campaign.Status,
            campaign.MembersCount,
            campaign.ProcessedCount,
            campaign.GeneratedInvoicesCount,
            campaign.TotalBilledAmount,
            campaign.TotalCollectedAmount,
            campaign.StartedAt,
            campaign.FinishedAt,
            campaign.CreatedAt);
    }

    /// <summary>The membership types a campaign is limited to.</summary>
    /// <param name="campaign">The campaign.</param>
    /// <returns>The identifiers, or <see langword="null"/> for every type.</returns>
    public static IReadOnlyList<Guid>? TypeIds(AssociationFeeCampaign campaign)
    {
        ArgumentNullException.ThrowIfNull(campaign);
        return campaign.MembershipTypeIdsJson is { } json ? JsonSerializer.Deserialize<List<Guid>>(json) : null;
    }
}
