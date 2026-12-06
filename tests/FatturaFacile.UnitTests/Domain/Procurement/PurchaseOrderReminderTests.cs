// <copyright file="PurchaseOrderReminderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class PurchaseOrderReminderTests
{
    [Fact]
    public void Constructor_KeepsTheGivenFigures()
    {
        var order = Guid.NewGuid();

        var reminder = new PurchaseOrderReminder(order, 2, "email", PurchaseOrderReminder.AutoTrigger, 9, "[]", "REM-PO-1-2-AB12CD");

        Assert.Equal((order, 2, "email", "auto", 9, "[]", "REM-PO-1-2-AB12CD"), (reminder.PurchaseOrderId, reminder.Level, reminder.Channel, reminder.Trigger, reminder.DaysOverdue, reminder.OverdueLineIds, reminder.MessageReference));
        Assert.Null(reminder.SentBy);
    }

    [Fact]
    public void Constructor_RefusesALevelBelowOneABlankChannelAndNullLines()
    {
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new PurchaseOrderReminder(Guid.NewGuid(), 0, "email", "auto", 1, "[]", "REF"));
        _ = Assert.Throws<ArgumentException>(() => new PurchaseOrderReminder(Guid.NewGuid(), 1, " ", "auto", 1, "[]", "REF"));
        _ = Assert.Throws<ArgumentNullException>(() => new PurchaseOrderReminder(Guid.NewGuid(), 1, "email", "auto", 1, null!, "REF"));
    }

    [Fact]
    public void AssignTenantAndRecord_StoreTheTenantTheMomentAndTheUser()
    {
        var reminder = new PurchaseOrderReminder(Guid.NewGuid(), 1, "email", PurchaseOrderReminder.ManualTrigger, 1, "[]", "REF");
        var tenant = Guid.NewGuid();
        var user = Guid.NewGuid();
        var at = new DateTime(2026, 12, 3, 8, 0, 0, DateTimeKind.Utc);

        reminder.AssignTenant(tenant);
        reminder.Record(at, user);

        Assert.Equal((tenant, at, user), (reminder.TenantId, reminder.SentAt, reminder.SentBy));
    }
}
