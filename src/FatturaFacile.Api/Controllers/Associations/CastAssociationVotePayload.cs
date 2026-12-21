// <copyright file="CastAssociationVotePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>
/// Request payload for POST /api/v1/association-area/ballots/{id}/vote.
/// </summary>
/// <param name="Choice">The selected ballot option.</param>
/// <param name="OnBehalfOf">Optional represented participant identifier.</param>
/// <param name="ParticipantId">Optional participant identifier.</param>
public sealed record CastAssociationVotePayload(
    [property: JsonPropertyName("choice")] string Choice,
    [property: JsonPropertyName("on_behalf_of")] Guid? OnBehalfOf,
    [property: JsonPropertyName("participant_id")] Guid? ParticipantId);
