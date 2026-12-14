// <copyright file="GradingEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Returns;

namespace FatturaFacile.UnitTests.Domain.Returns;

public sealed class GradingEntitiesTests
{
    private static readonly DateTime At = new(2026, 3, 2, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void GradingVocabularies_ListEveryValue()
    {
        Assert.Equal(["grade_a", "grade_b", "grade_c", "scrap_or_supplier"], ReturnGrades.All);
        Assert.Equal(["restock_primary", "convert_b_stock", "return_to_supplier", "scrap"], GradingDispositions.All);
        Assert.Equal(["pending_reconditioning", "in_progress", "completed"], RefurbishedWorkOrderStatuses.All);
    }

    [Fact]
    public void ReturnGradingInspection_KeepsTheEvidenceTheCostsAndTheOutcome()
    {
        var product = Guid.NewGuid();
        var inspection = new ReturnGradingInspection("GRD-2026-0001", product, 2m, ReturnGrades.GradeB, GradingDispositions.ConvertBStock, At);
        var tenant = Guid.NewGuid();
        inspection.AssignTenant(tenant);
        var customerReturn = Guid.NewGuid();
        var line = Guid.NewGuid();
        var rma = Guid.NewGuid();
        var rmaLine = Guid.NewGuid();
        var inspector = Guid.NewGuid();

        inspection.SetSources(customerReturn, line, rma, rmaLine);
        inspection.SetEvidence(" SN-1 ", " LOT-1 ", /*lang=json,strict*/ "{\"screen\":true}", ["https://photos/1.jpg", "https://photos/2.jpg"], " Scratched ", inspector);
        inspection.SetCosts(100m, 20m, 80m);
        var warehouse = Guid.NewGuid();
        var supplier = Guid.NewGuid();
        var supplierReturn = Guid.NewGuid();
        var item = Guid.NewGuid();
        var movement = Guid.NewGuid();
        inspection.SetOutcome(warehouse, supplier, supplierReturn, item, movement);

        Assert.Equal(("GRD-2026-0001", product, 2m, ReturnGrades.GradeB, GradingDispositions.ConvertBStock, At, tenant), (inspection.InspectionNumber, inspection.ProductId, inspection.QuantityInspected, inspection.Grade, inspection.Disposition, inspection.InspectedAt, inspection.TenantId));
        Assert.Equal((customerReturn, line, rma, rmaLine), (inspection.CustomerReturnId, inspection.CustomerReturnLineId, inspection.RmaId, inspection.RmaLineId));
        Assert.Equal(("SN-1", "LOT-1", /*lang=json,strict*/ "{\"screen\":true}", "Scratched", inspector), (inspection.SerialNumber, inspection.LotNumber, inspection.ChecklistJson, inspection.InspectorNotes, inspection.InspectedBy));
        Assert.Equal(["https://photos/1.jpg", "https://photos/2.jpg"], inspection.PhotoUrls);
        Assert.Equal((100m, 20m, 80m), (inspection.OriginalUnitCost, inspection.DevaluationPercent, inspection.RevaluedUnitCost));
        Assert.Equal((warehouse, supplier, supplierReturn, item, movement), (inspection.TargetWarehouseId, inspection.SupplierId, inspection.SupplierReturnId, inspection.RefurbishedItemId, inspection.StockMovementId));
    }

    [Fact]
    public void ReturnGradingInspection_RefusesInvalidValues()
    {
        var inspection = new ReturnGradingInspection("GRD-2026-0002", Guid.NewGuid(), 1m, ReturnGrades.GradeA, GradingDispositions.Scrap, At);

        Assert.Empty(inspection.PhotoUrls);
        _ = Assert.Throws<ArgumentNullException>(() => inspection.SetEvidence(null, null, null, null!, null, null));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new ReturnGradingInspection("GRD", Guid.NewGuid(), 0m, ReturnGrades.GradeA, GradingDispositions.Scrap, At));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new ReturnGradingInspection("GRD", Guid.NewGuid(), 1m, "grade_z", GradingDispositions.Scrap, At));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new ReturnGradingInspection("GRD", Guid.NewGuid(), 1m, ReturnGrades.GradeA, "burn", At));
    }

    [Fact]
    public void RefurbishedItem_FollowsItsCostsAndWorkOrder()
    {
        var original = Guid.NewGuid();
        var item = new RefurbishedItem("SKU-BSTOCK-B-ABC123", original, ReturnGrades.GradeB, 2m);
        var tenant = Guid.NewGuid();
        item.AssignTenant(tenant);
        var bStock = Guid.NewGuid();
        var customerReturn = Guid.NewGuid();
        var rma = Guid.NewGuid();
        item.SetSources(bStock, customerReturn, rma);
        item.Describe(" SN ", " LOT ", " Notes ");
        item.SetCosts(100m, 20m, 5m, 85m, 120m);
        item.SetWorkOrder(RefurbishedWorkOrderStatuses.InProgress, /*lang=json,strict*/ "{\"cleaning\":true}");
        var inspection = Guid.NewGuid();
        var warehouse = Guid.NewGuid();
        var movement = Guid.NewGuid();
        item.Place(inspection, warehouse, movement);

        Assert.Equal(("SKU-BSTOCK-B-ABC123", original, ReturnGrades.GradeB, 2m, tenant, true), (item.RefurbishedSku, item.OriginalProductId, item.Grade, item.Quantity, item.TenantId, item.IsAvailable));
        Assert.Equal((bStock, customerReturn, rma, "SN", "LOT", "Notes"), (item.RefurbishedProductId, item.CustomerReturnId, item.RmaId, item.SerialNumber, item.LotNumber, item.Notes));
        Assert.Equal((100m, 20m, 5m, 85m, 120m), (item.OriginalCost, item.DevaluationPercent, item.RefurbishmentCost, item.NewUnitCost, item.SuggestedSalePrice));
        Assert.Equal((RefurbishedWorkOrderStatuses.InProgress, /*lang=json,strict*/ "{\"cleaning\":true}", inspection, warehouse, movement), (item.WorkOrderStatus, item.WorkOrderStepsJson, item.ReturnGradingInspectionId, item.WarehouseId, item.StockMovementId));

        item.SetAvailable(isAvailable: false);
        item.SetNotes(null);
        Assert.Equal((false, null), (item.IsAvailable, item.Notes));
    }

    [Fact]
    public void RefurbishedItem_RefusesInvalidValues()
    {
        var item = new RefurbishedItem("SKU", Guid.NewGuid(), ReturnGrades.GradeC, 1m);

        Assert.Equal(RefurbishedWorkOrderStatuses.Completed, item.WorkOrderStatus);
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new RefurbishedItem("SKU", Guid.NewGuid(), ReturnGrades.GradeC, 0m));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => item.SetWorkOrder("done", null));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => item.SetCosts(-1m, 0m, 0m, 0m, 0m));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => item.SetCosts(0m, 0m, RefurbishedItem.MaxAmount + 1m, 0m, 0m));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => item.SetCosts(0m, -1m, 0m, 0m, 0m));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => item.SetCosts(0m, 100.5m, 0m, 0m, 0m));
    }

    [Fact]
    public void CustomerReturn_RecordsTheReceiptAndTheInspectionOfAGradedUnit()
    {
        var customerReturn = new CustomerReturn(Guid.NewGuid(), "CRMA-2026-0001", "BARCODE", "defective", new DateOnly(2026, 3, 1));
        var warehouse = Guid.NewGuid();
        customerReturn.SetSources(null, null, null, warehouse);

        customerReturn.MarkReceived(At);
        Assert.Equal((CustomerReturnStatuses.Received, At, warehouse), (customerReturn.Status, customerReturn.ReceivedAt, customerReturn.WarehouseId));
        customerReturn.MarkInspected(At.AddDays(1));
        Assert.Equal((CustomerReturnStatuses.Inspected, At.AddDays(1)), (customerReturn.Status, customerReturn.InspectedAt));
    }

    [Fact]
    public void CustomerReturnLine_RecordsTheGrading()
    {
        var movement = Guid.NewGuid();
        var line = new CustomerReturnLine(Guid.NewGuid(), Guid.NewGuid(), "Router", 3m, 10m, 22m);

        line.RecordInspection(2m, ReturnGrades.GradeB, GradingDispositions.ConvertBStock, movement, " Worn ");

        Assert.Equal((2m, ReturnGrades.GradeB, GradingDispositions.ConvertBStock, movement, "Worn"), (line.QuantityInspected, line.Grade, line.Disposition, line.StockMovementId, line.InspectionNotes));
    }
}
