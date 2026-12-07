// <copyright file="SwissVatTaxCodesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.SwissVatTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SwissVatTaxCodesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task SssSectors_ListsTheFlatRateCatalog()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvtSectors");

        var data = await world.Client.ReadDataAsync(SectorsRoot);

        Assert.True(data.GetArrayLength() >= 5);
        var first = data[0];
        Assert.Equal(JsonValueKind.String, first.GetProperty("code").ValueKind);
        Assert.True(first.GetProperty("rate_percent").AsDecimal() > 0m);
    }

    [Fact]
    public async Task TaxCodes_AreCreatedWithDefaultsAndListedWithTheSharedOnes()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvtList");
        var shared = "G" + Guid.NewGuid().ToString("N")[..8];
        _ = await factory.AddGlobalTaxCodeAsync(shared);

        using var created = await world.Client.PostAsJsonAsync(TaxCodesRoot, TaxCodeBody("Z-OWN"));
        var json = await created.ReadJsonAsync();
        var list = await world.Client.ReadDataAsync(TaxCodesRoot);

        var data = json.GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("Tax code created successfully", json.GetProperty("message").GetString());
        Assert.Equal(("Z-OWN", false, "none", "8.10", "303", false, true, true, "2024-01-01"), (data.GetProperty("code").GetString(), data.GetProperty("is_global").GetBoolean(), data.GetProperty("exemption_type").GetString(), data.GetProperty("rate_percent").GetString(), data.GetProperty("afc_box").GetString(), data.GetProperty("is_bezugsteuer").GetBoolean(), data.GetProperty("is_input_tax_deductible").GetBoolean(), data.GetProperty("is_active").GetBoolean(), data.GetProperty("effective_from").GetString()));
        Assert.Equal(JsonValueKind.Null, data.GetProperty("effective_to").ValueKind);
        var rows = list.EnumerateArray().ToDictionary(r => r.GetProperty("code").GetString()!, r => r.GetProperty("is_global").GetBoolean());
        Assert.True(rows[shared]);
        Assert.False(rows["Z-OWN"]);
    }

    [Fact]
    public async Task TaxCodes_AreCreatedWithEveryField()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvtFull");

        using var created = await world.Client.PostAsJsonAsync(TaxCodesRoot, new
        {
            code = "FULL",
            name = "Full",
            description = "d",
            rate_type = "reduced",
            exemption_type = "exempt_with_deduction",
            rate_percent = 2.6,
            afc_box = "311",
            is_bezugsteuer = true,
            is_input_tax_deductible = false,
            sss_sector_code = "x",
            effective_from = "2024-01-01",
            effective_to = "2025-12-31",
            is_active = false,
        });

        var data = (await created.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("reduced", "exempt_with_deduction", "2.60", true, false, "x", "2025-12-31", false), (data.GetProperty("rate_type").GetString(), data.GetProperty("exemption_type").GetString(), data.GetProperty("rate_percent").GetString(), data.GetProperty("is_bezugsteuer").GetBoolean(), data.GetProperty("is_input_tax_deductible").GetBoolean(), data.GetProperty("sss_sector_code").GetString(), data.GetProperty("effective_to").GetString(), data.GetProperty("is_active").GetBoolean()));
    }

    [Fact]
    public async Task Create_RefusesADuplicateCodeOfTheTenantOrOfASharedCode()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvtDuplicate");
        var shared = "D" + Guid.NewGuid().ToString("N")[..8];
        _ = await factory.AddGlobalTaxCodeAsync(shared);
        _ = await world.Client.CreateTaxCodeAsync(TaxCodeBody("OWN-1"));

        using var own = await world.Client.PostAsJsonAsync(TaxCodesRoot, TaxCodeBody("OWN-1"));
        using var global = await world.Client.PostAsJsonAsync(TaxCodesRoot, TaxCodeBody(shared));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, own.StatusCode);
        Assert.Equal(["code"], await UsTaxTestSupport.UsTaxErrorKeysAsync(own));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, global.StatusCode);
    }

    [Fact]
    public async Task Update_ChangesTheSuppliedFieldsAndNeverTheCode()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvtUpdate");
        var code = await world.Client.CreateTaxCodeAsync(TaxCodeBody("UPD-1"));

        using var response = await world.Client.PutAsJsonAsync($"{TaxCodesRoot}/{code.Id()}", new { code = "OTHER", name = "Renamed", rate_percent = 7.7, is_active = false, effective_to = "2025-12-31", description = "d" });
        var json = await response.ReadJsonAsync();
        using var untouched = await world.Client.PutAsJsonAsync($"{TaxCodesRoot}/{code.Id()}", new { });

        var data = json.GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Tax code updated successfully", json.GetProperty("message").GetString());
        Assert.Equal(("UPD-1", "Renamed", "7.70", false, "2025-12-31", "d"), (data.GetProperty("code").GetString(), data.GetProperty("name").GetString(), data.GetProperty("rate_percent").GetString(), data.GetProperty("is_active").GetBoolean(), data.GetProperty("effective_to").GetString(), data.GetProperty("description").GetString()));
        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);
    }

    [Fact]
    public async Task Update_OfASharedCodeIsForbiddenAndOfAMissingOrForeignCodeNotFound()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvtForbidden");
        using var other = await factory.SeedSwissVatWorldAsync("SvtForbiddenOther");
        var shared = await factory.AddGlobalTaxCodeAsync("S" + Guid.NewGuid().ToString("N")[..8]);
        var theirs = await other.Client.CreateTaxCodeAsync(TaxCodeBody("THEIRS"));

        using var global = await world.Client.PutAsJsonAsync($"{TaxCodesRoot}/{shared}", new { name = "Hacked" });
        using var missing = await world.Client.PutAsJsonAsync($"{TaxCodesRoot}/{Guid.NewGuid()}", new { name = "x" });
        using var foreign = await world.Client.PutAsJsonAsync($"{TaxCodesRoot}/{theirs.Id()}", new { name = "x" });

        Assert.Equal(HttpStatusCode.Forbidden, global.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
    }

    [Fact]
    public async Task Create_RejectsInvalidBodiesWith422()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvtInvalid");

        using var empty = await world.Client.PostAsJsonAsync(TaxCodesRoot, new { });
        using var values = await world.Client.PostAsJsonAsync(TaxCodesRoot, new { code = new string('c', 41), name = new string('n', 161), rate_type = "x", exemption_type = "x", rate_percent = 101, afc_box = new string('b', 11), effective_from = "2024-01-01", effective_to = "2023-01-01" });
        using var types = await world.Client.PostAsJsonAsync(TaxCodesRoot, new { code = 1, rate_percent = "x", is_active = "x", effective_from = "no" });

        Assert.All(new[] { empty, values, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["afc_box", "code", "effective_from", "name", "rate_percent", "rate_type"], await UsTaxTestSupport.UsTaxErrorKeysAsync(empty));
        Assert.Equal(["afc_box", "code", "effective_to", "exemption_type", "name", "rate_percent", "rate_type"], await UsTaxTestSupport.UsTaxErrorKeysAsync(values));
        Assert.Contains("code", await UsTaxTestSupport.UsTaxErrorKeysAsync(types));
    }

    [Fact]
    public async Task Update_RejectsInvalidBodiesAndAnEndBeforeTheStoredStart()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvtUpdateInvalid");
        var code = await world.Client.CreateTaxCodeAsync(TaxCodeBody("INV-1"));
        var path = $"{TaxCodesRoot}/{code.Id()}";

        using var nulls = await world.Client.PutAsJsonAsync(path, new { name = (string?)null, rate_type = (string?)null, is_active = (bool?)null });
        using var values = await world.Client.PutAsJsonAsync(path, new { rate_type = "x", rate_percent = -1 });
        using var reversed = await world.Client.PutAsJsonAsync(path, new { effective_to = "2023-01-01" });

        Assert.Equal(["is_active", "name", "rate_type"], await UsTaxTestSupport.UsTaxErrorKeysAsync(nulls));
        Assert.Equal(["rate_percent", "rate_type"], await UsTaxTestSupport.UsTaxErrorKeysAsync(values));
        Assert.Equal(["effective_to"], await UsTaxTestSupport.UsTaxErrorKeysAsync(reversed));
    }

    [Fact]
    public async Task TaxCodes_OfAnotherTenantAreInvisible()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvtIsolation");
        using var other = await factory.SeedSwissVatWorldAsync("SvtIsolationOther");
        _ = await other.Client.CreateTaxCodeAsync(TaxCodeBody("PRIVATE-" + Guid.NewGuid().ToString("N")[..6]));

        var own = await world.Client.ReadDataAsync(TaxCodesRoot);

        Assert.DoesNotContain(own.EnumerateArray(), r => r.GetProperty("code").GetString()!.StartsWith("PRIVATE-", StringComparison.Ordinal));
    }
}
