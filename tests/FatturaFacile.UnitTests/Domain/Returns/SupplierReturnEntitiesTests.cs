// <copyright file="SupplierReturnEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Returns;

namespace FatturaFacile.UnitTests.Domain.Returns;

public sealed class SupplierReturnEntitiesTests
{
    private static readonly DateTime At = new(2026, 3, 2, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void SupplierReturnStatuses_FollowTheLaravelTransitions()
    {
        Assert.Equal(["shipped", "cancelled"], SupplierReturnStatuses.From(SupplierReturnStatuses.Draft));
        Assert.Equal(["credited", "closed"], SupplierReturnStatuses.From(SupplierReturnStatuses.Shipped));
        Assert.Equal(["closed"], SupplierReturnStatuses.From(SupplierReturnStatuses.Credited));
        Assert.Empty(SupplierReturnStatuses.From(SupplierReturnStatuses.Closed));
        Assert.Empty(SupplierReturnStatuses.From(SupplierReturnStatuses.Cancelled));
        Assert.Empty(SupplierReturnStatuses.From("lost"));
        Assert.True(SupplierReturnStatuses.CanMove(SupplierReturnStatuses.Draft, SupplierReturnStatuses.Shipped));
        Assert.False(SupplierReturnStatuses.CanMove(SupplierReturnStatuses.Draft, SupplierReturnStatuses.Closed));
        Assert.True(SupplierReturnStatuses.IsValid("credited"));
        Assert.False(SupplierReturnStatuses.IsValid("lost"));
        Assert.False(SupplierReturnStatuses.IsValid(null));
        Assert.Equal(5, SupplierReturnStatuses.All.Count);
        Assert.Equal(["draft", "shipped", "credited"], SupplierReturnStatuses.Open);
        Assert.Equal(["draft", "shipped"], SupplierReturnStatuses.Expecting);
    }

    [Fact]
    public void SupplierReturn_StartsADraftAndFollowsItsWorkflow()
    {
        var supplier = Guid.NewGuid();
        var other = Guid.NewGuid();
        var warehouse = Guid.NewGuid();
        var rma = Guid.NewGuid();
        var tenant = Guid.NewGuid();
        var supplierReturn = new SupplierReturn(supplier, "RTV-2026-0001");
        supplierReturn.AssignTenant(tenant);

        Assert.Equal((SupplierReturnStatuses.Draft, "EUR", 0m, tenant, supplier), (supplierReturn.Status, supplierReturn.Currency, supplierReturn.CreditExpected, supplierReturn.TenantId, supplierReturn.SupplierId));

        supplierReturn.Arrange(other, warehouse, "chf", 80m);
        supplierReturn.Describe(rma, " defective ", " Cracked ");
        supplierReturn.SetTransport("UPS", "TRK-1");
        Assert.Equal((other, warehouse, "CHF", 80m, rma, "defective", "Cracked", "UPS", "TRK-1"), (supplierReturn.SupplierId, supplierReturn.WarehouseId, supplierReturn.Currency, supplierReturn.CreditExpected, supplierReturn.RmaId, supplierReturn.ReasonCode, supplierReturn.Notes, supplierReturn.Carrier, supplierReturn.TrackingNumber));

        supplierReturn.Describe(null, null, null);
        supplierReturn.SetTransport(null, null);
        Assert.Equal((null, null, null, null, null), (supplierReturn.RmaId, supplierReturn.ReasonCode, supplierReturn.Notes, supplierReturn.Carrier, supplierReturn.TrackingNumber));

        supplierReturn.Ship(At, warehouse);
        Assert.Equal((SupplierReturnStatuses.Shipped, warehouse, At), (supplierReturn.Status, supplierReturn.WarehouseId, supplierReturn.ShippedAt));
        supplierReturn.Credit(At.AddDays(1), 75.5m);
        Assert.Equal((SupplierReturnStatuses.Credited, 75.5m, At.AddDays(1)), (supplierReturn.Status, supplierReturn.CreditReceived, supplierReturn.CreditedAt));
        supplierReturn.Close(At.AddDays(2));
        Assert.Equal((SupplierReturnStatuses.Closed, At.AddDays(2)), (supplierReturn.Status, supplierReturn.ClosedAt));

        var cancelled = new SupplierReturn(supplier, "RTV-2026-0002");
        cancelled.Cancel(At);
        Assert.Equal((SupplierReturnStatuses.Cancelled, At), (cancelled.Status, cancelled.CancelledAt));
    }

    [Fact]
    public void SupplierReturn_RefusesCreditsOutOfRange()
    {
        var supplierReturn = new SupplierReturn(Guid.NewGuid(), "RTV-2026-0003");

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => supplierReturn.Arrange(Guid.NewGuid(), null, "EUR", -1m));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => supplierReturn.Arrange(Guid.NewGuid(), null, "EUR", SupplierReturn.MaxCredit + 1m));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => supplierReturn.Credit(At, -1m));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => supplierReturn.Credit(At, SupplierReturn.MaxCredit + 1m));
        _ = Assert.Throws<ArgumentException>(() => new SupplierReturn(Guid.NewGuid(), " "));
    }

    [Fact]
    public void SupplierReturnLine_KeepsItsSourcesAndShipment()
    {
        var supplierReturn = Guid.NewGuid();
        var product = Guid.NewGuid();
        var receipt = Guid.NewGuid();
        var rmaLine = Guid.NewGuid();
        var movement = Guid.NewGuid();
        var line = new SupplierReturnLine(supplierReturn, product, "Router", 2m, 40m);
        line.AssignTenant(Guid.NewGuid());
        line.SetSources(receipt, rmaLine);
        line.SetDetails(" SN-1 ", " LOT-1 ");

        Assert.Equal((supplierReturn, product, "Router", 2m, 40m, receipt, rmaLine, "SN-1", "LOT-1", null), (line.SupplierReturnId, line.ProductId, line.Description, line.Quantity, line.UnitCost, line.GoodsReceiptItemId, line.RmaLineId, line.SerialNumber, line.LotNumber, line.StockMovementId));

        line.RecordShipment(movement);
        Assert.Equal(movement, line.StockMovementId);
        line.SetDetails(null, null);
        Assert.Equal((null, null), (line.SerialNumber, line.LotNumber));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new SupplierReturnLine(supplierReturn, product, "Router", 0m, 1m));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new SupplierReturnLine(supplierReturn, product, "Router", 1m, -1m));
    }

    [Fact]
    public void WarrantyClaimStatuses_NameTheFourStates()
    {
        Assert.Equal(["open", "accepted", "rejected", "resolved"], WarrantyClaimStatuses.All);
        Assert.True(WarrantyClaimStatuses.IsValid("accepted"));
        Assert.False(WarrantyClaimStatuses.IsValid("lost"));
        Assert.False(WarrantyClaimStatuses.IsValid(null));
    }

    [Fact]
    public void WarrantyClaim_IsDecidedAndResolved()
    {
        var warranty = Guid.NewGuid();
        var rma = Guid.NewGuid();
        var day = new DateOnly(2026, 3, 1);
        var claim = new WarrantyClaim(warranty, "CLM-2026-0001", day, "Dead on arrival", isValid: false, "expired");
        claim.AssignTenant(Guid.NewGuid());
        claim.LinkRma(rma);

        Assert.Equal((WarrantyClaimStatuses.Open, warranty, rma, day, false, "expired"), (claim.Status, claim.WarrantyId, claim.RmaId, claim.ClaimDate, claim.IsValid, claim.ValidityNote));

        claim.Accept(At, " Replace ");
        Assert.Equal((WarrantyClaimStatuses.Accepted, "Replace", At), (claim.Status, claim.DecisionNotes, claim.DecidedAt));
        claim.Resolve(At.AddDays(1));
        Assert.Equal((WarrantyClaimStatuses.Resolved, At.AddDays(1)), (claim.Status, claim.ResolvedAt));

        var rejected = new WarrantyClaim(warranty, "CLM-2026-0002", day, "Scratched", isValid: true, validityNote: null);
        rejected.Reject(At, "Misuse");
        rejected.LinkRma(null);
        Assert.Equal((WarrantyClaimStatuses.Rejected, "Misuse", null), (rejected.Status, rejected.DecisionNotes, rejected.RmaId));
        _ = Assert.Throws<ArgumentException>(() => rejected.Reject(At, " "));
        var plain = new WarrantyClaim(warranty, "CLM-2026-0003", day, "Noise", isValid: true, validityNote: null);
        plain.Accept(At, null);
        Assert.Null(plain.DecisionNotes);
    }
}
