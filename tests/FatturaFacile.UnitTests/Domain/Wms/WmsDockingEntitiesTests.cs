// <copyright file="WmsDockingEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Wms;

namespace FatturaFacile.UnitTests.Domain.Wms;

public sealed class WmsDockingEntitiesTests
{
    private static readonly Guid Warehouse = Guid.CreateVersion7();
    private static readonly Guid Door = Guid.CreateVersion7();
    private static readonly DateTime Start = new(2026, 5, 4, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void ThePickingWaveRule_IsCreatedWithItsDefaults()
    {
        var rule = new PickingWaveRule(Warehouse, new PickingWaveRuleTerms { Name = "Morning", Code = "AM-1" });
        var tenant = Guid.CreateVersion7();
        var company = Guid.CreateVersion7();
        rule.AssignTenant(tenant);
        rule.AssignCompany(company);

        Assert.Equal((Warehouse, "Morning", "AM-1", true, 100, "all", "wave", false, false, tenant, company), (rule.WarehouseId, rule.Name, rule.Code, rule.IsActive, rule.Priority, rule.DeliveryPriority, rule.DefaultPickingStrategy, rule.SingleLineOnly, rule.AutoRelease, rule.TenantId, rule.CompanyId));
        Assert.Empty(rule.CarrierIds);
        Assert.Empty(rule.CountryCodes);
        Assert.Empty(rule.PostalCodePrefixes);
        Assert.All(new object?[] { rule.CutoffTime, rule.ShippingZone, rule.MaxOrdersPerWave, rule.MaxLinesPerWave, rule.MaxTotalWeightKg, rule.Notes }, Assert.Null);
    }

    [Fact]
    public void ThePickingWaveRule_IsChangedWithEveryValue()
    {
        var carrier = Guid.CreateVersion7();
        var rule = new PickingWaveRule(Warehouse, new PickingWaveRuleTerms { Name = "Morning", Code = "AM-1" });

        rule.Change(new PickingWaveRuleTerms
        {
            Name = "Evening",
            Code = "PM-2",
            IsActive = false,
            Priority = 3,
            CarrierIds = [carrier, carrier],
            CutoffTime = new TimeOnly(16, 30),
            DeliveryPriority = WmsDeliveryPriorities.Express,
            ShippingZone = "North",
            CountryCodes = ["IT", "CH"],
            PostalCodePrefixes = ["20"],
            SingleLineOnly = true,
            MaxOrdersPerWave = 10,
            MaxLinesPerWave = 40,
            MaxTotalWeightKg = 12.34567m,
            DefaultPickingStrategy = WmsPickingStrategies.Cluster,
            AutoRelease = true,
            Notes = "Notes",
        });

        Assert.Equal(("Evening", "PM-2", false, 3, "express", "North", true, 10, 40, 12.346m, "cluster", true, "Notes"), (rule.Name, rule.Code, rule.IsActive, rule.Priority, rule.DeliveryPriority, rule.ShippingZone, rule.SingleLineOnly, rule.MaxOrdersPerWave, rule.MaxLinesPerWave, rule.MaxTotalWeightKg, rule.DefaultPickingStrategy, rule.AutoRelease, rule.Notes));
        Assert.Equal([carrier], rule.CarrierIds);
        Assert.Equal(["IT", "CH"], rule.CountryCodes);
        Assert.Equal(["20"], rule.PostalCodePrefixes);
        Assert.Equal(new TimeOnly(16, 30), rule.CutoffTime);
    }

    [Fact]
    public void ThePickingWaveRule_RefusesBadValues()
    {
        var rule = new PickingWaveRule(Warehouse, new PickingWaveRuleTerms { Name = "Rule", Code = "R-1" });

        Assert.Throws<ArgumentNullException>(() => rule.Change(null!));
        Assert.ThrowsAny<ArgumentException>(() => rule.Change(new PickingWaveRuleTerms { Name = " ", Code = "R-1" }));
        Assert.ThrowsAny<ArgumentException>(() => rule.Change(new PickingWaveRuleTerms { Name = "Rule", Code = new string('c', PickingWaveRule.CodeMaxLength + 1) }));
        Assert.ThrowsAny<ArgumentException>(() => rule.Change(new PickingWaveRuleTerms { Name = "Rule", Code = "R-1", ShippingZone = new string('z', PickingWaveRule.ShippingZoneMaxLength + 1) }));
        Assert.Throws<ArgumentOutOfRangeException>(() => rule.Change(new PickingWaveRuleTerms { Name = "Rule", Code = "R-1", DeliveryPriority = "slow" }));
        Assert.Throws<ArgumentOutOfRangeException>(() => rule.Change(new PickingWaveRuleTerms { Name = "Rule", Code = "R-1", DefaultPickingStrategy = "chaos" }));
    }

    [Fact]
    public void TheValueLists_ListEveryAcceptedValue()
    {
        Assert.Equal(["all", "express", "standard", "economy"], WmsDeliveryPriorities.Values);
        Assert.Equal(["wave", "batch", "cluster", "zone"], WmsPickingStrategies.Values);
        Assert.Equal(["scheduled", "checked_in", "completed", "cancelled", "no_show"], WmsDockAppointmentStatuses.All);
        Assert.Equal(["scheduled", "checked_in"], WmsDockAppointmentStatuses.Busy);
    }

    [Fact]
    public void TheDockAppointment_IsBookedScheduled()
    {
        var crossDock = Guid.CreateVersion7();
        var appointment = new DockAppointment(Door, Warehouse, Slot(crossDock: crossDock));
        var tenant = Guid.CreateVersion7();
        var company = Guid.CreateVersion7();
        appointment.AssignTenant(tenant);
        appointment.AssignCompany(company);

        Assert.Equal((Door, Warehouse, "Fast Freight", "REF-1", "inbound", Start, Start.AddHours(1), "scheduled", crossDock, "Pallets", tenant, company), (appointment.DockDoorId, appointment.WarehouseId, appointment.CarrierName, appointment.Reference, appointment.Direction, appointment.StartsAt, appointment.EndsAt, appointment.Status, appointment.CrossDockOrderId, appointment.Notes, appointment.TenantId, appointment.CompanyId));
        Assert.Null(appointment.CheckedInAt);
        Assert.Null(appointment.CompletedAt);
    }

    [Fact]
    public void TheDockAppointment_IsRescheduled()
    {
        var appointment = new DockAppointment(Door, Warehouse, Slot());

        appointment.Reschedule(new DockAppointmentSlot { CarrierName = "Other", Direction = WmsDockDirections.Outbound, StartsAt = Start.AddHours(2), EndsAt = Start.AddHours(3) });

        Assert.Equal(("Other", null, "outbound", Start.AddHours(2), Start.AddHours(3), null, null), (appointment.CarrierName, appointment.Reference, appointment.Direction, appointment.StartsAt, appointment.EndsAt, appointment.CrossDockOrderId, appointment.Notes));
    }

    [Fact]
    public void TheDockAppointment_RefusesABadSlot()
    {
        var appointment = new DockAppointment(Door, Warehouse, Slot());

        Assert.Throws<ArgumentNullException>(() => appointment.Reschedule(null!));
        Assert.ThrowsAny<ArgumentException>(() => appointment.Reschedule(Slot(carrier: " ")));
        Assert.ThrowsAny<ArgumentException>(() => appointment.Reschedule(Slot(carrier: new string('c', DockAppointment.CarrierNameMaxLength + 1))));
        Assert.Throws<ArgumentOutOfRangeException>(() => appointment.Reschedule(Slot(direction: WmsDockDirections.Both)));
        Assert.Throws<ArgumentOutOfRangeException>(() => appointment.Reschedule(Slot(hours: 0)));
        Assert.Throws<ArgumentOutOfRangeException>(() => appointment.Reschedule(Slot(hours: -1)));
    }

    [Fact]
    public void TheDockAppointment_LivesThroughCheckInAndCompletion()
    {
        var appointment = new DockAppointment(Door, Warehouse, Slot());
        var arrived = Start.AddMinutes(5);
        var done = Start.AddMinutes(50);

        appointment.CheckIn(arrived);
        Assert.Equal(("checked_in", arrived), (appointment.Status, appointment.CheckedInAt));
        Assert.Throws<InvalidOperationException>(() => appointment.CheckIn(arrived));
        Assert.Throws<InvalidOperationException>(appointment.Cancel);
        Assert.Throws<InvalidOperationException>(appointment.MarkNoShow);

        appointment.Complete(done);
        Assert.Equal(("completed", done), (appointment.Status, appointment.CompletedAt));
        Assert.Throws<InvalidOperationException>(() => appointment.Complete(done));
    }

    [Fact]
    public void TheDockAppointment_CanBeCancelledOrMissedWhileScheduled()
    {
        var cancelled = new DockAppointment(Door, Warehouse, Slot());
        var missed = new DockAppointment(Door, Warehouse, Slot());
        var untouched = new DockAppointment(Door, Warehouse, Slot());

        cancelled.Cancel();
        missed.MarkNoShow();

        Assert.Equal("cancelled", cancelled.Status);
        Assert.Equal("no_show", missed.Status);
        Assert.Throws<InvalidOperationException>(() => untouched.Complete(Start));
        Assert.Throws<InvalidOperationException>(() => cancelled.CheckIn(Start));
        Assert.Throws<InvalidOperationException>(missed.Cancel);
    }

    private static DockAppointmentSlot Slot(string carrier = "Fast Freight", string direction = WmsDockDirections.Inbound, double hours = 1, Guid? crossDock = null) => new()
    {
        CarrierName = carrier,
        Reference = "REF-1",
        Direction = direction,
        StartsAt = Start,
        EndsAt = Start.AddHours(hours),
        CrossDockOrderId = crossDock,
        Notes = "Pallets",
    };
}
