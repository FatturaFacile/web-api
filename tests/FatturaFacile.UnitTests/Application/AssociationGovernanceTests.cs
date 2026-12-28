// <copyright file="AssociationGovernanceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Ballots;
using FatturaFacile.Application.Associations.Bookings;
using FatturaFacile.Application.Associations.Books;
using FatturaFacile.Application.Associations.Meetings;
using FatturaFacile.Domain.Associations;

namespace FatturaFacile.UnitTests.Application;

/// <summary>Unit tests of the validation and mapping rules of ballots, bookings and the archive (T2-9).</summary>
public sealed class AssociationGovernanceTests
{
    /// <summary>A booking needs a resource and a period that ends after it starts.</summary>
    [Fact]
    public void Booking_IsValidated()
    {
        var validator = new CreateBookingCommandValidator();
        var start = new DateTime(2030, 1, 1, 10, 0, 0, DateTimeKind.Utc);

        Assert.True(validator.Validate(new CreateBookingCommand(Guid.NewGuid(), start, start.AddHours(1), null, null, null)).IsValid);
        Assert.False(validator.Validate(new CreateBookingCommand(null, null, null, null, null, null)).IsValid);
        Assert.False(validator.Validate(new CreateBookingCommand(Guid.NewGuid(), start, start, null, null, new string('x', 256))).IsValid);
    }

    /// <summary>An instant without offset is read as UTC.</summary>
    [Fact]
    public void BookingClock_ReadsUtc()
    {
        var value = new DateTime(2030, 1, 1, 10, 0, 0, DateTimeKind.Unspecified);

        Assert.Equal(DateTimeKind.Utc, BookingClock.ToUtc(value).Kind);
        Assert.Equal(10, BookingClock.ToUtc(value).Hour);
        var local = DateTime.SpecifyKind(value, DateTimeKind.Local);
        Assert.Equal(local.ToUniversalTime(), BookingClock.ToUtc(local));
    }

    /// <summary>Decisions, in-person votes and archive filters are validated.</summary>
    [Fact]
    public void GovernanceInputs_AreValidated()
    {
        Assert.False(new DecideAgendaItemCommandValidator().Validate(new DecideAgendaItemCommand(Guid.NewGuid(), null, null)).IsValid);
        Assert.True(new DecideAgendaItemCommandValidator().Validate(new DecideAgendaItemCommand(Guid.NewGuid(), false, "no")).IsValid);
        Assert.False(new RecordBallotVoteCommandValidator().Validate(new RecordBallotVoteCommand(Guid.NewGuid(), null, null, string.Empty)).IsValid);
        Assert.True(new SearchArchiveQueryValidator().Validate(new SearchArchiveQuery(null, null, null, "board", null)).IsValid);
        Assert.False(new SearchArchiveQueryValidator().Validate(new SearchArchiveQuery(new string('x', 201), null, null, "club", null)).IsValid);
    }

    /// <summary>The view of a ballot reads its options and stored result.</summary>
    [Fact]
    public void Ballot_IsMapped()
    {
        var ballot = new AssociationBallot
        {
            Question = "Q",
            ResultsJson = /*lang=json,strict*/ """{"eligible":2,"voters":1,"counts":{"yes":1},"outcome":"approved"}""",
        };

        var view = BallotMapping.ToDto(ballot, 1, null);

        Assert.Equal(["yes", "no", "abstain"], view.Options);
        Assert.Equal("approved", view.Results!.Outcome);
        Assert.Null(view.Results.ByPerson);
    }
}
