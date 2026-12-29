// <copyright file="SocialRoleAssignmentFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>The values of an office given to a person.</summary>
/// <param name="SocialRoleId">The office.</param>
/// <param name="ValidFrom">The first day.</param>
/// <param name="ValidTo">The last day.</param>
/// <param name="Notes">The notes.</param>
public sealed record SocialRoleAssignmentFields(
    [property: JsonPropertyName("social_role_id")] string? SocialRoleId,
    [property: JsonPropertyName("valid_from")] string? ValidFrom,
    [property: JsonPropertyName("valid_to")] string? ValidTo,
    [property: JsonPropertyName("notes")] string? Notes);
