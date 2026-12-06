// <copyright file="PurchaseReturnListingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PurchaseReturnListingTests
{
    [Fact]
    public void Columns_ExposeTheFieldsOfTheResource()
    {
        foreach (var name in new[] { "id", "return_number", "purchase_order_id", "supplier_id", "return_date", "status", "total_amount", "reason", "created_at" })
        {
            Assert.True(PurchaseReturnListing.Columns.TryGet(name, out var column), name);
            Assert.NotNull(column);
        }
    }

    [Fact]
    public void Columns_DoNotExposeUnknownFields()
    {
        Assert.False(PurchaseReturnListing.Columns.TryGet("notes", out _));
        Assert.Equal(9, PurchaseReturnListing.Columns.Columns.Count);
    }
}
