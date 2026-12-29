// <copyright file="MemberSocialRoleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>An office a person holds over a period.</summary>
/// <param name="Id">The assignment.</param>
/// <param name="SocialRoleId">The office.</param>
/// <param name="Code">The office code.</param>
/// <param name="Name">The office name.</param>
/// <param name="ValidFrom">The first day.</param>
/// <param name="ValidTo">The last day.</param>
/// <param name="Notes">The notes.</param>
public sealed record MemberSocialRoleDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("social_role_id")] Guid SocialRoleId,
    [property: JsonPropertyName("code")] string? Code,
    [property: JsonPropertyName("name")] string? Name,
    [property: JsonPropertyName("valid_from")] DateOnly ValidFrom,
    [property: JsonPropertyName("valid_to")] DateOnly? ValidTo,
    [property: JsonPropertyName("notes")] string? Notes);
