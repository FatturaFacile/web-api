// <copyright file="DonationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Donations;

/// <summary>A donation.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="DonorId">The donor.</param>
/// <param name="CampaignId">The campaign.</param>
/// <param name="Kind">money or in_kind.</param>
/// <param name="Amount">The amount or value.</param>
/// <param name="InKindDescription">What was given in kind.</param>
/// <param name="ReceivedOn">The day.</param>
/// <param name="PaymentMethod">cash or bank.</param>
/// <param name="PaymentChannel">The channel of the payment.</param>
/// <param name="Purpose">The purpose.</param>
/// <param name="IsTaxDeductible">Whether it can appear in a tax certificate.</param>
/// <param name="NonDeductibleReason">Why it cannot.</param>
/// <param name="RevenueAccountId">The revenue account.</param>
/// <param name="CostCenterId">The cost centre.</param>
/// <param name="JournalEntryId">The posting.</param>
/// <param name="Status">The status.</param>
/// <param name="Receipts">The receipts.</param>
public sealed record DonationDto(
    Guid Id,
    Guid? DonorId,
    Guid? CampaignId,
    string Kind,
    decimal Amount,
    string? InKindDescription,
    DateOnly ReceivedOn,
    string? PaymentMethod,
    string? PaymentChannel,
    string? Purpose,
    bool IsTaxDeductible,
    string? NonDeductibleReason,
    Guid? RevenueAccountId,
    Guid? CostCenterId,
    Guid? JournalEntryId,
    string Status,
    IReadOnlyList<DonationReceiptDto> Receipts);
