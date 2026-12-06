// <copyright file="DsarRequestTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Privacy;

namespace FatturaFacile.UnitTests.Domain.Privacy;

public sealed class DsarRequestTests
{
    private static readonly DateTime Received = new(2026, 3, 1, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Constructor_StartsOpenWithA30DayDeadline()
    {
        var dsar = Create();

        Assert.Equal(DsarStatuses.Open, dsar.Status);
        Assert.Equal(Received.AddDays(30), dsar.StatutoryDeadlineAt);
        Assert.Equal(("jane@example.test", "Jane Doe"), (dsar.SubjectEmail, dsar.SubjectFullName));
        Assert.False(dsar.IsClosed);
        Assert.False(dsar.DeadlineExtended);
    }

    [Theory]
    [InlineData("", "a@b.test", "N", DsarSubjectTypes.Lead, DsarRequestTypes.Erasure)]
    [InlineData("N", " ", "N", DsarSubjectTypes.Lead, DsarRequestTypes.Erasure)]
    [InlineData("N", "a@b.test", " ", DsarSubjectTypes.Lead, DsarRequestTypes.Erasure)]
    [InlineData("N", "a@b.test", "N", "robot", DsarRequestTypes.Erasure)]
    [InlineData("N", "a@b.test", "N", DsarSubjectTypes.Lead, "teleport")]
    public void Constructor_RefusesBlankOrUnknownValues(string number, string email, string name, string subjectType, string requestType) =>
        Assert.Throws<ArgumentException>(() => new DsarRequest(number, subjectType, email, name, requestType, Received));

    [Fact]
    public void LinkSubjectAndNotes_TrimAndClearBlankValues()
    {
        var dsar = Create();

        dsar.LinkSubject(" 42 ");
        dsar.SetAuditNotes(" note ");
        Assert.Equal(("42", "note"), (dsar.SubjectEntityId, dsar.AuditNotes));

        dsar.LinkSubject(" ");
        dsar.SetAuditNotes(null);
        Assert.Null(dsar.SubjectEntityId);
        Assert.Null(dsar.AuditNotes);
    }

    [Fact]
    public void VerifyIdentity_MovesAnOpenRequestToIdentityVerified()
    {
        var dsar = Create();

        dsar.VerifyIdentity(" id card ", Received.AddDays(1));

        Assert.Equal(DsarStatuses.IdentityVerified, dsar.Status);
        Assert.Equal("id card", dsar.IdentityVerificationMethod);
        Assert.Equal(Received.AddDays(1), dsar.IdentityVerifiedAt);
    }

    [Fact]
    public void VerifyIdentity_RefusesANonOpenRequestOrBlankMethod()
    {
        var dsar = Create();
        Assert.Throws<ArgumentException>(() => dsar.VerifyIdentity(" ", Received));
        dsar.VerifyIdentity("passport", Received);

        var error = Assert.Throws<BusinessRuleViolationException>(() => dsar.VerifyIdentity("passport", Received));

        Assert.Equal("dsar_not_open", error.Code);
    }

    [Theory]
    [InlineData(10, 10)]
    [InlineData(60, 60)]
    [InlineData(90, 60)]
    public void Extend_AddsTheDaysCappedAtTheMaximum(int days, int added)
    {
        var dsar = Create();

        dsar.Extend(days, " complex ");

        Assert.True(dsar.DeadlineExtended);
        Assert.Equal("complex", dsar.ExtensionJustification);
        Assert.Equal(Received.AddDays(30 + added), dsar.StatutoryDeadlineAt);
    }

    [Fact]
    public void Extend_RefusesASecondExtensionAClosedRequestAndABlankJustification()
    {
        var extended = Create();
        extended.Extend(5, "x");
        var closed = Create();
        closed.CompleteErasure(partiallyRefused: false, Received, null);

        Assert.Throws<BusinessRuleViolationException>(() => extended.Extend(5, "x"));
        Assert.Throws<BusinessRuleViolationException>(() => closed.Extend(5, "x"));
        Assert.Throws<ArgumentException>(() => Create().Extend(5, " "));
    }

    [Fact]
    public void CompleteErasure_ClosesTheRequest()
    {
        var done = Create();
        var partial = Create();

        done.CompleteErasure(partiallyRefused: false, Received, null);
        partial.CompleteErasure(partiallyRefused: true, Received, "fiscal");

        Assert.Equal(DsarStatuses.Completed, done.Status);
        Assert.Equal(DsarStatuses.PartiallyRefusedFiscalRetention, partial.Status);
        Assert.Equal("fiscal", partial.RefusalLegalJustification);
        Assert.Equal(Received, done.CompletedAt);
        Assert.True(done.IsClosed);
    }

    [Fact]
    public void SetPackage_KeepsThePathUntilANewOneIsGiven()
    {
        var dsar = Create();

        dsar.SetPackage(DsarRequest.PackageReady, "a/b.zip");
        dsar.SetPackage(DsarRequest.PackageFailed, artifactPath: null);

        Assert.Equal(DsarRequest.PackageFailed, dsar.PackageStatus);
        Assert.Equal("a/b.zip", dsar.ExportArtifactPath);
        Assert.Throws<ArgumentException>(() => dsar.SetPackage(" ", null));
    }

    [Fact]
    public void DeadlineFigures_FollowTheClockAndTheStatus()
    {
        var dsar = Create();

        Assert.Equal(29, dsar.DaysRemaining(Received.AddDays(1)));
        Assert.False(dsar.IsOverdue(Received.AddDays(1)));
        Assert.Equal(-1, dsar.DaysRemaining(Received.AddDays(31)));
        Assert.True(dsar.IsOverdue(Received.AddDays(31)));

        dsar.CompleteErasure(partiallyRefused: false, Received, null);
        Assert.Null(dsar.DaysRemaining(Received.AddDays(31)));
        Assert.False(dsar.IsOverdue(Received.AddDays(31)));
    }

    [Fact]
    public void AssignTenant_SetsTheTenant()
    {
        var dsar = Create();
        var tenant = Guid.NewGuid();

        dsar.AssignTenant(tenant);

        Assert.Equal(tenant, dsar.TenantId);
    }

    private static DsarRequest Create(string type = DsarRequestTypes.Erasure) =>
        new("DSAR-2026-0001", DsarSubjectTypes.CustomerContact, " jane@example.test ", " Jane Doe ", type, Received);
}
