// <copyright file="GuardianshipDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Guardians;

/// <summary>A guardian of a minor.</summary>
/// <param name="Id">The link.</param>
/// <param name="MinorMemberId">The minor.</param>
/// <param name="GuardianContactId">The guardian.</param>
/// <param name="Relationship">The relationship.</param>
/// <param name="IsPrimary">Whether the guardian comes first.</param>
/// <param name="ValidFrom">The first day.</param>
/// <param name="ValidTo">The last day.</param>
/// <param name="Guardian">The contact.</param>
public sealed record GuardianshipDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("minor_member_id")] Guid MinorMemberId,
    [property: JsonPropertyName("guardian_contact_id")] Guid GuardianContactId,
    [property: JsonPropertyName("relationship")] string Relationship,
    [property: JsonPropertyName("is_primary")] bool IsPrimary,
    [property: JsonPropertyName("valid_from")] DateOnly? ValidFrom,
    [property: JsonPropertyName("valid_to")] DateOnly? ValidTo,
    [property: JsonPropertyName("guardian")] GuardianContactDto? Guardian);
