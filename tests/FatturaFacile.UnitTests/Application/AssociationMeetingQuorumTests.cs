// <copyright file="AssociationMeetingQuorumTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Meetings;
using FatturaFacile.Domain.Associations;

namespace FatturaFacile.UnitTests.Application;

/// <summary>Tests of the quorum of a meeting and of its validation.</summary>
public sealed class AssociationMeetingQuorumTests
{
    /// <summary>Proxies count only when their holder attends, and the share of the call is rounded up.</summary>
    [Fact]
    public void Compute_CountsAttendingAndRepresented()
    {
        var meeting = new AssociationMeeting { FirstCallQuorumPercent = 50m };
        var holder = new AssociationMeetingParticipant { Attendance = "online" };
        var represented = new AssociationMeetingParticipant { Attendance = "absent", ProxyHolderId = holder.Id };
        var absent = new AssociationMeetingParticipant { Attendance = "absent" };
        var observer = new AssociationMeetingParticipant { Attendance = "present", IsEligibleVoter = false };

        var quorum = MeetingQuorum.Compute(meeting, [holder, represented, absent, observer]);

        Assert.Equal(3, quorum.Eligible);
        Assert.Equal(2, quorum.Counted);
        Assert.Equal(2, quorum.Required);
        Assert.True(quorum.Reached);
    }

    /// <summary>Without a share the quorum needs somebody; nobody counted never reaches it.</summary>
    [Fact]
    public void Compute_WithoutShare_NeedsSomebody()
    {
        var quorum = MeetingQuorum.Compute(new AssociationMeeting(), [new AssociationMeetingParticipant()], "second");

        Assert.False(quorum.Configured);
        Assert.False(quorum.Reached);
    }

    /// <summary>A new meeting needs body and title, another body needs its name, the second call follows the first.</summary>
    [Fact]
    public void SaveValidator_ChecksRequiredValues()
    {
        var validator = new SaveMeetingCommandValidator();
        var fields = new MeetingFields
        {
            Body = "other",
            Title = string.Empty,
            ScheduledAt = new DateTime(2027, 1, 2, 0, 0, 0, DateTimeKind.Utc),
            SecondCallAt = new DateTime(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc),
        };

        List<string> errors = [.. validator.Validate(new SaveMeetingCommand(Id: null, fields)).Errors.Select(e => e.PropertyName)];

        Assert.Contains("title", errors);
        Assert.Contains("body_name", errors);
        Assert.Contains("second_call_at", errors);
        Assert.True(validator.Validate(new SaveMeetingCommand(Guid.NewGuid(), new MeetingFields())).IsValid);
    }
}
