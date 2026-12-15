// <copyright file="SupplierReturnErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Returns.SupplierReturns;

namespace FatturaFacile.UnitTests.Application.Returns;

public sealed class SupplierReturnErrorsTests
{
    [Fact]
    public void NotFoundErrors_CarryTheirCodes()
    {
        Assert.Equal(ReturnsErrors.SupplierReturnNotFound, ReturnsErrors.SupplierReturn().Code);
        Assert.Equal(ReturnsErrors.ClaimNotFound, ReturnsErrors.Claim().Code);
    }

    [Fact]
    public void SupplierReturnErrors_NameTheirFieldAndCode()
    {
        Assert.Equal(("status", ReturnsErrors.SupplierReturnLocked), (ReturnsErrors.SupplierReturnNotDraft().Field, ReturnsErrors.SupplierReturnNotDraft().Code));
        Assert.Equal(("status", ReturnsErrors.SupplierReturnFinal), (ReturnsErrors.SupplierReturnClosed().Field, ReturnsErrors.SupplierReturnClosed().Code));
        Assert.Equal(("lines", ReturnsErrors.SupplierReturnNoLines), (ReturnsErrors.SupplierReturnEmpty().Field, ReturnsErrors.SupplierReturnEmpty().Code));
        Assert.Equal(("supplier_id", ReturnsErrors.SupplierUnknown), (ReturnsErrors.UnknownSupplier().Field, ReturnsErrors.UnknownSupplier().Code));
        Assert.Equal(("lines.3.product_id", ReturnsErrors.SupplierLineProductUnknown), (ReturnsErrors.SupplierLineProduct(3).Field, ReturnsErrors.SupplierLineProduct(3).Code));
        Assert.Equal(("lines.1.goods_receipt_item_id", ReturnsErrors.ReceiptLineMismatch), (ReturnsErrors.ReceiptLineOther(1).Field, ReturnsErrors.ReceiptLineOther(1).Code));
        var tooMuch = ReturnsErrors.SupplierTooMuch(2, 1.5m, "Router");
        Assert.Equal(("lines.2.quantity", ReturnsErrors.SupplierQuantityExceeds, "Router"), (tooMuch.Field, tooMuch.Code, tooMuch.Parameters!["line"]));
        Assert.Equal("1.5", Convert.ToString(tooMuch.Parameters["available"], System.Globalization.CultureInfo.InvariantCulture));
    }

    [Fact]
    public void ClaimErrors_NameTheirFieldAndCode()
    {
        Assert.Equal(("warranty_id", ReturnsErrors.ClaimWarrantyUnknown), (ReturnsErrors.ClaimWarranty().Field, ReturnsErrors.ClaimWarranty().Code));
        Assert.Equal(("rma_id", ReturnsErrors.ClaimRmaMismatch), (ReturnsErrors.ClaimRma().Field, ReturnsErrors.ClaimRma().Code));
        var status = ReturnsErrors.ClaimStatus("accepted", "open");
        Assert.Equal(("status", ReturnsErrors.ClaimStatusExpected, "accepted", "open"), (status.Field, status.Code, status.Parameters!["status"], status.Parameters["expected"]));
        var outside = ReturnsErrors.ClaimOutsideWarranty("expired");
        Assert.Equal(("status", ReturnsErrors.ClaimNotValid, "expired"), (outside.Field, outside.Code, outside.Parameters!["reason"]));
    }

    [Fact]
    public void NumberingAndCreditHelpers_AreStable()
    {
        Assert.Equal("RTV", SupplierReturnNumbering.Prefix);
        Assert.Equal(80m, SupplierReturnLinePreparer.Total([new PreparedSupplierReturnLine(Guid.NewGuid(), "Router", 2m, 40m, null, null, null, null)]));
        Assert.Equal(0m, SupplierReturnLinePreparer.Total([]));
        _ = Assert.Throws<ArgumentNullException>(() => SupplierReturnLinePreparer.Total(null!));
        Assert.Equal("supplier_return", SupplierReturnWriter.EventType);
        Assert.Equal("returns_supplier_return", ShipSupplierReturnCommandHandler.OriginType);
    }
}
