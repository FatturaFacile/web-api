// <copyright file="IntrastatGenerateTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Crm;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The generation of the INTRASTAT declarations from the invoices, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class IntrastatGenerateTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Generate = IntrastatTestSupport.Declarations + "/generate";

    /// <summary>The sales of a month to partners in other member states become lines; credit notes become corrections.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Generate_BuildsTheSalesOfAMonth()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatGenerateSales");
        var german = await factory.AddPartnerAsync(world.Tenant, "Berlin GmbH", "DE", "DE 123456789");
        var french = await factory.AddPartnerAsync(world.Tenant, "Paris SARL", "FR", "FR98765432109");
        var american = await factory.AddPartnerAsync(world.Tenant, "Texas Inc", "US", "US123");
        var italian = await factory.AddPartnerAsync(world.Tenant, "Milano Srl", "IT", "IT01234567890");
        var february = await factory.AddSalesInvoiceAsync(world.Tenant, german, "INV-FEB", new DateOnly(2026, 2, 10), [new("Old goods", 400m, "84713000")]);
        _ = await factory.AddSalesInvoiceAsync(
            world.Tenant,
            german,
            "INV-1",
            new DateOnly(2026, 3, 5),
            [new("Laptops", 1000.40m, "8471300000", "CN"), new("Docking stations", 200m, "84713000", "CN"), new("Consulting", 500.50m), new("Free sample", 0m, "84713000")],
            new IntrastatInvoiceOptions { Incoterm = "DAP" });
        _ = await factory.AddSalesInvoiceAsync(world.Tenant, french, "INV-2", new DateOnly(2026, 3, 31), [new("Chargers", 300m, "85044090")]);
        _ = await factory.AddSalesInvoiceAsync(world.Tenant, german, "CN-1", new DateOnly(2026, 3, 20), [new("Returned laptop", 150m, "84713000")], new IntrastatInvoiceOptions { CreditNote = true, Related = february });
        _ = await factory.AddSalesInvoiceAsync(world.Tenant, german, "INV-DRAFT", new DateOnly(2026, 3, 6), [new("Draft", 999m, "84713000")], new IntrastatInvoiceOptions { Post = false });
        _ = await factory.AddSalesInvoiceAsync(world.Tenant, german, "INV-APR", new DateOnly(2026, 4, 1), [new("April", 999m, "84713000")]);
        _ = await factory.AddSalesInvoiceAsync(world.Tenant, american, "INV-US", new DateOnly(2026, 3, 7), [new("Export", 999m, "84713000")]);
        _ = await factory.AddSalesInvoiceAsync(world.Tenant, italian, "INV-IT", new DateOnly(2026, 3, 8), [new("Domestic", 999m, "84713000")]);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostJsonAsync(Generate, new
        {
            flow = "sales",
            year = 2026,
            periodicity = "M",
            period = 3,
            includes_statistical_data = true,
            has_annual_flows_above_20_million = true,
            unclassified_as = "services",
            defaults = new { transaction_nature_a = "2", transport_mode = "3", province_code = "MI", service_code = "620100", payment_country_code = "CH" },
        });

        var declaration = await response.IntrastatDataAsync(HttpStatusCode.Created);
        Assert.Equal("draft", declaration.GetProperty("status").GetString());
        Assert.Equal("INTRA-1", declaration.GetProperty("model").GetString());
        Assert.Equal(1, declaration.GetProperty("reference_number").GetInt32());
        var lines = declaration.GetProperty("lines").EnumerateArray().ToList();
        Assert.Equal([1, 1, 2, 3], lines.Select(l => l.GetProperty("section").GetInt32()));
        var laptops = lines[0];
        Assert.Equal("DE", laptops.GetProperty("partner_country_code").GetString());
        Assert.Equal("123456789", laptops.GetProperty("partner_vat_number").GetString());
        Assert.Equal("84713000", laptops.GetProperty("cn8_code").GetString());
        Assert.Equal(1200, laptops.GetProperty("amount_eur").GetInt64());
        Assert.Equal("2", laptops.GetProperty("transaction_nature_a").GetString());
        Assert.Equal("1", laptops.GetProperty("transaction_nature_b").GetString());
        Assert.Equal("D", laptops.GetProperty("delivery_terms").GetString());
        Assert.Equal("3", laptops.GetProperty("transport_mode").GetString());
        Assert.Equal("MI", laptops.GetProperty("province_code").GetString());
        Assert.Equal("CN", laptops.GetProperty("origin_country_code").GetString());
        Assert.Equal("DE", laptops.GetProperty("goods_country_code").GetString());
        Assert.Equal("INV-1", laptops.GetProperty("source_documents")[0].GetString());
        Assert.Equal("FR", lines[1].GetProperty("partner_country_code").GetString());
        Assert.Equal(300, lines[1].GetProperty("amount_eur").GetInt64());
        var correction = lines[2];
        Assert.Equal("-", correction.GetProperty("sign").GetString());
        Assert.Equal(150, correction.GetProperty("amount_eur").GetInt64());
        Assert.Equal(2026, correction.GetProperty("corrected_year").GetInt32());
        Assert.Equal(2, correction.GetProperty("corrected_month").GetInt32());
        Assert.Equal(JsonValueKind.Null, correction.GetProperty("corrected_quarter").ValueKind);
        var service = lines[3];
        Assert.Equal(501, service.GetProperty("amount_eur").GetInt64());
        Assert.Equal("620100", service.GetProperty("service_code").GetString());
        Assert.Equal("I", service.GetProperty("supply_mode").GetString());
        Assert.Equal("CH", service.GetProperty("payment_country_code").GetString());
        Assert.Equal("INV-1", service.GetProperty("invoice_number").GetString());
        Assert.Equal("2026-03-05", service.GetProperty("invoice_date").GetString());
        var totals = declaration.GetProperty("sections").EnumerateArray().Select(s => s.GetProperty("total_eur").GetInt64()).ToArray();
        Assert.Equal([1500, -150, 501, 0], totals);
        var report = declaration.GetProperty("generation_report");
        Assert.Equal(3, report.GetProperty("documents_considered").GetInt32());
        Assert.Equal(6, report.GetProperty("rows_read").GetInt32());
        Assert.Equal(4, report.GetProperty("lines_generated").GetInt32());
        Assert.Equal("2026-03-01", report.GetProperty("from").GetString());
        Assert.Equal("2026-03-31", report.GetProperty("to").GetString());
        var skipped = report.GetProperty("skipped").EnumerateArray().Single();
        Assert.Equal("zero_amount", skipped.GetProperty("reason").GetString());
        Assert.Equal("INV-1", skipped.GetProperty("document").GetString());
        Assert.Equal(new[] { "net_mass_missing" }, report.GetProperty("warnings").EnumerateArray().Select(w => w.GetString()).ToArray());
        Assert.Equal(4, (await factory.ReadLineRowsAsync(Guid.Parse(declaration.Id()))).Count);
    }

    /// <summary>Rows without a CN8 code are skipped unless the request says what they are, and the report tells what is missing.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Generate_SkipsWhatItCannotClassifyAndWarns()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatGenerateSkips");
        var partner = await factory.AddPartnerAsync(world.Tenant, "Wien GmbH", "AT", null);
        _ = await factory.AddSalesInvoiceAsync(world.Tenant, partner, "INV-A", new DateOnly(2026, 5, 3), [new("Advice", 100m), new("Goods", 50m, "12345678")]);
        _ = await factory.AddSalesInvoiceAsync(world.Tenant, partner, "INV-B", new DateOnly(2026, 5, 4), [new("Help", 70m)]);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var skipping = await client.PostJsonAsync(Generate, new { flow = "sales", year = 2026, periodicity = "M", period = 5, includes_statistical_data = true });
        using var asGoods = await client.PostJsonAsync(Generate, new { flow = "sales", year = 2026, periodicity = "M", period = 5, includes_statistical_data = true, unclassified_as = "goods" });
        using var asServices = await client.PostJsonAsync(Generate, new { flow = "sales", year = 2026, periodicity = "M", period = 5, includes_statistical_data = true, unclassified_as = "services" });

        var skippedDeclaration = await skipping.IntrastatDataAsync(HttpStatusCode.Created);
        Assert.Equal(1, skippedDeclaration.GetProperty("lines").GetArrayLength());
        var skippedRows = skippedDeclaration.GetProperty("generation_report").GetProperty("skipped").EnumerateArray().ToList();
        Assert.Equal(2, skippedRows.Count);
        Assert.All(skippedRows, r => Assert.Equal("unclassified", r.GetProperty("reason").GetString()));
        Assert.Equal(JsonValueKind.Null, skippedDeclaration.GetProperty("lines")[0].GetProperty("partner_vat_number").ValueKind);
        var goods = await asGoods.IntrastatDataAsync(HttpStatusCode.Created);
        Assert.Equal(2, goods.GetProperty("reference_number").GetInt32());
        var goodsWarnings = goods.GetProperty("generation_report").GetProperty("warnings").EnumerateArray().Select(w => w.GetString()).ToArray();
        Assert.Equal(new[] { "net_mass_missing", "goods_without_cn8" }, goodsWarnings);
        Assert.Equal(220, goods.GetProperty("sections")[0].GetProperty("total_eur").GetInt64());
        var services = await asServices.IntrastatDataAsync(HttpStatusCode.Created);
        var serviceWarnings = services.GetProperty("generation_report").GetProperty("warnings").EnumerateArray().Select(w => w.GetString()).ToArray();
        Assert.Equal(new[] { "net_mass_missing", "services_without_service_code" }, serviceWarnings);
        Assert.Equal(3, services.GetProperty("lines").GetArrayLength());
    }

    /// <summary>A quarter spans three months, a credit note names the quarter it corrects, and a foreign currency is converted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Generate_BuildsAQuarterAndConvertsTheCurrency()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatGenerateQuarter");
        var partner = await factory.AddPartnerAsync(world.Tenant, "Madrid SL", "ES", "ESB12345678");
        var november = await factory.AddSalesInvoiceAsync(world.Tenant, partner, "INV-NOV", new DateOnly(2025, 11, 20), [new("Old", 80m, "11112222")]);
        _ = await factory.AddSalesInvoiceAsync(world.Tenant, partner, "INV-JAN", new DateOnly(2026, 1, 15), [new("Goods", 1000m, "33334444")], new IntrastatInvoiceOptions { Currency = "USD", Rate = 0.9m });
        _ = await factory.AddSalesInvoiceAsync(world.Tenant, partner, "INV-MAR", new DateOnly(2026, 3, 31), [new("Goods", 100m, "33334444")]);
        _ = await factory.AddSalesInvoiceAsync(world.Tenant, partner, "CN-Q1", new DateOnly(2026, 2, 1), [new("Return", 20m, "11112222")], new IntrastatInvoiceOptions { CreditNote = true, Related = november });
        _ = await factory.AddSalesInvoiceAsync(world.Tenant, partner, "CN-NOREL", new DateOnly(2026, 2, 2), [new("Return", 10m, "11112222")], new IntrastatInvoiceOptions { CreditNote = true });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostJsonAsync(Generate, new { flow = "sales", year = 2026, periodicity = "T", period = 1 });

        var declaration = await response.IntrastatDataAsync(HttpStatusCode.Created);
        var lines = declaration.GetProperty("lines").EnumerateArray().ToList();
        var goods = lines.Where(l => l.GetProperty("section").GetInt32() == 1).ToList();
        Assert.Single(goods);
        Assert.Equal(1000, goods[0].GetProperty("amount_eur").GetInt64());
        Assert.Equal(1100, goods[0].GetProperty("amount_currency").GetInt64());
        Assert.Equal("2026-01-01", declaration.GetProperty("generation_report").GetProperty("from").GetString());
        Assert.Equal("2026-03-31", declaration.GetProperty("generation_report").GetProperty("to").GetString());
        var corrections = lines.Where(l => l.GetProperty("section").GetInt32() == 2).ToList();
        Assert.Equal(2, corrections.Count);
        var related = corrections.Single(c => c.GetProperty("corrected_year").GetInt32() == 2025);
        Assert.Equal(4, related.GetProperty("corrected_quarter").GetInt32());
        Assert.Equal(JsonValueKind.Null, related.GetProperty("corrected_month").ValueKind);
        var own = corrections.Single(c => c.GetProperty("corrected_year").GetInt32() == 2026);
        Assert.Equal(1, own.GetProperty("corrected_quarter").GetInt32());
    }

    /// <summary>Purchases are read from the received invoices of the suppliers in other member states.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Generate_BuildsThePurchasesOfAMonth()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatGeneratePurchases");
        var spanish = await factory.AddPartnerAsync(world.Tenant, "Madrid SL", "ES", "ESB12345678", ContactTypes.Supplier);
        var swiss = await factory.AddPartnerAsync(world.Tenant, "Zurich AG", "CH", null, ContactTypes.Supplier);
        _ = await factory.AddPurchaseInvoiceAsync(world.Tenant, spanish, "P-1", new DateOnly(2026, 6, 10), [new("Parts", 100.5m), new("Packaging", 20m)]);
        _ = await factory.AddPurchaseInvoiceAsync(world.Tenant, spanish, "P-2", new DateOnly(2026, 6, 12), [new("Foreign parts", 100m)], new IntrastatInvoiceOptions { Currency = "USD", Rate = 0.5m });
        _ = await factory.AddPurchaseInvoiceAsync(world.Tenant, spanish, "P-CN", new DateOnly(2026, 6, 20), [new("Returned", 30m)], new IntrastatInvoiceOptions { CreditNote = true });
        _ = await factory.AddPurchaseInvoiceAsync(world.Tenant, spanish, "P-JULY", new DateOnly(2026, 7, 1), [new("July", 30m)]);
        _ = await factory.AddPurchaseInvoiceAsync(world.Tenant, swiss, "P-CH", new DateOnly(2026, 6, 11), [new("Swiss", 500m)]);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostJsonAsync(Generate, new { flow = "purchases", year = 2026, periodicity = "M", period = 6, unclassified_as = "goods" });

        var declaration = await response.IntrastatDataAsync(HttpStatusCode.Created);
        Assert.Equal("INTRA-2", declaration.GetProperty("model").GetString());
        var lines = declaration.GetProperty("lines").EnumerateArray().ToList();
        Assert.Equal([1, 2], lines.Select(l => l.GetProperty("section").GetInt32()));
        Assert.Equal(171, lines[0].GetProperty("amount_eur").GetInt64());
        Assert.Equal(221, lines[0].GetProperty("amount_currency").GetInt64());
        Assert.Equal("ES", lines[0].GetProperty("goods_country_code").GetString());
        Assert.Equal("ES", lines[0].GetProperty("partner_country_code").GetString());
        Assert.Equal("B12345678", lines[0].GetProperty("partner_vat_number").GetString());
        Assert.Equal(new[] { "P-1", "P-2" }, lines[0].GetProperty("source_documents").EnumerateArray().Select(d => d.GetString()).ToArray());
        Assert.Equal("-", lines[1].GetProperty("sign").GetString());
        Assert.Equal(30, lines[1].GetProperty("amount_eur").GetInt64());
        Assert.Equal(3, declaration.GetProperty("generation_report").GetProperty("documents_considered").GetInt32());
    }

    /// <summary>A period without invoices makes an empty declaration, and long invoice numbers are cut for the services.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Generate_MakesAnEmptyDeclarationAndCutsLongNumbers()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatGenerateEmpty");
        var partner = await factory.AddPartnerAsync(world.Tenant, "Lisboa Lda", "PT", "PT123456789");
        _ = await factory.AddSalesInvoiceAsync(world.Tenant, partner, "VERY-LONG-INVOICE-NUMBER-2026", new DateOnly(2026, 8, 3), [new("Service", 75m)]);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostJsonAsync(Generate, new { flow = "purchases", year = 2026, periodicity = "M", period = 8 });
        using var service = await client.PostJsonAsync(Generate, new { flow = "sales", year = 2026, periodicity = "M", period = 8, unclassified_as = "services" });

        var emptyDeclaration = await empty.IntrastatDataAsync(HttpStatusCode.Created);
        Assert.Equal(0, emptyDeclaration.GetProperty("lines").GetArrayLength());
        Assert.Equal(0, emptyDeclaration.GetProperty("generation_report").GetProperty("documents_considered").GetInt32());
        var line = (await service.IntrastatDataAsync(HttpStatusCode.Created)).GetProperty("lines")[0];
        Assert.Equal("VERY-LONG-INVOI", line.GetProperty("invoice_number").GetString());
    }

    /// <summary>The body of the generation is validated.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Generate_ValidatesTheBody()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatGenerateInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostJsonAsync(Generate, new { });
        using var invalid = await client.PostJsonAsync(Generate, new
        {
            flow = "other",
            year = 2009,
            periodicity = "Q",
            period = 13,
            unclassified_as = "things",
            defaults = new
            {
                transaction_nature_a = "Z",
                transaction_nature_b = "12",
                delivery_terms = "XXX",
                transport_mode = "6",
                province_code = "mi",
                payment_country_code = "D",
                service_code = "12",
            },
        });
        using var quarter = await client.PostJsonAsync(Generate, new { flow = "sales", year = 2026, periodicity = "T", period = 5, includes_statistical_data = true });
        using var typed = await client.PostJsonAsync(Generate, new { flow = 1, year = "this", defaults = new { service_code = 1 } });
        using var notAnObject = await client.PostJsonAsync(Generate, new { flow = "sales", year = 2026, periodicity = "M", period = 1, defaults = "none" });

        var emptyBody = await empty.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(emptyBody.HasError("flow") && emptyBody.HasError("year") && emptyBody.HasError("periodicity") && emptyBody.HasError("period"));
        var invalidBody = await invalid.ReadJsonAsync();
        foreach (var field in new[]
        {
            "flow", "year", "periodicity", "period", "unclassified_as", "defaults.transaction_nature_a", "defaults.transaction_nature_b",
            "defaults.delivery_terms", "defaults.transport_mode", "defaults.province_code", "defaults.payment_country_code", "defaults.service_code",
        })
        {
            Assert.True(invalidBody.HasError(field), field);
        }

        Assert.True((await quarter.ReadJsonAsync()).HasError("period"));
        var typedBody = await typed.ReadJsonAsync();
        Assert.True(typedBody.HasError("flow") && typedBody.HasError("year") && typedBody.HasError("defaults.service_code"));
        Assert.True((await notAnObject.ReadJsonAsync()).HasError("defaults"));
        Assert.Empty(await factory.ReadDeclarationRowsAsync(world.Tenant));
    }
}
