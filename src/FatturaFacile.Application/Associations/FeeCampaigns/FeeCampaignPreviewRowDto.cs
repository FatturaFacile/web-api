// <copyright file="FeeCampaignPreviewRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>What one member would be charged.</summary>
/// <param name="MemberId">The member.</param>
/// <param name="MembershipId">The membership.</param>
/// <param name="MemberName">The name.</param>
/// <param name="MembershipTypeId">The membership type.</param>
/// <param name="MembershipType">The name of the type.</param>
/// <param name="FeePlanId">The fee plan.</param>
/// <param name="FamilyId">The family.</param>
/// <param name="Position">The position in the family run.</param>
/// <param name="BaseAmount">The amount before the discount.</param>
/// <param name="DiscountPercentage">The family discount percentage.</param>
/// <param name="DiscountAmount">The family discount.</param>
/// <param name="FinalAmount">The amount due.</param>
/// <param name="Status">Either pending or waived.</param>
/// <param name="WaiveReason">Why it is waived.</param>
public sealed record FeeCampaignPreviewRowDto(
    Guid MemberId,
    Guid MembershipId,
    string MemberName,
    Guid MembershipTypeId,
    string MembershipType,
    Guid? FeePlanId,
    Guid? FamilyId,
    int? Position,
    decimal BaseAmount,
    decimal DiscountPercentage,
    decimal DiscountAmount,
    decimal FinalAmount,
    string Status,
    string? WaiveReason);
