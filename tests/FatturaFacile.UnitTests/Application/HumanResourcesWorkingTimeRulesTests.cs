// <copyright file="HumanResourcesWorkingTimeRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.HumanResources.SelfService;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The time rules, the hash chain, the field rules and the records of the working time.</summary>
public sealed class HumanResourcesWorkingTimeRulesTests
{
    private static readonly DateTimeOffset Now = new(2027, 3, 10, 12, 0, 0, TimeSpan.Zero);

    /// <summary>Instants are written in the local time of the records, with winter and summer offsets.</summary>
    [Fact]
    public void Format_UsesTheLocalOffset()
    {
        Assert.Equal("2027-01-15T10:30:00+01:00", TimeClock.Format(new DateTime(2027, 1, 15, 9, 30, 0, DateTimeKind.Utc)));
        Assert.Equal("2027-07-15T11:30:00+02:00", TimeClock.Format(new DateTime(2027, 7, 15, 9, 30, 0, DateTimeKind.Unspecified)));
        Assert.Equal("2027-07-15T09:30:00Z", TimeClock.FormatUtc(new DateTime(2027, 7, 15, 9, 30, 0, DateTimeKind.Unspecified)));
        Assert.Equal(new DateOnly(2027, 1, 16), TimeClock.LocalDay(new DateTime(2027, 1, 15, 23, 30, 0, DateTimeKind.Utc)));
        Assert.Equal(DateTimeKind.Utc, TimeClock.AsUtc(DateTime.UnixEpoch).Kind);
    }

    /// <summary>A written instant is local time without an offset, taken as sent with one.</summary>
    [Fact]
    public void TryParse_ReadsLocalTime_AndOffsets()
    {
        Assert.True(TimeClock.TryParse("2027-01-15 10:30", out var local));
        Assert.Equal(new DateTime(2027, 1, 15, 9, 30, 0, DateTimeKind.Utc), local);
        Assert.True(TimeClock.TryParse("2027-07-15T10:30:00+02:00", out var withOffset));
        Assert.Equal(new DateTime(2027, 7, 15, 8, 30, 0, DateTimeKind.Utc), withOffset);
        Assert.True(TimeClock.TryParse("2027-07-15T08:30:00Z", out var zulu));
        Assert.Equal(withOffset, zulu);
        Assert.True(TimeClock.TryParse("2027-07-15", out var day));
        Assert.Equal(new DateTime(2027, 7, 14, 22, 0, 0, DateTimeKind.Utc), day);
        Assert.True(TimeClock.TryParse("2027-03-28 02:30", out var gap));
        Assert.Equal(new DateTime(2027, 3, 28, 1, 30, 0, DateTimeKind.Utc), gap);
        Assert.False(TimeClock.TryParse("tomorrow-ish", out _));
        Assert.False(TimeClock.TryParse("  ", out _));
        Assert.False(TimeClock.TryParse(null, out _));
    }

    /// <summary>The day boundaries and the cuts follow the local day.</summary>
    [Fact]
    public void Boundaries_FollowTheLocalDay()
    {
        Assert.Equal(new DateTime(2027, 1, 14, 23, 0, 0, DateTimeKind.Utc), TimeClock.StartOfDayUtc(new DateOnly(2027, 1, 15)));
        Assert.Equal(new DateTime(2027, 3, 10, 12, 34, 0, DateTimeKind.Utc), TimeClock.StartOfMinute(new DateTime(2027, 3, 10, 12, 34, 56, 789, DateTimeKind.Utc)));
        Assert.Equal(new DateTime(2027, 3, 10, 12, 34, 56, DateTimeKind.Utc), TimeClock.StartOfSecond(new DateTime(2027, 3, 10, 12, 34, 56, 789, DateTimeKind.Utc)));
    }

    /// <summary>The hash covers the content and the previous hash, whatever the order of the keys.</summary>
    [Fact]
    public void AuditChain_HashesContent_AndPreviousHash()
    {
        var tenant = Guid.NewGuid();
        var user = Guid.NewGuid();
        var at = new DateTime(2027, 3, 10, 12, 0, 0, DateTimeKind.Utc);
        var first = new TimeAuditContent(tenant, user, "TimeClockEvent", Guid.Empty, "Created", Before: null, new Dictionary<string, object?> { ["b"] = 1, ["a"] = "x" }, Guid.Empty, at);
        var reordered = first with { After = new Dictionary<string, object?> { ["a"] = "x", ["b"] = 1 } };
        var changed = first with { Action = "Deleted" };
        var anonymous = first with { UserId = null, EntityId = null, ActorId = null, Before = new Dictionary<string, object?>() };

        var hash = TimeAuditChain.ComputeHash(first, prevHash: null);

        Assert.Equal(64, hash.Length);
        Assert.Equal(hash, TimeAuditChain.ComputeHash(reordered, prevHash: null));
        Assert.NotEqual(hash, TimeAuditChain.ComputeHash(changed, prevHash: null));
        Assert.NotEqual(hash, TimeAuditChain.ComputeHash(first, "abc"));
        Assert.NotEqual(hash, TimeAuditChain.ComputeHash(anonymous, prevHash: null));
        Assert.Equal(/*lang=json,strict*/ "{\"a\":\"x\",\"b\":1}", TimeAuditChain.Canonical(first.After));
        Assert.Null(TimeAuditChain.Canonical(values: null));
    }

    /// <summary>The kinds, sources and locations are the documented ones.</summary>
    [Fact]
    public void Vocabulary_IsComplete()
    {
        Assert.True(ClockEventTypes.StartsWork(ClockEventTypes.In));
        Assert.True(ClockEventTypes.StartsWork(ClockEventTypes.BreakEnd));
        Assert.False(ClockEventTypes.StartsWork(ClockEventTypes.Out));
        Assert.False(ClockEventTypes.StartsWork(null));
        Assert.Equal(4, ClockEventTypes.All.Count);
        Assert.Equal(7, ClockSources.All.Count);
        Assert.True(WorkLocations.IsHomeBased(WorkLocations.Remote));
        Assert.True(WorkLocations.IsHomeBased(WorkLocations.SmartWorking));
        Assert.False(WorkLocations.IsHomeBased(WorkLocations.Office));
        Assert.False(WorkLocations.IsHomeBased(null));
        Assert.Equal(5, WorkLocations.All.Count);
    }

    /// <summary>A clock event needs its kind, and keeps source, texts, location and position in range.</summary>
    [Fact]
    public void ClockValidator_ReportsEveryField()
    {
        var validator = new RecordOwnClockEventCommandValidator();

        var empty = validator.Validate(new RecordOwnClockEventCommand());
        var invalid = validator.Validate(new RecordOwnClockEventCommand
        {
            EventType = new Optional<string?>("Lunch"),
            Source = new Optional<string?>("pigeon"),
            Note = new Optional<string?>(new string('n', 1001)),
            WorkLocation = new Optional<string?>("moon"),
            WorkLocationNote = new Optional<string?>(new string('n', 256)),
            GpsLat = new Optional<decimal?>(91m),
            GpsLng = new Optional<decimal?>(-181m),
        });
        var valid = validator.Validate(new RecordOwnClockEventCommand { EventType = new Optional<string?>("In"), GpsLat = new Optional<decimal?>(46m), GpsLng = new Optional<decimal?>(8m) });

        Assert.Equal(["event_type"], Fields(empty));
        foreach (var field in new[] { "event_type", "source", "note", "work_location", "work_location_note", "gps_lat", "gps_lng" })
        {
            Assert.Contains(field, Fields(invalid));
        }

        Assert.True(valid.IsValid);
    }

    /// <summary>A reason is needed for an entry in the past and for somebody else; an entry in the future is refused.</summary>
    [Fact]
    public void RecordValidator_RequiresAReason_ForThePastAndForOthers()
    {
        var me = Guid.NewGuid();
        var user = new Mock<ICurrentUserService>();
        _ = user.SetupGet(x => x.UserId).Returns(me);
        var validator = new RecordTimeEventCommandValidator(user.Object, new FixedClock(Now));
        var now = new RecordTimeEventCommand { EventType = new Optional<string?>("In") };

        Assert.True(validator.Validate(now).IsValid);
        Assert.True(validator.Validate(now with { EmployeeId = new Optional<Guid?>(me) }).IsValid);
        Assert.Contains("reason", Fields(validator.Validate(now with { EmployeeId = new Optional<Guid?>(Guid.NewGuid()) })));
        Assert.Contains("reason", Fields(validator.Validate(now with { OccurredAt = new Optional<string?>("2027-03-09 08:00") })));
        Assert.True(validator.Validate(now with { OccurredAt = new Optional<string?>("2027-03-09 08:00"), Reason = new Optional<string?>("Forgot to clock") }).IsValid);
        Assert.Contains("reason", Fields(validator.Validate(now with { OccurredAt = new Optional<string?>("2027-03-09 08:00"), Reason = new Optional<string?>("no") })));
        Assert.Contains("occurred_at", Fields(validator.Validate(now with { OccurredAt = new Optional<string?>("2027-03-11 08:00"), Reason = new Optional<string?>("Forgot") })));
        Assert.Contains("occurred_at", Fields(validator.Validate(now with { OccurredAt = new Optional<string?>("whenever"), Reason = new Optional<string?>("Forgot") })));
    }

    /// <summary>A correction keeps what is not sent, but what is sent cannot be empty; a deletion needs a reason.</summary>
    [Fact]
    public void CorrectionAndDeletionValidators_RequireTheReason()
    {
        var correct = new CorrectTimeEventCommandValidator(new FixedClock(Now));
        var delete = new DeleteTimeEventCommandValidator();

        Assert.Equal(["reason"], Fields(correct.Validate(new CorrectTimeEventCommand())));
        var empty = correct.Validate(new CorrectTimeEventCommand
        {
            EventType = new Optional<string?>(value: null),
            Source = new Optional<string?>(value: null),
            OccurredAt = new Optional<string?>(value: null),
            Reason = new Optional<string?>("fix"),
        });
        foreach (var field in new[] { "event_type", "source", "occurred_at" })
        {
            Assert.Contains(field, Fields(empty));
        }

        Assert.True(correct.Validate(new CorrectTimeEventCommand { OccurredAt = new Optional<string?>("2027-03-10 08:00"), Reason = new Optional<string?>("fix") }).IsValid);
        Assert.False(delete.Validate(new DeleteTimeEventCommand()).IsValid);
        Assert.False(delete.Validate(new DeleteTimeEventCommand { Reason = new Optional<string?>("x") }).IsValid);
        Assert.True(delete.Validate(new DeleteTimeEventCommand { Reason = new Optional<string?>("Entered twice") }).IsValid);
    }

    /// <summary>A day needs its date and minutes, cannot be in the future, and ends after it starts.</summary>
    [Fact]
    public void DailyRecordValidator_ChecksTheDay()
    {
        var validator = new SaveTimeDailyRecordCommandValidator(new FixedClock(Now));
        var valid = new SaveTimeDailyRecordCommand { Date = new Optional<DateOnly?>(new DateOnly(2027, 3, 9)), WorkedMinutes = new Optional<int?>(480) };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.Equal(["date", "worked_minutes"], Fields(validator.Validate(new SaveTimeDailyRecordCommand())));
        Assert.Contains("date", Fields(validator.Validate(valid with { Date = new Optional<DateOnly?>(new DateOnly(2027, 3, 11)) })));
        Assert.Contains("worked_minutes", Fields(validator.Validate(valid with { WorkedMinutes = new Optional<int?>(1441) })));
        Assert.Contains("worked_minutes", Fields(validator.Validate(valid with { WorkedMinutes = new Optional<int?>(-1) })));

        var reversed = validator.Validate(valid with { StartTime = new Optional<string?>("2027-03-09 17:00"), EndTime = new Optional<string?>("2027-03-09 08:00") });
        Assert.Contains("end_time", Fields(reversed));
        var texts = validator.Validate(valid with
        {
            Note = new Optional<string?>(new string('n', 1001)),
            WorkLocation = new Optional<string?>("moon"),
            WorkLocationNote = new Optional<string?>(new string('n', 256)),
            Reason = new Optional<string?>("x"),
        });
        foreach (var field in new[] { "note", "work_location", "work_location_note", "reason" })
        {
            Assert.Contains(field, Fields(texts));
        }
    }

    /// <summary>The holiday filters accept the cantons and the years of the calendar.</summary>
    [Fact]
    public void HolidayValidator_ChecksCantonAndYear()
    {
        var validator = new ListTimeHolidaysQueryValidator();

        Assert.True(validator.Validate(new ListTimeHolidaysQuery(Canton: null, Year: null)).IsValid);
        Assert.True(validator.Validate(new ListTimeHolidaysQuery("ti", 2027)).IsValid);
        Assert.Contains("canton", Fields(validator.Validate(new ListTimeHolidaysQuery("XX", Year: null))));
        Assert.Contains("year", Fields(validator.Validate(new ListTimeHolidaysQuery(Canton: null, 1800))));
        Assert.Contains("year", Fields(validator.Validate(new ListTimeHolidaysQuery(Canton: null, 2300))));
    }

    /// <summary>The period of an event list cannot end before it starts.</summary>
    [Fact]
    public void EventListValidator_ChecksThePeriod()
    {
        var validator = new ListTimeEventsQueryValidator();

        Assert.True(validator.Validate(new ListTimeEventsQuery(GridRequest.Default, EmployeeId: null, new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 2), IncludeDeleted: false)).IsValid);
        Assert.True(validator.Validate(new ListTimeEventsQuery(GridRequest.Default, EmployeeId: null, From: null, To: null, IncludeDeleted: true)).IsValid);
        Assert.Contains("to", Fields(validator.Validate(new ListTimeEventsQuery(GridRequest.Default, EmployeeId: null, new DateOnly(2027, 3, 2), new DateOnly(2027, 3, 1), IncludeDeleted: false))));
    }

    /// <summary>The own leave request needs its type, days and hours, and the withdrawal needs a reason.</summary>
    [Fact]
    public void OwnLeaveValidators_ReportEveryField()
    {
        var submit = new SubmitOwnLeaveRequestCommandValidator();
        var cancel = new CancelOwnLeaveRequestCommandValidator();

        var empty = submit.Validate(new SubmitOwnLeaveRequestCommand());
        foreach (var field in new[] { "leave_type_id", "start_date", "end_date", "total_hours" })
        {
            Assert.Contains(field, Fields(empty));
        }

        var invalid = submit.Validate(new SubmitOwnLeaveRequestCommand
        {
            LeaveTypeId = new Optional<Guid?>(Guid.NewGuid()),
            StartDate = new Optional<DateOnly?>(new DateOnly(2027, 5, 5)),
            EndDate = new Optional<DateOnly?>(new DateOnly(2027, 5, 1)),
            TotalHours = new Optional<decimal?>(8m),
            Reason = new Optional<string?>(new string('r', 1001)),
            MedicalCertificateRef = new Optional<string?>(new string('c', 121)),
        });
        foreach (var field in new[] { "end_date", "reason", "medical_certificate_ref" })
        {
            Assert.Contains(field, Fields(invalid));
        }

        Assert.False(cancel.Validate(new CancelOwnLeaveRequestCommand()).IsValid);
        Assert.False(cancel.Validate(new CancelOwnLeaveRequestCommand { Reason = new Optional<string?>("x") }).IsValid);
        Assert.True(cancel.Validate(new CancelOwnLeaveRequestCommand { Reason = new Optional<string?>("Plans changed") }).IsValid);
    }

    /// <summary>The working time errors carry their codes and fields.</summary>
    [Fact]
    public void Errors_CarryTheirCodes()
    {
        Assert.Equal("hr_time_user_not_found", HrErrors.TimeUserNotFound().Code);
        Assert.Equal("hr_time_event_not_found", HrErrors.TimeEventNotFound().Code);
        Assert.Equal("hr_time_forbidden", HrErrors.TimeForbidden().Code);
        Assert.Equal("hr_time_invalid_in_state", HrErrors.TimeInvalidInState("Off").Code);
        Assert.Equal("hr_time_event_voided", HrErrors.TimeEventVoided().Code);
        Assert.Equal("hr_time_correction_reason_required", HrErrors.TimeCorrectionReasonRequired().Code);
        Assert.Equal("03", HrErrors.TimePeriodClosed(2027, 3).Parameters["month"]);
    }

    private static string[] Fields(FluentValidation.Results.ValidationResult result) => [.. result.Errors.Select(x => x.PropertyName)];

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
