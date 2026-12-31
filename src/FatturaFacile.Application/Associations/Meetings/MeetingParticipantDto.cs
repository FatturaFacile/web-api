// <copyright file="MeetingParticipantDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>A participant of a meeting.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="MeetingId">The meeting.</param>
/// <param name="MemberId">The member.</param>
/// <param name="IsEligibleVoter">Whether the participant may vote.</param>
/// <param name="Attendance">The attendance state.</param>
/// <param name="AttendanceRecordedAt">When attendance was recorded (UTC).</param>
/// <param name="ProxyHolderId">Who holds the proxy.</param>
public sealed record MeetingParticipantDto(
    Guid Id,
    Guid MeetingId,
    Guid MemberId,
    bool IsEligibleVoter,
    string Attendance,
    DateTime? AttendanceRecordedAt,
    Guid? ProxyHolderId);
