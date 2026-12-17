// <copyright file="PpeAssetTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;

namespace FatturaFacile.UnitTests.Domain.AdventureParks;

public sealed class PpeAssetTests
{
    private static readonly DateOnly Day = new(2026, 6, 15);

    public static PpeAsset Asset(DateOnly? lifespan = null, string status = PpeStatuses.Available, DateOnly? inspectionDue = null) =>
        new("AD-1", PpeCategories.Harness, lifespan ?? new DateOnly(2030, 12, 31)) { Status = status, NextInspectionDueDate = inspectionDue };

    [Fact]
    public void Constructor_RejectsABlankSerialCodeOrCategory()
    {
        Assert.Throws<ArgumentException>(() => new PpeAsset(" ", PpeCategories.Harness, Day));
        Assert.Throws<ArgumentException>(() => new PpeAsset("AD-1", " ", Day));
    }

    [Fact]
    public void ANewItemIsAvailableAndOfNoParticularSize()
    {
        var asset = new PpeAsset("AD-1", PpeCategories.Helmet, Day);

        Assert.Equal(PpeStatuses.Available, asset.Status);
        Assert.Equal(PpeSizes.Universal, asset.Size);
        Assert.Equal(0, asset.RentalCycleCount);
        Assert.Equal(0m, asset.CumulativeUsageHours);
        Assert.Null(asset.TenantId);
        asset.AssignTenant(Guid.Empty);
        Assert.Equal(Guid.Empty, asset.TenantId);
    }

    [Theory]
    [InlineData(14, true)]
    [InlineData(15, false)]
    [InlineData(16, false)]
    public void TheLifespanRunsOutTheDayAfterItsLastDay(int lastDay, bool expectedExpired)
    {
        var asset = Asset(new DateOnly(2026, 6, lastDay));

        Assert.Equal(expectedExpired, asset.IsLifespanExpiredOn(Day));
    }

    [Fact]
    public void IsLifespanExpiredOn_ComparesWithTheLastDay()
    {
        var asset = Asset(new DateOnly(2026, 6, 14));

        Assert.True(asset.IsLifespanExpiredOn(Day));
        Assert.False(asset.IsLifespanExpiredOn(new DateOnly(2026, 6, 14)));
        Assert.False(asset.IsLifespanExpiredOn(new DateOnly(2026, 6, 13)));
    }

    [Fact]
    public void IsInspectionOverdueOn_NeedsADueDateAndComparesWithIt()
    {
        Assert.False(Asset().IsInspectionOverdueOn(Day));
        Assert.True(Asset(inspectionDue: new DateOnly(2026, 6, 14)).IsInspectionOverdueOn(Day));
        Assert.False(Asset(inspectionDue: Day).IsInspectionOverdueOn(Day));
    }

    [Fact]
    public void BlockedReason_ReportsTheLifespanBeforeTheInspectionBeforeTheStatus()
    {
        var everything = Asset(new DateOnly(2026, 6, 1), PpeStatuses.MaintenanceRequired, new DateOnly(2026, 6, 2));
        var inspectionAndStatus = Asset(status: PpeStatuses.MaintenanceRequired, inspectionDue: new DateOnly(2026, 6, 2));
        var statusOnly = Asset(status: PpeStatuses.InUse);

        Assert.Equal(PpeBlockReasons.LifespanExpired, everything.BlockedReason(Day));
        Assert.Equal(PpeBlockReasons.InspectionOverdue, inspectionAndStatus.BlockedReason(Day));
        Assert.Equal(PpeBlockReasons.Status, statusOnly.BlockedReason(Day));
        Assert.Null(Asset().BlockedReason(Day));
    }

    [Theory]
    [InlineData(PpeStatuses.Available, true)]
    [InlineData(PpeStatuses.InUse, true)]
    [InlineData(PpeStatuses.MaintenanceRequired, false)]
    [InlineData(PpeStatuses.ExpiredBlocked, false)]
    [InlineData(PpeStatuses.Decommissioned, false)]
    public void SyncStatus_BlocksOnlyAvailableOrRentedItemsWhoseLifeRanOut(string status, bool changes)
    {
        var asset = Asset(new DateOnly(2026, 6, 1), status);

        Assert.Equal(changes, asset.SyncStatus(Day));
        Assert.Equal(changes ? PpeStatuses.ExpiredBlocked : status, asset.Status);
    }

    [Fact]
    public void SyncStatus_AlsoBlocksAnOverdueInspection_AndLeavesAGoodItemAlone()
    {
        var late = Asset(inspectionDue: new DateOnly(2026, 6, 1));
        var fine = Asset(inspectionDue: new DateOnly(2026, 7, 1));

        Assert.True(late.SyncStatus(Day));
        Assert.Equal(PpeStatuses.ExpiredBlocked, late.Status);
        Assert.False(fine.SyncStatus(Day));
        Assert.Equal(PpeStatuses.Available, fine.Status);
    }

    [Fact]
    public void AFailedInspectionSendsTheItemToMaintenance_ExceptADecommissionedOne()
    {
        var asset = Asset();
        var retired = Asset(status: PpeStatuses.Decommissioned);

        asset.ApplyInspection(InspectionTypes.DailyVisual, InspectionOutcomes.Fail, Day, nextDue: null);
        retired.ApplyInspection(InspectionTypes.Incident, InspectionOutcomes.Fail, Day, nextDue: null);

        Assert.Equal(PpeStatuses.MaintenanceRequired, asset.Status);
        Assert.Equal(Day, asset.LastInspectionDate);
        Assert.Equal(PpeStatuses.Decommissioned, retired.Status);
        Assert.Equal(Day, retired.LastInspectionDate);
    }

    [Fact]
    public void APassedDailyOrIncidentInspectionOnlyRecordsTheDay()
    {
        var asset = Asset(status: PpeStatuses.MaintenanceRequired, inspectionDue: new DateOnly(2026, 7, 1));

        asset.ApplyInspection(InspectionTypes.DailyVisual, InspectionOutcomes.Pass, Day, new DateOnly(2027, 1, 1));
        asset.ApplyInspection(InspectionTypes.Incident, InspectionOutcomes.Pass, Day, nextDue: null);

        Assert.Equal(PpeStatuses.MaintenanceRequired, asset.Status);
        Assert.Equal(new DateOnly(2026, 7, 1), asset.NextInspectionDueDate);
        Assert.Equal(Day, asset.LastInspectionDate);
    }

    [Fact]
    public void APassedAnnualInspectionMovesTheDueDateAYearAheadOrToTheStatedDay()
    {
        var yearAhead = Asset();
        var stated = Asset();

        yearAhead.ApplyInspection(InspectionTypes.AnnualEn365, InspectionOutcomes.Pass, Day, nextDue: null);
        stated.ApplyInspection(InspectionTypes.AnnualEn365, InspectionOutcomes.Pass, Day, new DateOnly(2026, 12, 31));

        Assert.Equal(new DateOnly(2027, 6, 15), yearAhead.NextInspectionDueDate);
        Assert.Equal(new DateOnly(2026, 12, 31), stated.NextInspectionDueDate);
        Assert.Equal(PpeStatuses.Available, yearAhead.Status);
    }

    [Theory]
    [InlineData(PpeStatuses.MaintenanceRequired, 2030, PpeStatuses.Available)]
    [InlineData(PpeStatuses.ExpiredBlocked, 2030, PpeStatuses.Available)]
    [InlineData(PpeStatuses.ExpiredBlocked, 2020, PpeStatuses.ExpiredBlocked)]
    [InlineData(PpeStatuses.MaintenanceRequired, 2020, PpeStatuses.ExpiredBlocked)]
    [InlineData(PpeStatuses.Decommissioned, 2030, PpeStatuses.Decommissioned)]
    [InlineData(PpeStatuses.InUse, 2030, PpeStatuses.InUse)]
    public void APassedAnnualInspectionUnlocksAnItemOnlyWhileItsLifespanLasts(string status, int lifespanYear, string expected)
    {
        var asset = Asset(new DateOnly(lifespanYear, 1, 1), status);

        asset.ApplyInspection(InspectionTypes.AnnualEn365, InspectionOutcomes.Pass, Day, nextDue: null);

        Assert.Equal(expected, asset.Status);
    }

    [Fact]
    public void LifespanRemainingDays_IsNegativeAfterTheEnd()
    {
        var asset = Asset(new DateOnly(2026, 6, 20));

        Assert.Equal(5, asset.LifespanRemainingDays(Day));
        Assert.Equal(0, asset.LifespanRemainingDays(new DateOnly(2026, 6, 20)));
        Assert.Equal(-2, asset.LifespanRemainingDays(new DateOnly(2026, 6, 22)));
    }

    [Fact]
    public void LifespanPercentUsed_IsZeroWithoutAStartAndHundredWhenTheLifespanBeganAfterItsEnd()
    {
        var withoutStart = Asset();
        var inverted = Asset(new DateOnly(2026, 1, 1));
        inverted.PurchaseDate = new DateOnly(2026, 1, 1);

        Assert.Equal(0m, withoutStart.LifespanPercentUsed(Day));
        Assert.Equal(100m, inverted.LifespanPercentUsed(Day));
    }

    [Fact]
    public void LifespanPercentUsed_RunsFromTheFirstUseOrThePurchaseToTheLimit()
    {
        var purchased = Asset(new DateOnly(2026, 1, 4));
        purchased.PurchaseDate = new DateOnly(2026, 1, 1);
        var used = Asset(new DateOnly(2026, 1, 11));
        used.PurchaseDate = new DateOnly(2025, 1, 1);
        used.FirstUseDate = new DateOnly(2026, 1, 1);

        Assert.Equal(33.3m, purchased.LifespanPercentUsed(new DateOnly(2026, 1, 2)));
        Assert.Equal(30m, used.LifespanPercentUsed(new DateOnly(2026, 1, 4)));
        Assert.Equal(0m, used.LifespanPercentUsed(new DateOnly(2025, 12, 1)));
        Assert.Equal(100m, used.LifespanPercentUsed(new DateOnly(2026, 3, 1)));
    }
}
