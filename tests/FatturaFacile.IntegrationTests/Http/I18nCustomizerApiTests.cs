// <copyright file="I18nCustomizerApiTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Translation bundles and the terminology customizer over HTTP.</summary>
/// <param name="factory">The application factory.</param>
public sealed class I18nCustomizerApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Admin = "/api/v1/i18n/admin";
    private const string Key = "SALES.COL_CLIENT";

    /// <summary>Guests read the system dictionary with ETag; unknown locales are 404, metadata is protected.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Bundles_AreCachedByVersion()
    {
        using var guest = factory.CreateClient();

        using var first = await guest.GetAtAsync("/api/v1/i18n/bundles/de-CH");
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/i18n/bundles/de-CH");
        request.Headers.TryAddWithoutValidation("If-None-Match", first.Headers.ETag!.Tag);
        using var current = await guest.SendAsync(request);
        using var dictionary = await guest.GetAtAsync("/api/v1/i18n/dictionary?locale=it");
        using var unknown = await guest.GetAtAsync("/api/v1/i18n/bundles/es");
        using var metadata = await guest.GetAtAsync("/api/v1/i18n/bundles/en?include_metadata=true");
        using var realtime = await guest.GetAtAsync("/api/v1/i18n/realtime");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.NotModified, current.StatusCode);
        Assert.Equal("it-CH", (await dictionary.DataAsync()).GetProperty("locale").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, metadata.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, realtime.StatusCode);
    }

    /// <summary>Overrides are saved by administrators only, stay in the company, reach the bundle as delta and reset.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Overrides_AreManagedPerCompany()
    {
        var world = await factory.SeedCatalogWorldAsync("I18nOver");
        var (_, foreignEmail) = await factory.AddMemberAsync(world.Foreign, "i18n-foreign", TenantRoles.Owner);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var foreign = await factory.CreateBearerClientAsync(foreignEmail);
        var body = new { overrides = new[] { new { resource_key = Key, locale_code = "en", value = "Patient" } } };

        using var before = await owner.GetAtAsync("/api/v1/i18n/bundles/en");
        var version = (await before.DataAsync()).GetProperty("version_hash").GetString();
        using var forbidden = await member.PutJsonAsync($"{Admin}/overrides", body);
        using var unknown = await owner.PutJsonAsync($"{Admin}/overrides", new { overrides = new[] { new { resource_key = "nope.key", locale_code = "en", value = "x" } } });
        using var invalid = await owner.PutJsonAsync($"{Admin}/overrides", new { overrides = Array.Empty<object>() });
        using var saved = await owner.PutJsonAsync($"{Admin}/overrides", body);
        using var delta = await owner.GetAtAsync($"/api/v1/i18n/bundles/en?since_version={version}&include_metadata=true");
        using var listed = await owner.GetAtAsync($"{Admin}/entries?key={Key}&locale=en&overridden_only=true");
        using var other = await foreign.GetAtAsync($"{Admin}/entries?key={Key}&locale=en&overridden_only=true");
        using var exported = await owner.GetAtAsync($"{Admin}/export?format=csv");
        using var aliased = await owner.GetAtAsync("/api/v1/i18n/overrides/export?format=json");
        using var badFormat = await owner.GetAtAsync($"{Admin}/export?format=pdf");
        using var live = await owner.GetAtAsync("/api/v1/i18n/realtime");
        using var reset = await SendJsonAsync(owner, HttpMethod.Delete, $"{Admin}/overrides", new { keys = new[] { Key } });
        using var noScope = await SendJsonAsync(owner, HttpMethod.Delete, $"{Admin}/overrides", new { });

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(1, (await saved.DataAsync()).GetProperty("saved").GetInt32());
        var changes = await delta.DataAsync();
        Assert.Equal("delta", changes.GetProperty("mode").GetString());
        Assert.Contains(changes.GetProperty("delta").GetProperty("added").EnumerateObject(), p => string.Equals(p.Value.GetString(), "Patient", StringComparison.Ordinal));
        Assert.Equal(1, (await listed.DataAsync()).GetProperty("total").GetInt32());
        Assert.Equal(0, (await other.DataAsync()).GetProperty("total").GetInt32());
        Assert.Contains("Patient", await exported.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Contains("Patient", await aliased.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFormat.StatusCode);
        Assert.Equal("TranslationsUpdated", (await live.DataAsync()).GetProperty("event").GetString());
        Assert.Equal(1, (await reset.DataAsync()).GetProperty("deleted").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noScope.StatusCode);
    }

    /// <summary>A preset is previewed, applied keeping manual texts, and rolled back.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Presets_ApplyAndRollback()
    {
        var world = await factory.SeedCatalogWorldAsync("I18nPreset");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.ReaderEmail);
        const string Preset = Admin + "/presets/LEGAL_157";
        using var manual = await owner.PutJsonAsync($"{Admin}/overrides", new { overrides = new[] { new { resource_key = Key, locale_code = "en", value = "Guest" } } });

        using var forbidden = await member.GetAtAsync($"{Admin}/presets");
        using var missing = await owner.GetAtAsync($"{Admin}/presets/NOPE/preview");
        using var preview = await owner.GetAtAsync($"{Preset}/preview?locale=en");
        using var notApplied = await owner.PostJsonAsync($"{Preset}/rollback", new { });
        using var applied = await owner.PostJsonAsync($"{Preset}/apply", new { });
        using var listed = await owner.GetAtAsync($"{Admin}/presets");
        using var rolledBack = await owner.PostJsonAsync($"{Preset}/rollback", new { });
        using var bundle = await owner.GetAtAsync("/api/v1/i18n/bundles/en");

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Contains((await preview.DataAsync()).EnumerateArray(), r => string.Equals(r.GetProperty("status").GetString(), "manual_override", StringComparison.Ordinal));
        Assert.Equal(HttpStatusCode.NotFound, notApplied.StatusCode);
        Assert.Equal("manual_override", (await applied.DataAsync()).GetProperty("skipped").GetProperty("en").GetProperty(Key).GetString());
        Assert.Contains((await listed.DataAsync()).EnumerateArray(), p => p.GetProperty("applied").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, rolledBack.StatusCode);
        Assert.Equal("Guest", (await bundle.DataAsync()).GetProperty("entries").GetProperty(Key).GetString());
    }

    /// <summary>Imports default to a dry run and commit on request.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Import_PreviewsThenCommits()
    {
        var world = await factory.SeedCatalogWorldAsync("I18nImport");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var csv = $"locale,key,target\nen,{Key},Member\nen,nope.key,x\n";

        using var preview = await ImportAsync(owner, $"{Admin}/import", csv, dryRun: null, strict: null);
        using var strict = await ImportAsync(owner, $"{Admin}/import", csv, dryRun: "0", strict: "1");
        using var committed = await ImportAsync(owner, "/api/v1/i18n/overrides/import", csv, dryRun: "0", strict: null);

        var report = await preview.DataAsync();
        Assert.True(report.GetProperty("dry_run").GetBoolean());
        Assert.Equal(1, report.GetProperty("summary").GetProperty("rejected").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, strict.StatusCode);
        Assert.Equal(1, (await committed.DataAsync()).GetProperty("summary").GetProperty("applied").GetInt32());
    }

    private static async Task<HttpResponseMessage> SendJsonAsync(HttpClient client, HttpMethod method, string path, object body)
    {
        using var request = new HttpRequestMessage(method, path) { Content = JsonContent.Create(body, options: JsonSerializerOptions.Web) };
        return await client.SendAsync(request);
    }

    private static async Task<HttpResponseMessage> ImportAsync(HttpClient client, string path, string csv, string? dryRun, string? strict)
    {
        using var form = new MultipartFormDataContent();
        using var file = new ByteArrayContent(Encoding.UTF8.GetBytes(csv));
        form.Add(file, "file", "texts.csv");
        using var flag = new StringContent(dryRun ?? "1");
        using var mode = new StringContent(strict ?? "0");
        if (dryRun is not null)
        {
            form.Add(flag, "dry_run");
        }

        if (strict is not null)
        {
            form.Add(mode, "strict");
        }

        return await client.PostAsync(new Uri(path, UriKind.Relative), form);
    }
}
