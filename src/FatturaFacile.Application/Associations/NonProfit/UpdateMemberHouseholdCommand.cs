// <copyright file="UpdateMemberHouseholdCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Associations.NonProfit;

/// <summary>Links a person to a household, marks the head and sets the voting right. Absent fields stay as they are.</summary>
/// <param name="MemberId">The person.</param>
/// <param name="FamilyId">The household; null unlinks.</param>
/// <param name="IsHouseholdHead">Whether the person heads it.</param>
/// <param name="VotingRights">The voting right; null follows the category.</param>
public sealed record UpdateMemberHouseholdCommand(Guid MemberId, Optional<Guid?> FamilyId, Optional<bool?> IsHouseholdHead, Optional<bool?> VotingRights)
    : IRequest<MemberHouseholdDto>;
