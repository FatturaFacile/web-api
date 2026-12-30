// <copyright file="ProcurementOffersAndPriceChecksTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.ProcurementAgreementsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementFulfilmentTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementInsightsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementOffersAndPriceChecksTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Offers_ListsTheValidPricesOfTheSkuCheapestFirst()
    {
        var world = await factory.SeedProcurementWorldAsync("OfOffers");
        var alpha = await factory.AddSupplierAsync(world.Tenant, "A", "Alpha");
        var beta = await factory.AddSupplierAsync(world.Tenant, "B", "Beta");
        var dear = await factory.AddCatalogAsync(world.Tenant, alpha, "A-1", "Bolt", c => c.SetInternalSku("SKU-1"));
        _ = await factory.AddPriceAsync(world.Tenant, dear, 5m, -10);
        var cheap = await factory.AddCatalogAsync(world.Tenant, beta, "B-1", "Bolt", c => c.SetInternalSku("SKU-1"));
        _ = await factory.AddPriceAsync(world.Tenant, cheap, 4m, -10);
        _ = await factory.AddPriceAsync(world.Tenant, cheap, 1m, 5);
        var foreign = await factory.AddSupplierAsync(world.Foreign, "F", "Foreign");
        var other = await factory.AddCatalogAsync(world.Foreign, foreign, "F-1", "Bolt", c => c.SetInternalSku("SKU-1"));
        _ = await factory.AddPriceAsync(world.Foreign, other, 0.5m, -10);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.ReadDataAsync($"{OffersRoot}?sku=SKU-1&quantity=5");

        var rows = data.EnumerateArray().ToList();
        Assert.Equal([beta.ToString(), alpha.ToString()], rows.Select(r => r.GetProperty("supplier_id").GetString()));
        Assert.Equal(("4.0000", "EUR"), (rows[0].GetProperty("unit_price").GetString(), rows[0].GetProperty("currency").GetString()));
    }

    [Fact]
    public async Task Offers_AnUnknownSkuHasNoOffers()
    {
        var world = await factory.SeedProcurementWorldAsync("OfNone");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.ReadDataAsync($"{OffersRoot}?sku=NOPE");

        Assert.Equal(0, data.GetArrayLength());
    }

    [Theory]
    [InlineData("", "sku")]
    [InlineData("?sku=SKU-1&quantity=0", "quantity")]
    [InlineData("?sku=SKU-1&quantity=abc", "quantity")]
    public async Task Offers_InvalidInputIsRejectedWith422(string query, string field)
    {
        var world = await factory.SeedProcurementWorldAsync("OfOffers422");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync(OffersRoot + query);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains(field, await response.ErrorKeysAsync());
    }

    [Fact]
    public async Task PriceCheck_ComparesTheInvoicedPricesWithTheOrder()
    {
        var world = await factory.SeedProcurementWorldAsync("PcCheck");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "A", "Alpha");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Approved);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync(PriceChecksRoot, new { purchase_order_id = order, lines = new object[] { new { description = "Seed line", quantity = 10, unit_price = 12 }, new { description = "Mystery", unit_price = 1 } } }, HttpStatusCode.OK);

        Assert.True(data.GetProperty("has_differences").GetBoolean());
        var lines = data.GetProperty("lines").EnumerateArray().ToList();
        Assert.Equal(("above_order", "2.0000", "20.00"), (lines[0].GetProperty("status").GetString(), lines[0].GetProperty("variance_amount").GetString(), lines[0].GetProperty("variance_percent").GetString()));
        Assert.Equal("unmatched", lines[1].GetProperty("status").GetString());
    }

    [Fact]
    public async Task PriceCheck_AToleranceAbsorbsTheDifference()
    {
        var world = await factory.SeedProcurementWorldAsync("PcTolerance");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "A", "Alpha");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Approved);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync(PriceChecksRoot, new { purchase_order_id = order, tolerance_percent = 25, lines = new[] { new { description = "Seed line", unit_price = 12 } } }, HttpStatusCode.OK);

        Assert.False(data.GetProperty("has_differences").GetBoolean());
        Assert.Equal("25.00", data.GetProperty("tolerance_percent").GetString());
    }

    [Fact]
    public async Task PriceCheck_ReadsTheLinesOfAnInvoiceDocument()
    {
        var world = await factory.SeedProcurementWorldAsync("PcInvoice");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "A", "Alpha");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Approved);
        var invoice = await factory.AddPassiveInvoiceAsync(world.Tenant, supplier, new PassiveInvoiceSeed { Number = "INV-1", Net = 100m });
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var row = await ctx.PassiveInvoices.IgnoreQueryFilters().SingleAsync(i => i.Id == invoice.Id);
            row.SetSource(row.DocumentHash, row.SdiFileName, "<Fattura><DettaglioLinee><Descrizione>Bolt</Descrizione><Quantita>1.00</Quantita><PrezzoUnitario>100.00</PrezzoUnitario></DettaglioLinee></Fattura>", null);
            return await ctx.SaveChangesAsync();
        });
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync(PriceChecksRoot, new { purchase_order_id = order, passive_invoice_id = invoice.Id }, HttpStatusCode.OK);

        Assert.Equal(order.ToString(), data.GetProperty("purchase_order_id").GetString());
        Assert.NotEqual(0, data.GetProperty("lines").GetArrayLength());
    }

    [Fact]
    public async Task PriceCheck_AnOrderOfAnotherTenantIsRejectedWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("PcForeign");
        var foreign = await factory.AddSupplierAsync(world.Foreign, "F", "Foreign");
        var order = await factory.AddProcurementOrderAsync(world.Foreign, foreign, PurchaseOrderStatus.Approved);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(PriceChecksRoot, new { purchase_order_id = order, lines = new[] { new { unit_price = 1 } } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains("purchase_order_id", await response.ErrorKeysAsync());
    }

    [Fact]
    public async Task PriceCheck_AnUnknownInvoiceIsRejectedWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("PcNoInvoice");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "A", "Alpha");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Approved);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(PriceChecksRoot, new { purchase_order_id = order, passive_invoice_id = Guid.NewGuid() });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains("passive_invoice_id", await response.ErrorKeysAsync());
    }

    [Fact]
    public async Task PriceCheck_MissingAndMalformedFieldsAreRejectedWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("PcInvalid");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var missing = await http.PostAsJsonAsync(PriceChecksRoot, new { });
        using var malformed = await http.PostAsJsonAsync(PriceChecksRoot, new { purchase_order_id = 5, tolerance_percent = "x", lines = new[] { new { code = 1, unit_price = "y" } } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Contains("purchase_order_id", await missing.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, malformed.StatusCode);
        Assert.Contains("lines.0.unit_price", await malformed.ErrorKeysAsync());
    }

    [Fact]
    public async Task Evaluations_ListsTheLatestPeriodFirstAndFiltersBySupplier()
    {
        var world = await factory.SeedProcurementWorldAsync("EvList");
        var alpha = await factory.AddSupplierAsync(world.Tenant, "A", "Alpha");
        var beta = await factory.AddSupplierAsync(world.Tenant, "B", "Beta");
        var early = await factory.AddEvaluationAsync(world.Tenant, alpha, new DateOnly(2026, 1, 1), "B");
        var late = await factory.AddEvaluationAsync(world.Tenant, alpha, new DateOnly(2026, 4, 1), "A");
        var other = await factory.AddEvaluationAsync(world.Tenant, beta, new DateOnly(2026, 2, 1), "C");
        var foreignSupplier = await factory.AddSupplierAsync(world.Foreign, "F", "Foreign");
        _ = await factory.AddEvaluationAsync(world.Foreign, foreignSupplier, new DateOnly(2026, 5, 1));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var all = await http.ReadDataAsync(EvaluationsRoot);
        var filtered = await http.ReadDataAsync($"{EvaluationsRoot}?supplier_id={beta}");
        var paged = await http.ReadDataAsync($"{EvaluationsRoot}?per_page=1&page=2");

        Assert.Equal([late.ToString(), other.ToString(), early.ToString()], all.EnumerateArray().Select(e => e.GetProperty("id").GetString()));
        Assert.Equal(other.ToString(), Assert.Single(filtered.EnumerateArray()).GetProperty("id").GetString());
        Assert.Equal(1, paged.GetArrayLength());
    }
}
