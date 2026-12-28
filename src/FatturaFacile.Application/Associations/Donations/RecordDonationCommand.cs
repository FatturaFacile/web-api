// <copyright file="RecordDonationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Donations;

/// <summary>Records a donation of money or in kind.</summary>
/// <param name="DonorId">The donor.</param>
/// <param name="CampaignId">The campaign.</param>
/// <param name="Kind">money or in_kind.</param>
/// <param name="Amount">The amount or value.</param>
/// <param name="InKindDescription">What was given in kind.</param>
/// <param name="ReceivedOn">The day.</param>
/// <param name="PaymentMethod">cash or bank.</param>
/// <param name="PaymentChannel">The channel of the payment.</param>
/// <param name="Purpose">The purpose.</param>
/// <param name="RevenueAccountId">The revenue account.</param>
/// <param name="CostCenterId">The cost centre.</param>
public sealed record RecordDonationCommand(
    Guid? DonorId,
    Guid? CampaignId,
    string? Kind,
    decimal? Amount,
    string? InKindDescription,
    DateOnly? ReceivedOn,
    string? PaymentMethod,
    string? PaymentChannel,
    string? Purpose,
    Guid? RevenueAccountId,
    Guid? CostCenterId) : IRequest<DonationDto>;
