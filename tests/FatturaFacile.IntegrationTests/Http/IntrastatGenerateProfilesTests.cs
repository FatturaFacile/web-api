// <copyright file="IntrastatGenerateProfilesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Intrastat;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The generation of the INTRASTAT declarations with the profiles of the products, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class IntrastatGenerateProfilesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Generate = IntrastatTestSupport.Declarations + "/generate";

    /// <summary>The profile of a product tells the CN8 code, the net mass, the units, the origin and the service code of the rows that sell it.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Generate_ReadsTheProfilesOfTheProducts()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatGenerateProfiles");
        var laptop = await factory.AddProductAsync(world.Tenant, "GP-1", "Laptop");
        var consulting = await factory.AddProductAsync(world.Tenant, "GP-2", "Consulting");
        var mug = await factory.AddProductAsync(world.Tenant, "GP-3", "Mug");
        var bare = await factory.AddProductAsync(world.Tenant, "GP-4", "Bare");
        _ = await factory.AddProfileRowAsync(world.Tenant, laptop, p => (p.SupplyKind, p.Cn8Code, p.NetMassKg, p.SupplementaryUnitsPerUnit, p.OriginCountryCode, p.OriginProvinceCode) = (IntrastatSupplyKinds.Goods, "84713000", 1.5m, 2m, "CN", "MI"));
        _ = await factory.AddProfileRowAsync(world.Tenant, consulting, p => (p.SupplyKind, p.ServiceCode) = (IntrastatSupplyKinds.Services, "620100"));
        _ = await factory.AddProfileRowAsync(world.Tenant, mug, p => (p.SupplyKind, p.NetMassKg) = (IntrastatSupplyKinds.Goods, 0.1m));
        var german = await factory.AddPartnerAsync(world.Tenant, "Berlin GmbH", "DE", "DE 123456789");
        _ = await factory.AddSalesInvoiceAsync(
            world.Tenant,
            german,
            "INV-1",
            new DateOnly(2026, 3, 5),
            [
                new("Laptops", 1000m, Product: laptop, Quantity: 4m),
                new("Consulting", 500m, Product: consulting),
                new("Mugs", 30m, Product: mug, Quantity: 3m),
                new("Cables", 80m, Taric: "85444290", Product: laptop, Quantity: 2m),
                new("Bare", 60m, Taric: "39269097", Product: bare),
            ]);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostJsonAsync(Generate, new
        {
            flow = "sales",
            year = 2026,
            periodicity = "M",
            period = 3,
            includes_statistical_data = true,
            defaults = new { province_code = "RM", service_code = "999999" },
        });

        var declaration = await response.IntrastatDataAsync(HttpStatusCode.Created);
        var lines = declaration.GetProperty("lines").EnumerateArray().ToList();
        Assert.Equal(5, lines.Count);
        var byInvoiceRow = lines.ToDictionary(l => (l.GetProperty("section").GetInt32(), l.GetProperty("cn8_code").GetString()));
        var laptops = byInvoiceRow[(1, "84713000")];
        Assert.Equal(6, laptops.GetProperty("net_mass_kg").GetInt64());
        Assert.Equal(8, laptops.GetProperty("supplementary_units").GetInt64());
        Assert.Equal("CN", laptops.GetProperty("origin_country_code").GetString());
        Assert.Equal("MI", laptops.GetProperty("province_code").GetString());
        var cables = byInvoiceRow[(1, "85444290")];
        Assert.Equal(3, cables.GetProperty("net_mass_kg").GetInt64());
        Assert.Equal(4, cables.GetProperty("supplementary_units").GetInt64());
        var bareLine = byInvoiceRow[(1, "39269097")];
        Assert.Equal(JsonValueKind.Null, bareLine.GetProperty("net_mass_kg").ValueKind);
        Assert.Equal("RM", bareLine.GetProperty("province_code").GetString());
        var mugs = byInvoiceRow[(1, null)];
        Assert.Equal(1, mugs.GetProperty("net_mass_kg").GetInt64());
        Assert.Equal(JsonValueKind.Null, mugs.GetProperty("supplementary_units").ValueKind);
        var service = byInvoiceRow[(3, null)];
        Assert.Equal("620100", service.GetProperty("service_code").GetString());
        var warnings = declaration.GetProperty("generation_report").GetProperty("warnings").EnumerateArray().Select(w => w.GetString()).ToArray();
        Assert.Equal(new[] { "net_mass_missing", "goods_without_cn8" }, warnings);
    }

    /// <summary>When every goods line has a net mass the warning is not raised.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Generate_DoesNotWarnWhenEveryLineHasANetMass()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatGenerateMass");
        var laptop = await factory.AddProductAsync(world.Tenant, "GM-1", "Laptop");
        _ = await factory.AddProfileRowAsync(world.Tenant, laptop, p => (p.Cn8Code, p.NetMassKg) = ("84713000", 2m));
        var german = await factory.AddPartnerAsync(world.Tenant, "Berlin GmbH", "DE", "DE 123456789");
        _ = await factory.AddSalesInvoiceAsync(world.Tenant, german, "INV-1", new DateOnly(2026, 3, 5), [new("Laptops", 1000m, Product: laptop, Quantity: 2m)]);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostJsonAsync(Generate, new { flow = "sales", year = 2026, periodicity = "M", period = 3, includes_statistical_data = true });

        var declaration = await response.IntrastatDataAsync(HttpStatusCode.Created);
        Assert.Equal(4, declaration.GetProperty("lines")[0].GetProperty("net_mass_kg").GetInt64());
        Assert.Equal(0, declaration.GetProperty("generation_report").GetProperty("warnings").GetArrayLength());
    }

    /// <summary>The profile of a product that is deleted is not used.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Generate_IgnoresADeletedProfile()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatGenerateDeleted");
        var laptop = await factory.AddProductAsync(world.Tenant, "GD-1", "Laptop");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var saved = await client.PutJsonAsync($"{IntrastatTestSupport.Root}/product-profiles/{laptop}", new { supply_kind = "goods", cn8_code = "84713000", net_mass_kg = 2 });
        using var removed = await client.DeleteAtAsync($"{IntrastatTestSupport.Root}/product-profiles/{laptop}");
        var german = await factory.AddPartnerAsync(world.Tenant, "Berlin GmbH", "DE", "DE 123456789");
        _ = await factory.AddSalesInvoiceAsync(world.Tenant, german, "INV-1", new DateOnly(2026, 3, 5), [new("Laptops", 1000m, Taric: "85444290", Product: laptop, Quantity: 2m)]);

        using var response = await client.PostJsonAsync(Generate, new { flow = "sales", year = 2026, periodicity = "M", period = 3, includes_statistical_data = true });

        var declaration = await response.IntrastatDataAsync(HttpStatusCode.Created);
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.Equal(JsonValueKind.Null, declaration.GetProperty("lines")[0].GetProperty("net_mass_kg").ValueKind);
        Assert.Equal("85444290", declaration.GetProperty("lines")[0].GetProperty("cn8_code").GetString());
    }
}
