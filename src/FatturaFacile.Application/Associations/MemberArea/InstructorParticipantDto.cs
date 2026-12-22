// <copyright file="InstructorParticipantDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Participant summary visible to a course instructor (without fee information).
/// </summary>
/// <param name="MemberId">The member identifier.</param>
/// <param name="Name">The participant's display name.</param>
public sealed record InstructorParticipantDto(
    [property: JsonPropertyName("member_id")] Guid MemberId,
    [property: JsonPropertyName("name")] string Name);
