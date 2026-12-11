// <copyright file="GoodsReceivingErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Application.GoodsReceiving;

public sealed class GoodsReceivingErrorsTests
{
    [Fact]
    public void NotFoundErrors_CarryTheirCode()
    {
        Assert.Equal(GoodsReceivingErrors.ReceiptNotFound, GoodsReceivingErrors.Receipt().Code);
        Assert.Equal(GoodsReceivingErrors.ToleranceSettingNotFound, GoodsReceivingErrors.ToleranceSetting().Code);
        Assert.Equal(GoodsReceivingErrors.QcRuleNotFound, GoodsReceivingErrors.QcRule().Code);
    }

    [Fact]
    public void RuleErrors_CarryTheirCodeAndTheValuesOfTheMessage()
    {
        var location = Guid.NewGuid();

        Assert.Equal(("po_not_receivable", "draft"), (GoodsReceivingErrors.OrderNotReceivable("draft").Code, GoodsReceivingErrors.OrderNotReceivable("draft").Parameters!["status"]));
        Assert.Equal(("line_not_in_order", "2"), (GoodsReceivingErrors.LineNotOnOrder(2).Code, GoodsReceivingErrors.LineNotOnOrder(2).Parameters!["line"]));
        Assert.Equal("line_duplicate", GoodsReceivingErrors.DuplicateLine(1).Code);
        Assert.Equal("quantity_invalid", GoodsReceivingErrors.InvalidQuantity(1).Code);
        Assert.Equal("warehouse_required", GoodsReceivingErrors.NoWarehouse().Code);
        Assert.Equal(location.ToString("D"), GoodsReceivingErrors.WrongWarehouseLocation(location).Parameters!["location"]);
        Assert.Equal("supplier", GoodsReceivingErrors.InvalidScope("supplier").Parameters!["scope"]);
        Assert.Equal("tenant_default_not_removable", GoodsReceivingErrors.DefaultNotRemovable().Code);
    }

    [Fact]
    public void TrackingErrors_NameTheSerialWhenThereIsOne()
    {
        var plain = GoodsReceivingErrors.Tracking(GoodsReceivingErrors.LotRequired, 3);
        var serial = GoodsReceivingErrors.Tracking(GoodsReceivingErrors.SerialDuplicate, 3, "SN-1");
        var mismatch = GoodsReceivingErrors.TrackingMismatch(3, 5m, 4.5m);

        Assert.Equal(("lot_required", false), (plain.Code, plain.Parameters!.ContainsKey("serial")));
        Assert.Equal("SN-1", serial.Parameters!["serial"]);
        Assert.Equal(("tracking_quantity_mismatch", "5", "4.5"), (mismatch.Code, mismatch.Parameters!["expected"], mismatch.Parameters["actual"]));
    }

    [Fact]
    public void TheReceiptNumbersHaveTheirOwnSeries()
    {
        Assert.Equal("GRN-", DocumentTypes.DefaultPrefix(DocumentTypes.GoodsReceiving));
        Assert.NotEqual(DocumentTypes.GoodsReceipt, DocumentTypes.GoodsReceiving);
    }
}
