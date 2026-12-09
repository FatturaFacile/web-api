// <copyright file="PpeCommandTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Application.AdventureParks.Ppe;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AdventureParks;

public sealed class PpeCommandTests
{
    public static CreatePpeCommand NewItem(string serial = "HEL-1") => new()
    {
        SerialCode = new Optional<string?>(serial),
        Category = new Optional<string?>(PpeCategories.Helmet),
        ManufacturerMaxLifespanDate = new Optional<DateOnly?>(new DateOnly(2030, 1, 1)),
    };

    public static CreatePpeCommandHandler Creator(AdventureParksHarness harness) =>
        new(harness.Assets, harness.Registrar, harness.Clock.Object, harness.UnitOfWork.Object);

    public static UpdatePpeCommandHandler Updater(AdventureParksHarness harness) =>
        new(harness.Lookup, harness.Registrar, harness.Clock.Object, harness.UnitOfWork.Object);

    [Fact]
    public async Task Create_RegistersAnAvailableItemOfNoParticularSizeAndSavesOnce()
    {
        var harness = new AdventureParksHarness();
        var command = NewItem() with
        {
            Brand = new Optional<string?>("Petzl"),
            Model = new Optional<string?>("Pro"),
            BatchNumber = new Optional<string?>("LOT-1"),
            PurchaseDate = new Optional<DateOnly?>(new DateOnly(2026, 1, 10)),
            FirstUseDate = new Optional<DateOnly?>(new DateOnly(2026, 2, 1)),
            LastInspectionDate = new Optional<DateOnly?>(new DateOnly(2026, 3, 1)),
            NextInspectionDueDate = new Optional<DateOnly?>(new DateOnly(2027, 3, 1)),
            MinHeightCm = new Optional<int?>(100),
            MaxHeightCm = new Optional<int?>(200),
            MinWeightKg = new Optional<int?>(30),
            MaxWeightKg = new Optional<int?>(120),
            RentalCycleCount = new Optional<int?>(4),
            CumulativeUsageHours = new Optional<decimal?>(1.255m),
            Notes = new Optional<string?>("n"),
        };

        var dto = await Creator(harness).Handle(command, default);

        var stored = Assert.Single(harness.Assets.Added);
        Assert.Equal(1, harness.Saves);
        Assert.Equal(stored.Id, dto.Id);
        Assert.Equal(("HEL-1", PpeCategories.Helmet, PpeSizes.Universal, PpeStatuses.Available), (dto.SerialCode, dto.Category, dto.Size, dto.Status));
        Assert.Equal(("Petzl", "Pro", "LOT-1"), (dto.Brand, dto.Model, dto.BatchNumber));
        Assert.Equal((100, 200, 30, 120), (dto.MinHeightCm, dto.MaxHeightCm, dto.MinWeightKg, dto.MaxWeightKg));
        Assert.Equal((4, 1.26m), (dto.RentalCycleCount, dto.CumulativeUsageHours));
        Assert.Equal(new DateOnly(2026, 3, 1), dto.LastInspectionDate);
        Assert.Equal(new DateOnly(2027, 3, 1), dto.NextInspectionDueDate);
        Assert.Equal(new DateOnly(2026, 1, 10), dto.PurchaseDate);
        Assert.Equal(new DateOnly(2026, 2, 1), dto.FirstUseDate);
        Assert.Equal("n", stored.Notes);
        Assert.True(dto.IsAssignable);
        Assert.Null(dto.BlockedReason);
    }

    [Fact]
    public async Task Create_TakesTheSizeAndStatusThatWereSent_AndBlocksAnItemPastItsLife()
    {
        var harness = new AdventureParksHarness();
        var sized = NewItem("S-1") with { Size = new Optional<string?>(PpeSizes.Xl), Status = new Optional<string?>(PpeStatuses.InUse) };
        var expired = NewItem("S-2") with { ManufacturerMaxLifespanDate = new Optional<DateOnly?>(new DateOnly(2026, 6, 14)) };
        var late = NewItem("S-3") with { NextInspectionDueDate = new Optional<DateOnly?>(new DateOnly(2026, 6, 14)) };

        var first = await Creator(harness).Handle(sized, default);
        var second = await Creator(harness).Handle(expired, default);
        var third = await Creator(harness).Handle(late, default);

        Assert.Equal((PpeSizes.Xl, PpeStatuses.InUse), (first.Size, first.Status));
        Assert.Equal((PpeStatuses.ExpiredBlocked, PpeBlockReasons.LifespanExpired), (second.Status, second.BlockedReason));
        Assert.Equal((PpeStatuses.ExpiredBlocked, PpeBlockReasons.InspectionOverdue), (third.Status, third.BlockedReason));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Creator(harness).Handle(null!, default));
    }

    [Fact]
    public async Task Create_RefusesASerialCodeThatIsTaken()
    {
        var harness = new AdventureParksHarness();
        _ = harness.AddAsset("HEL-1");

        var problem = await Assert.ThrowsAsync<FieldRuleViolationException>(() => Creator(harness).Handle(NewItem(), default));

        Assert.Equal(AdventureParksErrors.SerialTaken, problem.Code);
        Assert.Equal("serial_code", problem.Field);
        Assert.Empty(harness.Assets.Added);
        Assert.Equal(0, harness.Saves);
    }

    [Theory]
    [InlineData(150, 140, null, null, "max_height_cm")]
    [InlineData(null, null, 80, 70, "max_weight_kg")]
    public async Task Create_RefusesAMaximumBelowItsMinimum(int? minHeight, int? maxHeight, int? minWeight, int? maxWeight, string field)
    {
        var harness = new AdventureParksHarness();
        var command = NewItem() with
        {
            MinHeightCm = new Optional<int?>(minHeight),
            MaxHeightCm = new Optional<int?>(maxHeight),
            MinWeightKg = new Optional<int?>(minWeight),
            MaxWeightKg = new Optional<int?>(maxWeight),
        };

        var problem = await Assert.ThrowsAsync<FieldRuleViolationException>(() => Creator(harness).Handle(command, default));

        Assert.Equal(AdventureParksErrors.RangeInvalid, problem.Code);
        Assert.Equal(field, problem.Field);
    }

    [Fact]
    public async Task Update_ChangesWhatWasSent_ClearsWhatWasSentEmpty_AndKeepsTheRest()
    {
        var harness = new AdventureParksHarness();
        var asset = harness.AddAsset("AD-1", configure: a =>
        {
            a.Brand = "Petzl";
            a.MinHeightCm = 100;
            a.Size = PpeSizes.Adult;
            a.RentalCycleCount = 3;
            a.CumulativeUsageHours = 2m;
            a.Notes = "keep";
        });
        var command = new UpdatePpeCommand
        {
            Id = asset.Id,
            Brand = new Optional<string?>(value: null),
            MinHeightCm = new Optional<int?>(value: null),
            Size = new Optional<string?>(value: null),
            Status = new Optional<string?>(PpeStatuses.MaintenanceRequired),
            RentalCycleCount = new Optional<int?>(5),
            CumulativeUsageHours = new Optional<decimal?>(value: null),
            Category = new Optional<string?>(PpeCategories.Carabiner),
        };

        var dto = await Updater(harness).Handle(command, default);

        Assert.Equal(1, harness.Saves);
        Assert.Null(dto.Brand);
        Assert.Null(dto.MinHeightCm);
        Assert.Equal(PpeSizes.Adult, dto.Size);
        Assert.Equal(PpeStatuses.MaintenanceRequired, dto.Status);
        Assert.Equal(5, dto.RentalCycleCount);
        Assert.Equal(2m, dto.CumulativeUsageHours);
        Assert.Equal(PpeCategories.Carabiner, dto.Category);
        Assert.Equal("keep", asset.Notes);
        Assert.Equal("AD-1", asset.SerialCode);
    }

    [Fact]
    public async Task Update_ChecksTheSerialCodeAgainstTheOtherItems()
    {
        var harness = new AdventureParksHarness();
        var mine = harness.AddAsset("MINE-1");
        _ = harness.AddAsset("TAKEN-1");
        var handler = Updater(harness);

        var same = await handler.Handle(new UpdatePpeCommand { Id = mine.Id, SerialCode = new Optional<string?>("MINE-1") }, default);
        var problem = await Assert.ThrowsAsync<FieldRuleViolationException>(
            () => handler.Handle(new UpdatePpeCommand { Id = mine.Id, SerialCode = new Optional<string?>("TAKEN-1") }, default));
        var renamed = await handler.Handle(new UpdatePpeCommand { Id = mine.Id, SerialCode = new Optional<string?>("MINE-2") }, default);

        Assert.Equal("MINE-1", same.SerialCode);
        Assert.Equal(AdventureParksErrors.SerialTaken, problem.Code);
        Assert.Equal("MINE-2", renamed.SerialCode);
        Assert.Equal("MINE-2", mine.SerialCode);
    }

    [Fact]
    public async Task Update_ComparesAMaximumWithTheStoredMinimum_AndBlocksAnItemWhoseLifeWasShortened()
    {
        var harness = new AdventureParksHarness();
        var asset = harness.AddAsset("AD-1", configure: a => a.MinWeightKg = 50);
        var handler = Updater(harness);

        var problem = await Assert.ThrowsAsync<FieldRuleViolationException>(
            () => handler.Handle(new UpdatePpeCommand { Id = asset.Id, MaxWeightKg = new Optional<int?>(40) }, default));
        var heights = await Assert.ThrowsAsync<FieldRuleViolationException>(
            () => handler.Handle(new UpdatePpeCommand { Id = asset.Id, MinHeightCm = new Optional<int?>(180), MaxHeightCm = new Optional<int?>(170) }, default));
        var shortened = await handler.Handle(new UpdatePpeCommand { Id = asset.Id, ManufacturerMaxLifespanDate = new Optional<DateOnly?>(new DateOnly(2026, 6, 1)) }, default);

        Assert.Equal("max_weight_kg", problem.Field);
        Assert.Equal("max_height_cm", heights.Field);
        Assert.Equal((PpeStatuses.ExpiredBlocked, PpeBlockReasons.LifespanExpired), (shortened.Status, shortened.BlockedReason));
    }

    [Fact]
    public async Task Update_RefusesAnUnknownItem()
    {
        var harness = new AdventureParksHarness();

        var problem = await Assert.ThrowsAsync<EntityNotFoundException>(() => Updater(harness).Handle(new UpdatePpeCommand { Id = Guid.CreateVersion7() }, default));

        Assert.Equal(AdventureParksErrors.PpeNotFound, problem.Code);
        await Assert.ThrowsAsync<ArgumentNullException>(() => Updater(harness).Handle(null!, default));
    }

    [Fact]
    public async Task Delete_RemovesAFreeItem()
    {
        var harness = new AdventureParksHarness();
        var asset = harness.AddAsset("AD-1");
        var handler = new DeletePpeCommandHandler(harness.Lookup, harness.Assets, harness.PpeUsage.Object, harness.UnitOfWork.Object);

        var done = await handler.Handle(new DeletePpeCommand(asset.Id), default);

        Assert.True(done);
        Assert.Empty(harness.Assets.Items);
        Assert.Equal(1, harness.Saves);
    }

    [Fact]
    public async Task Delete_RefusesAnItemThatIsRentedOrOutOnATicket()
    {
        var harness = new AdventureParksHarness();
        var rented = harness.AddAsset("RENTED-1", configure: a => a.Status = PpeStatuses.InUse);
        var out_ = harness.AddAsset("OUT-1");
        harness.PpeUsage.Setup(u => u.IsOutAsync(out_.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var handler = new DeletePpeCommandHandler(harness.Lookup, harness.Assets, harness.PpeUsage.Object, harness.UnitOfWork.Object);

        var first = await Assert.ThrowsAsync<AdventureParksRuleException>(() => handler.Handle(new DeletePpeCommand(rented.Id), default));
        var second = await Assert.ThrowsAsync<AdventureParksRuleException>(() => handler.Handle(new DeletePpeCommand(out_.Id), default));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeletePpeCommand(Guid.CreateVersion7()), default));

        Assert.Equal(AdventureParksErrors.PpeInUse, first.Code);
        Assert.Equal("RENTED-1", first.Parameters["serial_code"]);
        Assert.Equal("OUT-1", second.Parameters["serial_code"]);
        Assert.Equal(AdventureParksErrors.PpeNotFound, missing.Code);
        Assert.Equal(2, harness.Assets.Items.Count);
        Assert.Equal(0, harness.Saves);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task TheDefaultUsageCheckerKnowsNothingIsOut()
    {
        Assert.False(await new NoPpeAssignmentUsageChecker().IsOutAsync(Guid.CreateVersion7(), default));
        await Task.CompletedTask;
    }

    [Fact]
    public async Task Inspection_IsRecordedAndAppliedToTheItem()
    {
        var harness = new AdventureParksHarness();
        var asset = harness.AddAsset("AD-1", configure: a => a.Status = PpeStatuses.MaintenanceRequired);
        var handler = new RecordPpeInspectionCommandHandler(harness.Lookup, harness.Inspections, harness.UnitOfWork.Object);
        var command = new RecordPpeInspectionCommand
        {
            PpeId = asset.Id,
            InspectionType = InspectionTypes.AnnualEn365,
            Outcome = InspectionOutcomes.Pass,
            InspectedOn = new DateOnly(2026, 6, 15),
            InspectorName = "Bianchi",
            InspectorLicenseNumber = "CP-1",
            Signature = "sig",
            Notes = "ok",
            Checklist = [new ChecklistItemInput("webbing_wear", Ok: true), new ChecklistItemInput("load_test", Ok: false)],
        };

        var dto = await handler.Handle(command, default);

        var log = Assert.Single(harness.Inspections.Added);
        Assert.Equal(1, harness.Saves);
        Assert.Equal(log.Id, dto.Id);
        Assert.Equal(asset.Id, dto.PpeId);
        Assert.Equal(new DateOnly(2027, 6, 15), dto.NextDueDate);
        Assert.Equal(("Bianchi", "CP-1", "sig", "ok"), (dto.InspectorName, dto.InspectorLicenseNumber, dto.Signature, dto.Notes));
        Assert.Equal([new InspectionChecklistItem("webbing_wear", true), new InspectionChecklistItem("load_test", false)], dto.Checklist);
        Assert.Equal(PpeStatuses.Available, asset.Status);
        Assert.Equal(new DateOnly(2027, 6, 15), asset.NextInspectionDueDate);
    }

    [Fact]
    public async Task Inspection_KeepsTheStatedDueDateOfAFailedOrNonAnnualOne_AndRefusesAnUnknownItem()
    {
        var harness = new AdventureParksHarness();
        var asset = harness.AddAsset("AD-1");
        var handler = new RecordPpeInspectionCommandHandler(harness.Lookup, harness.Inspections, harness.UnitOfWork.Object);

        var failed = await handler.Handle(
            new RecordPpeInspectionCommand { PpeId = asset.Id, InspectionType = InspectionTypes.Incident, Outcome = InspectionOutcomes.Fail, InspectedOn = AdventureParksHarness.Today, NextDueDate = new DateOnly(2026, 6, 30) },
            default);
        var plain = await handler.Handle(
            new RecordPpeInspectionCommand { PpeId = asset.Id, InspectionType = InspectionTypes.DailyVisual, Outcome = InspectionOutcomes.Pass, InspectedOn = AdventureParksHarness.Today },
            default);
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(
            () => handler.Handle(new RecordPpeInspectionCommand { PpeId = Guid.CreateVersion7(), InspectionType = InspectionTypes.DailyVisual, Outcome = InspectionOutcomes.Pass, InspectedOn = AdventureParksHarness.Today }, default));

        Assert.Equal(new DateOnly(2026, 6, 30), failed.NextDueDate);
        Assert.Null(plain.NextDueDate);
        Assert.Empty(plain.Checklist);
        Assert.Equal(PpeStatuses.MaintenanceRequired, asset.Status);
        Assert.Equal(AdventureParksErrors.PpeNotFound, missing.Code);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Lookup_FindsTheItemOrFails()
    {
        var harness = new AdventureParksHarness();
        var asset = harness.AddAsset("AD-1");

        Assert.Same(asset, await harness.Lookup.RequireAsync(asset.Id, default));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => harness.Lookup.RequireAsync(Guid.CreateVersion7(), default));
    }
}
