// <copyright file="BillingScheduleItemTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class BillingScheduleItemTests
{
    private static readonly DateOnly Target = new(2026, 7, 1);

    [Fact]
    public void New_StartsPendingAndTrimsTheName()
    {
        var plan = Guid.NewGuid();

        var item = new BillingScheduleItem(plan, " Kick-off ", 250m, Target);

        Assert.Equal((plan, "Kick-off", 250m, Target), (item.BillingScheduleId, item.MilestoneName, item.Amount, item.TargetDate));
        Assert.Equal((BillingPlanStatuses.ItemPending, true), (item.Status, item.IsPending));
        Assert.Equal((null, null, null, null, null), (item.MilestoneId, item.Percentage, item.InvoiceId, item.InvoicedAt, item.TenantId));
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void New_ABlankName_IsRejected(string name) =>
        Assert.Throws<ArgumentException>(() => new BillingScheduleItem(Guid.NewGuid(), name, 1m, Target));

    [Fact]
    public void New_ANameBeyondTheLimit_IsRejected() =>
        Assert.ThrowsAny<ArgumentException>(() => new BillingScheduleItem(Guid.NewGuid(), new string('x', BillingScheduleItem.NameMaxLength + 1), 1m, Target));

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void New_ANonPositiveAmount_IsRejected(int amount) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new BillingScheduleItem(Guid.NewGuid(), "Item", amount, Target));

    [Fact]
    public void AssignTenant_StoresTheTenant()
    {
        var tenant = Guid.NewGuid();
        var item = Create();

        item.AssignTenant(tenant);

        Assert.Equal(tenant, item.TenantId);
    }

    [Fact]
    public void SetOrigin_RecordsTheMilestoneAndThePercentage()
    {
        var milestone = Guid.NewGuid();
        var item = Create();

        item.SetOrigin(milestone, 25m);

        Assert.Equal((milestone, 25m), (item.MilestoneId, item.Percentage));
    }

    [Fact]
    public void MarkInvoiced_LinksTheInvoiceAndStopsBeingPending()
    {
        var invoice = Guid.NewGuid();
        var at = new DateTime(2026, 7, 1, 10, 0, 0, DateTimeKind.Utc);
        var item = Create();

        item.MarkInvoiced(invoice, at);

        Assert.Equal((BillingPlanStatuses.ItemInvoiced, invoice, (DateTime?)at, false), (item.Status, item.InvoiceId, item.InvoicedAt, item.IsPending));
    }

    [Fact]
    public void Cancel_CancelsAPendingItem()
    {
        var item = Create();

        item.Cancel();

        Assert.Equal((BillingPlanStatuses.ItemCancelled, false), (item.Status, item.IsPending));
    }

    [Fact]
    public void Cancel_KeepsAnInvoicedItemInvoiced()
    {
        var item = Create();
        item.MarkInvoiced(Guid.NewGuid(), DateTime.UtcNow);

        item.Cancel();

        Assert.Equal(BillingPlanStatuses.ItemInvoiced, item.Status);
    }

    private static BillingScheduleItem Create() => new(Guid.NewGuid(), "Item", 100m, Target);
}
