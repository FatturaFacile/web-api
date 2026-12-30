// <copyright file="AgendaItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>A point of the agenda.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="MeetingId">The meeting.</param>
/// <param name="Position">The position.</param>
/// <param name="Title">The title.</param>
/// <param name="Description">The description.</param>
/// <param name="ApplicationId">The enrolment application.</param>
/// <param name="Decision">The decision.</param>
/// <param name="DecisionNotes">The notes.</param>
public sealed record AgendaItemDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("meeting_id")] Guid MeetingId,
    [property: JsonPropertyName("position")] int Position,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("description")] string? Description,
    [property: JsonPropertyName("application_id")] Guid? ApplicationId,
    [property: JsonPropertyName("decision")] string? Decision,
    [property: JsonPropertyName("decision_notes")] string? DecisionNotes);
