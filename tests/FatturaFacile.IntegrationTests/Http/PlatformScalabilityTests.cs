// <copyright file="PlatformScalabilityTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Api.PlatformScalability;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Probes, datasets, streaming, limits, exports, imports and the task center over HTTP, with tenant isolation.</summary>
/// <param name="factory">The API factory.</param>
public sealed class PlatformScalabilityTests(PlatformScaleFactory factory) : IClassFixture<PlatformScaleFactory>
{
    private const string Root = "/api/v1/platform";

    /// <summary>The probes are anonymous.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Probes_Anonymous_AnswerOk()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var health = await anonymous.GetAtAsync("/api/health");
        using var readiness = await anonymous.GetAtAsync("/api/readiness");
        using var unauthorized = await anonymous.GetAtAsync($"{Root}/limits");

        Assert.Equal(HttpStatusCode.OK, health.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readiness.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>Datasets page by offset and cursor, stream and stay inside the tenant.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Datasets_PageStreamAndIsolation()
    {
        var world = await factory.SeedCatalogWorldAsync("ScaleData");
        _ = await factory.SeedExportDataAsync(world.Tenant, "MINE");
        _ = await factory.SeedExportDataAsync(world.Foreign, "THEIRS");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var sources = await DataAsync(await owner.GetAtAsync($"{Root}/data-sources"));
        var first = await BodyAsync(await owner.GetAtAsync($"{Root}/data/invoices?per_page=1&sort=invoice_number&direction=asc"), HttpStatusCode.OK);
        var cursor = await BodyAsync(await owner.GetAtAsync($"{Root}/data/invoices?per_page=1&pagination=cursor"), HttpStatusCode.OK);
        var next = cursor.GetProperty("meta").GetProperty("next_cursor").GetString();
        var rest = await BodyAsync(await owner.GetAtAsync($"{Root}/data/invoices?per_page=1&cursor={next}&total=0"), HttpStatusCode.OK);
        var searched = await DataAsync(await owner.GetAtAsync($"{Root}/data/contacts?search=mine&filter%5Bcountry%5D=CH"));
        using var stream = await owner.GetAtAsync($"{Root}/data/invoices/stream?format=csv");
        var csv = await stream.Content.ReadAsStringAsync();
        var kpis = await DataAsync(await owner.GetAtAsync($"{Root}/dashboard-kpis"));
        var limits = await DataAsync(await owner.GetAtAsync($"{Root}/limits"));
        using var unknown = await owner.GetAtAsync($"{Root}/data/secrets");
        using var invalid = await owner.GetAtAsync($"{Root}/data/invoices?per_page=1000");
        using var badFormat = await owner.GetAtAsync($"{Root}/data/invoices/stream?format=pdf");

        Assert.Equal(3, sources.GetProperty("sources").GetArrayLength());
        Assert.Equal("MINE-1", first.GetProperty("data")[0].GetProperty("invoice_number").GetString());
        Assert.Equal(2, first.GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(1, rest.GetProperty("data").GetArrayLength());
        Assert.False(rest.GetProperty("meta").GetProperty("has_more").GetBoolean());
        Assert.Equal(1, searched.GetArrayLength());
        Assert.Contains("MINE-2", csv, StringComparison.Ordinal);
        Assert.DoesNotContain("THEIRS", csv, StringComparison.Ordinal);
        Assert.Equal(2, kpis.GetProperty("invoices").GetInt32());
        Assert.Equal("enterprise", limits.GetProperty("limits").GetProperty("plan_code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFormat.StatusCode);
    }

    /// <summary>An export runs, is downloaded by its owner only and can be cancelled while pending.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Export_LifecycleAndOwnership()
    {
        var world = await factory.SeedCatalogWorldAsync("ScaleExp");
        _ = await factory.SeedExportDataAsync(world.Tenant, "MINE");
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "ScaleExpMember", TenantRoles.Member);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(memberEmail);

        var queued = await DataAsync(await owner.PostJsonAsync($"{Root}/exports", new { resource = "contacts", format = "json" }), HttpStatusCode.Accepted);
        var id = queued.GetProperty("id").GetGuid();
        using var early = await owner.GetAtAsync($"{Root}/tasks/{id}/download");
        _ = await factory.Services.GetRequiredService<PlatformTaskRunner>().RunAsync(CancellationToken.None);
        var shown = await DataAsync(await owner.GetAtAsync($"{Root}/tasks/{id}"));
        var listed = await DataAsync(await owner.GetAtAsync($"{Root}/tasks?status=completed&type=export"));
        using var file = await owner.GetAtAsync($"{Root}/tasks/{id}/download");
        var json = await file.Content.ReadAsStringAsync();
        using var noErrors = await owner.GetAtAsync($"{Root}/tasks/{id}/errors");
        using var foreignShow = await member.GetAtAsync($"{Root}/tasks/{id}");
        using var foreignDownload = await member.GetAtAsync($"{Root}/tasks/{id}/download");
        using var foreignCancel = await member.PostJsonAsync($"{Root}/tasks/{id}/cancel", new { });
        var second = await DataAsync(await owner.PostJsonAsync($"{Root}/exports", new { resource = "invoices", format = "xml" }), HttpStatusCode.Accepted);
        var cancelled = await DataAsync(await owner.PostJsonAsync($"{Root}/tasks/{second.GetProperty("id").GetGuid()}/cancel", new { }));
        using var invalid = await owner.PostJsonAsync($"{Root}/exports", new { resource = "secrets", format = "pdf" });

        Assert.Equal("pending", queued.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, early.StatusCode);
        Assert.Equal("completed", shown.GetProperty("status").GetString());
        Assert.True(shown.GetProperty("has_artifact").GetBoolean());
        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, file.StatusCode);
        Assert.Contains("MINE", json, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.Conflict, noErrors.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignDownload.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignCancel.StatusCode);
        Assert.Equal("cancelled", cancelled.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }

    /// <summary>An import saves the valid rows, reports the rejected ones and needs write access to the module.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Import_ReportsRejectedRowsAndChecksWriteAccess()
    {
        var world = await factory.SeedCatalogWorldAsync("ScaleImp");
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "ScaleImpMember", TenantRoles.Member);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(memberEmail);
        const string Csv = "sku,name,sale_price\nIMP-1,One,10.50\nIMP-1,Twice,1\nIMP-2,,3\n";

        using var accepted = await UploadAsync(owner, "products", Csv);
        var id = (await DataAsync(accepted, HttpStatusCode.Accepted)).GetProperty("id").GetGuid();
        _ = await factory.Services.GetRequiredService<PlatformTaskRunner>().RunAsync(CancellationToken.None);
        var shown = await DataAsync(await owner.GetAtAsync($"{Root}/tasks/{id}"));
        using var report = await owner.GetAtAsync($"{Root}/tasks/{id}/errors");
        var text = await report.Content.ReadAsStringAsync();
        using var forbidden = await UploadAsync(member, "contacts", "company_name\nAcme\n");
        using var badTarget = await UploadAsync(owner, "secrets", Csv);
        using var empty = await UploadAsync(owner, "products", string.Empty);

        Assert.Equal("completed", shown.GetProperty("status").GetString());
        Assert.Equal(1, shown.GetProperty("summary").GetProperty("imported").GetInt32());
        Assert.Equal(2, shown.GetProperty("summary").GetProperty("rejected").GetInt32());
        Assert.Equal(HttpStatusCode.OK, report.StatusCode);
        Assert.Contains("SKU", text, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badTarget.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
    }

    private static async Task<HttpResponseMessage> UploadAsync(HttpClient client, string target, string csv)
    {
        using var form = new MultipartFormDataContent();
        using var field = new StringContent(target);
        using var content = new ByteArrayContent(Encoding.UTF8.GetBytes(csv));
        form.Add(field, "target");
        form.Add(content, "file", "data.csv");
        return await client.PostAsync(new Uri($"{Root}/imports", UriKind.Relative), form);
    }

    private static async Task<JsonElement> BodyAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        var json = await response.ReadJsonAsync();
        Assert.True(expected == response.StatusCode, json.ToString());
        return json.Clone();
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK) =>
        (await BodyAsync(response, expected)).GetProperty("data");
}
