// <copyright file="GradingErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Returns.AdvanceReplacements;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Returns.Grading;

namespace FatturaFacile.UnitTests.Application.Returns;

public sealed class GradingErrorsTests
{
    [Fact]
    public void NotFoundErrors_CarryTheirCodes()
    {
        Assert.Equal(ReturnsErrors.AdvanceReplacementNotFound, ReturnsErrors.AdvanceReplacement().Code);
        Assert.Equal(ReturnsErrors.RefurbishedItemNotFound, ReturnsErrors.RefurbishedItem().Code);
    }

    [Fact]
    public void ReplacementErrors_NameTheirFieldAndCode()
    {
        Assert.Equal(("faulty_product_id", ReturnsErrors.WarrantyProductUnknown), (ReturnsErrors.FaultyProductUnknown().Field, ReturnsErrors.FaultyProductUnknown().Code));
        Assert.Equal(("replacement_product_id", ReturnsErrors.WarrantyProductUnknown), (ReturnsErrors.ReplacementProductUnknown().Field, ReturnsErrors.ReplacementProductUnknown().Code));
        Assert.Equal(("refurbished_item_id", ReturnsErrors.RefurbishedItemUnknown), (ReturnsErrors.RefurbishedUnknown().Field, ReturnsErrors.RefurbishedUnknown().Code));
        Assert.Equal(("return_due_on", ReturnsErrors.ReplacementNotOverdue), (ReturnsErrors.NotOverdue().Field, ReturnsErrors.NotOverdue().Code));
        Assert.Equal(("warehouse_id", ReturnsErrors.WarehouseRequired), (ReturnsErrors.NoWarehouse().Field, ReturnsErrors.NoWarehouse().Code));
        Assert.Equal(("target_warehouse_id", ReturnsErrors.WarehouseRequired), (ReturnsErrors.NoWarehouse("target_warehouse_id").Field, ReturnsErrors.NoWarehouse("target_warehouse_id").Code));
    }

    [Fact]
    public void NumberingAndEventNames_AreStable()
    {
        Assert.Equal("XSHP", AdvanceReplacementNumbering.Prefix);
        Assert.Equal("GRD", GradingNumbering.Prefix);
        Assert.Equal("returns_advance_replacement", CreateAdvanceReplacementCommandHandler.OriginType);
        Assert.Equal("advance_replacement", CreateAdvanceReplacementCommandHandler.EventType);
        Assert.Equal("returns_grading_inspection", RecordGradingInspectionCommandHandler.OriginType);
        Assert.Equal("return_grading_inspection", RecordGradingInspectionCommandHandler.EventType);
        Assert.Equal("OUTLET", RecordGradingInspectionCommandHandler.OutletWarehouseCode);
        Assert.Equal("returns_refurbished_item", BStockProvisioner.OriginType);
        Assert.Equal("refurbished_item", CompleteWorkOrderCommandHandler.EventType);
        Assert.Equal(15, AdvanceReplacementBiller.InvoiceDueDays);
    }

    [Fact]
    public void GradingJson_ReadsAndWritesTheFreeStructures()
    {
        Assert.Equal(JsonValueKind.Array, GradingJson.Read(null).ValueKind);
        Assert.Equal(JsonValueKind.Array, GradingJson.Read(" ").ValueKind);
        Assert.True(GradingJson.Read(/*lang=json,strict*/ "{\"screen\":true}").GetProperty("screen").GetBoolean());
        Assert.Equal("[]", GradingJson.Write(null, GradingJson.EmptyList));
        Assert.Equal(GradingJson.DefaultSteps, GradingJson.Write(null, GradingJson.DefaultSteps));
        Assert.Equal(/*lang=json,strict*/ "{\"a\":1}", GradingJson.Write(JsonElement.Parse("{\"a\":1}"), GradingJson.EmptyList));
        Assert.True(GradingJson.Read(GradingJson.DefaultSteps).GetProperty("cleaning").GetBoolean());
    }
}
