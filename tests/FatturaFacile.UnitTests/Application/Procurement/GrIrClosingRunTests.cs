// <copyright file="GrIrClosingRunTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GrIrClosingRunTests
{
    [Fact]
    public void ClosesWithAccrualOrWithout()
    {
        var accrued = new GrIrClosingRun("2026-11", new DateOnly(2026, 11, 30), "EUR");
        var empty = new GrIrClosingRun("2026-10", new DateOnly(2026, 10, 31), "EUR");

        accrued.Close(("oic", "2010", "2020"), 40m, 1, new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc), null);
        empty.Close(("oic", "2010", "2020"), 0m, 0, new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc), null);

        Assert.Equal((GrIrClosingStatuses.Posted, GrIrClosingStatuses.ReversalPending, new DateOnly(2026, 12, 1)), (accrued.Status, accrued.ReversalStatus, accrued.ReversalDate));
        Assert.Equal((GrIrClosingStatuses.NoAccrual, GrIrClosingStatuses.ReversalNotRequired), (empty.Status, empty.ReversalStatus));
    }

    [Fact]
    public void ReverseRecordsTheReversal()
    {
        var run = new GrIrClosingRun("2026-11", new DateOnly(2026, 11, 30), "EUR");
        var user = Guid.NewGuid();

        run.Reverse(new DateOnly(2026, 12, 2), "  ", user, new DateTime(2026, 12, 2, 0, 0, 0, DateTimeKind.Utc));

        Assert.Equal((GrIrClosingStatuses.Reversed, GrIrClosingStatuses.ReversalPosted, user, new DateOnly(2026, 12, 2)), (run.Status, run.ReversalStatus, run.ReversedBy, run.ReversalDate));
        Assert.Null(run.ReversalReason);
    }

    [Fact]
    public void AccountMapping_CarriesItsAccountsAndCanBeSwitchedOff()
    {
        var mapping = new GrIrAccountMapping("oic", "2010", "Clearing", "2020", "Accrued");
        var tenant = Guid.NewGuid();

        mapping.AssignTenant(tenant);
        mapping.SetActive(false);

        Assert.Equal((tenant, false, "2020"), (mapping.TenantId, mapping.IsActive, mapping.AccruedAccountCode));
    }
}
