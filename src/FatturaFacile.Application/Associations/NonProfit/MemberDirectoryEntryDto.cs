// <copyright file="MemberDirectoryEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.NonProfit;

/// <summary>A row of the member directory. It carries no health or identity data.</summary>
/// <param name="Id">The person.</param>
/// <param name="MemberNumber">The card number of the membership.</param>
/// <param name="Name">The display name.</param>
/// <param name="Email">The email.</param>
/// <param name="Status">The status of the person.</param>
/// <param name="Category">The name of the membership category.</param>
/// <param name="MembershipTypeId">The membership category.</param>
/// <param name="Household">The household.</param>
/// <param name="VotingRights">Whether the person votes.</param>
/// <param name="JoinedOn">The day of joining.</param>
/// <param name="Dues">The state of the dues.</param>
public sealed record MemberDirectoryEntryDto(
    Guid Id,
    string? MemberNumber,
    string Name,
    string? Email,
    string Status,
    string? Category,
    Guid? MembershipTypeId,
    MemberDirectoryHouseholdDto? Household,
    bool VotingRights,
    DateOnly? JoinedOn,
    string Dues);
