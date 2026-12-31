// <copyright file="LedgerTaxSettlementsExportsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Xml.Linq;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.VatTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerTaxSettlementsExportsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task F24_ReturnsThePaymentData()
    {
        using var world = await factory.SeedVatWorldAsync("TsF24");
        _ = await factory.PostSaleAsync(world, "2026-03-10", 1000m);
        var settlement = await world.Client.CalculateMonthAsync(3);

        using var response = await world.Client.GetAtAsync($"{TaxSettlementsRoot}/{settlement.Id()}/f24");
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("6003", "2026-04-16", "220.00", "2026-03"), (data.GetProperty("tax_code").GetString(), data.GetProperty("due_date").GetString(), data.GetProperty("amount").GetString(), data.GetProperty("reference_period").GetString()));
    }

    [Fact]
    public async Task Lipe_NeedsTheVatNumberOfTheCompanyAndThenDownloadsTheXml()
    {
        using var world = await factory.SeedVatWorldAsync("TsLipe");
        _ = await factory.PostSaleAsync(world, "2026-03-10", 1000m);
        var settlement = await world.Client.CalculateMonthAsync(3);
        var path = $"{TaxSettlementsRoot}/{settlement.Id()}/lipe";
        await factory.SetTenantAsync(world.World.Tenant, "IT", null, null);

        using var refused = await world.Client.GetAtAsync(path);
        await factory.SetTenantAsync(world.World.Tenant, "IT", "RSSMRA80A01H501U", "IT12345678901");
        using var response = await world.Client.GetAtAsync(path);
        var xml = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("application/xml", "ITRSSMRA80A01H501U_LI_26M03.xml"), (response.Content.Headers.ContentType?.MediaType, response.Content.Headers.ContentDisposition?.FileName));
        Assert.Contains("12345678901", xml, StringComparison.Ordinal);
        Assert.Equal("no-store, max-age=0", response.Headers.CacheControl?.ToString());
    }

    [Fact]
    public async Task SwissDocuments_AreMadeForASwissCompany()
    {
        using var world = await factory.SeedVatWorldAsync("TsSwiss");
        await factory.SetTenantAsync(world.World.Tenant, "CH", null, "CHE-123.456.789");
        _ = await factory.PostSaleAsync(world, "2026-03-10", 1000m, 8.1m);
        var settlement = await world.Client.CalculateMonthAsync(3);
        var path = $"{TaxSettlementsRoot}/{settlement.Id()}";

        using var csv = await world.Client.GetAtAsync(path + "/statement");
        using var pdf = await world.Client.GetAtAsync(path + "/statement?format=pdf");
        using var xml = await world.Client.GetAtAsync(path + "/swiss-xml");

        Assert.Equal(("CH", 7), (settlement.GetProperty("country").GetString(), settlement.GetProperty("estv_boxes").GetArrayLength()));
        Assert.Equal(HttpStatusCode.OK, csv.StatusCode);
        Assert.Equal("text/csv", csv.Content.Headers.ContentType?.MediaType);
        Assert.StartsWith("box,description,amount", await csv.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);
        Assert.StartsWith("%PDF-1.4", Encoding.Latin1.GetString(await pdf.Content.ReadAsByteArrayAsync()), StringComparison.Ordinal);
        Assert.Equal("application/xml", xml.Content.Headers.ContentType?.MediaType);
        var root = XDocument.Parse(await xml.Content.ReadAsStringAsync()).Root!;
        Assert.Equal(("EstvVatReturn", "2026-03", "CHE-123.456.789"), (root.Name.LocalName, root.Attribute("period")!.Value, root.Element("Uid")!.Value));
    }

    [Fact]
    public async Task SwissDocuments_AreRefusedForAnItalianSettlement()
    {
        using var world = await factory.SeedVatWorldAsync("TsNotSwiss");
        await factory.SetCountryAsync(world.World.Tenant, "IT", "EUR");
        var settlement = await world.Client.CalculateMonthAsync(3);
        var path = $"{TaxSettlementsRoot}/{settlement.Id()}";

        using var statement = await world.Client.GetAtAsync(path + "/statement");
        using var xml = await world.Client.GetAtAsync(path + "/swiss-xml");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, statement.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, xml.StatusCode);
    }

    [Fact]
    public async Task Exports_OfAMissingSettlementAreNotFound()
    {
        using var world = await factory.SeedVatWorldAsync("TsExportMissing");
        var id = Guid.NewGuid();

        foreach (var suffix in new[] { "f24", "lipe", "statement", "swiss-xml" })
        {
            using var response = await world.Client.GetAtAsync($"{TaxSettlementsRoot}/{id}/{suffix}");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}
