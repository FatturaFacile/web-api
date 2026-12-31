// <copyright file="InventoryRepairInvoiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryRepairInvoiceTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root + "/repair-orders";
    private static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public async Task Invoice_BillsLabourAndParts_Once_AndAnswers200ForARepairThatIsInvoicedAlready()
    {
        var s = await SeedAsync("RepairInvoice", salePrice: 20m);
        using var owner = await factory.CreateBearerClientAsync(s.Owner);
        var id = await ReadyRepairAsync(owner, s, parts: 2, labour: 80.5m);
        var part = await PartLineAsync(owner, id);

        using var withoutRate = await owner.PostAsJsonAsync($"{Root}/{id}/invoice", new { });
        using var created = await owner.PostAsJsonAsync($"{Root}/{id}/invoice", new { tax_rate = 8.1, parts = new[] { new { line_id = part, unit_price = 25, tax_rate = 0 } } });
        using var again = await owner.PostAsJsonAsync($"{Root}/{id}/invoice", new { tax_rate = 8.1 });

        (await withoutRate.ReadJsonAsync()).AssertErrors("tax_rate");
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var data = await created.DataAsync();
        Assert.False(string.IsNullOrEmpty(data.GetProperty("invoice_number").GetString()));
        Assert.Equal(137.02m, data.GetProperty("total_gross").GetDecimal());
        Assert.Equal(id, data.GetProperty("repair_order").GetProperty("id").GetString());
        Assert.Equal(JsonValueKind.String, data.GetProperty("repair_order").GetProperty("invoiced_at").ValueKind);
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        var second = await again.DataAsync();
        Assert.Equal(data.GetProperty("invoice_id").GetString(), second.GetProperty("invoice_id").GetString());
        Assert.Equal(137.02m, second.GetProperty("total_gross").GetDecimal());
    }

    [Fact]
    public async Task Invoice_PricesThePartsAtTheSalePriceOfTheirProduct_AndInvoicesADeliveredRepair()
    {
        var s = await SeedAsync("RepairPrice", salePrice: 20m);
        using var owner = await factory.CreateBearerClientAsync(s.Owner);
        var id = await ReadyRepairAsync(owner, s, parts: 2, labour: 0m);
        using var delivered = await owner.PostAsJsonAsync($"{Root}/{id}/status", new { status = "delivered" });
        Assert.Equal(HttpStatusCode.OK, delivered.StatusCode);

        using var invoiced = await owner.PostAsJsonAsync($"{Root}/{id}/invoice", new { tax_rate = 10, date = Today.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), currency = "eur" });

        Assert.Equal(HttpStatusCode.Created, invoiced.StatusCode);
        Assert.Equal(44m, (await invoiced.DataAsync()).GetProperty("total_gross").GetDecimal());
    }

    [Fact]
    public async Task Invoice_RefusesWarrantyRepairs_UnfinishedOnes_PartsWithoutPrice_AndRepairsWithNothingToBill()
    {
        var s = await SeedAsync("RepairRefuse", salePrice: 0m);
        using var owner = await factory.CreateBearerClientAsync(s.Owner);
        var warranty = await OpenAsync(owner, await SoldSerialAsync(s, Today.AddDays(30)));
        var early = await OpenAsync(owner, await SoldSerialAsync(s, Today.AddDays(-30)));
        var unpriced = await ReadyRepairAsync(owner, s, parts: 1, labour: 10m);
        var empty = await ReadyRepairAsync(owner, s, parts: 0, labour: 0m);

        using var underWarranty = await owner.PostAsJsonAsync($"{Root}/{warranty}/invoice", new { tax_rate = 8.1 });
        using var unfinished = await owner.PostAsJsonAsync($"{Root}/{early}/invoice", new { tax_rate = 8.1 });
        using var noPrice = await owner.PostAsJsonAsync($"{Root}/{unpriced}/invoice", new { tax_rate = 8.1 });
        using var nothing = await owner.PostAsJsonAsync($"{Root}/{empty}/invoice", new { tax_rate = 8.1 });
        using var missing = await owner.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/invoice", new { tax_rate = 8.1 });

        Assert.Equal("inventory_repair_under_warranty", (await underWarranty.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("inventory_repair_not_finished", (await unfinished.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("inventory_repair_part_no_price", (await noPrice.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("inventory_repair_nothing_to_invoice", (await nothing.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Invoice_RefusesInvalidBodies_AndNeedsWriteAccess()
    {
        var s = await SeedAsync("RepairInvalid", salePrice: 20m);
        using var owner = await factory.CreateBearerClientAsync(s.Owner);
        using var reader = await factory.CreateBearerClientAsync(s.Reader);
        var id = await ReadyRepairAsync(owner, s, parts: 1, labour: 5m);

        using var invalid = await owner.PostAsJsonAsync($"{Root}/{id}/invoice", new { tax_rate = 101, currency = "EU", parts = new object[] { new { line_id = Guid.NewGuid(), unit_price = -1, tax_rate = 101 }, new { unit_price = 1 } } });
        using var typed = await owner.PostAsJsonAsync($"{Root}/{id}/invoice", new { tax_rate = "x", date = "soon", currency = 3, parts = new object[] { 1, new { line_id = "y", unit_price = "z", tax_rate = "w" } } });
        using var scalar = await owner.PostAsJsonAsync($"{Root}/{id}/invoice", new { tax_rate = 8, parts = "none" });
        using var forbidden = await reader.PostAsJsonAsync($"{Root}/{id}/invoice", new { tax_rate = 8 });

        (await invalid.ReadJsonAsync()).AssertErrors("tax_rate", "currency", "parts.0.line_id", "parts.0.unit_price", "parts.0.tax_rate", "parts.1.line_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, scalar.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    private static async Task<string> OpenAsync(HttpClient client, Guid serial)
    {
        using var response = await client.PostAsJsonAsync(Root, new { stock_serial_number_id = serial, fault_description = "Does not start" });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.DataAsync()).GetProperty("id").GetString()!;
    }

    private static async Task<Guid> PartLineAsync(HttpClient client, string id)
    {
        using var shown = await client.GetAtAsync($"{Root}/{id}");
        return Guid.Parse((await shown.DataAsync()).GetProperty("lines")[0].GetProperty("id").GetString()!);
    }

    private async Task<Guid> SoldSerialAsync(WaveWorld s, DateOnly warrantyEnd) =>
        await factory.AddSerialAsync(s.Tenant, s.ItemA, $"SN-{Guid.NewGuid():N}", serial =>
        {
            serial.RecordSale(s.Customer, Today.AddDays(-200), 120m, "CHF", "Parts and labour");
            serial.SetWarranty(Today.AddDays(-190), warrantyEnd);
        });

    private async Task<string> ReadyRepairAsync(HttpClient owner, WaveWorld s, int parts, decimal labour)
    {
        var id = await OpenAsync(owner, await SoldSerialAsync(s, Today.AddDays(-30)));
        if (parts > 0)
        {
            using var part = await owner.PostAsJsonAsync($"{Root}/{id}/parts", new { stock_item_id = s.ItemA, quantity = parts, source_bin_id = s.Storage });
            Assert.Equal(HttpStatusCode.Created, part.StatusCode);
        }

        foreach (var step in new[] { "diagnosing", "repairing" })
        {
            using var moved = await owner.PostAsJsonAsync($"{Root}/{id}/status", new { status = step });
            Assert.Equal(HttpStatusCode.OK, moved.StatusCode);
        }

        using var ready = await owner.PostAsJsonAsync($"{Root}/{id}/status", new { status = "ready", resolution = "Fixed", labour_amount = labour });
        Assert.Equal(HttpStatusCode.OK, ready.StatusCode);
        return id;
    }

    private async Task<WaveWorld> SeedAsync(string label, decimal salePrice)
    {
        var world = await factory.SeedInventoryWorldAsync(label);
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Repair Customer SA");
        var product = await factory.AddProductAsync(world.Tenant, "RP-" + Guid.NewGuid().ToString("N")[..6], salePrice: salePrice);
        await factory.LinkItemToProductAsync(stock.ItemA, product);

        // Invoices are booked as of today, so the ledger of the year has to be open; one euro is one franc for the euro invoice
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, today.Year, today.Year);
        await factory.SeedExchangeRateAsync(world.Tenant, "EUR", "CHF", today, 1m);
        return new WaveWorld(world.Tenant, world.OwnerEmail, world.ReaderEmail, world.DeniedEmail, stock.Warehouse, stock.Bin, stock.OtherBin, stock.OtherBin, customer, product, product) { ItemA = stock.ItemA, ItemB = stock.ItemB };
    }
}
