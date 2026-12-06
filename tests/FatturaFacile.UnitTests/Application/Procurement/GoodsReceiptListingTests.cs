// <copyright file="GoodsReceiptListingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GoodsReceiptListingTests
{
    [Fact]
    public void Columns_ExposeTheFieldsOfTheResource()
    {
        foreach (var name in new[] { "id", "receipt_number", "purchase_order_id", "supplier_delivery_note_ref", "received_date", "received_by_user_id", "warehouse_id", "inspection_required", "inspection_status", "inspected_at", "landed_cost_amount", "created_at" })
        {
            Assert.True(GoodsReceiptListing.Columns.TryGet(name, out var column), name);
            Assert.NotNull(column);
        }
    }

    [Fact]
    public void Columns_DoNotExposeUnknownFields()
    {
        Assert.False(GoodsReceiptListing.Columns.TryGet("notes", out _));
        Assert.False(GoodsReceiptListing.Columns.TryGet(null, out _));
        Assert.Equal(12, GoodsReceiptListing.Columns.Columns.Count);
    }
}
