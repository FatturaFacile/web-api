// <copyright file="PassiveInvoiceSelfInvoiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PassiveInvoiceSelfInvoiceTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = PurchasesTestSupport.PassiveInvoicesRoot;

    [Fact]
    public async Task SelfInvoice_IssuesAnInvoiceLinkedToTheReceivedDocumentWithNothingReceivable()
    {
        var world = await factory.SeedPurchasesWorldAsync("SelfInvoice");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var source = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { ExchangeRate = 1.1m });

        using var response = await client.PostAsJsonAsync($"{Root}/{source.Id}/self-invoice", new { document_type = "TD16", date = "2026-03-20", tax_rate = 22m, description = "Reverse charge", notes = "Auto" });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("TD16", data.GetProperty("document_type").GetString());
        Assert.Equal(source.Id.ToString(), data.GetProperty("source_passive_invoice_id").GetString());
        Assert.Equal(0m, data.GetProperty("receivable_amount").AsDecimal());
        Assert.Equal(world.Supplier.ToString(), data.GetProperty("contact_id").GetString());
        Assert.Equal("2026-03-20", data.GetProperty("date").GetString());
        Assert.Equal(100m, data.GetProperty("total_net").AsDecimal());
    }

    [Fact]
    public async Task SelfInvoice_WithAZeroRateKeepsTheVatNature_AndTheSameTypeCannotBeIssuedTwice()
    {
        var world = await factory.SeedPurchasesWorldAsync("SelfInvoiceNature");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var source = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { ExchangeRate = 1.1m });
        var body = new { document_type = "TD17", date = "2026-03-20", tax_rate = 0m, vat_nature = "N4" };

        using var first = await client.PostAsJsonAsync($"{Root}/{source.Id}/self-invoice", body);
        using var second = await client.PostAsJsonAsync($"{Root}/{source.Id}/self-invoice", body);
        using var other = await client.PostAsJsonAsync($"{Root}/{source.Id}/self-invoice", new { document_type = "TD21", date = "2026-03-20", tax_rate = 22m });

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("N4", (await first.ReadJsonAsync()).GetProperty("data").GetProperty("vat_nature").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, second.StatusCode);
        Assert.True((await second.ReadJsonAsync()).HasError("document_type"));
        Assert.Equal(HttpStatusCode.Created, other.StatusCode);
    }

    [Fact]
    public async Task SelfInvoice_RefusesInvalidInputAndTypesThatCannotStartFromAReceivedDocument()
    {
        var world = await factory.SeedPurchasesWorldAsync("SelfInvoiceRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var source = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier);
        var path = $"{Root}/{source.Id}/self-invoice";

        using var empty = await client.PostAsJsonAsync(path, new { });
        using var unknownType = await client.PostAsJsonAsync(path, new { document_type = "TD99", date = "2026-03-20", tax_rate = 22m });
        using var wrongType = await client.PostAsJsonAsync(path, new { document_type = "TD01", date = "2026-03-20", tax_rate = 22m });
        using var zeroWithoutNature = await client.PostAsJsonAsync(path, new { document_type = "TD16", date = "2026-03-20", tax_rate = 0m });
        using var badNature = await client.PostAsJsonAsync(path, new { document_type = "TD16", date = "2026-03-20", tax_rate = 22m, vat_nature = "N9" });
        using var outOfRange = await client.PostAsJsonAsync(path, new { document_type = "TD16", date = "2026-03-20", tax_rate = 101m, description = new string('d', 1001), notes = new string('n', 2001) });
        using var negative = await client.PostAsJsonAsync(path, new { document_type = "TD16", date = "2026-03-20", tax_rate = -1m });
        using var typed = await client.PostAsJsonAsync(path, new { document_type = 3, date = "soon", tax_rate = "x" });
        using var missing = await client.PostAsJsonAsync($"{Root}/{Guid.CreateVersion7()}/self-invoice", new { document_type = "TD16", date = "2026-03-20", tax_rate = 22m });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var emptyBody = await empty.ReadJsonAsync();
        Assert.True(emptyBody.HasError("document_type"));
        Assert.True(emptyBody.HasError("date"));
        Assert.True(emptyBody.HasError("tax_rate"));
        Assert.True((await unknownType.ReadJsonAsync()).HasError("document_type"));
        Assert.True((await wrongType.ReadJsonAsync()).HasError("document_type"));
        Assert.True((await zeroWithoutNature.ReadJsonAsync()).HasError("vat_nature"));
        Assert.True((await badNature.ReadJsonAsync()).HasError("vat_nature"));
        var rangeBody = await outOfRange.ReadJsonAsync();
        Assert.True(rangeBody.HasError("tax_rate"));
        Assert.True(rangeBody.HasError("description"));
        Assert.True(rangeBody.HasError("notes"));
        Assert.True((await negative.ReadJsonAsync()).HasError("tax_rate"));
        var typedBody = await typed.ReadJsonAsync();
        Assert.True(typedBody.HasError("document_type"));
        Assert.True(typedBody.HasError("date"));
        Assert.True(typedBody.HasError("tax_rate"));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }
}
