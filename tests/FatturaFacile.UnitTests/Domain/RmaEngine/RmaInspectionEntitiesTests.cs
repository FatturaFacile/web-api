// <copyright file="RmaInspectionEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.RmaEngine;

namespace FatturaFacile.UnitTests.Domain.RmaEngine;

public sealed class RmaInspectionEntitiesTests
{
    private static readonly DateTime At = new(2026, 3, 2, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Dispositions_AndResolutions_ListTheLaravelValues()
    {
        Assert.Equal(["restock_sellable", "quarantine_repair", "scrap_write_off", "return_to_supplier"], RmaEngineDispositions.All);
        Assert.Equal(["credit_note_refund", "replacement_shipment", "store_credit_gift_card", "reject_no_refund"], RmaEngineResolutions.All);
        Assert.True(RmaEngineResolutions.ReversesRevenue(RmaEngineResolutions.CreditNoteRefund));
        Assert.True(RmaEngineResolutions.ReversesRevenue(RmaEngineResolutions.StoreCreditGiftCard));
        Assert.False(RmaEngineResolutions.ReversesRevenue(RmaEngineResolutions.ReplacementShipment));
        Assert.False(RmaEngineResolutions.ReversesRevenue(RmaEngineResolutions.RejectNoRefund));
    }

    [Fact]
    public void Line_RecordsItsInspectionAndKeepsTheSupplierItAlreadyHad()
    {
        var line = NewLine();
        var supplier = Guid.NewGuid();
        var warehouse = Guid.NewGuid();

        line.RecordInspection(RmaEngineDispositions.QuarantineRepair, warehouse, "  Cracked ", supplier, "[]");
        line.RecordInspection(RmaEngineDispositions.RestockSellable, null, null, null, null);

        Assert.Equal(("restock_sellable", null, null, supplier, null), (line.InspectionDisposition, line.DispositionWarehouseId, line.InspectionNotes, line.SupplierId, line.PhotoAttachments));
        Assert.ThrowsAny<ArgumentException>(() => line.RecordInspection(string.Empty, null, null, null, null));
        Assert.ThrowsAny<ArgumentException>(() => line.RecordInspection("x", null, new string('n', RmaInspectionLog.NotesMaxLength + 1), null, null));
    }

    [Fact]
    public void Line_RecordsItsSettlementWithinTheLimits()
    {
        var line = NewLine();
        var product = Guid.NewGuid();

        line.RecordSettlement(RmaEngineResolutions.CreditNoteRefund, 10m, 18m, 162m, product, At);

        Assert.Equal(("credit_note_refund", 10m, 18m, 162m, product, At), (line.FinancialResolution, line.RestockingFeePercent, line.RestockingFeeAmount, line.NetRefundAmount, line.ReplacementProductId, line.SettledAt));
        Assert.Throws<ArgumentOutOfRangeException>(() => line.RecordSettlement("x", 101m, 0m, 0m, null, At));
        Assert.Throws<ArgumentOutOfRangeException>(() => line.RecordSettlement("x", 0m, -1m, 0m, null, At));
        Assert.Throws<ArgumentOutOfRangeException>(() => line.RecordSettlement("x", 0m, 0m, -1m, null, At));
        Assert.ThrowsAny<ArgumentException>(() => line.RecordSettlement(string.Empty, 0m, 0m, 0m, null, At));
    }

    [Fact]
    public void InspectionLog_KeepsWhoDidWhatAndWhatItProduced()
    {
        var rma = Guid.NewGuid();
        var line = Guid.NewGuid();
        var operatorId = Guid.NewGuid();
        var movement = Guid.NewGuid();
        var supplierReturn = Guid.NewGuid();
        var tenant = Guid.NewGuid();
        var log = new RmaInspectionLog(rma, line, RmaInspectionLog.ActionInspect, "wms", 2m, operatorId);

        log.AssignTenant(tenant);
        log.RecordOutcome(RmaEngineDispositions.ReturnToSupplier, "[]", " Cracked ", movement, supplierReturn);

        Assert.Equal((tenant, rma, line, "inspect", "wms", 2m, operatorId), (log.TenantId, log.RmaId, log.RmaLineId, log.Action, log.Source, log.Quantity, log.OperatorId));
        Assert.Equal(("return_to_supplier", "[]", "Cracked", movement, supplierReturn), (log.Disposition, log.Photos, log.Notes, log.StockMovementId, log.SupplierReturnId));
        Assert.Throws<ArgumentOutOfRangeException>(() => new RmaInspectionLog(rma, null, RmaInspectionLog.ActionReceive, "web", -1m, null));
        Assert.ThrowsAny<ArgumentException>(() => new RmaInspectionLog(rma, null, string.Empty, "web", 1m, null));
        Assert.ThrowsAny<ArgumentException>(() => log.RecordOutcome(string.Empty, null, null, null, null));
    }

    private static RmaAuthorizationLine NewLine()
    {
        var line = new RmaAuthorizationLine(Guid.NewGuid(), Guid.NewGuid(), "Router", 2m, 90m, 22m, RmaEngineReasons.CustomerRemorse);
        line.Approve(2m);
        line.RecordReceipt(2m);
        return line;
    }
}
