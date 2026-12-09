// <copyright file="AcademyMissionCompletionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Academy;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Application.Academy;

public sealed class AcademyMissionCompletionTests
{
    private static readonly JsonElement Empty = JsonSerializer.SerializeToElement(new { });

    [Fact]
    public async Task Events_CompleteMatchingMissionsAndTheLastOneIssuesTheCertificate()
    {
        var harness = new AcademyHarness();
        var track = harness.AddTrack("t");
        var order = harness.AddProgress(harness.AddMission(track, "order"));
        var approve = harness.AddProgress(harness.AddMission(track, "approve", 2, "sales.order.approved"));
        harness.Users.Setup(u => u.FindAsync(harness.UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UserInfo { Id = harness.UserId, Name = "Ada", Email = "a@x.test", Locale = "it" });

        var first = await harness.Completer.CompleteAsync(Event(harness, "sales.order.created"), default);

        Assert.Equal(1, first);
        Assert.Equal(AcademyProgressStatuses.Completed, order.Status);
        Assert.Equal(AcademyProgressStatuses.Started, approve.Status);
        Assert.Empty(harness.Certificates.Items);

        var second = await harness.Completer.CompleteAsync(Event(harness, "sales.order.approved"), default);

        Assert.Equal(1, second);
        var certificate = Assert.Single(harness.Certificates.Items);
        Assert.Equal(("Ada", 200, harness.Tenant.Id), (certificate.HolderName, certificate.TotalXp, certificate.TenantId!.Value));
        Assert.StartsWith("ACA-", certificate.CertificateCode, StringComparison.Ordinal);
        Assert.Equal(20, certificate.CertificateCode.Length);
        harness.TenantProvider.Verify(t => t.SetTenant(harness.Tenant.Id), Times.AtLeast(2));
    }

    [Fact]
    public async Task ACertificateIsIssuedOnlyOnce()
    {
        var harness = new AcademyHarness();
        var track = harness.AddTrack("t");
        var row = harness.AddProgress(harness.AddMission(track, "m"), completed: true);
        _ = harness.AddCertificate(track);

        await harness.Issuer.IssueWhenTrackIsCompleteAsync(harness.Tenant.Id, row, default);

        _ = Assert.Single(harness.Certificates.Items);
    }

    [Fact]
    public async Task ATrackWithoutMissionsHasNoCertificate_AndAMissingUserHasNoName()
    {
        var harness = new AcademyHarness();
        var track = harness.AddTrack("t");
        var orphan = new UserAcademyProgress(harness.UserId, Guid.NewGuid(), Guid.NewGuid(), null);
        await harness.Issuer.IssueWhenTrackIsCompleteAsync(harness.Tenant.Id, orphan, default);
        Assert.Empty(harness.Certificates.Items);

        var row = harness.AddProgress(harness.AddMission(track, "m"), completed: true);
        await harness.Issuer.IssueWhenTrackIsCompleteAsync(harness.Tenant.Id, row, default);

        Assert.Equal(string.Empty, Assert.Single(harness.Certificates.Items).HolderName);
    }

    [Fact]
    public async Task ProductionAndUnknownTenantsNeverAdvance()
    {
        var harness = new AcademyHarness(sandbox: false);
        var row = harness.AddProgress(harness.AddMission(harness.AddTrack("t"), "m"));

        Assert.Equal(0, await harness.Completer.CompleteAsync(Event(harness, "sales.order.created"), default));
        Assert.Equal(0, await harness.Completer.CompleteAsync(new AcademyErpEventNotification(Guid.NewGuid(), "sales.order.created", Empty), default));
        Assert.Equal(AcademyProgressStatuses.Started, row.Status);
    }

    [Fact]
    public async Task ProgressOfAMissingMissionIsSkipped()
    {
        var harness = new AcademyHarness();
        var mission = harness.AddMission(harness.AddTrack("t"), "m");
        _ = harness.AddProgress(mission);
        harness.Missions.Items.Clear();

        Assert.Equal(0, await harness.Completer.CompleteAsync(Event(harness, "sales.order.created"), default));
    }

    [Fact]
    public async Task TheHandlerNeverLetsAFailureReachThePublisher()
    {
        var harness = new AcademyHarness();
        _ = harness.AddProgress(harness.AddMission(harness.AddTrack("t"), "m"));
        harness.UnitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidOperationException("boom"));
        var handler = new AcademyErpEventNotificationHandler(harness.Completer, NullLogger<AcademyErpEventNotificationHandler>.Instance);

        var failure = await Record.ExceptionAsync(() => handler.Handle(Event(harness, "sales.order.created"), default));

        Assert.Null(failure);
    }

    private static AcademyErpEventNotification Event(AcademyHarness harness, string name) => new(harness.Tenant.Id, name, Empty);
}
