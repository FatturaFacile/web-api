// <copyright file="InvoiceListingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class InvoiceListingTests
{
    [Theory]
    [InlineData("invoice_number")]
    [InlineData("payment_status")]
    [InlineData("total_gross")]
    [InlineData("is_deposit")]
    [InlineData("posted_at")]
    public void Columns_ExposeTheStoredAttributes(string column) =>
        Assert.True(InvoiceListing.Columns.TryGet(column, out _));

    [Fact]
    public void Columns_DoNotExposeDeletionMetadata() =>
        Assert.False(InvoiceListing.Columns.TryGet("deleted_at", out _));

    [Fact]
    public async Task Json_SerializesTheDocumentWithSnakeCaseNames()
    {
        var invoices = new InvoiceHarness();
        var dto = await invoices.Assembler.AssembleAsync(invoices.AddInvoice(), CancellationToken.None);

        var element = InvoiceJson.ToElement(dto);

        Assert.Equal("INV-2026-0001", element.GetProperty("invoice_number").GetString());
        Assert.Equal(JsonValueKind.Object, element.ValueKind);
        Assert.Throws<ArgumentNullException>(() => InvoiceJson.ToElement(null!));
    }

    [Fact]
    public void ExchangeRateSource_IsDocument() =>
        Assert.Equal("document", InvoiceExchangeRateSources.Document);
}
