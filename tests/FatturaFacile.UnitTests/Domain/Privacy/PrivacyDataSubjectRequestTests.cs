// <copyright file="PrivacyDataSubjectRequestTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Privacy;

namespace FatturaFacile.UnitTests.Domain.Privacy;

public sealed class PrivacyDataSubjectRequestTests
{
    private static readonly DateTime Received = new(2026, 3, 1, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Register_DefaultsRegulationAndTrimsText()
    {
        var request = Create();

        Assert.Equal(PrivacyRegulations.Nlpd, request.Regulation);
        Assert.Equal("ref", request.RequesterReference);
        Assert.Equal("note", request.Notes);
        Assert.Equal(PrivacyRequestStatuses.Received, request.Status);
    }

    [Fact]
    public void AssignTenant_StoresTenant()
    {
        var request = Create();
        var tenant = Guid.NewGuid();

        request.AssignTenant(tenant);

        Assert.Equal(tenant, request.TenantId);
    }

    [Fact]
    public void Workflow_RunsFromReceivedToCompleted()
    {
        var request = Create();
        var actor = Guid.NewGuid();

        request.VerifyIdentity("id card", actor, Received.AddDays(1));
        request.Start(Received.AddDays(2));
        request.Complete("done", Received.AddDays(3));

        Assert.Equal(PrivacyRequestStatuses.Completed, request.Status);
        Assert.True(request.IsClosed);
        Assert.Equal("done", request.ResponseSummary);
        Assert.Equal(actor, request.HandledBy);
        Assert.Null(request.DaysRemaining(Received));
        Assert.False(request.IsOverdue(Received.AddDays(90)));
    }

    [Fact]
    public void Workflow_RejectsOutOfOrderTransitions()
    {
        var request = Create();

        Assert.Throws<PrivacyWorkflowException>(() => request.Start(Received));
        Assert.Throws<PrivacyWorkflowException>(() => request.Complete(null, Received));

        request.VerifyIdentity("passport", null, Received);

        Assert.Throws<PrivacyWorkflowException>(() => request.VerifyIdentity("passport", null, Received));
    }

    [Fact]
    public void Reject_ClosesTheRequestWithAReason()
    {
        var request = Create();

        request.Reject("manifestly unfounded", Received.AddDays(1));

        Assert.Equal(PrivacyRequestStatuses.Rejected, request.Status);
        Assert.Equal("manifestly unfounded", request.RejectionReason);
        Assert.Throws<PrivacyWorkflowException>(() => request.Reject("again", Received));
    }

    [Fact]
    public void Extend_MovesTheEffectiveDeadlineOnce()
    {
        var request = Create();

        request.Extend(20, "complex");

        Assert.Equal(Received.AddDays(50), request.EffectiveDeadline);
        Assert.Throws<PrivacyWorkflowException>(() => request.Extend(5, "again"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(61)]
    public void Extend_RejectsOutOfRangeDays(int days)
        => Assert.Throws<PrivacyWorkflowException>(() => Create().Extend(days, "x"));

    [Fact]
    public void Extend_RejectsClosedRequests()
    {
        var request = Create();
        request.Reject("no", Received);

        Assert.Throws<PrivacyWorkflowException>(() => request.Extend(5, "x"));
    }

    [Fact]
    public void DeadlineMath_ReportsRemainingDaysAndOverdue()
    {
        var request = Create();

        Assert.Equal(20, request.DaysRemaining(Received.AddDays(10)));
        Assert.False(request.IsOverdue(Received.AddDays(10)));
        Assert.True(request.IsOverdue(Received.AddDays(31)));
        Assert.True(request.DaysRemaining(Received.AddDays(31)) < 0);
    }

    [Fact]
    public void RecordErasure_WithoutHoldsCompletesTheRequest()
    {
        var request = Create(PrivacyRequestTypes.Erasure);
        using var holds = JsonDocument.Parse("[]");
        using var summary = JsonDocument.Parse("{}");

        request.RecordErasure(holds.RootElement.Clone(), summary.RootElement.Clone(), Guid.NewGuid(), Received);

        Assert.Equal(PrivacyRequestStatuses.Completed, request.Status);
        Assert.Throws<PrivacyWorkflowException>(request.EnsureErasureAllowed);
    }

    [Fact]
    public void RecordErasure_WithHoldsIsPartiallyCompleted()
    {
        var request = Create(PrivacyRequestTypes.Erasure);
        using var holds = JsonDocument.Parse("[{\"table\":\"invoices\"}]");
        using var summary = JsonDocument.Parse("{}");

        request.RecordErasure(holds.RootElement.Clone(), summary.RootElement.Clone(), null, Received);

        Assert.Equal(PrivacyRequestStatuses.PartiallyCompletedLegalHold, request.Status);
    }

    [Fact]
    public void EnsureErasureAllowed_RejectsNonErasureTypes()
        => Assert.Throws<PrivacyWorkflowException>(Create(PrivacyRequestTypes.Access).EnsureErasureAllowed);

    [Fact]
    public void SetResponse_StoresTheSummary()
    {
        var request = Create();

        request.SetResponse(" sent ");

        Assert.Equal("sent", request.ResponseSummary);
    }

    private static PrivacyDataSubjectRequest Create(string type = PrivacyRequestTypes.Access)
    {
        var request = new PrivacyDataSubjectRequest(type, PrivacySubjectTypes.Contact, Guid.NewGuid(), Received.AddDays(30));
        request.Register(null, 30, " ref ", " note ", null);
        return request;
    }
}
