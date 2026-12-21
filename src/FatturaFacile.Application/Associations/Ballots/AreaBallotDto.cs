// <copyright file="AreaBallotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Ballots;

/// <summary>
/// Represents an open ballot visible to the authenticated member-area caller.
/// </summary>
/// <param name="Id">The ballot identifier.</param>
/// <param name="MeetingId">The meeting identifier.</param>
/// <param name="Question">The ballot question.</param>
/// <param name="Options">The allowed voting options.</param>
/// <param name="IsSecret">Whether the ballot is secret.</param>
/// <param name="CanVoteSelf">Whether the caller can cast their own vote.</param>
/// <param name="CanVoteFor">Participant identifiers the caller can vote for by proxy.</param>
public sealed record AreaBallotDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("meeting_id")] Guid MeetingId,
    [property: JsonPropertyName("question")] string Question,
    [property: JsonPropertyName("options")] IReadOnlyList<string> Options,
    [property: JsonPropertyName("is_secret")] bool IsSecret,
    [property: JsonPropertyName("can_vote_self")] bool CanVoteSelf,
    [property: JsonPropertyName("can_vote_for")] IReadOnlyList<Guid> CanVoteFor);
