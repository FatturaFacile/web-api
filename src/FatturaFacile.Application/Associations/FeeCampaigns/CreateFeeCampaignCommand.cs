// <copyright file="CreateFeeCampaignCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>Prepares a fee campaign.</summary>
/// <param name="FiscalYear">The year.</param>
/// <param name="CampaignName">The name.</param>
/// <param name="BillingDate">The billing day.</param>
/// <param name="DueDate">The due day.</param>
/// <param name="PaymentChannel">The channel; the default of the jurisdiction when absent.</param>
/// <param name="IncludeOpenAmountDonationSlip">Whether the notices carry a donation slip (Switzerland only).</param>
/// <param name="MembershipTypeIds">The types to limit to.</param>
public sealed record CreateFeeCampaignCommand(
    int? FiscalYear,
    string? CampaignName,
    DateOnly? BillingDate,
    DateOnly? DueDate,
    string? PaymentChannel,
    bool IncludeOpenAmountDonationSlip,
    IReadOnlyList<Guid>? MembershipTypeIds) : IRequest<FeeCampaignDto>;
