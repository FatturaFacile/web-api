// <copyright file="AddMeetingParticipantsResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>The people added to a meeting.</summary>
/// <param name="Added">How many people were added.</param>
public sealed record AddMeetingParticipantsResultDto(
    [property: JsonPropertyName("added")] int Added);
