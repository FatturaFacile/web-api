// <copyright file="LedgerVatCodePacksTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.VatTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerVatCodePacksTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Index_ListsThePacksWithNothingImported()
    {
        using var world = await factory.SeedVatWorldAsync("VcpIndex");

        using var response = await world.Client.GetAtAsync(VatCodePacksRoot);
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(["IT", "DE", "FR", "ES", "CH"], data.EnumerateArray().Select(p => p.GetProperty("country").GetString()));
        Assert.All(data.EnumerateArray(), p => Assert.Equal((0, false), (p.GetProperty("imported_count").GetInt32(), p.GetProperty("imported").GetBoolean())));
        Assert.Equal((7, "Italy"), (data[0].GetProperty("code_count").GetInt32(), data[0].GetProperty("name").GetString()));
    }

    [Fact]
    public async Task Import_CreatesTheCodesOfTheCountryAndRepeatingItCreatesNothing()
    {
        using var world = await factory.SeedVatWorldAsync("VcpImport");

        using var first = await world.Client.PostAsJsonAsync(VatCodePacksRoot + "/it/import", new { });
        using var again = await world.Client.PostAsJsonAsync(VatCodePacksRoot + "/IT/import", new { });
        var created = (await first.ReadJsonAsync()).GetProperty("data");
        var repeated = (await again.ReadJsonAsync()).GetProperty("data");
        var packs = await world.Client.ReadDataAsync(VatCodePacksRoot);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(("IT", 7, 0, 7), (created.GetProperty("country").GetString(), created.GetProperty("created").GetInt32(), created.GetProperty("skipped").GetInt32(), created.GetProperty("total").GetInt32()));
        Assert.Equal((0, 7), (repeated.GetProperty("created").GetInt32(), repeated.GetProperty("skipped").GetInt32()));
        Assert.Equal((7, true), (packs[0].GetProperty("imported_count").GetInt32(), packs[0].GetProperty("imported").GetBoolean()));
    }

    [Fact]
    public async Task Options_ListTheImportedCodesToTheMembersWithLedgerAccess()
    {
        const string options = "/api/v1/tax/vat-codes";
        using var world = await factory.SeedVatWorldAsync("VcpOptions");
        var access = await factory.SeedLedgerWorldAsync("VcpOptionsAccess");
        using var denied = await factory.CreateBearerClientAsync(access.DeniedEmail);
        _ = await world.Client.PostAsJsonAsync(VatCodePacksRoot + "/IT/import", new { });

        var codes = await world.Client.ReadDataAsync(options);
        using var refused = await denied.GetAtAsync(options);

        Assert.Equal(7, codes.GetArrayLength());
        Assert.All(codes.EnumerateArray(), c => Assert.NotEqual(Guid.Empty, c.GetProperty("id").GetGuid()));
        Assert.Equal(HttpStatusCode.Forbidden, refused.StatusCode);
    }

    [Fact]
    public async Task Import_ACountryWithoutAPackIsNotFound()
    {
        using var world = await factory.SeedVatWorldAsync("VcpUnknown");

        using var response = await world.Client.PostAsJsonAsync(VatCodePacksRoot + "/XX/import", new { });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Import_WithAnIdempotencyKey_IsReplayed()
    {
        using var world = await factory.SeedVatWorldAsync("VcpIdem");
        var key = "vcp-" + Guid.NewGuid().ToString("N");

        using var first = await world.Client.PostIdempotentAsync(VatCodePacksRoot + "/DE/import", new { }, key);
        using var replay = await world.Client.PostIdempotentAsync(VatCodePacksRoot + "/DE/import", new { }, key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
    }

    [Fact]
    public async Task Packs_AreKeptPerTenant()
    {
        using var world = await factory.SeedVatWorldAsync("VcpIsolation");
        using var other = await factory.SeedVatWorldAsync("VcpIsolationOther");
        _ = await other.Client.PostAsJsonAsync(VatCodePacksRoot + "/FR/import", new { });

        var packs = await world.Client.ReadDataAsync(VatCodePacksRoot);
        using var import = await world.Client.PostAsJsonAsync(VatCodePacksRoot + "/FR/import", new { });

        Assert.Equal(0, packs[2].GetProperty("imported_count").GetInt32());
        Assert.Equal(5, (await import.ReadJsonAsync()).GetProperty("data").GetProperty("created").GetInt32());
    }

    [Fact]
    public async Task Access_IsLimitedByAuthenticationRoleAndModulePermission()
    {
        var world = await factory.SeedLedgerWorldAsync("VcpAccess");
        using var anonymous = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        const string import = VatCodePacksRoot + "/IT/import";

        using var anonymousRead = await anonymous.GetAtAsync(VatCodePacksRoot);
        using var deniedRead = await denied.GetAtAsync(VatCodePacksRoot);
        using var readerRead = await reader.GetAtAsync(VatCodePacksRoot);
        using var anonymousWrite = await anonymous.PostAsJsonAsync(import, new { });
        using var deniedWrite = await denied.PostAsJsonAsync(import, new { });
        using var readerWrite = await reader.PostAsJsonAsync(import, new { });

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerRead.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerWrite.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var response = await client.PostAsJsonAsync(VatCodePacksRoot + "/IT/import", new { });

        Assert.Equal(419, (int)response.StatusCode);
    }
}
