// <copyright file="MembershipFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Memberships;

/// <summary>The values of a new membership.</summary>
/// <param name="MemberId">The person.</param>
/// <param name="YearId">The year.</param>
/// <param name="MembershipTypeId">The type.</param>
/// <param name="Activate">Whether to activate at once.</param>
public sealed record MembershipFields(
    [property: JsonPropertyName("member_id")] string? MemberId,
    [property: JsonPropertyName("year_id")] string? YearId,
    [property: JsonPropertyName("membership_type_id")] string? MembershipTypeId,
    [property: JsonPropertyName("activate")] bool Activate);
