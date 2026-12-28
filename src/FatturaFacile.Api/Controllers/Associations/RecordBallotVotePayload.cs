// <copyright file="RecordBallotVotePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>A vote given in person.</summary>
/// <param name="Choice">The choice.</param>
/// <param name="ParticipantId">The participant.</param>
/// <param name="OnBehalfOf">The represented participant.</param>
public sealed record RecordBallotVotePayload(
    [property: JsonPropertyName("choice")] string? Choice,
    [property: JsonPropertyName("participant_id")] Guid? ParticipantId,
    [property: JsonPropertyName("on_behalf_of")] Guid? OnBehalfOf);
