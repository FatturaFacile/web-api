// <copyright file="BallotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Ballots;

/// <summary>A ballot.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="MeetingId">The meeting.</param>
/// <param name="AgendaItemId">The agenda item.</param>
/// <param name="Question">The question.</param>
/// <param name="Options">The options.</param>
/// <param name="IsSecret">Secret ballot.</param>
/// <param name="MajorityRule">The majority rule.</param>
/// <param name="QualifiedPercent">The qualified share.</param>
/// <param name="Status">The status.</param>
/// <param name="OpenedAt">When it opened.</param>
/// <param name="ClosedAt">When it closed.</param>
/// <param name="Results">The stored result.</param>
/// <param name="Voters">The people who voted.</param>
/// <param name="LiveResults">The running counts of an open ballot that is not closed.</param>
public sealed record BallotDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("meeting_id")] Guid MeetingId,
    [property: JsonPropertyName("agenda_item_id")] Guid? AgendaItemId,
    [property: JsonPropertyName("question")] string Question,
    [property: JsonPropertyName("options")] IReadOnlyList<string> Options,
    [property: JsonPropertyName("is_secret")] bool IsSecret,
    [property: JsonPropertyName("majority_rule")] string MajorityRule,
    [property: JsonPropertyName("qualified_percent")] decimal? QualifiedPercent,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("opened_at")] DateTime? OpenedAt,
    [property: JsonPropertyName("closed_at")] DateTime? ClosedAt,
    [property: JsonPropertyName("results")] BallotTallyDto? Results,
    [property: JsonPropertyName("voters")] int Voters,
    [property: JsonPropertyName("live_results")] BallotTallyDto? LiveResults);
