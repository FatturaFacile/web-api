// <copyright file="IntrastatProductProfilesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Intrastat;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The INTRASTAT profiles of the products, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class IntrastatProductProfilesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Profiles = IntrastatTestSupport.Root + "/product-profiles";

    /// <summary>A profile is created, changed field by field, listed with the name of the product and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Profile_IsCreatedChangedListedAndDeleted()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatProfiles");
        var product = await factory.AddProductAsync(world.Tenant, "IP-1", "Laptop");
        var global = await factory.AddProductAsync(tenantId: null, "IP-2", "Cable");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PutJsonAsync($"{Profiles}/{product}", new
        {
            supply_kind = "goods",
            cn8_code = "84713000",
            net_mass_kg = 1.25,
            supplementary_units_per_unit = "2",
            origin_country_code = "CN",
            origin_province_code = "MI",
        });
        using var changed = await client.PutJsonAsync($"{Profiles}/{product}", new { supply_kind = "services", service_code = "620100", cn8_code = (string?)null, net_mass_kg = (decimal?)null });
        using var forGlobal = await client.PutJsonAsync($"{Profiles}/{global}", new { supply_kind = "goods" });
        using var listed = await client.GetAtAsync(Profiles);
        using var values = await client.GetAtAsync(Profiles + "?grid_values=supply_kind");
        using var deleted = await client.DeleteAtAsync($"{Profiles}/{product}");
        using var deletedAgain = await client.DeleteAtAsync($"{Profiles}/{product}");
        using var recreated = await client.PutJsonAsync($"{Profiles}/{product}", new { supply_kind = "goods" });

        var first = await created.IntrastatDataAsync();
        Assert.Equal(product, Guid.Parse(first.GetProperty("product_id").GetString()!));
        Assert.Equal("Laptop", first.GetProperty("product_name").GetString());
        Assert.Equal("goods", first.GetProperty("supply_kind").GetString());
        Assert.Equal("84713000", first.GetProperty("cn8_code").GetString());
        Assert.Equal(1.25m, first.GetProperty("net_mass_kg").GetDecimal());
        Assert.Equal(2m, first.GetProperty("supplementary_units_per_unit").GetDecimal());
        Assert.Equal("CN", first.GetProperty("origin_country_code").GetString());
        Assert.Equal("MI", first.GetProperty("origin_province_code").GetString());
        var second = await changed.IntrastatDataAsync();
        Assert.Equal(first.Id(), second.Id());
        Assert.Equal("services", second.GetProperty("supply_kind").GetString());
        Assert.Equal("620100", second.GetProperty("service_code").GetString());
        Assert.Equal(JsonValueKind.Null, second.GetProperty("cn8_code").ValueKind);
        Assert.Equal(JsonValueKind.Null, second.GetProperty("net_mass_kg").ValueKind);
        Assert.Equal(2m, second.GetProperty("supplementary_units_per_unit").GetDecimal());
        Assert.Equal("CN", second.GetProperty("origin_country_code").GetString());
        Assert.Equal("Cable", (await forGlobal.IntrastatDataAsync()).GetProperty("product_name").GetString());
        var page = await listed.ReadJsonAsync();
        Assert.Equal(2, page.GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(["Cable", "Laptop"], page.GetProperty("data").EnumerateArray().Select(r => r.GetProperty("product_name").GetString()).Order().ToArray());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        Assert.Equal("intrastat_product_profile_not_found", (await deletedAgain.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.NotEqual(first.Id(), (await recreated.IntrastatDataAsync()).Id());
        Assert.Equal(3, (await factory.ReadProfileRowsAsync(world.Tenant)).Count);
    }

    /// <summary>A product that does not exist, or that is another company's, has no profile.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Profile_NeedsAProductOfTheCompany()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatProfilesProduct");
        var foreign = await factory.AddProductAsync(world.Foreign, "IP-3", "Other");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var missing = await client.PutJsonAsync($"{Profiles}/{Guid.NewGuid()}", new { supply_kind = "goods" });
        using var other = await client.PutJsonAsync($"{Profiles}/{foreign}", new { supply_kind = "goods" });
        using var noProfile = await client.DeleteAtAsync($"{Profiles}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal("intrastat_product_not_found", (await missing.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, noProfile.StatusCode);
    }

    /// <summary>The body of a profile is checked.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Profile_ValidatesTheBody()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatProfilesBody");
        var product = await factory.AddProductAsync(world.Tenant, "IP-4", "Checked");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = $"{Profiles}/{product}";

        using var empty = await client.PutJsonAsync(path, new { });
        using var nullKind = await client.PutJsonAsync(path, new { supply_kind = (string?)null });
        using var formats = await client.PutJsonAsync(path, new
        {
            supply_kind = "digital",
            cn8_code = "1234",
            net_mass_kg = -1,
            supplementary_units_per_unit = 10000000000m,
            service_code = "12",
            origin_country_code = "cn",
            origin_province_code = "MIL",
        });
        using var notNumbers = await client.PutJsonAsync(path, new { supply_kind = "goods", net_mass_kg = "heavy", supplementary_units_per_unit = new[] { 1 } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True((await empty.ReadJsonAsync()).HasError("supply_kind"));
        Assert.True((await nullKind.ReadJsonAsync()).HasError("supply_kind"));
        var body = await formats.ReadJsonAsync();
        foreach (var key in new[] { "supply_kind", "cn8_code", "net_mass_kg", "supplementary_units_per_unit", "service_code", "origin_country_code", "origin_province_code" })
        {
            Assert.True(body.HasError(key), key);
        }

        var numbers = await notNumbers.ReadJsonAsync();
        Assert.True(numbers.HasError("net_mass_kg"));
        Assert.True(numbers.HasError("supplementary_units_per_unit"));
        Assert.Empty(await factory.ReadProfileRowsAsync(world.Tenant));
    }

    /// <summary>The routes need a session and the module, writes need write access, and only the profiles of the company are listed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Profiles_AreProtected()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatProfilesAccess");
        var product = await factory.AddProductAsync(world.Tenant, "IP-5", "Mine");
        var foreignProduct = await factory.AddProductAsync(world.Foreign, "IP-6", "Theirs");
        _ = await factory.AddProfileRowAsync(world.Tenant, product);
        _ = await factory.AddProfileRowAsync(world.Foreign, foreignProduct);
        var deniedEmail = await factory.AddIntrastatDeniedMemberAsync(world.Tenant);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var unauthenticated = await anonymous.GetAtAsync(Profiles);
        using var forbidden = await denied.GetAtAsync(Profiles);
        using var forbiddenWrite = await denied.PutJsonAsync($"{Profiles}/{product}", new { supply_kind = "goods" });
        using var readOnly = await reader.PutJsonAsync($"{Profiles}/{product}", new { supply_kind = "goods" });
        using var readOnlyDelete = await reader.DeleteAtAsync($"{Profiles}/{product}");
        using var read = await reader.GetAtAsync(Profiles);

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnlyDelete.StatusCode);
        var page = await read.ReadJsonAsync();
        Assert.Equal(1, page.GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal("Mine", page.GetProperty("data")[0].GetProperty("product_name").GetString());
    }
}
