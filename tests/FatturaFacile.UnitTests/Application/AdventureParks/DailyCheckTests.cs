// <copyright file="DailyCheckTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.DailyChecks;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AdventureParks;

public sealed class DailyCheckTests
{
    public static RecordDailyCheckCommand Check(bool ok = true, DateOnly? day = null, string by = "Luca") => new()
    {
        CheckDate = day ?? AdventureParksHarness.Today,
        CheckedByName = by,
        Signature = "data:image/png;base64,AA",
        Notes = "windy",
        Items = [new DailyCheckItemInput("cables_tension", Ok: true, Notes: null), new DailyCheckItemInput("safety_nets", ok, Notes: ok ? null : "torn")],
    };

    public static async Task<string[]> FailuresAsync(RecordDailyCheckCommand command)
    {
        var result = await new RecordDailyCheckCommandValidator().ValidateAsync(command);
        return [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
    }

    [Fact]
    public async Task Record_StoresTheSignedCheckAndFailsItWhenAPointIsNotOk()
    {
        var harness = new AdventureParksHarness();
        var handler = new RecordDailyCheckCommandHandler(harness.DailyChecks, harness.UnitOfWork.Object);

        var passing = await handler.Handle(Check(), default);
        var failing = await handler.Handle(Check(ok: false), default);

        Assert.Equal(2, harness.DailyChecks.Added.Count);
        Assert.Equal(2, harness.Saves);
        Assert.Equal(InspectionOutcomes.Pass, passing.Outcome);
        Assert.Equal(InspectionOutcomes.Fail, failing.Outcome);
        Assert.Equal("Luca", failing.CheckedByName);
        Assert.Equal("windy", failing.Notes);
        Assert.Equal("data:image/png;base64,AA", failing.Signature);
        Assert.Equal(new DailyCheckItem("safety_nets", Ok: false, Notes: "torn"), failing.Items[1]);
        Assert.Equal(AdventureParksHarness.Today, failing.CheckDate);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Reader_ReturnsTheLatestCheckOfTheDay()
    {
        var harness = new AdventureParksHarness();
        var handler = new RecordDailyCheckCommandHandler(harness.DailyChecks, harness.UnitOfWork.Object);
        _ = await handler.Handle(Check(by: "First"), default);
        await Task.Delay(5);
        var second = await handler.Handle(Check(by: "Second"), default);
        _ = await handler.Handle(Check(day: AdventureParksHarness.Today.AddDays(1), by: "Tomorrow"), default);

        var latest = await harness.Checks.ForDayAsync(AdventureParksHarness.Today, default);
        var none = await harness.Checks.ForDayAsync(AdventureParksHarness.Today.AddDays(-5), default);

        Assert.Equal(second.Id, latest!.Id);
        Assert.Null(none);
    }

    [Fact]
    public async Task Get_DefaultsToTodayAndAnswersNothingWhenTheDayHasNoCheck()
    {
        var harness = new AdventureParksHarness();
        var recorder = new RecordDailyCheckCommandHandler(harness.DailyChecks, harness.UnitOfWork.Object);
        var handler = new GetDailyCheckQueryHandler(harness.Checks, harness.Clock.Object);
        _ = await recorder.Handle(Check(day: new DateOnly(2026, 6, 10)), default);

        var empty = await handler.Handle(new GetDailyCheckQuery(null), default);
        var emptyText = await handler.Handle(new GetDailyCheckQuery(string.Empty), default);
        var other = await handler.Handle(new GetDailyCheckQuery("2026-06-10"), default);
        _ = await recorder.Handle(Check(), default);
        var today = await handler.Handle(new GetDailyCheckQuery(null), default);

        Assert.Null(empty);
        Assert.Null(emptyText);
        Assert.Equal(new DateOnly(2026, 6, 10), other!.CheckDate);
        Assert.Equal(AdventureParksHarness.Today, today!.CheckDate);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("", true)]
    [InlineData("2026-06-15", true)]
    [InlineData("15-06-2026", false)]
    [InlineData("2026-6-5", false)]
    [InlineData("2026-13-01", false)]
    [InlineData("tomorrow", false)]
    public async Task Get_ValidatesTheDateFormat(string? date, bool valid) =>
        Assert.Equal(valid, (await new GetDailyCheckQueryValidator().ValidateAsync(new GetDailyCheckQuery(date))).IsValid);

    [Fact]
    public async Task Validator_AcceptsAFullCheck_AndRequiresTheMainFields()
    {
        Assert.Empty(await FailuresAsync(Check()));
        Assert.Equal(["check_date", "checked_by_name", "items", "signature"], await FailuresAsync(new RecordDailyCheckCommand()));
        Assert.Equal(["checked_by_name", "signature"], await FailuresAsync(Check() with { CheckedByName = " ", Signature = string.Empty }));
    }

    [Fact]
    public async Task Validator_ChecksTheLengthsAndTheNumberOfPoints()
    {
        var longValues = Check() with { CheckedByName = new string('n', 151), Signature = new string('s', 700_001), Notes = new string('x', 2001) };
        var noItems = Check() with { Items = [] };
        var tooMany = Check() with { Items = [.. Enumerable.Range(0, 51).Select(_ => new DailyCheckItemInput("signage", Ok: true, Notes: null))] };
        var fifty = Check() with { Items = [.. Enumerable.Range(0, 50).Select(_ => new DailyCheckItemInput("signage", Ok: true, Notes: null))] };

        Assert.Equal(["checked_by_name", "notes", "signature"], await FailuresAsync(longValues));
        Assert.Equal(["items"], await FailuresAsync(noItems));
        Assert.Equal(["items"], await FailuresAsync(tooMany));
        Assert.Empty(await FailuresAsync(fifty));
    }

    [Fact]
    public async Task Validator_ChecksEveryPoint()
    {
        var command = Check() with
        {
            Items =
            [
                new DailyCheckItemInput("unknown", Ok: true, Notes: null),
                new DailyCheckItemInput(null, null, null),
                new DailyCheckItemInput("signage", Ok: true, Notes: new string('n', 501)),
                new DailyCheckItemInput("first_aid_kit", Ok: false, Notes: new string('n', 500)),
            ],
        };

        Assert.Equal(["items.0.key", "items.1.key", "items.1.ok", "items.2.notes"], await FailuresAsync(command));
    }

    [Fact]
    public void TheDtoCarriesTheCreationTime()
    {
        var check = new DailyCourseCheck(AdventureParksHarness.Today, "Luca");
        check.Record([new DailyCheckItem("signage", Ok: true, Notes: null)]);

        var dto = DailyCheckDto.From(check);

        Assert.Equal(check.Id, dto.Id);
        Assert.Null(dto.CreatedAt);
        Assert.Throws<ArgumentNullException>(() => DailyCheckDto.From(null!));
    }
}
