// <copyright file="TenantAccessRequestTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;

namespace FatturaFacile.UnitTests.Domain.Platform;

public sealed class TenantAccessRequestTests
{
    private static readonly DateTime Now = new(2026, 6, 1, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void New_StartsPendingWithNormalizedFields()
    {
        var request = new TenantAccessRequest(Guid.NewGuid(), "  Acme Srl ", " 0123 ", "it");

        Assert.True(request.IsPending);
        Assert.Equal(TenantAccessRequestStatuses.Pending, request.Status);
        Assert.Equal("Acme Srl", request.RequestedCompanyName);
        Assert.Equal("0123", request.RequestedTaxId);
        Assert.Equal("IT", request.RequestedCountry);
        Assert.Null(request.TenantId);
        Assert.Null(request.DecidedAt);
    }

    [Fact]
    public void New_RejectsMissingFields()
    {
        _ = Assert.Throws<ArgumentException>(() => new TenantAccessRequest(Guid.Empty, "A", "1", "IT"));
        _ = Assert.Throws<ArgumentException>(() => new TenantAccessRequest(Guid.NewGuid(), " ", "1", "IT"));
        _ = Assert.Throws<ArgumentException>(() => new TenantAccessRequest(Guid.NewGuid(), "A", string.Empty, "IT"));
        _ = Assert.Throws<ArgumentException>(() => new TenantAccessRequest(Guid.NewGuid(), "A", "1", " "));
    }

    [Fact]
    public void Approve_RecordsTheDecision()
    {
        var request = new TenantAccessRequest(Guid.NewGuid(), "A", "1", "IT");
        var tenant = Guid.NewGuid();
        var admin = Guid.NewGuid();

        request.Approve(tenant, admin, Now);

        Assert.False(request.IsPending);
        Assert.Equal(TenantAccessRequestStatuses.Approved, request.Status);
        Assert.Equal(tenant, request.TenantId);
        Assert.Equal(admin, request.DecidedBy);
        Assert.Equal(Now, request.DecidedAt);
        Assert.Null(request.RejectionReason);
    }

    [Fact]
    public void Approve_RejectsAnEmptyTenantAndADecidedRequest()
    {
        var request = new TenantAccessRequest(Guid.NewGuid(), "A", "1", "IT");

        _ = Assert.Throws<ArgumentException>(() => request.Approve(Guid.Empty, Guid.NewGuid(), Now));
        request.Approve(Guid.NewGuid(), Guid.NewGuid(), Now);
        _ = Assert.Throws<InvalidOperationException>(() => request.Approve(Guid.NewGuid(), Guid.NewGuid(), Now));
    }

    [Theory]
    [InlineData("  too expensive ", "too expensive")]
    [InlineData("   ", null)]
    [InlineData(null, null)]
    public void Reject_StoresTheTrimmedReason(string? reason, string? expected)
    {
        var request = new TenantAccessRequest(Guid.NewGuid(), "A", "1", "IT");

        request.Reject(Guid.NewGuid(), reason, Now);

        Assert.Equal(TenantAccessRequestStatuses.Rejected, request.Status);
        Assert.Null(request.TenantId);
        Assert.Equal(expected, request.RejectionReason);
        _ = Assert.Throws<InvalidOperationException>(() => request.Reject(Guid.NewGuid(), null, Now));
    }

    [Fact]
    public void Statuses_ListEveryState() =>
        Assert.Equal(["pending", "approved", "rejected"], TenantAccessRequestStatuses.All);
}
