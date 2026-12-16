// <copyright file="MaintenanceHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Alerts;
using FatturaFacile.Application.AssetManagement.Maintenance;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.AssetManagement;

/// <summary>The maintenance plans, work orders and expiry alerts, over in-memory repositories.</summary>
public sealed class MaintenanceHandlerTests
{
    private static readonly IMapper Mapper = new MapperConfiguration(cfg => cfg.AddProfile<AssetManagementMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();

    private static readonly DateTime Now = new(2027, 3, 4, 10, 0, 0, DateTimeKind.Utc);

    private static readonly DateOnly Today = new(2027, 3, 4);

    [Fact]
    public async Task Plans_ComputeTheirNextDateAndMeter_AndAreChanged()
    {
        var rig = new Rig();
        var asset = rig.AddAsset();
        await rig.Readings.AddAsync(new AssetMeterReading { AssetId = asset.Id, MeterCode = "hours", ReadingValue = 120m, ReadAt = Now });
        var create = new CreateMaintenancePlanCommandHandler(rig.Plans, rig.Writer, rig.UnitOfWork.Object, Mapper);

        var timed = await create.Handle(new CreateMaintenancePlanCommand { Name = new("Oil"), AssetId = new(asset.Id), Checklist = new(new[] { "drain" }) }, CancellationToken.None);
        var metered = await create.Handle(
            new CreateMaintenancePlanCommand { Name = new("Belt"), PlanCode = new("BELT"), AssetId = new(asset.Id), TriggerType = new("meter"), MeterCode = new("hours"), MeterIntervalUnits = new(100m) },
            CancellationToken.None);
        var changed = await new UpdateMaintenancePlanCommandHandler(rig.Plans, rig.Writer, rig.UnitOfWork.Object, Mapper).Handle(
            new UpdateMaintenancePlanCommand { Id = timed.Id, PlanCode = new("OIL"), FrequencyDays = new(10), NextDueDate = new(Today), IsActive = new(false), Checklist = new(value: null) },
            CancellationToken.None);

        Assert.StartsWith("MPLAN-", timed.PlanCode, StringComparison.Ordinal);
        Assert.Equal((90, Today.AddDays(90), "preventive", "time"), (timed.FrequencyDays, timed.NextDueDate, timed.MaintenanceType, timed.TriggerType));
        Assert.Equal("drain", timed.Checklist!.Value[0].GetString());
        Assert.Equal(("BELT", "120.00", "220.00", "100.00"), (metered.PlanCode, metered.LastMeterReading, metered.NextDueMeter, metered.MeterIntervalUnits));
        Assert.Equal(("OIL", 10, Today, false), (changed.PlanCode, changed.FrequencyDays, changed.NextDueDate, changed.IsActive));
        Assert.Null(changed.Checklist);
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => new GetMaintenancePlanQueryHandler(rig.Plans, Mapper).Handle(new GetMaintenancePlanQuery(Guid.NewGuid()), CancellationToken.None));
        Assert.Equal("asset_management_maintenance_plan_not_found", missing.Code);
    }

    [Fact]
    public async Task DuePlans_ListTheTimeAndMeterTriggers()
    {
        var rig = new Rig();
        var asset = rig.AddAsset();
        await rig.Readings.AddAsync(new AssetMeterReading { AssetId = asset.Id, MeterCode = "km", ReadingValue = 500m, ReadAt = Now });
        await rig.Plans.AddAsync(new MaintenancePlan { AssetId = asset.Id, Name = "lead", PlanCode = "A", NextDueDate = Today.AddDays(5), LeadTimeDays = 5 });
        await rig.Plans.AddAsync(new MaintenancePlan { AssetId = asset.Id, Name = "later", PlanCode = "B", NextDueDate = Today.AddDays(5) });
        await rig.Plans.AddAsync(new MaintenancePlan { AssetId = asset.Id, Name = "meter", PlanCode = "C", TriggerType = "meter", MeterCode = "km", NextDueMeter = 500m });
        await rig.Plans.AddAsync(new MaintenancePlan { AssetId = asset.Id, Name = "off", PlanCode = "D", NextDueDate = Today, IsActive = false });
        var handler = new ListDueMaintenancePlansQueryHandler(rig.Plans, rig.Readings, new FakeQueryExecutor(), rig.Clock.Object, Mapper);

        var today = await handler.Handle(new ListDueMaintenancePlansQuery(null), CancellationToken.None);
        var later = await handler.Handle(new ListDueMaintenancePlansQuery("2027-03-09"), CancellationToken.None);

        Assert.Equal(["lead", "meter"], today.Select(p => p.Name).Order(StringComparer.Ordinal));
        Assert.Equal(["later", "lead", "meter"], later.Select(p => p.Name).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task WorkOrders_StopTheAsset_AndCancellingRestoresIt()
    {
        var rig = new Rig();
        var asset = rig.AddAsset(AssetStatuses.InService);
        var create = new CreateWorkOrderCommandHandler(rig.Opener, rig.UnitOfWork.Object, Mapper);
        var first = await create.Handle(new CreateWorkOrderCommand { AssetId = new(asset.Id), MaintenanceType = new("corrective") }, CancellationToken.None);
        var second = await create.Handle(new CreateWorkOrderCommand { AssetId = new(asset.Id), Priority = new("critical") }, CancellationToken.None);
        var cancel = new CancelWorkOrderCommandHandler(rig.Orders, rig.Parts, rig.Assets, rig.Stopper, rig.Clock.Object, rig.UnitOfWork.Object, Mapper);

        Assert.Equal(AssetStatuses.UnderMaintenance, asset.Status);
        _ = await cancel.Handle(new CancelWorkOrderCommand { Id = first.Id }, CancellationToken.None);
        Assert.Equal(AssetStatuses.UnderMaintenance, asset.Status);
        var cancelled = await cancel.Handle(new CancelWorkOrderCommand { Id = second.Id, Reason = new("not needed") }, CancellationToken.None);

        Assert.Equal(AssetStatuses.InService, asset.Status);
        Assert.Equal(("cancelled", "not needed"), (cancelled.Status, cancelled.ResolutionNotes));
        var again = await Assert.ThrowsAsync<FieldRuleViolationException>(() => cancel.Handle(new CancelWorkOrderCommand { Id = second.Id }, CancellationToken.None));
        Assert.Equal("asset_management_work_order_closed", again.Code);
    }

    [Fact]
    public async Task WorkOrders_RefuseADisposedAsset_AStartTwice_AndCancellingWithParts()
    {
        var rig = new Rig();
        var disposed = rig.AddAsset(AssetStatuses.Disposed);
        var asset = rig.AddAsset();
        var create = new CreateWorkOrderCommandHandler(rig.Opener, rig.UnitOfWork.Object, Mapper);
        var start = new StartWorkOrderCommandHandler(rig.Orders, rig.Assets, rig.Stopper, rig.Clock.Object, rig.UnitOfWork.Object, Mapper);

        var closed = await Assert.ThrowsAsync<FieldRuleViolationException>(() => create.Handle(new CreateWorkOrderCommand { AssetId = new(disposed.Id) }, CancellationToken.None));
        var order = await create.Handle(new CreateWorkOrderCommand { AssetId = new(asset.Id) }, CancellationToken.None);
        var started = await start.Handle(new StartWorkOrderCommand { Id = order.Id, StopsAsset = new(false) }, CancellationToken.None);
        var twice = await Assert.ThrowsAsync<FieldRuleViolationException>(() => start.Handle(new StartWorkOrderCommand { Id = order.Id }, CancellationToken.None));
        await rig.Parts.AddAsync(new WorkOrderPart { WorkOrderId = order.Id, Quantity = 1m, UnitCost = 2m, TotalCost = 2m, ConsumedAt = Now });
        var parts = await Assert.ThrowsAsync<FieldRuleViolationException>(() => new CancelWorkOrderCommandHandler(rig.Orders, rig.Parts, rig.Assets, rig.Stopper, rig.Clock.Object, rig.UnitOfWork.Object, Mapper)
            .Handle(new CancelWorkOrderCommand { Id = order.Id }, CancellationToken.None));
        var detail = await new GetWorkOrderQueryHandler(rig.Orders, rig.Parts, Mapper).Handle(new GetWorkOrderQuery(order.Id), CancellationToken.None);

        Assert.Equal("asset_management_maintenance_asset_closed", closed.Code);
        Assert.Matches("^MWO-20270304-[A-Z0-9]{6}$", order.WorkOrderNumber);
        Assert.Equal(("in_progress", null), (started.Status, started.DowntimeStartedAt));
        Assert.Equal(AssetStatuses.Capitalized, asset.Status);
        Assert.Equal("asset_management_work_order_not_startable", twice.Code);
        Assert.Equal("asset_management_work_order_has_parts", parts.Code);
        Assert.Equal(("1.0000", "2.0000", "2.00"), (detail.Parts[0].Quantity, detail.Parts[0].UnitCost, detail.Parts[0].TotalCost));
    }

    [Fact]
    public async Task Summary_AddsTheCompletedOrders_AndComputesTheMeanTimes()
    {
        var rig = new Rig();
        var asset = rig.AddAsset();
        await rig.Orders.AddAsync(Completed(asset.Id, "corrective", Now.AddDays(-10), 2, 100m));
        await rig.Orders.AddAsync(Completed(asset.Id, "emergency", Now, 4, 50m));
        await rig.Orders.AddAsync(new MaintenanceWorkOrder { AssetId = asset.Id });

        var summary = await new GetMaintenanceSummaryQueryHandler(rig.Assets, rig.Orders).Handle(new GetMaintenanceSummaryQuery(asset.Id), CancellationToken.None);

        Assert.Equal((3, 1, 2, "150.00", "150.00", "6.00"), (summary.WorkOrdersTotal, summary.WorkOrdersOpen, summary.WorkOrdersCompleted, summary.LaborCost, summary.TotalCost, summary.DowntimeHours));
        Assert.Equal((10m, 3m, Now), (summary.MeanDaysBetweenFailures!.Value, summary.MeanTimeToRepairHours!.Value, summary.LastCompletedAt!.Value));
    }

    [Fact]
    public async Task ExpiringCoverages_HonourTheHorizonAndTheExpiredFlag()
    {
        var rig = new Rig();
        rig.AddAsset().WarrantyExpiryDate = Today.AddDays(20);
        rig.AddAsset().InsuranceExpiryDate = Today.AddDays(-1);
        rig.AddAsset().WarrantyExpiryDate = Today.AddDays(200);
        rig.AddAsset(AssetStatuses.Disposed).WarrantyExpiryDate = Today;
        var handler = new ListExpiringCoveragesQueryHandler(rig.Assets, new FakeQueryExecutor(), rig.Clock.Object, Mapper);

        Assert.Single(await handler.Handle(new ListExpiringCoveragesQuery(null, null), CancellationToken.None));
        Assert.Equal(2, (await handler.Handle(new ListExpiringCoveragesQuery(null, "true"), CancellationToken.None)).Count);
        Assert.Equal(2, (await handler.Handle(new ListExpiringCoveragesQuery("999", "0"), CancellationToken.None)).Count);
        Assert.Empty(await handler.Handle(new ListExpiringCoveragesQuery("abc", null), CancellationToken.None));
    }

    private static MaintenanceWorkOrder Completed(Guid asset, string type, DateTime at, int hours, decimal labor) => new()
    {
        AssetId = asset,
        MaintenanceType = type,
        Status = MaintenanceStatuses.Completed,
        StartedAt = at.AddHours(-hours),
        CompletedAt = at,
        DowntimeHours = hours,
        LaborCost = labor,
        TotalCost = labor,
    };

    private sealed class Rig
    {
        public Rig()
        {
            _ = Clock.SetupGet(c => c.UtcNow).Returns(Now);
            Writer = new MaintenancePlanWriter(new AssetMeterLookup(Readings), Clock.Object);
            Stopper = new MaintenanceAssetStopper(Assets, Orders);
            Opener = new WorkOrderOpener(Assets, Orders, Stopper, Clock.Object);
        }

        public InMemoryRepository<ManagedAsset> Assets { get; } = new();

        public InMemoryRepository<MaintenancePlan> Plans { get; } = new();

        public InMemoryRepository<MaintenanceWorkOrder> Orders { get; } = new();

        public InMemoryRepository<WorkOrderPart> Parts { get; } = new();

        public InMemoryRepository<AssetMeterReading> Readings { get; } = new();

        public Mock<IUnitOfWork> UnitOfWork { get; } = new();

        public Mock<IDateTimeProvider> Clock { get; } = new();

        public MaintenancePlanWriter Writer { get; }

        public MaintenanceAssetStopper Stopper { get; }

        public WorkOrderOpener Opener { get; }

        public ManagedAsset AddAsset(string status = AssetStatuses.Capitalized)
        {
            var asset = new ManagedAsset { AssetNumber = "AST-1", Name = "Lathe", Status = status };
            Assets.Items.Add(asset);
            return asset;
        }
    }
}
