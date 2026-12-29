// <copyright file="MeetingMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Maps meetings and their records to their views.</summary>
public static class MeetingMapping
{
    /// <summary>Maps a meeting.</summary>
    /// <param name="meeting">The meeting.</param>
    /// <returns>The view.</returns>
    public static MeetingDto ToDto(AssociationMeeting meeting)
    {
        ArgumentNullException.ThrowIfNull(meeting);
        return new MeetingDto(
            meeting.Id,
            meeting.Body,
            meeting.BodyName,
            meeting.Title,
            meeting.Subject,
            meeting.ScheduledAt,
            meeting.SecondCallAt,
            meeting.Location,
            meeting.OnlineUrl,
            meeting.Status,
            meeting.FirstCallQuorumPercent,
            meeting.SecondCallQuorumPercent,
            meeting.ProxiesAllowed,
            meeting.ConvenedAt,
            meeting.HeldAt,
            meeting.HeldOnCall,
            meeting.ClosedAt);
    }

    /// <summary>Maps a point of the agenda.</summary>
    /// <param name="item">The point.</param>
    /// <returns>The view.</returns>
    public static AgendaItemDto ToDto(AssociationMeetingAgendaItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return new AgendaItemDto(item.Id, item.MeetingId, item.Position, item.Title, item.Description, item.ApplicationId, item.Decision, item.DecisionNotes);
    }

    /// <summary>Maps an attachment.</summary>
    /// <param name="attachment">The attachment.</param>
    /// <returns>The view.</returns>
    public static MeetingAttachmentDto ToDto(AssociationMeetingAttachment attachment)
    {
        ArgumentNullException.ThrowIfNull(attachment);
        return new MeetingAttachmentDto(attachment.Id, attachment.MeetingId, attachment.OriginalName, attachment.MimeType, attachment.Size);
    }
}
