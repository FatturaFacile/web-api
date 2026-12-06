// <copyright file="LedgerAccountTemplatesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerAccountTemplatesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task List_ReturnsTheSixSeededTemplatesWithTheUiCopy()
    {
        var world = await factory.SeedLedgerWorldAsync("TplList");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync(TemplatesRoot);
        var json = await response.ReadJsonAsync();
        var data = json.GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(["ch_kmu_pme", "it_general_ledger", "fr_pcg", "es_pgc", "de_skr03", "de_skr04"], data.EnumerateArray().Select(t => t.GetProperty("key").GetString()));
        var swiss = data[0];
        Assert.Equal(("CH", "CHF", 96), (swiss.GetProperty("country").GetString(), swiss.GetProperty("currency").GetString(), swiss.GetProperty("account_count").GetInt32()));
        Assert.Equal(48, swiss.GetProperty("default_mappings_count").GetInt32());
        Assert.False(string.IsNullOrWhiteSpace(swiss.GetProperty("name").GetString()));
        Assert.NotEmpty(json.GetProperty("meta").GetProperty("ui_copy").EnumerateObject());
    }

    [Fact]
    public async Task Import_CreatesTheChartTheHierarchyAndTheDefaultMappings()
    {
        var world = await factory.SeedLedgerWorldAsync("TplImport");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync($"{TemplatesRoot}/ch_kmu_pme/import", new { });
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var list = await http.ReadDataAsync(AccountsRoot + "?per_page=200&sort_by=account_code");
        var cash = (await http.ReadDataAsync(AccountsRoot + "?search=1000&per_page=200")).EnumerateArray().First(a => string.Equals(a.GetProperty("account_code").GetString(), "1000", StringComparison.Ordinal));
        var mappings = await http.ReadDataAsync(MappingsRoot);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("ch_kmu_pme", 96, 0, 48), (data.GetProperty("template").GetString(), data.GetProperty("created").GetInt32(), data.GetProperty("skipped").GetInt32(), data.GetProperty("mappings_created").GetInt32()));
        Assert.Equal(96, list.GetArrayLength());
        Assert.True(cash.GetProperty("is_system").GetBoolean());
        Assert.Equal("ch_kmu_pme", cash.GetProperty("template_code").GetString());
        Assert.True(cash.GetProperty("level").GetInt32() > 1);
        Assert.Equal(48, mappings.GetArrayLength());
    }

    [Fact]
    public async Task Import_IsIdempotent()
    {
        var world = await factory.SeedLedgerWorldAsync("TplTwice");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.ImportTemplateAsync("ch_kmu_pme");

        var second = await http.ImportTemplateAsync("ch_kmu_pme");

        Assert.Equal((0, 96, 0), (second.GetProperty("created").GetInt32(), second.GetProperty("skipped").GetInt32(), second.GetProperty("mappings_created").GetInt32()));
    }

    [Fact]
    public async Task Import_WithoutDefaultMappings_ThenSeedDefaults_CreatesThemLater()
    {
        var world = await factory.SeedLedgerWorldAsync("TplNoMappings");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var imported = await http.ImportTemplateAsync("ch_kmu_pme", includeDefaultMappings: false);
        using var seeded = await http.PostAsJsonAsync($"{MappingsRoot}/seed-defaults", new { source_standard = "ch_kmu_pme" });

        Assert.Equal(0, imported.GetProperty("mappings_created").GetInt32());
        Assert.Equal(HttpStatusCode.OK, seeded.StatusCode);
        Assert.Equal(48, (await seeded.ReadJsonAsync()).GetProperty("data").GetProperty("created").GetInt32());
    }

    [Fact]
    public async Task Import_LocalizesTheAccountNamesWithTheLocaleOfTheBody()
    {
        var world = await factory.SeedLedgerWorldAsync("TplLocale");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync($"{TemplatesRoot}/ch_kmu_pme/import", new { locale = "de", include_default_mappings = false });
        var assets = (await http.ReadDataAsync(AccountsRoot + "?search=aktiven")).EnumerateArray().Select(a => a.GetProperty("name").GetString()).ToList();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Aktiven", assets);
    }

    [Fact]
    public async Task Import_AcceptsAnEmptyBody()
    {
        var world = await factory.SeedLedgerWorldAsync("TplEmpty");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var content = new StringContent(string.Empty, Encoding.UTF8, "application/json");

        using var response = await http.PostAsync(new Uri($"{TemplatesRoot}/fr_pcg/import", UriKind.Relative), content);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Import_RejectsAnUnsupportedLocaleAndAWrongType()
    {
        var world = await factory.SeedLedgerWorldAsync("TplBadBody");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var locale = await http.PostAsJsonAsync($"{TemplatesRoot}/ch_kmu_pme/import", new { locale = "es" });
        using var flag = await http.PostAsJsonAsync($"{TemplatesRoot}/ch_kmu_pme/import", new { include_default_mappings = "perhaps" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, locale.StatusCode);
        Assert.True((await locale.ReadJsonAsync()).GetProperty("errors").TryGetProperty("locale", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, flag.StatusCode);
        Assert.True((await flag.ReadJsonAsync()).GetProperty("errors").TryGetProperty("include_default_mappings", out _));
    }

    [Fact]
    public async Task Import_ReturnsNotFoundForAnUnknownTemplate()
    {
        var world = await factory.SeedLedgerWorldAsync("TplUnknown");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync($"{TemplatesRoot}/not_a_template/import", new { });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Import_WithAnIdempotencyKey_ImportsOnlyOnce()
    {
        var world = await factory.SeedLedgerWorldAsync("TplIdem");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "tpl-" + Guid.NewGuid().ToString("N");

        using var first = await http.PostIdempotentAsync($"{TemplatesRoot}/ch_kmu_pme/import", new { include_default_mappings = false }, key);
        using var replay = await http.PostIdempotentAsync($"{TemplatesRoot}/ch_kmu_pme/import", new { include_default_mappings = false }, key);
        var firstData = (await first.ReadJsonAsync()).GetProperty("data");
        var replayData = (await replay.ReadJsonAsync()).GetProperty("data");

        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(96, firstData.GetProperty("created").GetInt32());
        Assert.Equal(96, replayData.GetProperty("created").GetInt32());
    }

    [Fact]
    public async Task Import_KeepsTheChartOfEachTenantApart()
    {
        var world = await factory.SeedLedgerWorldAsync("TplTenancy");
        var other = await factory.SeedLedgerWorldAsync("TplTenancyOther");
        using var otherHttp = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await otherHttp.ImportTemplateAsync("ch_kmu_pme");

        var imported = await http.ImportTemplateAsync("ch_kmu_pme");

        Assert.Equal(96, imported.GetProperty("created").GetInt32());
        Assert.Equal(0, imported.GetProperty("skipped").GetInt32());
    }

    [Fact]
    public async Task Anonymous_DeniedAndReadOnlyUsers_AreRejected()
    {
        var world = await factory.SeedLedgerWorldAsync("TplAccess");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var import = $"{TemplatesRoot}/ch_kmu_pme/import";

        using var anonymousList = await anonymous.GetAtAsync(TemplatesRoot);
        using var anonymousImport = await anonymous.PostAsJsonAsync(import, new { });
        using var deniedList = await denied.GetAtAsync(TemplatesRoot);
        using var deniedImport = await denied.PostAsJsonAsync(import, new { });
        using var readerList = await reader.GetAtAsync(TemplatesRoot);
        using var readerImport = await reader.PostAsJsonAsync(import, new { });

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousImport.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedImport.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerImport.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var import = await client.PostAsJsonAsync($"{TemplatesRoot}/ch_kmu_pme/import", new { });

        Assert.Equal(419, (int)import.StatusCode);
    }
}
