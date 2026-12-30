// <copyright file="BeekeepingCensusDocumentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// HTTP integration tests of the census declarations, their exports and the PDF documents.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class BeekeepingCensusDocumentTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/beekeeping";

    /// <summary>A census is generated, rebuilt, exported and submitted once; roles and tenants are enforced.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Census_GenerateExportSubmit()
    {
        var world = await factory.SeedInvoicingWorldAsync("BeeCensusA");
        var other = await factory.SeedInvoicingWorldAsync("BeeCensusB");
        var reader = await AddUserAsync(world.Tenant, TenantRoles.AccountantReadonly);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var readerClient = await factory.CreateBearerClientAsync(reader);
        using var anonymous = factory.CreateClient();
        var apiaryId = await CreateApiaryAsync(client, "AP1");
        _ = await CreateApiaryAsync(client, "EMPTY");
        _ = await CreateHiveAsync(client, apiaryId, "H1", "langstroth");
        _ = await CreateHiveAsync(client, apiaryId, "N1", "nucleus");

        using var invalid = await client.PostJsonAsync($"{Root}/census/generate", new { census_year = 1999, country = "FR" });
        using var empty = await client.PostJsonAsync($"{Root}/census/generate", new { });
        using var readOnly = await readerClient.PostJsonAsync($"{Root}/census/generate", new { census_year = 2030, country = "IT" });
        using var unauthenticated = await anonymous.GetAsync(new Uri($"{Root}/census", UriKind.Relative));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);

        var draft = await GenerateAsync(client);
        Assert.Equal(1, draft.GetProperty("total_hives").GetInt32());
        Assert.Equal(1, draft.GetProperty("total_nuclei").GetInt32());
        Assert.Equal("2030-11-01", draft.GetProperty("window_start").GetString());
        Assert.False(draft.GetProperty("in_window").GetBoolean());
        var id = draft.Id();
        Assert.Equal(id, (await GenerateAsync(client)).Id());
        Assert.Equal(1, (await DataAsync(readerClient, $"{Root}/census")).GetArrayLength());
        Assert.Equal(0, (await DataAsync(otherClient, $"{Root}/census")).GetArrayLength());

        using var csv = await readerClient.GetAtAsync($"{Root}/census/{id}/export/csv");
        using var xml = await readerClient.GetAtAsync($"{Root}/census/{id}/export/xml");
        using var foreignCsv = await otherClient.GetAtAsync($"{Root}/census/{id}/export/csv");
        using var missingXml = await client.GetAtAsync($"{Root}/census/{Guid.NewGuid()}/export/xml");
        Assert.Contains("census_year,country", await csv.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Contains("<BeekeepingCensus year=\"2030\"", await xml.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal("census-IT-2030.csv", csv.Content.Headers.ContentDisposition?.FileName);
        Assert.Equal(HttpStatusCode.NotFound, foreignCsv.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingXml.StatusCode);

        using var foreignSubmit = await otherClient.PostJsonAsync($"{Root}/census/{id}/submit", new { });
        using var tooLong = await client.PostJsonAsync($"{Root}/census/{id}/submit", new { submission_reference = new string('x', 81) });
        using var submitted = await client.PostJsonAsync($"{Root}/census/{id}/submit", new { submission_reference = "BDA-1" });
        using var again = await client.PostJsonAsync($"{Root}/census/{id}/submit", new { });
        using var regenerate = await client.PostJsonAsync($"{Root}/census/generate", new { census_year = 2030, country = "IT" });
        Assert.Equal(HttpStatusCode.NotFound, foreignSubmit.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal("submitted", (await submitted.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Contains("census_submitted", await regenerate.Content.ReadAsStringAsync(), StringComparison.Ordinal);
    }

    /// <summary>Every document is a PDF of its own tenant only.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Documents_ArePdfAndTenantIsolated()
    {
        var world = await factory.SeedInvoicingWorldAsync("BeeDocA");
        var other = await factory.SeedInvoicingWorldAsync("BeeDocB");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var anonymous = factory.CreateClient();
        var apiaryId = await CreateApiaryAsync(client, "AP1");
        var hiveId = await CreateHiveAsync(client, apiaryId, "H1", "langstroth");
        var today = DateOnly.FromDateTime(DateTime.UtcNow).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        var intake = await CreateAsync(client, $"{Root}/intakes", new { apiary_id = apiaryId, harvested_on = today, botanical_origin = "acacia", supers_count = 1, gross_weight_kg = 12, net_weight_kg = 10 });
        var batch = await CreateAsync(client, $"{Root}/batches", new { intake_ids = new[] { intake }, extracted_on = today });
        var run = await CreateAsync(client, $"{Root}/batches/{batch}/jarring", new { jarred_on = today, jar_format_g = 1000, jars_count = 1 });
        var movement = await CreateAsync(client, $"{Root}/movements", new { kind = "sale", origin_apiary_id = apiaryId, counterpart = "Buyer", quantity = 1, departure_date = today });
        using var treated = await client.PostJsonAsync($"{Root}/varroa/treatments", new { apiary_id = apiaryId, whole_apiary = false, hive_ids = new[] { hiveId }, treatment_date = today, product = "thymol" });
        Assert.Equal(HttpStatusCode.Created, treated.StatusCode);
        var census = (await GenerateAsync(client)).Id();

        string[] owned =
        [
            $"jarring-runs/{run}/label",
            $"movements/{movement}",
            $"census/{census}",
            $"batches/{batch}/haccp",
        ];
        foreach (var path in owned)
        {
            await AssertPdfAsync(client, $"{Root}/documents/{path}");
            using var foreign = await otherClient.GetAtAsync($"{Root}/documents/{path}");
            Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        }

        await AssertPdfAsync(client, $"{Root}/documents/hive-qr-sheet");
        await AssertPdfAsync(client, $"{Root}/documents/hive-qr-sheet?apiary_id={apiaryId}&hive_ids[]={hiveId}");
        await AssertPdfAsync(otherClient, $"{Root}/documents/hive-qr-sheet?hive_ids={hiveId}");
        await AssertPdfAsync(client, $"{Root}/documents/varroa-register");
        var year = today[..4];
        var register = await AssertPdfAsync(client, $"{Root}/documents/varroa-register?year={year}&apiary_id={apiaryId}");
        Assert.Contains("H1", register, StringComparison.Ordinal);
        var foreignRegister = await AssertPdfAsync(otherClient, $"{Root}/documents/varroa-register?apiary_id={apiaryId}");
        Assert.DoesNotContain("AP1", foreignRegister, StringComparison.Ordinal);
        using var unauthenticated = await anonymous.GetAsync(new Uri($"{Root}/documents/varroa-register", UriKind.Relative));
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
    }

    private static async Task<string> AssertPdfAsync(HttpClient client, string url)
    {
        using var response = await client.GetAtAsync(url);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/pdf", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("inline", response.Content.Headers.ContentDisposition?.DispositionType);
        var text = Encoding.Latin1.GetString(await response.Content.ReadAsByteArrayAsync());
        Assert.StartsWith("%PDF-1.4", text, StringComparison.Ordinal);
        return text;
    }

    private static async Task<JsonElement> GenerateAsync(HttpClient client)
    {
        using var response = await client.PostJsonAsync($"{Root}/census/generate", new { census_year = 2030, country = "IT" });
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data");
    }

    private static async Task<JsonElement> DataAsync(HttpClient client, string url)
    {
        using var response = await client.GetAtAsync(url);
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
    }

    private static async Task<string> CreateAsync(HttpClient client, string url, object body)
    {
        using var response = await client.PostJsonAsync(url, body);
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Id();
    }

    private static Task<string> CreateApiaryAsync(HttpClient client, string code) =>
        CreateAsync(client, $"{Root}/apiaries", new { code, name = code, country = "IT" });

    private static Task<string> CreateHiveAsync(HttpClient client, string apiaryId, string code, string hiveType) =>
        CreateAsync(client, $"{Root}/hives", new { apiary_id = apiaryId, code, hive_type = hiveType });

    private Task<string> AddUserAsync(Guid tenantId, string role) =>
        factory.InGlobalScopeAsync(async context =>
        {
            var user = await TestData.AddUserAsync(context, $"{role}-{Guid.NewGuid():N}@bee.test", activeTenantId: tenantId);
            _ = await TestData.AddMembershipAsync(context, tenantId, user.Id, role);
            return user.Email!;
        });
}
