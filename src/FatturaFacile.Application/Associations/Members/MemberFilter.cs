// <copyright file="MemberFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Members;

/// <summary>The filters of the registry.</summary>
/// <param name="Status">Only this status.</param>
/// <param name="RegistryTypeId">Only the holders of this type today.</param>
/// <param name="SocialRoleId">Only the holders of this office.</param>
/// <param name="YearId">Only the people with a membership of this year.</param>
/// <param name="MembershipStatus">Only the people with a membership in this status.</param>
/// <param name="Search">Text in the name or email.</param>
public sealed record MemberFilter(
    string? Status = null,
    Guid? RegistryTypeId = null,
    Guid? SocialRoleId = null,
    Guid? YearId = null,
    string? MembershipStatus = null,
    string? Search = null);
