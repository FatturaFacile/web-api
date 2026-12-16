// <copyright file="AssetOperationsHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Allocations;
using FatturaFacile.Application.AssetManagement.Assignments;
using FatturaFacile.Application.AssetManagement.Components;
using FatturaFacile.Application.AssetManagement.Custody;
using FatturaFacile.Application.AssetManagement.Maintenance;
using FatturaFacile.Application.AssetManagement.Meters;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.AssetManagement;

/// <summary>The components, custody, assignments, allocations, meter readings and maintenance summary of an asset, over in-memory repositories.</summary>
public sealed class AssetOperationsHandlerTests
{
    private static readonly IMapper Mapper = new MapperConfiguration(cfg => cfg.AddProfile<AssetManagementMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();

    private static readonly DateTime Now = new(2027, 3, 4, 10, 0, 0, DateTimeKind.Utc);

    private static readonly Guid Actor = Guid.NewGuid();

    [Fact]
    public async Task Components_AreAttached_Listed_AndRetired()
    {
        var rig = new Rig();
        var asset = rig.AddAsset();
        var attach = new AttachComponentCommandHandler(rig.Assets, rig.Components, rig.Clock.Object, rig.UnitOfWork.Object, Mapper);

        var motor = await attach.Handle(new AttachComponentCommand { Id = asset.Id, Name = new Optional<string?>("Motor"), ComponentCode = new Optional<string?>("MOT"), CostAllocation = new Optional<decimal?>(300m), SerialNumber = new Optional<string?>("S1"), Condition = new Optional<string?>("good"), UsefulLifeMonths = new Optional<int?>(24), InstalledDate = new Optional<DateOnly?>(new DateOnly(2027, 1, 2)) }, CancellationToken.None);
        var generated = await attach.Handle(new AttachComponentCommand { Id = asset.Id, Name = new Optional<string?>("Screen") }, CancellationToken.None);
        var listed = await new ListComponentsQueryHandler(rig.Assets, rig.Components, Mapper).Handle(new ListComponentsQuery(asset.Id), CancellationToken.None);
        var retired = await new RetireComponentCommandHandler(rig.Assets, rig.Components, rig.Clock.Object, rig.UnitOfWork.Object, Mapper).Handle(new RetireComponentCommand { Id = asset.Id, ComponentId = Guid.Parse(motor.Id.ToString()), Status = new Optional<string?>("failed") }, CancellationToken.None);

        Assert.Equal(("MOT", "300.00", 24, "good", "active", new DateOnly(2027, 1, 2), "S1"), (motor.ComponentCode, motor.CostAllocation, motor.UsefulLifeMonths, motor.Condition, motor.Status, motor.InstalledDate, motor.SerialNumber));
        Assert.Matches("^CMP-[A-Z0-9]{6}$", generated.ComponentCode);
        Assert.Equal(("0.00", 60, "new", new DateOnly(2027, 3, 4)), (generated.CostAllocation, generated.UsefulLifeMonths, generated.Condition, generated.InstalledDate));
        Assert.Equal(2, listed.Count);
        Assert.Equal("failed", retired.Status);
        Assert.Contains("retired_on", rig.Components.Items.Single(c => c.Id == motor.Id).MetadataJson, StringComparison.Ordinal);
        Assert.Equal(3, rig.UnitOfWork.Invocations.Count(i => string.Equals(i.Method.Name, nameof(IUnitOfWork.SaveChangesAsync), StringComparison.Ordinal)));
    }

    [Fact]
    public async Task Components_RefuseTooMuchCost_ASelfComponent_AMissingAssetAndAClosedOne()
    {
        var rig = new Rig();
        var asset = rig.AddAsset();
        var closed = rig.AddAsset(status: AssetStatuses.Disposed);
        var attach = new AttachComponentCommandHandler(rig.Assets, rig.Components, rig.Clock.Object, rig.UnitOfWork.Object, Mapper);
        _ = await attach.Handle(new AttachComponentCommand { Id = asset.Id, Name = new Optional<string?>("Motor"), CostAllocation = new Optional<decimal?>(900m) }, CancellationToken.None);

        var over = await Assert.ThrowsAsync<FieldRuleViolationException>(() => attach.Handle(new AttachComponentCommand { Id = asset.Id, Name = new Optional<string?>("Pump"), CostAllocation = new Optional<decimal?>(100.01m) }, CancellationToken.None));
        var self = await Assert.ThrowsAsync<FieldRuleViolationException>(() => attach.Handle(new AttachComponentCommand { Id = asset.Id, Name = new Optional<string?>("Me"), ComponentAssetId = new Optional<Guid?>(asset.Id) }, CancellationToken.None));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => attach.Handle(new AttachComponentCommand { Id = Guid.NewGuid(), Name = new Optional<string?>("X") }, CancellationToken.None));
        var shut = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => attach.Handle(new AttachComponentCommand { Id = closed.Id, Name = new Optional<string?>("X") }, CancellationToken.None));
        var listMissing = await Assert.ThrowsAsync<EntityNotFoundException>(() => new ListComponentsQueryHandler(rig.Assets, rig.Components, Mapper).Handle(new ListComponentsQuery(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(("asset_management_component_cost_exceeds_asset", "cost_allocation"), (over.Code, over.Field));
        Assert.Equal("asset_management_component_of_itself", self.Code);
        Assert.Equal("asset_management_asset_not_found", missing.Code);
        Assert.Equal("asset_management_asset_closed", shut.Code);
        Assert.Equal("asset_management_asset_not_found", listMissing.Code);
        await Assert.ThrowsAsync<ArgumentNullException>(() => attach.Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListComponentsQueryHandler(rig.Assets, rig.Components, Mapper).Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Components_UseTheAcquisitionCost_WhenTheAssetIsNotCapitalizedYet()
    {
        var rig = new Rig();
        var asset = rig.AddAsset(capitalizedCost: 0m);
        var attach = new AttachComponentCommandHandler(rig.Assets, rig.Components, rig.Clock.Object, rig.UnitOfWork.Object, Mapper);

        var fits = await attach.Handle(new AttachComponentCommand { Id = asset.Id, Name = new Optional<string?>("Motor"), CostAllocation = new Optional<decimal?>(1000m) }, CancellationToken.None);

        Assert.Equal("1000.00", fits.CostAllocation);
    }

    [Fact]
    public async Task RetireComponent_RefusesARetiredOrMissingComponent()
    {
        var rig = new Rig();
        var asset = rig.AddAsset();
        var retire = new RetireComponentCommandHandler(rig.Assets, rig.Components, rig.Clock.Object, rig.UnitOfWork.Object, Mapper);
        var component = new AssetComponent { ParentAssetId = asset.Id, ComponentCode = "OLD", Name = "Old", Status = "detached" };
        await rig.Components.AddAsync(component);
        var active = new AssetComponent { ParentAssetId = asset.Id, ComponentCode = "NEW", Name = "New", Status = "active" };
        await rig.Components.AddAsync(active);

        var already = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => retire.Handle(new RetireComponentCommand { Id = asset.Id, ComponentId = component.Id }, CancellationToken.None));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => retire.Handle(new RetireComponentCommand { Id = asset.Id, ComponentId = Guid.NewGuid() }, CancellationToken.None));
        var noAsset = await Assert.ThrowsAsync<EntityNotFoundException>(() => retire.Handle(new RetireComponentCommand { Id = Guid.NewGuid(), ComponentId = active.Id }, CancellationToken.None));
        var replaced = await retire.Handle(new RetireComponentCommand { Id = asset.Id, ComponentId = active.Id }, CancellationToken.None);

        Assert.Equal("asset_management_component_not_active", already.Code);
        Assert.Equal("asset_management_component_not_found", missing.Code);
        Assert.Equal("asset_management_asset_not_found", noAsset.Code);
        Assert.Equal("replaced", replaced.Status);
        await Assert.ThrowsAsync<ArgumentNullException>(() => retire.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Custody_ReturnsThePreviousCustodian_AndTheAssetTakesTheNewOne()
    {
        var rig = new Rig();
        var asset = rig.AddAsset();
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        var handler = new AssignCustodianCommandHandler(rig.Assets, rig.Keeper, rig.UnitOfWork.Object, Mapper);

        var one = await handler.Handle(new AssignCustodianCommand { Id = asset.Id, CustodianUserId = new Optional<Guid?>(first), Department = new Optional<string?>("Workshop") }, CancellationToken.None);
        var two = await handler.Handle(new AssignCustodianCommand { Id = asset.Id, CustodianUserId = new Optional<Guid?>(second) }, CancellationToken.None);

        Assert.Equal(("active", "Workshop", first, Actor, "good"), (one.Status, one.Department, one.CustodianUserId, one.AssignedByUserId, one.ConditionOnCheckout));
        Assert.Equal(("active", second), (two.Status, two.CustodianUserId));
        var rows = rig.Custodians.Items;
        Assert.Equal("returned", rows.Single(c => c.CustodianUserId == first).Status);
        Assert.Equal(Now, rows.Single(c => c.CustodianUserId == first).ReturnedAt);
        Assert.Equal(second, asset.CustodianUserId);
        Assert.Contains(asset, rig.Assets.Updated);
    }

    [Fact]
    public async Task Custody_RefusesAMissingOrClosedAsset_AndAKeeperWithoutAnAsset()
    {
        var rig = new Rig();
        var closed = rig.AddAsset(status: AssetStatuses.Sold);
        var handler = new AssignCustodianCommandHandler(rig.Assets, rig.Keeper, rig.UnitOfWork.Object, Mapper);
        var command = new AssignCustodianCommand { CustodianUserId = new Optional<Guid?>(Guid.NewGuid()) };

        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(command with { Id = Guid.NewGuid() }, CancellationToken.None));
        var shut = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(command with { Id = closed.Id }, CancellationToken.None));

        Assert.Equal("asset_management_asset_not_found", missing.Code);
        Assert.Equal("asset_management_asset_closed", shut.Code);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => rig.Keeper.AssignAsync(null!, Guid.NewGuid(), department: null, persistAsset: false, CancellationToken.None));
    }

    [Fact]
    public async Task Keeper_LeavesTheAssetAlone_WhenTheCallerSavesIt()
    {
        var rig = new Rig();
        var asset = rig.AddAsset();
        var user = Guid.NewGuid();

        var custody = await rig.Keeper.AssignAsync(asset, user, department: null, persistAsset: false, CancellationToken.None);

        Assert.Equal(user, asset.CustodianUserId);
        Assert.Equal(user, custody.CustodianUserId);
        Assert.Empty(rig.Assets.Updated);
    }

    [Fact]
    public async Task Assignments_ReturnThePreviousOne_AndDefaultTheLocationAndDates()
    {
        var rig = new Rig();
        var location = Guid.NewGuid();
        var asset = rig.AddAsset(location: location);
        var handler = new AssignAssetCommandHandler(rig.Assets, rig.Assignments, rig.User.Object, rig.Clock.Object, rig.UnitOfWork.Object, Mapper);
        var other = Guid.NewGuid();

        var first = await handler.Handle(new AssignAssetCommand { Id = asset.Id, AssigneeType = new Optional<string?>("employee"), AssigneeName = new Optional<string?>("Anna") }, CancellationToken.None);
        var second = await handler.Handle(new AssignAssetCommand { Id = asset.Id, AssigneeType = new Optional<string?>("project"), AssigneeName = new Optional<string?>("Bridge"), AssigneeId = new Optional<Guid?>(other), DepartmentId = new Optional<Guid?>(other), ProjectId = new Optional<Guid?>(other), LocationId = new Optional<Guid?>(other), AssignedAt = new Optional<DateOnly?>(new DateOnly(2027, 4, 1)), ExpectedReturnAt = new Optional<DateOnly?>(new DateOnly(2027, 5, 1)), Notes = new Optional<string?>("Site work") }, CancellationToken.None);

        Assert.Matches("^ASN-20270304-[A-Z0-9]{6}$", first.AssignmentNumber);
        Assert.Equal((location, new DateOnly(2027, 3, 4), "active"), (first.LocationId, first.AssignedAt, first.Status));
        Assert.Equal(("project", other, other, other, other, new DateOnly(2027, 5, 1), "Site work"), (second.AssigneeType, second.AssigneeId, second.DepartmentId, second.ProjectId, second.LocationId, second.ExpectedReturnAt, second.Notes));
        var stored = rig.Assignments.Items.Single(a => a.Id == first.Id);
        Assert.Equal(("returned", new DateOnly(2027, 3, 4), "good", Actor), (stored.Status, stored.ReturnedAt, stored.ConditionOnAssignment, stored.AssignedBy));
    }

    [Fact]
    public async Task Assignments_RefuseAMissingOrClosedAsset()
    {
        var rig = new Rig();
        var closed = rig.AddAsset(status: AssetStatuses.Retired);
        var handler = new AssignAssetCommandHandler(rig.Assets, rig.Assignments, rig.User.Object, rig.Clock.Object, rig.UnitOfWork.Object, Mapper);
        var command = new AssignAssetCommand { AssigneeName = new Optional<string?>("Anna") };

        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(command with { Id = Guid.NewGuid() }, CancellationToken.None));
        await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(command with { Id = closed.Id }, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Allocations_AttributeTheCost_AndMoveTheAssetToTheProject()
    {
        var rig = new Rig();
        var asset = rig.AddAsset();
        var project = Guid.NewGuid();
        var handler = new AllocateAssetToProjectCommandHandler(rig.Assets, rig.Allocations, rig.User.Object, rig.Clock.Object, rig.UnitOfWork.Object, Mapper);

        var priced = await handler.Handle(new AllocateAssetToProjectCommand { Id = asset.Id, ProjectId = new Optional<Guid?>(project), AllocatedFrom = new Optional<DateOnly?>(new DateOnly(2027, 2, 1)), AllocatedTo = new Optional<DateOnly?>(new DateOnly(2027, 2, 28)), HourlyRate = new Optional<decimal?>(12.5m), DailyRate = new Optional<decimal?>(80m), UtilizedHours = new Optional<decimal?>(10m), UtilizedDays = new Optional<decimal?>(2m), Notes = new Optional<string?>("Crane") }, CancellationToken.None);
        var bare = await handler.Handle(new AllocateAssetToProjectCommand { Id = asset.Id, ProjectId = new Optional<Guid?>(project) }, CancellationToken.None);

        Assert.Equal(("12.50", "80.00", "10.00", "2.00", "285.00", "active", "Crane"), (priced.HourlyRate, priced.DailyRate, priced.UtilizedHours, priced.UtilizedDays, priced.AttributedCost, priced.Status, priced.Notes));
        Assert.Equal((new DateOnly(2027, 2, 28), project), (priced.AllocatedTo, priced.ProjectId));
        Assert.Equal(("0.00", new DateOnly(2027, 3, 4)), (bare.AttributedCost, bare.AllocatedFrom));
        Assert.Equal(project, asset.ProjectId);
        Assert.Equal(Actor, rig.Allocations.Items[0].AllocatedByUserId);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new AllocateAssetToProjectCommand { Id = Guid.NewGuid(), ProjectId = new Optional<Guid?>(project) }, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task MeterReadings_AreRecordedInOrder_AndNeverGoBackwards()
    {
        var rig = new Rig();
        var asset = rig.AddAsset();
        var handler = new RecordMeterReadingCommandHandler(rig.Assets, rig.Readings, rig.User.Object, rig.Clock.Object, rig.UnitOfWork.Object, Mapper);
        RecordMeterReadingCommand Reading(string meter, decimal value) => new() { Id = asset.Id, MeterCode = new Optional<string?>(meter), ReadingValue = new Optional<decimal?>(value) };

        var first = await handler.Handle(Reading("hours", 100m) with { Notes = new Optional<string?>("Start"), ReadAt = new Optional<DateTime?>(new DateTime(2027, 3, 1, 8, 0, 0, DateTimeKind.Utc)) }, CancellationToken.None);
        var same = await handler.Handle(Reading("hours", 100m), CancellationToken.None);
        var other = await handler.Handle(Reading("km", 5m), CancellationToken.None);
        var lower = await Assert.ThrowsAsync<FieldRuleViolationException>(() => handler.Handle(Reading("hours", 99.99m), CancellationToken.None));

        Assert.Equal(("100.00", "manual", Actor, "Start", new DateTime(2027, 3, 1, 8, 0, 0, DateTimeKind.Utc)), (first.ReadingValue, first.Source, first.RecordedByUserId, first.Notes, first.ReadAt));
        Assert.Equal(Now, same.ReadAt);
        Assert.Equal("5.00", other.ReadingValue);
        Assert.Equal(("asset_management_meter_reading_below_previous", "reading_value"), (lower.Code, lower.Field));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(Reading("hours", 1m) with { Id = Guid.NewGuid() }, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task MeterReadings_AreListedOfAnAssetAndAMeter()
    {
        var rig = new Rig();
        var asset = rig.AddAsset();
        var grid = new Mock<IGridQuery>();
        IQueryable<AssetMeterReading>? seen = null;
        _ = grid.Setup(g => g.ExecuteAsync(It.IsAny<IQueryable<AssetMeterReading>>(), It.IsAny<GridColumnMap<AssetMeterReading>>(), It.IsAny<GridRequest>(), It.IsAny<Func<IQueryable<AssetMeterReading>, IQueryable<AssetMeterReading>>>(), It.IsAny<CancellationToken>()))
            .Callback((IQueryable<AssetMeterReading> source, GridColumnMap<AssetMeterReading> _, GridRequest _, Func<IQueryable<AssetMeterReading>, IQueryable<AssetMeterReading>> _, CancellationToken _) => seen = source)
            .ReturnsAsync(() => GridResult.FromPage(new GridPagedResult<AssetMeterReading>([.. seen!], seen.Count(), 1, 25)));
        var handler = new ListMeterReadingsQueryHandler(rig.Assets, rig.Readings, grid.Object, Mapper);
        await rig.Readings.AddAsync(new AssetMeterReading { AssetId = asset.Id, MeterCode = "hours", ReadingValue = 5m, ReadAt = Now });
        await rig.Readings.AddAsync(new AssetMeterReading { AssetId = asset.Id, MeterCode = "km", ReadingValue = 9m, ReadAt = Now.AddDays(1) });
        await rig.Readings.AddAsync(new AssetMeterReading { AssetId = Guid.NewGuid(), MeterCode = "hours", ReadingValue = 1m, ReadAt = Now });

        var all = await handler.Handle(new ListMeterReadingsQuery(asset.Id, null, new GridRequest()), CancellationToken.None);
        var hours = await handler.Handle(new ListMeterReadingsQuery(asset.Id, "hours", new GridRequest()), CancellationToken.None);

        Assert.Equal(["km", "hours"], all.Page!.Items.Select(r => r.MeterCode));
        Assert.Equal(["hours"], hours.Page!.Items.Select(r => r.MeterCode));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ListMeterReadingsQuery(Guid.NewGuid(), null, new GridRequest()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task MeterReadings_ReturnTheDistinctValues_WhenAColumnIsAsked()
    {
        var rig = new Rig();
        var asset = rig.AddAsset();
        var grid = new Mock<IGridQuery>();
        _ = grid.Setup(g => g.ExecuteAsync(It.IsAny<IQueryable<AssetMeterReading>>(), It.IsAny<GridColumnMap<AssetMeterReading>>(), It.IsAny<GridRequest>(), It.IsAny<Func<IQueryable<AssetMeterReading>, IQueryable<AssetMeterReading>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(GridResult.FromValues<AssetMeterReading>(new GridValuesResult("meter_code", [], Truncated: false)));

        var result = await new ListMeterReadingsQueryHandler(rig.Assets, rig.Readings, grid.Object, Mapper).Handle(new ListMeterReadingsQuery(asset.Id, " ", new GridRequest()), CancellationToken.None);

        Assert.True(result.IsValues);
    }

    [Fact]
    public async Task MaintenanceSummary_IsEmpty_WithoutWorkOrders()
    {
        var rig = new Rig();
        var asset = rig.AddAsset();
        var handler = new GetMaintenanceSummaryQueryHandler(rig.Assets, new InMemoryRepository<MaintenanceWorkOrder>());

        var summary = await handler.Handle(new GetMaintenanceSummaryQuery(asset.Id), CancellationToken.None);

        Assert.Equal((asset.Id, 0, 0, 0, "0.00", "0.00", "0.00", "0.00", "0.00", "0.00", null, null, null), (summary.AssetId, summary.WorkOrdersTotal, summary.WorkOrdersOpen, summary.WorkOrdersCompleted, summary.LaborCost, summary.PartsCost, summary.ExternalServiceCost, summary.TotalCost, summary.CapitalizedCost, summary.DowntimeHours, summary.LastCompletedAt, summary.MeanDaysBetweenFailures, summary.MeanTimeToRepairHours));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetMaintenanceSummaryQuery(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    private sealed class Rig
    {
        public Rig()
        {
            Clock = new Mock<IDateTimeProvider>();
            _ = Clock.SetupGet(c => c.UtcNow).Returns(Now);
            User = new Mock<ICurrentUserService>();
            _ = User.SetupGet(u => u.UserId).Returns(Actor);
            Keeper = new AssetCustodyKeeper(Custodians, Assets, User.Object, Clock.Object);
        }

        public InMemoryRepository<ManagedAsset> Assets { get; } = new();

        public InMemoryRepository<AssetComponent> Components { get; } = new();

        public InMemoryRepository<AssetCustodian> Custodians { get; } = new();

        public InMemoryRepository<AssetAssignment> Assignments { get; } = new();

        public InMemoryRepository<ProjectAssetAllocation> Allocations { get; } = new();

        public InMemoryRepository<AssetMeterReading> Readings { get; } = new();

        public Mock<IUnitOfWork> UnitOfWork { get; } = new();

        public Mock<IDateTimeProvider> Clock { get; }

        public Mock<ICurrentUserService> User { get; }

        public AssetCustodyKeeper Keeper { get; }

        public ManagedAsset AddAsset(string status = AssetStatuses.Capitalized, decimal capitalizedCost = 1000m, Guid? location = null)
        {
            var asset = new ManagedAsset
            {
                AssetNumber = "AST-2027-00001",
                Name = "Lathe",
                Status = status,
                Condition = "good",
                AcquisitionCost = 1000m,
                CapitalizedCost = capitalizedCost,
                UsefulLifeMonths = 60,
                LocationId = location,
            };
            Assets.Items.Add(asset);
            return asset;
        }
    }
}
