// <copyright file="StatutoryPackagesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.StatutoryFinancials;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Preview, indicators and deposit package of the statutory dossiers, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class StatutoryPackagesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/statutory-financials";

    /// <summary>The XBRL export validates the dossier, the documents are stored and downloadable, and the dossier can be locked.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Package_GoesFromNotesToLockedDossier()
    {
        var (client, years) = await factory.SeedStatutoryWorldAsync("SfsPackage");
        using var http = client;
        var path = await CreateDossierAsync(client, years);

        var preview = await DataAsync(await client.GetAtAsync($"{path}/preview"));
        var live = await DataAsync(await client.GetAtAsync($"{path}/indicators"));
        var simulated = await DataAsync(await client.PostJsonAsync($"{path}/indicators/simulate", new { what_if = new { extra_liquidity = 100 } }));
        var computed = await DataAsync(await client.PostJsonAsync($"{path}/indicators", new { persist = true }));
        var exported = await DataAsync(await client.PostJsonAsync($"{path}/xbrl/export", new { }));
        var generated = await DataAsync(await client.PostJsonAsync($"{path}/pdfa", new { kinds = new[] { "dossier", "board_minutes" }, meeting = new { chair = "Ada" } }));
        var package = await DataAsync(await client.GetAtAsync($"{path}/package"));
        var shown = await DataAsync(await client.GetAtAsync(path));

        Assert.NotEmpty(preview.GetProperty("sections").EnumerateArray());
        Assert.Contains("xbrl", preview.GetProperty("xbrl_excerpt").GetString(), StringComparison.Ordinal);
        Assert.NotEmpty(live.GetProperty("indicators").EnumerateArray());
        Assert.Equal("100.0000", simulated.GetProperty("what_if").GetProperty("extra_liquidity").GetString());
        Assert.NotEmpty(computed.GetProperty("indicators").EnumerateArray());
        Assert.NotEqual("invalid", exported.GetProperty("tebeni_validation_report").GetProperty("status").GetString());
        Assert.Equal(2, generated.GetProperty("artifacts").EnumerateArray().Count(a => string.Equals(a.GetProperty("mime_type").GetString(), "application/pdf", StringComparison.Ordinal)));
        Assert.All(generated.GetProperty("artifacts").EnumerateArray(), a => Assert.Equal(JsonValueKind.Null, a.GetProperty("pdfa_conformance").ValueKind));
        Assert.Equal(3, package.GetProperty("artifacts").GetArrayLength());
        Assert.Equal("validated", shown.GetProperty("status").GetString());

        foreach (var artifact in package.GetProperty("artifacts").EnumerateArray())
        {
            var id = artifact.GetProperty("id").GetGuid();
            using var download = await client.GetAtAsync($"{path}/artifacts/{id}/download");
            var bytes = await download.Content.ReadAsByteArrayAsync();
            var verified = await DataAsync(await client.PostJsonAsync($"{path}/artifacts/{id}/verify", new { }));

            Assert.Equal(HttpStatusCode.OK, download.StatusCode);
            Assert.Equal("nosniff", download.Headers.GetValues("X-Content-Type-Options").Single());
            Assert.Equal(artifact.GetProperty("size_bytes").GetInt64(), bytes.LongLength);
            Assert.True(verified.GetProperty("verification").GetProperty("compliant").GetBoolean());
        }

        _ = await DataAsync(await client.PostJsonAsync($"{path}/transition", new { target = "locked" }));
        using var export = await client.PostJsonAsync($"{path}/xbrl/export", new { });
        using var documents = await client.PostJsonAsync($"{path}/pdfa", new { kinds = new[] { "dossier" } });
        using var compute = await client.PostJsonAsync($"{path}/indicators", new { });

        Assert.Equal("dossier_locked", await CodeAsync(export, HttpStatusCode.Conflict));
        Assert.Equal("dossier_locked", await CodeAsync(documents, HttpStatusCode.Conflict));
        Assert.Equal("dossier_locked", await CodeAsync(compute, HttpStatusCode.Conflict));
    }

    /// <summary>Another tenant cannot reach a document, and an altered record is neither served nor verified as intact.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Artifacts_AreScopedAndCheckedAgainstTheirHash()
    {
        var (client, years) = await factory.SeedStatutoryWorldAsync("SfsOwner");
        using var http = client;
        var (stranger, strangerYears) = await factory.SeedStatutoryWorldAsync("SfsStranger");
        using var other = stranger;
        var path = await CreateDossierAsync(client, years);
        var secondPath = await CreateDossierAsync(client, years);
        var otherPath = await CreateDossierAsync(stranger, strangerYears);
        var generated = await DataAsync(await client.PostJsonAsync($"{path}/pdfa", new { kinds = new[] { "management_report" } }));
        var id = generated.GetProperty("artifacts")[0].GetProperty("id").GetGuid();

        using var foreignDossier = await stranger.GetAtAsync($"{path}/artifacts/{id}/download");
        using var foreignArtifact = await stranger.GetAtAsync($"{otherPath}/artifacts/{id}/download");
        using var otherDossier = await client.GetAtAsync($"{secondPath}/artifacts/{id}/download");
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var row = await ctx.Set<StatutoryArtifact>().IgnoreQueryFilters().SingleAsync(a => a.Id == id);
            row.Sha256 = new string('0', 64);
            return await ctx.SaveChangesAsync();
        });
        using var altered = await client.GetAtAsync($"{path}/artifacts/{id}/download");
        var verified = await DataAsync(await client.PostJsonAsync($"{path}/artifacts/{id}/verify", new { }));

        Assert.Equal("statutory_dossier_not_found", await CodeAsync(foreignDossier, HttpStatusCode.NotFound));
        Assert.Equal("artifact_missing", await CodeAsync(foreignArtifact, HttpStatusCode.NotFound));
        Assert.Equal("artifact_missing", await CodeAsync(otherDossier, HttpStatusCode.NotFound));
        Assert.Equal("artifact_integrity_failed", await CodeAsync(altered, HttpStatusCode.Conflict));
        Assert.False(verified.GetProperty("verification").GetProperty("compliant").GetBoolean());
    }

    /// <summary>Invalid document requests and dossiers without statements are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Package_RejectsInvalidRequests()
    {
        var (client, years) = await factory.SeedStatutoryWorldAsync("SfsInvalid");
        using var http = client;
        var response = await DataAsync(await client.PostJsonAsync($"{Root}/dossiers", new { fiscal_year_id = years["FY2026"], accounting_standard = "IT_OIC_Micro" }));
        var path = $"{Root}/dossiers/{response.GetProperty("id").GetGuid()}";

        using var preview = await client.GetAtAsync($"{path}/preview");
        using var export = await client.PostJsonAsync($"{path}/xbrl/export", new { });
        using var kinds = await client.PostJsonAsync($"{path}/pdfa", new { kinds = new[] { "other" } });
        using var none = await client.PostJsonAsync($"{path}/pdfa", new { });
        using var whatIf = await client.PostJsonAsync($"{path}/indicators/simulate", new { what_if = new { revenue_change_percent = "much" } });

        Assert.Equal("statements_not_generated", await CodeAsync(preview, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("statements_not_generated", await CodeAsync(export, HttpStatusCode.UnprocessableEntity));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, kinds.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, none.StatusCode);
        Assert.Contains("what_if.revenue_change_percent", Encoding.UTF8.GetString(await whatIf.Content.ReadAsByteArrayAsync()), StringComparison.Ordinal);
    }

    private static async Task<string> CreateDossierAsync(HttpClient client, IReadOnlyDictionary<string, Guid> years)
    {
        var created = await DataAsync(await client.PostJsonAsync($"{Root}/dossiers", new { fiscal_year_id = years["FY2026"], comparative_prior_year_id = years["FY2025"], accounting_standard = "IT_OIC_Ordinario" }));
        var path = $"{Root}/dossiers/{created.GetProperty("id").GetGuid()}";
        _ = await DataAsync(await client.PostJsonAsync($"{path}/generate", new { }));
        _ = await DataAsync(await client.PostJsonAsync($"{path}/notes/populate", new { }));
        return path;
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response)
    {
        var body = await response.ReadJsonAsync();
        Assert.True(response.IsSuccessStatusCode, body.ToString());
        return body.GetProperty("data");
    }

    private static async Task<string?> CodeAsync(HttpResponseMessage response, HttpStatusCode status)
    {
        Assert.Equal(status, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("code").GetString();
    }
}
