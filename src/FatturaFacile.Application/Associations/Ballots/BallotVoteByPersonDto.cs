// <copyright file="BallotVoteByPersonDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Ballots;

/// <summary>The choice of a person in an open ballot.</summary>
/// <param name="ParticipantId">The participant.</param>
/// <param name="Choice">The choice.</param>
public sealed record BallotVoteByPersonDto(
    [property: JsonPropertyName("participant_id")] Guid? ParticipantId,
    [property: JsonPropertyName("choice")] string Choice);
