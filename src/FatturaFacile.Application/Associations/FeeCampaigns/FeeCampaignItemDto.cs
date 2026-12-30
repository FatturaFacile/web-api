// <copyright file="FeeCampaignItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>The fee of one member in a campaign.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="MemberId">The member.</param>
/// <param name="MemberName">The name.</param>
/// <param name="BaseAmount">The amount before the discount.</param>
/// <param name="DiscountAmount">The family discount.</param>
/// <param name="FinalAmount">The amount charged.</param>
/// <param name="PaymentChannel">The payment channel.</param>
/// <param name="Status">The status.</param>
/// <param name="WaiveReason">Why it is waived.</param>
/// <param name="FailureReason">Why the charge failed.</param>
public sealed record FeeCampaignItemDto(
    Guid Id,
    Guid MemberId,
    string MemberName,
    decimal BaseAmount,
    decimal DiscountAmount,
    decimal FinalAmount,
    string PaymentChannel,
    string Status,
    string? WaiveReason,
    string? FailureReason);
