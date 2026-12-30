// <copyright file="RecordMeetingAttendanceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Records who is present and who is absent.</summary>
/// <param name="MeetingId">The meeting.</param>
/// <param name="Entries">The attendance per participant.</param>
public sealed record RecordMeetingAttendanceCommand(Guid MeetingId, IReadOnlyList<MeetingAttendanceEntry>? Entries) : IRequest<MeetingQuorumDto>;
