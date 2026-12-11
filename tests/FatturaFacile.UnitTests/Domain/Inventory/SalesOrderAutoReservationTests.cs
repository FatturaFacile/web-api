// <copyright file="SalesOrderAutoReservationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Domain.Inventory;

public sealed class SalesOrderAutoReservationTests
{
    [Fact]
    public void NewRun_IsPending_WithoutAttempts()
    {
        var order = Guid.CreateVersion7();
        var warehouse = Guid.CreateVersion7();

        var run = new SalesOrderAutoReservation(order, warehouse);

        Assert.Equal((order, warehouse, SalesOrderAutoReservation.Pending, 0), (run.SalesOrderId, run.WarehouseId, run.Status, run.Attempts));
        Assert.Equal("[]", run.LinesJson);
        Assert.Null(run.ProcessedAt);
    }

    [Fact]
    public void Complete_RecordsTheOutcome_AndCountsTheAttempt()
    {
        var run = new SalesOrderAutoReservation(Guid.CreateVersion7(), Guid.CreateVersion7());
        var moment = new DateTime(2026, 12, 11, 10, 0, 0, DateTimeKind.Utc);
        var tenant = Guid.CreateVersion7();
        var company = Guid.CreateVersion7();

        run.AssignTenant(tenant);
        run.AssignCompany(company);
        run.Complete(SalesOrderAutoReservation.Partial, 2, 1, 3.5m, "[{}]", "short", moment);
        run.Complete(SalesOrderAutoReservation.Reserved, 3, 0, 0m, "[]", null, moment);

        Assert.Equal((tenant, company), (run.TenantId, run.CompanyId));
        Assert.Equal((SalesOrderAutoReservation.Reserved, 3, 0, 0m, "[]", 2, moment), (run.Status, run.ReservedLines, run.ShortLines, run.ShortQuantity, run.LinesJson, run.Attempts, run.ProcessedAt));
        Assert.Null(run.FailureReason);
    }

    [Fact]
    public void Complete_RefusesABlankStatus()
    {
        var run = new SalesOrderAutoReservation(Guid.CreateVersion7(), Guid.CreateVersion7());

        _ = Assert.Throws<ArgumentException>(() => run.Complete(" ", 0, 0, 0m, "[]", null, DateTime.UtcNow));
        _ = Assert.Throws<ArgumentNullException>(() => run.Complete("failed", 0, 0, 0m, null!, null, DateTime.UtcNow));
    }

    [Fact]
    public void Statuses_ListEveryStatus()
    {
        Assert.Equal(4, SalesOrderAutoReservation.Statuses.Count);
        Assert.Contains(SalesOrderAutoReservation.Failed, SalesOrderAutoReservation.Statuses);
    }
}
