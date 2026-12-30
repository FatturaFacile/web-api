// <copyright file="MemberDirectoryFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.NonProfit;

/// <summary>The filters of the member directory.</summary>
/// <param name="Search">Text in the name or email.</param>
/// <param name="Status">Only this status of the person.</param>
/// <param name="MembershipTypeId">Only people with an active membership of this category.</param>
/// <param name="FamilyId">Only this household.</param>
/// <param name="VotingRights">Only people with, or without, the voting right.</param>
/// <param name="Dues">Only this state of the dues ("settled", "attention", "overdue").</param>
public sealed record MemberDirectoryFilter(string? Search, string? Status, Guid? MembershipTypeId, Guid? FamilyId, bool? VotingRights, string? Dues);
