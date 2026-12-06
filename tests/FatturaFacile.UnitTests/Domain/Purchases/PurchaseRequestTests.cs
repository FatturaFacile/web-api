// <copyright file="PurchaseRequestTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.UnitTests.Domain.Purchases;

public sealed class PurchaseRequestTests
{
    [Fact]
    public void New_StartsPending()
    {
        var user = Guid.NewGuid();

        var request = new PurchaseRequest(user, " PR-1 ", new DateOnly(2026, 3, 1));

        Assert.Equal((user, "PR-1", new DateOnly(2026, 3, 1), PurchaseRequest.PendingStatus), (request.UserId, request.RequestNumber, request.RequestedDate, request.Status));
        Assert.Equal(0m, request.TotalEstimated);
        Assert.Null(request.Department);
        Assert.Null(request.Notes);
        Assert.Null(request.TenantId);
    }

    [Fact]
    public void New_RequiresANumber() =>
        Assert.Throws<ArgumentException>(() => new PurchaseRequest(Guid.NewGuid(), " ", new DateOnly(2026, 3, 1)));

    [Fact]
    public void Describe_SetsTheFields()
    {
        var request = NewRequest();
        var tenant = Guid.NewGuid();

        request.Describe(" IT ", " approved ", 120.5m, " note ");
        request.AssignTenant(tenant);

        Assert.Equal(("IT", "approved", 120.5m, "note", tenant), (request.Department, request.Status, request.TotalEstimated, request.Notes, request.TenantId));
    }

    [Fact]
    public void Describe_BlankOptionalFieldsBecomeNull()
    {
        var request = NewRequest();

        request.Describe(" ", "pending", 0m, null);

        Assert.Null(request.Department);
        Assert.Null(request.Notes);
    }

    [Fact]
    public void Describe_RejectsANegativeTotalAndABlankStatus()
    {
        var request = NewRequest();

        Assert.Throws<ArgumentOutOfRangeException>(() => request.Describe(null, "pending", -1m, null));
        Assert.Throws<ArgumentException>(() => request.Describe(null, " ", 0m, null));
    }

    private static PurchaseRequest NewRequest() => new(Guid.NewGuid(), "PR-1", new DateOnly(2026, 3, 1));
}
