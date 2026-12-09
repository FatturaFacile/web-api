// <copyright file="AcademyClassroomTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Classroom;
using FatturaFacile.Application.Academy.Common;
using FatturaFacile.Application.Settings.TenantUsers;
using FatturaFacile.Domain.Academy;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Academy;

public sealed class AcademyClassroomTests
{
    [Fact]
    public async Task Create_AssignsEachTrackOnceAndGeneratesAJoinCode()
    {
        var harness = new AcademyHarness();
        var track = harness.AddTrack("t");
        var handler = new CreateClassroomCohortCommandHandler(
            harness.Learner, harness.Cohorts, new InMemoryCrossTenantReader<ClassroomCohort>(harness.Cohorts), harness.Assignments, harness.UnitOfWork.Object);

        var cohort = await handler.Handle(new CreateClassroomCohortCommand { Name = "Class", TrackIds = [track.Id.ToString(), track.Id.ToString()], DueDate = new DateOnly(2026, 7, 1) }, default);
        var empty = await handler.Handle(new CreateClassroomCohortCommand { Name = "Empty" }, default);

        Assert.Equal(harness.UserId, cohort.TeacherId);
        Assert.Matches("^[A-Z0-9]{8}$", cohort.JoinCode);
        Assert.NotEqual(cohort.JoinCode, empty.JoinCode);
        var assignment = Assert.Single(harness.Assignments.Items);
        Assert.Equal((cohort.Id, track.Id, new DateOnly(2026, 7, 1)), (assignment.CohortId, assignment.TrackId, assignment.DueDate!.Value));
        Assert.Equal(harness.Tenant.Id, assignment.TenantId);
    }

    [Fact]
    public async Task CreateValidator_ChecksNameTracksAndDueDate()
    {
        var harness = new AcademyHarness();
        var track = harness.AddTrack("t");
        var validator = new CreateClassroomCohortCommandValidator(harness.Tracks, harness.Clock.Object);

        var valid = await validator.ValidateAsync(new CreateClassroomCohortCommand { Name = "n", TrackIds = [track.Id.ToString()], DueDate = new DateOnly(2026, 6, 10) });
        var invalid = await validator.ValidateAsync(new CreateClassroomCohortCommand
        {
            Name = new string('n', 161),
            TrackIds = ["x", Guid.NewGuid().ToString()],
            DueDate = new DateOnly(2026, 6, 9),
        });
        var tooMany = await validator.ValidateAsync(new CreateClassroomCohortCommand { TrackIds = [.. Enumerable.Repeat("x", 21)] });

        Assert.True(valid.IsValid);
        Assert.Equal(["due_date", "name", "track_ids.0", "track_ids.1"], invalid.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Equal(["name", "track_ids"], tooMany.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData("abc", false)]
    [InlineData("abcd", true)]
    [InlineData("abcdefghijklm", false)]
    public void JoinValidator_LimitsTheCode(string? code, bool valid) =>
        Assert.Equal(valid, new JoinClassroomCommandValidator().Validate(new JoinClassroomCommand(code)).IsValid);

    [Fact]
    public async Task Join_EnrollsOnceAndRefusesUnknownCodes()
    {
        var harness = new AcademyHarness();
        var cohort = Cohort(harness, Guid.NewGuid());
        var handler = new JoinClassroomCommandHandler(harness.Learner, harness.Cohorts, harness.Enrollments, harness.Clock.Object, harness.UnitOfWork.Object);

        var first = await handler.Handle(new JoinClassroomCommand(" join1234 "), default);
        var again = await handler.Handle(new JoinClassroomCommand("JOIN1234"), default);
        var unknown = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new JoinClassroomCommand("NOPE0000"), default));

        Assert.Equal(new ClassroomEnrollmentDto(cohort.Id, AcademyHarness.Now), first);
        Assert.Equal(first, again);
        _ = Assert.Single(harness.Enrollments.Items);
        Assert.Equal(AcademyErrors.CohortNotFound, unknown.Code);
    }

    [Fact]
    public async Task Dashboard_SummarisesTheStudentsOnTheAssignedTracks()
    {
        var harness = new AcademyHarness();
        var assigned = harness.AddTrack("assigned");
        var other = harness.AddTrack("other", 2);
        var done = harness.AddMission(assigned, "a1");
        _ = harness.AddMission(assigned, "a2", 2);
        var outside = harness.AddMission(other, "o1");
        var cohort = Cohort(harness, harness.UserId);
        var student = Guid.NewGuid();
        Enroll(harness, cohort, student);
        var assignment = new ClassroomAssignment(cohort.Id, assigned.Id, null);
        assignment.AssignTenant(harness.Tenant.Id);
        harness.Assignments.Items.Add(assignment);
        _ = harness.AddProgress(done, student, completed: true);
        _ = harness.AddProgress(outside, student, completed: true);
        _ = harness.AddCertificate(assigned, "ACA-S", student);

        var dashboard = await Dashboard(harness, [new MemberAccount(student, "Sam", "s@x.test", true, null, 0, null)])
            .Handle(new GetClassroomDashboardQuery(cohort.Id), default);

        Assert.Equal("JOIN1234", dashboard.Cohort.JoinCode);
        Assert.Equal("assigned", Assert.Single(dashboard.Assignments).TrackCode);
        var row = Assert.Single(dashboard.Students);
        Assert.Equal(("Sam", 1, 1, 2, 100), (row.Name, row.MissionsStarted, row.MissionsCompleted, row.MissionsTotal, row.TotalXp));
        Assert.Equal(["ACA-S"], row.Certificates);
    }

    [Theory]
    [InlineData(TenantRoles.Owner, true)]
    [InlineData(TenantRoles.Admin, true)]
    [InlineData(TenantRoles.Member, false)]
    [InlineData(null, false)]
    public async Task Dashboard_IsForTheTeacherOwnersAndAdministrators(string? role, bool allowed)
    {
        var harness = new AcademyHarness();
        var cohort = Cohort(harness, Guid.NewGuid());
        Enroll(harness, cohort, Guid.NewGuid());
        var handler = Dashboard(harness, [], role);

        if (allowed)
        {
            var dashboard = await handler.Handle(new GetClassroomDashboardQuery(cohort.Id), default);
            Assert.Equal(string.Empty, Assert.Single(dashboard.Students).Name);
        }
        else
        {
            var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => handler.Handle(new GetClassroomDashboardQuery(cohort.Id), default));
            Assert.Equal(AcademyErrors.TeacherOnly, error.Code);
        }

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetClassroomDashboardQuery(Guid.NewGuid()), default));
    }

    private static ClassroomCohort Cohort(AcademyHarness harness, Guid teacher)
    {
        var cohort = new ClassroomCohort(teacher, "Class", "JOIN1234");
        cohort.AssignTenant(harness.Tenant.Id);
        harness.Cohorts.Items.Add(cohort);
        return cohort;
    }

    private static void Enroll(AcademyHarness harness, ClassroomCohort cohort, Guid student)
    {
        var enrollment = new ClassroomEnrollment(cohort.Id, student, AcademyHarness.Now);
        enrollment.AssignTenant(harness.Tenant.Id);
        harness.Enrollments.Items.Add(enrollment);
    }

    private static GetClassroomDashboardQueryHandler Dashboard(AcademyHarness harness, IReadOnlyList<MemberAccount> accounts, string? role = null)
    {
        var memberships = new InMemoryRepository<TenantMembership>();
        if (role is not null)
        {
            memberships.Items.Add(new TenantMembership(harness.Tenant.Id, harness.UserId, role));
        }

        var members = new Mock<IMemberDirectory>();
        members.Setup(m => m.ListAsync(It.IsAny<IReadOnlyCollection<Guid>>(), It.IsAny<CancellationToken>())).ReturnsAsync(accounts);
        return new GetClassroomDashboardQueryHandler(
            harness.Learner,
            harness.Cohorts,
            harness.Assignments,
            harness.Enrollments,
            harness.Tracks,
            harness.Missions,
            harness.Progress,
            harness.Certificates,
            memberships,
            members.Object);
    }
}
