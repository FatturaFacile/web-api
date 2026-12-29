// <copyright file="AddParticipantsPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The people to call to a meeting.</summary>
/// <param name="Source">Members, board, registry_type or selected.</param>
/// <param name="MemberIds">The selection.</param>
/// <param name="RegistryTypeId">The registry type.</param>
/// <param name="SocialRoleIds">The offices.</param>
/// <param name="Eligible">Whether the adults can vote.</param>
public sealed record AddParticipantsPayload(
    [property: JsonPropertyName("source")] string? Source,
    [property: JsonPropertyName("member_ids")] IReadOnlyList<Guid>? MemberIds,
    [property: JsonPropertyName("registry_type_id")] Guid? RegistryTypeId,
    [property: JsonPropertyName("social_role_ids")] IReadOnlyList<Guid>? SocialRoleIds,
    [property: JsonPropertyName("eligible")] bool? Eligible);
