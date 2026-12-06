// <copyright file="PurchaseRequisitionLineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Requisitions;

namespace FatturaFacile.UnitTests.Domain.Buying;

public sealed class PurchaseRequisitionLineTests
{
    [Fact]
    public void Constructor_StartsUnconvertedAndOpen()
    {
        var requisition = Guid.NewGuid();

        var line = new PurchaseRequisitionLine(requisition, 1, "Chairs", 10m);

        Assert.Equal((requisition, 1, "Chairs", 10m), (line.PurchaseRequisitionId, line.LineNumber, line.Description, line.Quantity));
        Assert.Equal((RequisitionLineStatuses.Unconverted, RequisitionLineStatuses.Open, 10m), (line.ConversionStatus, line.SourcingStatus, line.RemainingConvertibleQuantity));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_RefusesAQuantityThatIsNotPositive(int quantity) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new PurchaseRequisitionLine(Guid.NewGuid(), 1, "Chairs", quantity));

    [Fact]
    public void Constructor_RefusesABlankDescription() =>
        Assert.ThrowsAny<ArgumentException>(() => new PurchaseRequisitionLine(Guid.NewGuid(), 1, " ", 1m));

    [Fact]
    public void AssignTenant_StoresTheTenant()
    {
        var tenant = Guid.NewGuid();
        var line = new PurchaseRequisitionLine(Guid.NewGuid(), 1, "Chairs", 1m);

        line.AssignTenant(tenant);

        Assert.Equal(tenant, line.TenantId);
    }

    [Fact]
    public void SetDetails_StoresTheItemAndPricing()
    {
        var (item, catalog, supplier, center, project) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var line = new PurchaseRequisitionLine(Guid.NewGuid(), 1, "Chairs", 4m);

        line.SetDetails(new RequisitionLineDetails(RequisitionLineStatuses.CatalogItem, item, catalog, supplier, "BOX", 2.5m, 10m, center, project));

        Assert.Equal((RequisitionLineStatuses.CatalogItem, item, catalog, supplier), (line.ItemType, line.CatalogItemId, line.SupplierCatalogId, line.SuggestedSupplierId));
        Assert.Equal(("BOX", 2.5m, 10m, center, project), (line.UnitOfMeasure, line.EstimatedUnitPrice, line.EstimatedLineTotal, line.CostCenterId, line.ProjectId));
    }

    [Fact]
    public void SetDetails_NullDetails_Throws() =>
        Assert.Throws<ArgumentNullException>(() => new PurchaseRequisitionLine(Guid.NewGuid(), 1, "Chairs", 1m).SetDetails(null!));

    [Fact]
    public void AddConverted_PartialThenFull_TracksTheConversionAndTheOrder()
    {
        var line = new PurchaseRequisitionLine(Guid.NewGuid(), 1, "Chairs", 10m);

        line.AddConverted(4m, ordered: true);
        var partial = (line.ConversionStatus, line.SourcingStatus, line.QuantityOrdered, line.RemainingConvertibleQuantity);
        line.AddConverted(6m, ordered: true);

        Assert.Equal((RequisitionLineStatuses.PartiallyConverted, RequisitionLineStatuses.PartiallyOrdered, 4m, 6m), partial);
        Assert.Equal((RequisitionLineStatuses.FullyConverted, RequisitionLineStatuses.Ordered, 10m, 0m), (line.ConversionStatus, line.SourcingStatus, line.QuantityOrdered, line.RemainingConvertibleQuantity));
    }

    [Fact]
    public void AddConverted_ForAnRfq_LeavesTheOrderedQuantityAlone()
    {
        var line = new PurchaseRequisitionLine(Guid.NewGuid(), 1, "Chairs", 10m);

        line.AddConverted(10m, ordered: false);

        Assert.Equal((RequisitionLineStatuses.FullyConverted, RequisitionLineStatuses.Open, 0m), (line.ConversionStatus, line.SourcingStatus, line.QuantityOrdered));
    }

    [Fact]
    public void RemainingConvertibleQuantity_NeverGoesNegative()
    {
        var line = new PurchaseRequisitionLine(Guid.NewGuid(), 1, "Chairs", 1m);

        line.AddConverted(5m, ordered: false);

        Assert.Equal(0m, line.RemainingConvertibleQuantity);
    }

    [Fact]
    public void LockForRfq_AndRelease_MoveTheSourcingStatus()
    {
        var line = new PurchaseRequisitionLine(Guid.NewGuid(), 1, "Chairs", 10m);

        line.LockForRfq(6m);
        line.LockForRfq(2m);
        var locked = (line.QuantityQuoted, line.SourcingStatus);
        line.ReleaseFromRfq(5m);
        var partlyReleased = (line.QuantityQuoted, line.SourcingStatus);
        line.ReleaseFromRfq(50m);

        Assert.Equal((8m, RequisitionLineStatuses.InQuotation), locked);
        Assert.Equal((3m, RequisitionLineStatuses.InQuotation), partlyReleased);
        Assert.Equal((0m, RequisitionLineStatuses.Open), (line.QuantityQuoted, line.SourcingStatus));
    }

    [Fact]
    public void ReleaseFromRfq_OfAFullyOrderedLine_StaysOrdered()
    {
        var line = new PurchaseRequisitionLine(Guid.NewGuid(), 1, "Chairs", 5m);
        line.AddConverted(5m, ordered: true);
        line.LockForRfq(1m);

        line.ReleaseFromRfq(1m);

        Assert.Equal(RequisitionLineStatuses.Ordered, line.SourcingStatus);
    }

    [Fact]
    public void MarkOrdered_CapsTheOrderedQuantityAtTheRequestedOne()
    {
        var line = new PurchaseRequisitionLine(Guid.NewGuid(), 1, "Chairs", 5m);

        line.MarkOrdered(3m);
        line.MarkOrdered(10m);

        Assert.Equal((5m, RequisitionLineStatuses.Ordered), (line.QuantityOrdered, line.SourcingStatus));
    }
}
