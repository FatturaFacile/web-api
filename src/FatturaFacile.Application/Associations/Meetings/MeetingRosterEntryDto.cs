// <copyright file="MeetingRosterEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>A participant of a meeting with its name.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="MemberId">The member.</param>
/// <param name="Name">The name.</param>
/// <param name="IsEligibleVoter">Whether the participant may vote.</param>
/// <param name="Attendance">invited, present, online or absent.</param>
/// <param name="AttendanceRecordedAt">When attendance was recorded (UTC).</param>
/// <param name="ProxyHolderId">Who holds the proxy.</param>
public sealed record MeetingRosterEntryDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("member_id")] Guid MemberId,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("is_eligible_voter")] bool IsEligibleVoter,
    [property: JsonPropertyName("attendance")] string Attendance,
    [property: JsonPropertyName("attendance_recorded_at")] DateTime? AttendanceRecordedAt,
    [property: JsonPropertyName("proxy_holder_id")] Guid? ProxyHolderId);
