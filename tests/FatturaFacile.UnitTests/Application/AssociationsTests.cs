// <copyright file="AssociationsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Associations.Access;
using FatturaFacile.Application.Associations.Ballots;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Associations.MemberArea;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Repositories;
using FluentValidation.TestHelper;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.Application;

/// <summary>
/// Unit tests for the Associations module (T2-7): domain helpers, credential resolution,
/// course calendar, fee standing, medical certificates, area access context, and validators.
/// </summary>
public sealed class AssociationsTests
{
    private static readonly DateTimeOffset FixedNow = new(2026, 6, 15, 10, 0, 0, TimeSpan.Zero);

    /// <summary>
    /// Verifies minor age calculation on <see cref="AssociationMember.IsMinor"/>.
    /// </summary>
    [Fact]
    public void MemberIsMinor_EvaluatesAgeCorrectly()
    {
        var today = new DateOnly(2026, 6, 15);
        Assert.True(new AssociationMember { BirthDate = "2010-06-15" }.IsMinor(today));
        Assert.True(new AssociationMember { BirthDate = "2008-06-16" }.IsMinor(today));
        Assert.False(new AssociationMember { BirthDate = "2008-06-15" }.IsMinor(today));
        Assert.False(new AssociationMember { BirthDate = null }.IsMinor(today));
        Assert.False(new AssociationMember { BirthDate = "not-a-date" }.IsMinor(today));
    }

    /// <summary>
    /// Verifies guardianship date-window checks on <see cref="AssociationGuardianship.IsActiveOn"/>.
    /// </summary>
    [Fact]
    public void GuardianshipIsActiveOn_RespectsBounds()
    {
        var today = new DateOnly(2026, 6, 15);
        Assert.True(new AssociationGuardianship().IsActiveOn(today));
        Assert.True(new AssociationGuardianship { ValidFrom = today, ValidTo = today }.IsActiveOn(today));
        Assert.False(new AssociationGuardianship { ValidFrom = today.AddDays(1) }.IsActiveOn(today));
        Assert.False(new AssociationGuardianship { ValidTo = today.AddDays(-1) }.IsActiveOn(today));
    }

    /// <summary>
    /// Verifies membership active check and instalment outstanding calculation.
    /// </summary>
    [Fact]
    public void MembershipAndInstalmentHelpers_WorkAsExpected()
    {
        var today = new DateOnly(2026, 6, 15);
        Assert.True(new AssociationMembership
        {
            Status = AssociationMembership.ActiveStatus,
            ValidFrom = today.AddDays(-10),
            ValidTo = today.AddDays(10),
        }.IsCurrentOn(today));

        Assert.False(new AssociationMembership
        {
            Status = "pending",
            ValidFrom = today.AddDays(-10),
            ValidTo = today.AddDays(10),
        }.IsCurrentOn(today));

        Assert.Equal(40m, new AssociationFeeInstalment { Amount = 100m, PaidAmount = 60m }.Outstanding);
        Assert.Equal(0m, new AssociationFeeInstalment { Amount = 100m, PaidAmount = 120m }.Outstanding);
    }

    /// <summary>
    /// Verifies QR signing, tamper detection, revocation, expiry, and badge lookup.
    /// </summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task CredentialService_ResolvesQrAndBadges()
    {
        var tenantId = Guid.CreateVersion7();
        var memberId = Guid.CreateVersion7();

        var activeQr = new AssociationCredential
        {
            MemberId = memberId,
            Kind = AssociationCredential.QrKind,
            PublicId = "pub123",
            ExpiresAt = FixedNow.UtcDateTime.AddDays(10),
        };
        var revokedQr = new AssociationCredential
        {
            MemberId = memberId,
            Kind = AssociationCredential.QrKind,
            PublicId = "revoked1",
            RevokedAt = FixedNow.UtcDateTime.AddDays(-1),
        };
        var expiredQr = new AssociationCredential
        {
            MemberId = memberId,
            Kind = AssociationCredential.QrKind,
            PublicId = "expired1",
            ExpiresAt = FixedNow.UtcDateTime.AddMinutes(-1),
        };
        var badge = new AssociationCredential
        {
            MemberId = memberId,
            Kind = AssociationCredential.BadgeKind,
            LookupHash = AssociationCredentialService.BadgeHash("BADGE-42", tenantId),
        };

        var repo = new InMemoryRepository<AssociationCredential>([activeQr, revokedQr, expiredQr, badge]);
        var service = new AssociationCredentialService(
            repo,
            Options.Create(new AssociationOptions { CredentialSecret = "test-secret" }),
            new FixedTimeProvider(FixedNow));

        var validPayload = service.BuildQrPayload(activeQr);
        var (resolved, reason) = await service.ResolveAsync(validPayload, tenantId);
        Assert.Equal(activeQr.Id, resolved?.Id);
        Assert.Null(reason);

        var (tampered, tamperedReason) = await service.ResolveAsync("AC1.pub123.00000000000000000000000000000000", tenantId);
        Assert.Null(tampered);
        Assert.Equal("invalid_signature", tamperedReason);

        var (_, revokedReason) = await service.ResolveAsync(service.BuildQrPayload(revokedQr), tenantId);
        Assert.Equal("credential_revoked", revokedReason);

        var (_, expiredReason) = await service.ResolveAsync(service.BuildQrPayload(expiredQr), tenantId);
        Assert.Equal("credential_expired", expiredReason);

        var (badgeResolved, badgeReason) = await service.ResolveAsync("BADGE-42", tenantId);
        Assert.Equal(badge.Id, badgeResolved?.Id);
        Assert.Null(badgeReason);

        var (unknown, unknownReason) = await service.ResolveAsync("UNKNOWN-UID", tenantId);
        Assert.Null(unknown);
        Assert.Equal("unknown_credential", unknownReason);
    }

    /// <summary>
    /// Verifies course calendar occurrence expansion and suspension handling.
    /// </summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task CourseCalendar_ExpandsPatternsAndSuspensions()
    {
        var course = new AssociationCourse
        {
            Title = "Swimming",
            StartsOn = new DateOnly(2026, 6, 15), // Monday
            EndsOn = new DateOnly(2026, 6, 17),
        };
        var schedule = new AssociationCourseSchedule
        {
            CourseId = course.Id,
            Pattern = AssociationCourseSchedule.WeekdayPattern,
            Weekday = 1, // Monday
            StartsAt = new TimeOnly(18, 0),
            EndsAt = new TimeOnly(19, 0),
        };
        var dateSchedule = new AssociationCourseSchedule
        {
            CourseId = course.Id,
            Pattern = AssociationCourseSchedule.DatePattern,
            OnDate = new DateOnly(2026, 6, 16),
            StartsAt = new TimeOnly(17, 0),
            EndsAt = new TimeOnly(18, 0),
        };
        var suspension = new AssociationCourseSuspension
        {
            CourseId = course.Id,
            StartsOn = new DateOnly(2026, 6, 16),
            EndsOn = new DateOnly(2026, 6, 16),
        };

        var calendar = new AssociationCourseCalendar(
            new InMemoryRepository<AssociationCourseSchedule>([schedule, dateSchedule]),
            new InMemoryRepository<AssociationCourseSuspension>([suspension]));

        var occurrences = await calendar.GetOccurrencesAsync(course, new DateOnly(2026, 6, 15), new DateOnly(2026, 6, 17));
        Assert.Equal(2, occurrences.Count);
        Assert.False(occurrences[0].Suspended);
        Assert.True(occurrences[1].Suspended);

        Assert.Equal("lesson", await calendar.GetDayStateAsync(course, new DateOnly(2026, 6, 15)));
        Assert.Equal("suspended", await calendar.GetDayStateAsync(course, new DateOnly(2026, 6, 16)));
        Assert.Equal("none", await calendar.GetDayStateAsync(course, new DateOnly(2026, 6, 17)));
    }

    /// <summary>
    /// Verifies fee standing calculation across settled, attention, and overdue states.
    /// </summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task FeeStandingService_ComputesCorrectStanding()
    {
        var memberId = Guid.CreateVersion7();
        var assignment = new AssociationFeeAssignment
        {
            MemberId = memberId,
            Status = AssociationFeeAssignment.ActiveStatus,
        };
        var today = DateOnly.FromDateTime(FixedNow.UtcDateTime);

        // No fees -> attention
        var emptyStanding = new AssociationFeeStandingService(
            new InMemoryRepository<AssociationFeeAssignment>([]),
            new InMemoryRepository<AssociationFeeInstalment>([]),
            new FixedTimeProvider(FixedNow));
        Assert.Equal(AssociationFeeStandingService.Attention, await emptyStanding.GetStandingAsync(memberId));

        // Overdue open instalment -> overdue
        var overdueInstalment = new AssociationFeeInstalment
        {
            FeeAssignmentId = assignment.Id,
            DueOn = today.AddDays(-1),
            Amount = 50m,
            Status = AssociationFeeInstalment.OpenStatus,
        };
        var overdueStanding = new AssociationFeeStandingService(
            new InMemoryRepository<AssociationFeeAssignment>([assignment]),
            new InMemoryRepository<AssociationFeeInstalment>([overdueInstalment]),
            new FixedTimeProvider(FixedNow));
        Assert.Equal(AssociationFeeStandingService.Overdue, await overdueStanding.GetStandingAsync(memberId));

        // Future partial instalment -> attention
        var partialInstalment = new AssociationFeeInstalment
        {
            FeeAssignmentId = assignment.Id,
            DueOn = today.AddDays(5),
            Amount = 50m,
            PaidAmount = 20m,
            Status = AssociationFeeInstalment.PartialStatus,
        };
        var partialStanding = new AssociationFeeStandingService(
            new InMemoryRepository<AssociationFeeAssignment>([assignment]),
            new InMemoryRepository<AssociationFeeInstalment>([partialInstalment]),
            new FixedTimeProvider(FixedNow));
        Assert.Equal(AssociationFeeStandingService.Attention, await partialStanding.GetStandingAsync(memberId));

        // Paid instalment -> settled
        var paidInstalment = new AssociationFeeInstalment
        {
            FeeAssignmentId = assignment.Id,
            DueOn = today.AddDays(-5),
            Amount = 50m,
            PaidAmount = 50m,
            Status = AssociationFeeInstalment.PaidStatus,
        };
        var settledStanding = new AssociationFeeStandingService(
            new InMemoryRepository<AssociationFeeAssignment>([assignment]),
            new InMemoryRepository<AssociationFeeInstalment>([paidInstalment]),
            new FixedTimeProvider(FixedNow));
        Assert.Equal(AssociationFeeStandingService.Settled, await settledStanding.GetStandingAsync(memberId));
    }

    /// <summary>
    /// Verifies medical certificate checks including competitive-covers-non-competitive and expiry.
    /// </summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task CertificateService_EvaluatesCoverageAndExpiry()
    {
        var memberId = Guid.CreateVersion7();
        var today = DateOnly.FromDateTime(FixedNow.UtcDateTime);

        var missingService = new AssociationCertificateService(new InMemoryRepository<AssociationMedicalCertificate>([]));
        Assert.Equal("certificate_missing", await missingService.GetProblemAsync(memberId, null, AssociationMedicalCertificate.NonCompetitiveKind, today));

        var expiredCert = new AssociationMedicalCertificate
        {
            MemberId = memberId,
            Kind = AssociationMedicalCertificate.CompetitiveKind,
            ExpiresOn = today.AddDays(-1),
        };
        var expiredService = new AssociationCertificateService(new InMemoryRepository<AssociationMedicalCertificate>([expiredCert]));
        Assert.Equal("certificate_expired", await expiredService.GetProblemAsync(memberId, null, AssociationMedicalCertificate.NonCompetitiveKind, today));

        var validCert = new AssociationMedicalCertificate
        {
            MemberId = memberId,
            Kind = AssociationMedicalCertificate.CompetitiveKind,
            ExpiresOn = today.AddDays(30),
        };
        var validService = new AssociationCertificateService(new InMemoryRepository<AssociationMedicalCertificate>([validCert]));
        Assert.Null(await validService.GetProblemAsync(memberId, null, AssociationMedicalCertificate.NonCompetitiveKind, today));
        Assert.Null(await validService.GetProblemAsync(memberId, null, AssociationMedicalCertificate.CompetitiveKind, today));
    }

    /// <summary>
    /// Verifies <see cref="AreaAccessContext"/> subject, guardian, course, and role helpers.
    /// </summary>
    [Fact]
    public void AreaAccessContext_EnforcesScopeAndRoles()
    {
        var contact = new Contact(ContactTypes.Customer, "CH");
        contact.SetLegalProfile(null, null, "Mario", "Rossi");
        var self = new AssociationMember { ContactId = contact.Id };
        var ward = new AssociationMember { ContactId = Guid.CreateVersion7(), BirthDate = "2015-01-01" };
        var course = new AssociationCourse { Title = "Yoga" };
        var token = new PortalAccessToken(contact.Id, "hash", AssociationAreaTokenService.TokenType, DateTime.UtcNow.AddDays(1), isSingleUse: false);

        var context = new AreaAccessContext(
            token,
            contact,
            self,
            [ward],
            [course],
            new Dictionary<Guid, Contact>());

        Assert.Equal(2, context.Subjects().Count);
        Assert.Equal(self, context.Subject(self.Id));
        Assert.Equal(ward, context.Subject(ward.Id));
        Assert.True(context.IsGuardianOf(ward.Id));
        Assert.False(context.IsGuardianOf(self.Id));
        Assert.Equal(course, context.Course(course.Id));
        Assert.Equal(["member", "guardian", "instructor"], context.Roles());

        _ = Assert.Throws<EntityNotFoundException>(() => context.Subject(Guid.CreateVersion7()));
        _ = Assert.Throws<EntityNotFoundException>(() => context.Course(Guid.CreateVersion7()));
    }

    /// <summary>
    /// Verifies FluentValidation rules for access verify, vote, contact update, and attendance commands.
    /// </summary>
    [Fact]
    public void Validators_EnforceInputRules()
    {
        var verifyValidator = new VerifyAccessCommandValidator();
        verifyValidator.TestValidate(new VerifyAccessCommand("k", "s", string.Empty, "sideways"))
            .ShouldHaveValidationErrorFor(x => x.Credential);
        verifyValidator.TestValidate(new VerifyAccessCommand("k", "s", "AC1.abc.def", "sideways"))
            .ShouldHaveValidationErrorFor(x => x.Direction);
        verifyValidator.TestValidate(new VerifyAccessCommand("k", "s", "AC1.abc.def", "in"))
            .ShouldNotHaveAnyValidationErrors();

        var voteValidator = new CastAreaVoteCommandValidator();
        voteValidator.TestValidate(new CastAreaVoteCommand("t", Guid.NewGuid(), string.Empty, null, null))
            .ShouldHaveValidationErrorFor(x => x.Choice);
        voteValidator.TestValidate(new CastAreaVoteCommand("t", Guid.NewGuid(), "yes", null, null))
            .ShouldNotHaveAnyValidationErrors();

        var contactValidator = new UpdateAreaContactCommandValidator();
        contactValidator.TestValidate(new UpdateAreaContactCommand("t", "bad-email", true, null, false, null))
            .ShouldHaveValidationErrorFor(x => x.Email);
        contactValidator.TestValidate(new UpdateAreaContactCommand("t", "ok@example.com", true, "+41790000000", true, new AreaAddressInput("Via Roma", "1", "6900", "Lugano", "TI")))
            .ShouldNotHaveAnyValidationErrors();

        var attendanceValidator = new RecordInstructorAttendanceCommandValidator();
        var dupId = Guid.NewGuid();
        attendanceValidator.TestValidate(new RecordInstructorAttendanceCommand("t", Guid.NewGuid(), new DateOnly(2026, 6, 15), []))
            .ShouldHaveValidationErrorFor(x => x.Entries);
        attendanceValidator.TestValidate(new RecordInstructorAttendanceCommand(
            "t",
            Guid.NewGuid(),
            new DateOnly(2026, 6, 15),
            [new AttendanceEntryInput(dupId, "present"), new AttendanceEntryInput(dupId, "absent")]))
            .ShouldHaveValidationErrorFor(x => x.Entries);
        attendanceValidator.TestValidate(new RecordInstructorAttendanceCommand(
            "t",
            Guid.NewGuid(),
            new DateOnly(2026, 6, 15),
            [new AttendanceEntryInput(dupId, "present")]))
            .ShouldNotHaveAnyValidationErrors();
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    private sealed class InMemoryRepository<T>(IEnumerable<T> seed) : IRepository<T>
        where T : class, IEntity
    {
        private readonly List<T> _items = [.. seed];

        public IQueryable<T> Query() => _items.AsQueryable();

        public Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(_items.FirstOrDefault(x => x.Id == id));

        public Task<IReadOnlyList<T>> ListAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            IEnumerable<T> query = _items;
            if (predicate is not null)
            {
                query = query.Where(predicate.Compile());
            }

            return Task.FromResult<IReadOnlyList<T>>(query.ToList());
        }

        public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default) =>
            Task.FromResult(_items.Any(predicate.Compile()));

        public Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken cancellationToken = default) =>
            Task.FromResult(predicate is null ? _items.Count : _items.Count(predicate.Compile()));

        public Task AddAsync(T entity, CancellationToken cancellationToken = default)
        {
            _items.Add(entity);
            return Task.CompletedTask;
        }

        public void Update(T entity)
        {
        }

        public void Remove(T entity) => _items.Remove(entity);
    }
}
