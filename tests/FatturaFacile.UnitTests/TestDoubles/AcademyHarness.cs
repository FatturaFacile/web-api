// <copyright file="AcademyHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Academy.Common;
using FatturaFacile.Application.Academy.Learning;
using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Academy;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The Academy over in-memory stores, with one learner in one tenant.
/// </summary>
public sealed class AcademyHarness
{
    public AcademyHarness(bool sandbox = true)
    {
        Tenant = new Tenant("Sandbox", "Sandbox SA", "CH", "CHF");
        if (sandbox)
        {
            Tenant.MergeSettings(new Dictionary<string, JsonElement>(StringComparer.Ordinal) { ["sandbox"] = JsonSerializer.SerializeToElement(true) });
        }

        Tenants = new InMemoryRepository<Tenant>(Tenant);
        TenantProvider.SetupGet(t => t.TenantId).Returns(() => Tenant.Id);
        CurrentUser.SetupGet(u => u.UserId).Returns(UserId);
        Clock.SetupGet(c => c.UtcNow).Returns(Now);
        Learner = new AcademyLearner(CurrentUser.Object, TenantProvider.Object);
        Reader = new AcademyProgressReader(Tracks, Missions, Progress, Certificates);
        Issuer = new AcademyCertificateIssuer(Missions, Progress, Certificates, Users.Object, Clock.Object, UnitOfWork.Object);
        Completer = new AcademyMissionCompleter(Tenants, Missions, Progress, Issuer, TenantProvider.Object, Clock.Object, UnitOfWork.Object);
    }

    public static DateTime Now { get; } = new(2026, 6, 10, 12, 0, 0, DateTimeKind.Utc);

    public Guid UserId { get; } = Guid.NewGuid();

    public Tenant Tenant { get; }

    public InMemoryRepository<Tenant> Tenants { get; }

    public InMemoryRepository<AcademyLearningTrack> Tracks { get; } = new();

    public InMemoryRepository<InteractiveMission> Missions { get; } = new();

    public InMemoryRepository<UserAcademyProgress> Progress { get; } = new();

    public InMemoryRepository<AcademyCertificate> Certificates { get; } = new();

    public InMemoryRepository<ClassroomCohort> Cohorts { get; } = new();

    public InMemoryRepository<ClassroomAssignment> Assignments { get; } = new();

    public InMemoryRepository<ClassroomEnrollment> Enrollments { get; } = new();

    public Mock<ITenantProvider> TenantProvider { get; } = new();

    public Mock<ICurrentUserService> CurrentUser { get; } = new();

    public Mock<IDateTimeProvider> Clock { get; } = new();

    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    public Mock<IUserDirectory> Users { get; } = new();

    public AcademyLearner Learner { get; }

    public AcademyProgressReader Reader { get; }

    public AcademyCertificateIssuer Issuer { get; }

    public AcademyMissionCompleter Completer { get; }

    public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> Texts(string title) => new Dictionary<string, IReadOnlyDictionary<string, string>>(StringComparer.Ordinal)
    {
        ["en"] = new Dictionary<string, string>(StringComparer.Ordinal) { ["title"] = title, ["description"] = title + " description" },
        ["de-CH"] = new Dictionary<string, string>(StringComparer.Ordinal) { ["title"] = title + " DE" },
    };

    public AcademyLearningTrack AddTrack(string code, int sortOrder = 1)
    {
        var track = new AcademyLearningTrack(code);
        track.Describe(AcademyDifficulties.Beginner, sortOrder, Texts(code));
        Tracks.Items.Add(track);
        return track;
    }

    public InteractiveMission AddMission(AcademyLearningTrack track, string code, int sequence = 1, string eventName = "sales.order.created", bool sandboxOnly = true)
    {
        var mission = new InteractiveMission(track.Id, code);
        mission.Place(track.Id, sequence, AcademyDifficulties.Beginner);
        mission.Reward(100, code + "-badge", new VerificationRule(eventName, string.Empty, sandboxOnly));
        mission.Describe(Texts(code), [new GuidedTourStep("/route", "[data-tour]", new Dictionary<string, string>(StringComparer.Ordinal) { ["en"] = "Press" })]);
        Missions.Items.Add(mission);
        return mission;
    }

    public UserAcademyProgress AddProgress(InteractiveMission mission, Guid? userId = null, bool completed = false)
    {
        var row = new UserAcademyProgress(userId ?? UserId, mission.TrackId, mission.Id, Now);
        row.AssignTenant(Tenant.Id);
        if (completed)
        {
            row.Complete(mission.XpReward, mission.BadgeCode, Now);
        }

        Progress.Items.Add(row);
        return row;
    }

    public AcademyCertificate AddCertificate(AcademyLearningTrack track, string code = "ACA-CODE", Guid? userId = null)
    {
        var certificate = new AcademyCertificate(userId ?? UserId, track.Id, code, "Ada (Lovelace)", 100, Now);
        certificate.AssignTenant(Tenant.Id);
        Certificates.Items.Add(certificate);
        return certificate;
    }
}
