// <copyright file="PurchaseReceiptTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class PurchaseReceiptTests
{
    private static readonly DateOnly Day = new(2026, 12, 2);

    [Fact]
    public void Constructor_StartsPassedWithoutInspection()
    {
        var order = Guid.NewGuid();
        var user = Guid.NewGuid();

        var receipt = new PurchaseReceipt(order, " GR-1 ", Day, user);

        Assert.Equal((order, "GR-1", Day, user, PurchaseReceipt.PassedInspection), (receipt.PurchaseOrderId, receipt.ReceiptNumber, receipt.ReceivedDate, receipt.ReceivedByUserId, receipt.InspectionStatus));
        Assert.False(receipt.InspectionRequired);
        Assert.Equal(0m, receipt.LandedCostAmount);
        _ = Assert.Throws<ArgumentException>(() => new PurchaseReceipt(order, " ", Day, user));
    }

    [Fact]
    public void AssignTenantAndCompany_StoreTheScope()
    {
        var receipt = new PurchaseReceipt(Guid.NewGuid(), "GR-1", Day, Guid.NewGuid());
        var tenant = Guid.NewGuid();
        var company = Guid.NewGuid();

        receipt.AssignTenant(tenant);
        receipt.AssignCompany(company);

        Assert.Equal((tenant, company), (receipt.TenantId, receipt.CompanyId));
    }

    [Fact]
    public void Describe_WithAnInspectionWaitsForIt()
    {
        var receipt = new PurchaseReceipt(Guid.NewGuid(), "GR-1", Day, Guid.NewGuid());
        var warehouse = Guid.NewGuid();

        receipt.Describe(" DN-9 ", warehouse, inspectionRequired: true, "failed", " Dock 2 ");

        Assert.Equal(("DN-9", warehouse, true, PurchaseReceipt.PendingInspection, "Dock 2"), (receipt.SupplierDeliveryNoteRef, receipt.WarehouseId, receipt.InspectionRequired, receipt.InspectionStatus, receipt.Notes));
    }

    [Theory]
    [InlineData(null, "passed")]
    [InlineData("conditional", "conditional")]
    public void Describe_WithoutAnInspectionKeepsTheGivenStatus(string? status, string expected)
    {
        var receipt = new PurchaseReceipt(Guid.NewGuid(), "GR-1", Day, Guid.NewGuid());

        receipt.Describe("DN-9", warehouseId: null, inspectionRequired: false, status, notes: null);

        Assert.Equal((expected, false, null), (receipt.InspectionStatus, receipt.InspectionRequired, receipt.Notes));
    }
}
