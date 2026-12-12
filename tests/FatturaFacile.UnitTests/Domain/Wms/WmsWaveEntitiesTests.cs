// <copyright file="WmsWaveEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Wms;

namespace FatturaFacile.UnitTests.Domain.Wms;

public sealed class WmsWaveEntitiesTests
{
    private static readonly Guid Warehouse = Guid.CreateVersion7();
    private static readonly DateTime Now = new(2026, 5, 4, 9, 30, 0, DateTimeKind.Utc);

    [Fact]
    public void TheWave_IsPlannedFromARule()
    {
        var rule = Guid.CreateVersion7();
        var tenant = Guid.CreateVersion7();
        var company = Guid.CreateVersion7();
        var wave = new WmsWave(Warehouse, rule, " WV-2026-0001 ", 4);
        wave.AssignTenant(tenant);
        wave.AssignCompany(company);

        Assert.Equal((Warehouse, rule, "WV-2026-0001", WmsWaveStatuses.Planned, 4, tenant, company), (wave.WarehouseId, wave.WaveRuleId, wave.Number, wave.Status, wave.TaskCount, wave.TenantId, wave.CompanyId));
        Assert.All(new object?[] { wave.ReleasedAt, wave.CompletedAt, wave.Notes }, Assert.Null);
        Assert.Throws<ArgumentException>(() => new WmsWave(Warehouse, null, " ", 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new WmsWave(Warehouse, null, new string('W', WmsWave.NumberMaxLength + 1), 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new WmsWave(Warehouse, null, "WV-1", -1));
    }

    [Fact]
    public void TheWave_IsReleasedThenCompleted()
    {
        var wave = new WmsWave(Warehouse, null, "WV-1", 0);

        wave.Release(Now);
        var released = (wave.Status, wave.ReleasedAt);
        wave.Complete(Now.AddHours(1));

        Assert.Equal((WmsWaveStatuses.Released, (DateTime?)Now), released);
        Assert.Equal((WmsWaveStatuses.Completed, (DateTime?)Now.AddHours(1)), (wave.Status, wave.CompletedAt));
        Assert.Throws<InvalidOperationException>(() => wave.Release(Now));
        Assert.Throws<InvalidOperationException>(() => wave.Complete(Now));
        Assert.Throws<InvalidOperationException>(wave.Cancel);
    }

    [Fact]
    public void TheWave_IsCancelledWhilePlannedOrReleased()
    {
        var planned = new WmsWave(Warehouse, null, "WV-1", 1);
        var released = new WmsWave(Warehouse, null, "WV-2", 1);
        released.Release(Now);

        planned.Cancel();
        released.Cancel();

        Assert.Equal(WmsWaveStatuses.Cancelled, planned.Status);
        Assert.Equal(WmsWaveStatuses.Cancelled, released.Status);
        Assert.Throws<InvalidOperationException>(planned.Cancel);
        Assert.Throws<InvalidOperationException>(() => planned.Release(Now));
        Assert.Throws<InvalidOperationException>(() => new WmsWave(Warehouse, null, "WV-3", 1).Complete(Now));
        Assert.Equal([WmsWaveStatuses.Planned, WmsWaveStatuses.Released], WmsWaveStatuses.Open);
        Assert.Equal(4, WmsWaveStatuses.All.Count);
    }

    [Fact]
    public void TheTask_IsCreatedOpenWithTheDefaultPriority()
    {
        var task = new WmsTask(Warehouse, WmsTaskTypes.Move, 3.5m);
        var tenant = Guid.CreateVersion7();
        var company = Guid.CreateVersion7();
        task.AssignTenant(tenant);
        task.AssignCompany(company);

        Assert.Equal((Warehouse, WmsTaskTypes.Move, WmsTaskStatuses.Open, 50, 3.5m, 0m, 0, tenant, company), (task.WarehouseId, task.TaskType, task.Status, task.Priority, task.PlannedQuantity, task.ConfirmedQuantity, task.SkipCount, task.TenantId, task.CompanyId));
        Assert.All(new object?[] { task.StockItemId, task.SourceBinId, task.DestinationBinId, task.AssignedTo, task.WaveId, task.Reference, task.DueAt, task.StartedAt, task.CompletedAt, task.ShortReason, task.SkipReason, task.Notes, task.StockPostingKey, task.StockMovementId, task.StockPostedAt }, Assert.Null);
        Assert.Throws<ArgumentOutOfRangeException>(() => new WmsTask(Warehouse, "teleport", 1m));
        Assert.Throws<ArgumentOutOfRangeException>(() => new WmsTask(Warehouse, WmsTaskTypes.Pick, -1m));
        Assert.Equal(5, WmsTaskTypes.All.Count);
        Assert.Equal(7, WmsTaskStatuses.All.Count);
        Assert.Equal([WmsTaskStatuses.Open, WmsTaskStatuses.Assigned, WmsTaskStatuses.InProgress], WmsTaskStatuses.Active);
        Assert.Equal(4, WmsTaskStatuses.Closed.Count);
        Assert.Equal(3, WmsTaskStatuses.Started.Count);
    }

    [Fact]
    public void TheTask_IsRoutedScheduledAndGroupedInAWave()
    {
        var item = Guid.CreateVersion7();
        var source = Guid.CreateVersion7();
        var destination = Guid.CreateVersion7();
        var wave = Guid.CreateVersion7();
        var task = new WmsTask(Warehouse, WmsTaskTypes.Pick, 1m);

        task.Route(item, source, destination);
        task.Schedule(80, " SO-1 ", Now, " Careful ");
        task.JoinWave(wave);
        var joined = task.WaveId;
        task.LeaveWave();

        Assert.Equal((item, source, destination, 80, "SO-1", (DateTime?)Now, "Careful"), (task.StockItemId, task.SourceBinId, task.DestinationBinId, task.Priority, task.Reference, task.DueAt, task.Notes));
        Assert.Equal(wave, joined);
        Assert.Null(task.WaveId);
        task.Schedule(10, " ", null, null);
        Assert.Equal((10, null, null), (task.Priority, task.Reference, task.Notes));
        Assert.Throws<ArgumentOutOfRangeException>(() => task.Schedule(1, new string('r', WmsTask.ReferenceMaxLength + 1), null, null));
    }

    [Fact]
    public void TheSlottingRecommendation_IsAcceptedOrRejectedOnce()
    {
        var item = Guid.CreateVersion7();
        var from = Guid.CreateVersion7();
        var to = Guid.CreateVersion7();
        var rule = Guid.CreateVersion7();
        var task = Guid.CreateVersion7();
        var accepted = new SlottingRecommendation(Warehouse, item, to, new SlottingProposal("A", 0.5m, 30, rule, from, "picking", " Busy item "));
        var rejected = new SlottingRecommendation(Warehouse, item, to, new SlottingProposal("C", 0m, 7, null, null, "bulk", null));
        var tenant = Guid.CreateVersion7();
        var company = Guid.CreateVersion7();
        accepted.AssignTenant(tenant);
        accepted.AssignCompany(company);

        Assert.Equal((Warehouse, item, to, rule, from, "A", 0.5m, 30, "picking", WmsSlottingStatuses.Pending, "Busy item", tenant, company), (accepted.WarehouseId, accepted.StockItemId, accepted.ToBinId, accepted.SlottingRuleId, accepted.FromBinId, accepted.AbcClass, accepted.Velocity, accepted.PeriodDays, accepted.TargetBinType, accepted.Status, accepted.Reason, accepted.TenantId, accepted.CompanyId));
        accepted.Accept(task, Now);
        rejected.Reject(Now);

        Assert.Equal((WmsSlottingStatuses.Accepted, (Guid?)task, (DateTime?)Now), (accepted.Status, accepted.TaskId, accepted.DecidedAt));
        Assert.Equal((WmsSlottingStatuses.Rejected, null, (DateTime?)Now), (rejected.Status, rejected.TaskId, rejected.DecidedAt));
        Assert.Throws<InvalidOperationException>(() => accepted.Accept(task, Now));
        Assert.Throws<InvalidOperationException>(() => accepted.Reject(Now));
        Assert.Throws<InvalidOperationException>(() => rejected.Accept(task, Now));
        Assert.Equal(3, WmsSlottingStatuses.All.Count);
    }

    [Fact]
    public void TheSlottingRecommendation_RefusesAnInvalidProposal()
    {
        var item = Guid.CreateVersion7();
        var to = Guid.CreateVersion7();

        Assert.Throws<ArgumentNullException>(() => new SlottingRecommendation(Warehouse, item, to, null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => new SlottingRecommendation(Warehouse, item, to, new SlottingProposal("D", 1m, 30, null, null, "bulk", null)));
        Assert.Throws<ArgumentOutOfRangeException>(() => new SlottingRecommendation(Warehouse, item, to, new SlottingProposal("A", 1m, 0, null, null, "bulk", null)));
        Assert.Throws<ArgumentException>(() => new SlottingRecommendation(Warehouse, item, to, new SlottingProposal("A", 1m, 30, null, null, " ", null)));
        Assert.Throws<ArgumentOutOfRangeException>(() => new SlottingRecommendation(Warehouse, item, to, new SlottingProposal("A", 1m, 30, null, null, "bulk", new string('r', SlottingRecommendation.ReasonMaxLength + 1))));
    }

    [Fact]
    public void TheLoadUnit_IsCreatedEmptyWithItsIdentifiers()
    {
        var bin = Guid.CreateVersion7();
        var unit = new LoadUnit(Warehouse, bin, new LoadUnitIdentity(" LPN-000001 ", "300000000000000011"), WmsContainerTypes.EuroPallet, new LoadUnitDimensions(25m, 1000m, 120m, 80m, 150m));
        var tenant = Guid.CreateVersion7();
        var company = Guid.CreateVersion7();
        unit.AssignTenant(tenant);
        unit.AssignCompany(company);
        unit.Describe(isHazmat: true, " Handle with care ");

        Assert.Equal((Warehouse, (Guid?)bin, "LPN-000001", "300000000000000011", WmsContainerTypes.EuroPallet, WmsLoadUnitStatuses.Created, 25m, 1000m, 120m, 80m, 150m, true, "Handle with care", tenant, company), (unit.WarehouseId, unit.BinId, unit.Lpn, unit.Sscc, unit.ContainerType, unit.Status, unit.TareWeightKg, unit.MaxWeightKg, unit.LengthCm, unit.WidthCm, unit.HeightCm, unit.IsHazmat, unit.Notes, unit.TenantId, unit.CompanyId));
        Assert.All(new object?[] { unit.ParentLoadUnitId, unit.SealNumber, unit.SealedAt, unit.ShippedAt }, Assert.Null);
        unit.Describe(isHazmat: false, null);
        Assert.Equal((false, null), (unit.IsHazmat, unit.Notes));
    }

    [Fact]
    public void TheLoadUnit_RefusesAnInvalidIdentityOrType()
    {
        var dimensions = new LoadUnitDimensions(0m, null, null, null, null);
        var identity = new LoadUnitIdentity("LPN-1", "300000000000000011");

        Assert.Throws<ArgumentNullException>(() => new LoadUnit(Warehouse, null, null!, WmsContainerTypes.Tote, dimensions));
        Assert.Throws<ArgumentNullException>(() => new LoadUnit(Warehouse, null, identity, WmsContainerTypes.Tote, null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => new LoadUnit(Warehouse, null, identity, "bag", dimensions));
        Assert.Throws<ArgumentOutOfRangeException>(() => new LoadUnit(Warehouse, null, new LoadUnitIdentity("LPN-1", "123"), WmsContainerTypes.Tote, dimensions));
        Assert.Throws<ArgumentOutOfRangeException>(() => new LoadUnit(Warehouse, null, new LoadUnitIdentity("LPN-1", "30000000000000001X"), WmsContainerTypes.Tote, dimensions));
        Assert.Throws<ArgumentException>(() => new LoadUnit(Warehouse, null, new LoadUnitIdentity(" ", "300000000000000011"), WmsContainerTypes.Tote, dimensions));
    }

    [Fact]
    public void TheLoadUnitItem_HoldsAPositiveQuantity()
    {
        var unit = Guid.CreateVersion7();
        var item = Guid.CreateVersion7();
        var lot = Guid.CreateVersion7();
        var line = new LoadUnitItem(unit, item, lot, 4.5m);
        var tenant = Guid.CreateVersion7();
        var company = Guid.CreateVersion7();
        line.AssignTenant(tenant);
        line.AssignCompany(company);

        Assert.Equal((unit, item, (Guid?)lot, 4.5m, tenant, company), (line.LoadUnitId, line.StockItemId, line.LotId, line.Quantity, line.TenantId, line.CompanyId));
        Assert.Throws<ArgumentOutOfRangeException>(() => new LoadUnitItem(unit, item, null, 0m));
        Assert.Throws<ArgumentOutOfRangeException>(() => new LoadUnitItem(unit, item, null, -1m));
    }

    [Fact]
    public void TheContainerTypes_KnowTheirTareAndFootprint()
    {
        Assert.Equal(8, WmsContainerTypes.All.Count);
        Assert.Equal([25m, 30m, 35m, 0.2m, 1.5m, 60m, 15m, 0m], WmsContainerTypes.All.Select(WmsContainerTypes.TareKg));
        Assert.Equal((120m, 80m), WmsContainerTypes.Footprint(WmsContainerTypes.EuroPallet));
        Assert.Equal((120m, 100m), WmsContainerTypes.Footprint(WmsContainerTypes.IndustrialPallet));
        Assert.Equal((80m, 70m), WmsContainerTypes.Footprint(WmsContainerTypes.RollCage));
        Assert.Equal((60m, 40m), WmsContainerTypes.Footprint(WmsContainerTypes.Tote));
        Assert.Equal((120m, 100m), WmsContainerTypes.Footprint(WmsContainerTypes.Ibc));
        Assert.Equal((60m, 60m), WmsContainerTypes.Footprint(WmsContainerTypes.Drum));
        Assert.Null(WmsContainerTypes.Footprint(WmsContainerTypes.Carton));
        Assert.Null(WmsContainerTypes.Footprint(WmsContainerTypes.Custom));
        Assert.Equal(9, WmsLoadUnitStatuses.All.Count);
        Assert.Equal([WmsLoadUnitStatuses.Created, WmsLoadUnitStatuses.Open, WmsLoadUnitStatuses.Stored], WmsLoadUnitStatuses.Editable);
        Assert.Equal([WmsLoadUnitStatuses.Shipped, WmsLoadUnitStatuses.Consumed], WmsLoadUnitStatuses.Terminal);
    }
}
