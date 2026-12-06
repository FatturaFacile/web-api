// <copyright file="PurchaseReturnLineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class PurchaseReturnLineTests
{
    [Fact]
    public void Constructor_KeepsTheFigures()
    {
        var purchaseReturn = Guid.NewGuid();
        var line = Guid.NewGuid();

        var row = new PurchaseReturnLine(purchaseReturn, line, 4m, 5m, 20m);

        Assert.Equal((purchaseReturn, line, 4m, 5m, 20m), (row.PurchaseReturnId, row.PurchaseOrderLineId, row.QuantityReturned, row.UnitPrice, row.LineTotal));
        Assert.Null(row.PurchaseReceiptLineId);
    }

    [Fact]
    public void AssignTenant_StoresTheTenant()
    {
        var row = new PurchaseReturnLine(Guid.NewGuid(), Guid.NewGuid(), 1m, 1m, 1m);
        var tenant = Guid.NewGuid();

        row.AssignTenant(tenant);

        Assert.Equal(tenant, row.TenantId);
    }

    [Fact]
    public void Describe_LinksTheReceiptLineAndTrimsTheReason()
    {
        var row = new PurchaseReturnLine(Guid.NewGuid(), Guid.NewGuid(), 1m, 1m, 1m);
        var receiptLine = Guid.NewGuid();

        row.Describe(receiptLine, " Broken ");

        Assert.Equal((receiptLine, "Broken"), (row.PurchaseReceiptLineId, row.Reason));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => row.Describe(null, new string('x', PurchaseReturnLine.ReasonMaxLength + 1)));
    }
}
