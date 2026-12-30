// <copyright file="MinutesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>The minutes of a meeting.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="MeetingId">The meeting.</param>
/// <param name="Status">draft or approved.</param>
/// <param name="Title">The title.</param>
/// <param name="Body">The text.</param>
/// <param name="Number">The number in the meetings book.</param>
/// <param name="ApprovedAt">When they were approved.</param>
public sealed record MinutesDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("meeting_id")] Guid MeetingId,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("body")] string Body,
    [property: JsonPropertyName("number")] string? Number,
    [property: JsonPropertyName("approved_at")] DateTime? ApprovedAt);
