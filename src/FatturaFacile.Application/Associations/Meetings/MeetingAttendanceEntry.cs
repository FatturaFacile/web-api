// <copyright file="MeetingAttendanceEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>The attendance of one participant.</summary>
/// <param name="ParticipantId">The participant.</param>
/// <param name="Attendance">invited, present, online or absent.</param>
public sealed record MeetingAttendanceEntry(
    [property: JsonPropertyName("participant_id")] Guid ParticipantId,
    [property: JsonPropertyName("attendance")] string? Attendance);
