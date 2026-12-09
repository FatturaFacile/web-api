// <copyright file="AcademyLearningTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Academy.Common;
using FatturaFacile.Application.Academy.Learning;
using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Academy;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Academy;

public sealed class AcademyLearningTests
{
    [Fact]
    public async Task Progress_ReportsMissionsXpBadgesAndCertificates()
    {
        var harness = new AcademyHarness();
        var second = harness.AddTrack("second", 2);
        var first = harness.AddTrack("first");
        var done = harness.AddMission(first, "m1");
        _ = harness.AddMission(first, "m3", 3);
        var started = harness.AddMission(first, "m2", 2);
        _ = harness.AddProgress(done, completed: true);
        _ = harness.AddProgress(started);
        _ = harness.AddProgress(done, Guid.NewGuid(), completed: true);
        _ = harness.AddCertificate(first);

        var progress = await new GetAcademyProgressQueryHandler(harness.Learner, harness.Reader).Handle(new GetAcademyProgressQuery("de"), default);

        Assert.Equal(100, progress.TotalXp);
        Assert.Equal(["m1-badge"], progress.Badges);
        Assert.Equal([first.Id, second.Id], progress.Tracks.Select(t => t.Id));
        var track = progress.Tracks[0];
        Assert.Equal((3, 1, 33, 100), (track.MissionsTotal, track.MissionsCompleted, track.CompletionPercent, track.XpEarned));
        Assert.Equal("ACA-CODE", track.CertificateCode);
        Assert.Equal("first DE", track.Title);
        Assert.Equal("first description", track.Description);
        Assert.Equal(["completed", "started", "not_started"], track.Missions.Select(m => m.Status));
        Assert.Equal("Press", track.Missions[0].TourSteps[0].Text);
        Assert.True(track.Missions[0].RequiresSandbox);
        Assert.Equal(0, progress.Tracks[1].CompletionPercent);
    }

    [Fact]
    public async Task TracksAndTrack_AreReadAndAnUnknownTrackIsNotFound()
    {
        var harness = new AcademyHarness();
        var track = harness.AddTrack("only");

        var list = await new ListAcademyTracksQueryHandler(harness.Learner, harness.Reader).Handle(new ListAcademyTracksQuery(null), default);
        var handler = new GetAcademyTrackQueryHandler(harness.Learner, harness.Reader);
        var one = await handler.Handle(new GetAcademyTrackQuery(track.Id, null), default);

        Assert.Equal(track.Id, Assert.Single(list).Id);
        Assert.Equal("only", one.Code);
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetAcademyTrackQuery(Guid.NewGuid(), null), default));
        Assert.Equal(AcademyErrors.TrackNotFound, error.Code);
    }

    [Theory]
    [InlineData("fr", "it", "fr-CH")]
    [InlineData(null, "de", "de-CH")]
    [InlineData(null, null, null)]
    public void Learner_ResolvesTheLanguage(string? requested, string? userLocale, string? expected)
    {
        var harness = new AcademyHarness();
        harness.CurrentUser.SetupGet(u => u.Locale).Returns(userLocale);

        var locale = harness.Learner.Locale(requested);

        Assert.Equal(expected ?? AcademyLocales.FromInput(System.Globalization.CultureInfo.CurrentUICulture.Name), locale);
    }

    [Fact]
    public void Learner_NeedsAUserAndATenant()
    {
        var learner = new AcademyLearner(Mock.Of<FatturaFacile.Application.Abstractions.ICurrentUserService>(), Mock.Of<FatturaFacile.Application.Abstractions.ITenantProvider>());

        _ = Assert.Throws<UnauthenticatedException>(() => learner.RequireUserId());
        _ = Assert.Throws<ForbiddenAccessException>(() => learner.RequireTenantId());
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("", true)]
    [InlineData("it-IT", true)]
    [InlineData("fr", true)]
    [InlineData("es", false)]
    public void LocaleValidators_AcceptOnlyTheAcademyLanguages(string? locale, bool valid)
    {
        Assert.Equal(valid, new GetAcademyProgressQueryValidator().Validate(new GetAcademyProgressQuery(locale)).IsValid);
        Assert.Equal(valid, new ListAcademyTracksQueryValidator().Validate(new ListAcademyTracksQuery(locale)).IsValid);
        Assert.Equal(valid, new GetAcademyTrackQueryValidator().Validate(new GetAcademyTrackQuery(Guid.Empty, locale)).IsValid);
        Assert.Equal(valid, new StartAcademyMissionCommandValidator().Validate(new StartAcademyMissionCommand(Guid.Empty, locale)).IsValid);
        Assert.Equal(valid, new VerifyAcademyMissionStepQueryValidator().Validate(new VerifyAcademyMissionStepQuery(Guid.Empty, locale)).IsValid);
    }

    [Fact]
    public async Task Start_CreatesTheProgressOnce()
    {
        var harness = new AcademyHarness();
        var mission = harness.AddMission(harness.AddTrack("t"), "m");
        var handler = Start(harness);

        var first = await handler.Handle(new StartAcademyMissionCommand(mission.Id, null), default);
        var again = await handler.Handle(new StartAcademyMissionCommand(mission.Id, null), default);

        Assert.Equal(first, again);
        Assert.False(first.Completed);
        Assert.Equal(AcademyHarness.Now, first.StartedAt);
        Assert.Equal(harness.Tenant.Id, Assert.Single(harness.Progress.Added).TenantId);
        harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Start_RefusesUnknownMissionsAndProductionTenants()
    {
        var harness = new AcademyHarness(sandbox: false);
        var track = harness.AddTrack("t");
        var sandboxed = harness.AddMission(track, "sandboxed");
        var open = harness.AddMission(track, "open", 2, sandboxOnly: false);
        var handler = Start(harness);

        var unknown = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new StartAcademyMissionCommand(Guid.NewGuid(), null), default));
        var refused = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(new StartAcademyMissionCommand(sandboxed.Id, null), default));
        var started = await handler.Handle(new StartAcademyMissionCommand(open.Id, null), default);

        Assert.Equal(AcademyErrors.MissionNotFound, unknown.Code);
        Assert.Equal(AcademyErrors.SandboxRequired, refused.Code);
        Assert.Equal(open.Id, started.MissionId);
    }

    [Fact]
    public async Task VerifyStep_ReadsOnlyTheOwnProgress()
    {
        var harness = new AcademyHarness();
        var mission = harness.AddMission(harness.AddTrack("t"), "m");
        var handler = new VerifyAcademyMissionStepQueryHandler(harness.Learner, harness.Missions, harness.Progress);
        _ = harness.AddProgress(mission, Guid.NewGuid(), completed: true);

        var unknown = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new VerifyAcademyMissionStepQuery(Guid.NewGuid(), null), default));
        var notStarted = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new VerifyAcademyMissionStepQuery(mission.Id, null), default));
        _ = harness.AddProgress(mission, completed: true);
        var done = await handler.Handle(new VerifyAcademyMissionStepQuery(mission.Id, null), default);

        Assert.Equal(AcademyErrors.MissionNotFound, unknown.Code);
        Assert.Equal(AcademyErrors.MissionNotStarted, notStarted.Code);
        Assert.True(done.Completed);
        Assert.Equal("m-badge", done.BadgeCode);
    }

    [Theory]
    [InlineData("true", true)]
    [InlineData("false", false)]
    [InlineData("\"true\"", false)]
    public void Sandbox_NeedsTheBooleanFlag(string value, bool expected)
    {
        var harness = new AcademyHarness(sandbox: false);
        harness.Tenant.MergeSettings(new Dictionary<string, JsonElement>(StringComparer.Ordinal) { ["sandbox"] = JsonElement.Parse(value) });

        Assert.Equal(expected, AcademySandbox.IsSandbox(harness.Tenant));
        Assert.False(AcademySandbox.IsSandbox(new AcademyHarness(sandbox: false).Tenant));
    }

    private static StartAcademyMissionCommandHandler Start(AcademyHarness harness) =>
        new(harness.Learner, harness.Missions, harness.Progress, harness.Tenants, harness.Clock.Object, harness.UnitOfWork.Object);
}
