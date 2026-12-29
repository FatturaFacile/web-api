// <copyright file="MemberHouseholdDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.NonProfit;

/// <summary>The household and voting right of a person.</summary>
/// <param name="Id">The person.</param>
/// <param name="FamilyId">The household.</param>
/// <param name="IsHouseholdHead">Whether the person heads it.</param>
/// <param name="VotingRights">The right set on the person; null follows the category.</param>
public sealed record MemberHouseholdDto(Guid Id, Guid? FamilyId, bool IsHouseholdHead, bool? VotingRights);
