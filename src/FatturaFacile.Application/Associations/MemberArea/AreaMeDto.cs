// <copyright file="AreaMeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Response payload for GET /api/v1/association-area/me.
/// </summary>
/// <param name="Roles">The caller's roles ("member", "guardian", "instructor").</param>
/// <param name="Contact">The caller's contact summary.</param>
/// <param name="Profile">The caller's own adult member profile, if any.</param>
/// <param name="Wards">Minor wards in the caller's care.</param>
public sealed record AreaMeDto(
    [property: JsonPropertyName("roles")] IReadOnlyList<string> Roles,
    [property: JsonPropertyName("contact")] AreaContactSummaryDto Contact,
    [property: JsonPropertyName("profile")] AreaMemberDto? Profile,
    [property: JsonPropertyName("wards")] IReadOnlyList<AreaMemberDto> Wards);
