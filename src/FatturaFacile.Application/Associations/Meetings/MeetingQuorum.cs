// <copyright file="MeetingQuorum.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Computes the quorum of a meeting.</summary>
public static class MeetingQuorum
{
    /// <summary>Counts the eligible voters present or represented.</summary>
    /// <param name="meeting">The meeting.</param>
    /// <param name="participants">The participants of the meeting.</param>
    /// <param name="call">first or second; the call it was held on when not given.</param>
    /// <returns>The quorum; without a configured share it is reached as soon as somebody counts.</returns>
    public static MeetingQuorumDto Compute(AssociationMeeting meeting, IReadOnlyList<AssociationMeetingParticipant> participants, string? call = null)
    {
        ArgumentNullException.ThrowIfNull(meeting);
        ArgumentNullException.ThrowIfNull(participants);
        var voters = participants.Where(p => p.IsEligibleVoter).ToList();
        var attending = voters.Where(p => IsAttending(p.Attendance)).Select(p => p.Id).ToHashSet();
        var represented = voters.Count(p => p.ProxyHolderId is { } holder && attending.Contains(holder));
        var counted = attending.Count + represented;
        var held = call ?? meeting.HeldOnCall ?? "first";
        var percent = string.Equals(held, "second", StringComparison.Ordinal) ? meeting.SecondCallQuorumPercent : meeting.FirstCallQuorumPercent;
        int? required = percent is { } share ? (int)Math.Ceiling(voters.Count * share / 100m) : null;
        var reached = counted > 0 && (required is null || counted >= required);
        return new MeetingQuorumDto(held, voters.Count, attending.Count, represented, counted, percent, required, percent is not null, reached);
    }

    /// <summary>Tells whether an attendance state counts as present.</summary>
    /// <param name="attendance">The state.</param>
    /// <returns><see langword="true"/> for present and online.</returns>
    public static bool IsAttending(string attendance) =>
        string.Equals(attendance, "present", StringComparison.Ordinal) || string.Equals(attendance, "online", StringComparison.Ordinal);
}
