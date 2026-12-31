// <copyright file="MeetingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>A meeting; agenda, attachments, participants and quorum are filled when a single meeting is shown.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Body">The body.</param>
/// <param name="BodyName">The name of another body.</param>
/// <param name="Title">The title.</param>
/// <param name="Subject">The subject.</param>
/// <param name="ScheduledAt">The first call.</param>
/// <param name="SecondCallAt">The second call.</param>
/// <param name="Location">The place.</param>
/// <param name="OnlineUrl">The online address.</param>
/// <param name="Status">draft, convened, held, closed or cancelled.</param>
/// <param name="FirstCallQuorumPercent">The quorum of the first call.</param>
/// <param name="SecondCallQuorumPercent">The quorum of the second call.</param>
/// <param name="ProxiesAllowed">Whether proxies are accepted.</param>
/// <param name="ConvenedAt">When the notice first left.</param>
/// <param name="HeldAt">When it was opened.</param>
/// <param name="HeldOnCall">The call it was held on.</param>
/// <param name="ClosedAt">When it was closed.</param>
public sealed record MeetingDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("body")] string Body,
    [property: JsonPropertyName("body_name")] string? BodyName,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("subject")] string? Subject,
    [property: JsonPropertyName("scheduled_at")] DateTime? ScheduledAt,
    [property: JsonPropertyName("second_call_at")] DateTime? SecondCallAt,
    [property: JsonPropertyName("location")] string? Location,
    [property: JsonPropertyName("online_url")] string? OnlineUrl,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("first_call_quorum_percent")] decimal? FirstCallQuorumPercent,
    [property: JsonPropertyName("second_call_quorum_percent")] decimal? SecondCallQuorumPercent,
    [property: JsonPropertyName("proxies_allowed")] bool ProxiesAllowed,
    [property: JsonPropertyName("convened_at")] DateTime? ConvenedAt,
    [property: JsonPropertyName("held_at")] DateTime? HeldAt,
    [property: JsonPropertyName("held_on_call")] string? HeldOnCall,
    [property: JsonPropertyName("closed_at")] DateTime? ClosedAt)
{
    /// <summary>Gets the agenda.</summary>
    [JsonPropertyName("agenda_items")]
    public IReadOnlyList<AgendaItemDto>? AgendaItems { get; init; }

    /// <summary>Gets the attachments.</summary>
    [JsonPropertyName("attachments")]
    public IReadOnlyList<MeetingAttachmentDto>? Attachments { get; init; }

    /// <summary>Gets the participants.</summary>
    [JsonPropertyName("participants")]
    public IReadOnlyList<MeetingRosterEntryDto>? Participants { get; init; }

    /// <summary>Gets the quorum.</summary>
    [JsonPropertyName("quorum")]
    public MeetingQuorumDto? Quorum { get; init; }
}
