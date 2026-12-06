// <copyright file="ProcurementRfqAttachmentsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementRfqsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementRfqAttachmentsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Store_Returns201WithTheFileDetails()
    {
        var (world, http, rfq) = await SeedAsync("RfqAttStore");
        using var client = http;

        using var response = await client.PostAsync($"{Rfqs}/{rfq}/attachments", Form("drawing.pdf", "%PDF-1.4 content"));
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("drawing.pdf", data.GetProperty("file_name").GetString());
        Assert.Equal(16, data.GetProperty("file_size_bytes").GetInt64());
        Assert.True(data.GetProperty("is_visible_to_suppliers").GetBoolean());
        Assert.Equal(64, data.GetProperty("sha256_hash").GetString()!.Length);
        Assert.Equal(1, (await factory.RfqStateAsync(rfq)).Attachments);
        Assert.NotEqual(Guid.Empty, world.Tenant);
    }

    [Fact]
    public async Task Store_CanHideTheFileFromTheSuppliers()
    {
        var (_, http, rfq) = await SeedAsync("RfqAttHidden");
        using var client = http;

        using var response = await client.PostAsync($"{Rfqs}/{rfq}/attachments", Form("internal.txt", "notes", visible: false));
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.False(data.GetProperty("is_visible_to_suppliers").GetBoolean());
    }

    [Fact]
    public async Task Store_RejectsAMissingFileAndAForbiddenType()
    {
        var (_, http, rfq) = await SeedAsync("RfqAttInvalid");
        using var client = http;

        using var missing = await client.PostAsync($"{Rfqs}/{rfq}/attachments", new MultipartFormDataContent { { new StringContent("1"), "is_visible_to_suppliers" } });
        using var executable = await client.PostAsync($"{Rfqs}/{rfq}/attachments", Form("run.exe", "MZ"));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(["file"], await missing.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, executable.StatusCode);
        Assert.Equal(0, (await factory.RfqStateAsync(rfq)).Attachments);
    }

    [Fact]
    public async Task Store_ReturnsNotFoundForAnUnknownRfq()
    {
        var (_, http, _) = await SeedAsync("RfqAttStoreMissing");
        using var client = http;

        using var response = await client.PostAsync($"{Rfqs}/{Guid.NewGuid()}/attachments", Form("a.pdf", "x"));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_TogglesTheSupplierVisibility()
    {
        var (_, http, rfq) = await SeedAsync("RfqAttUpdate");
        using var client = http;
        var attachment = await client.UploadAttachmentAsync(rfq);

        using var response = await client.PatchAsJsonAsync($"{Rfqs}/{rfq}/attachments/{attachment}", new { is_visible_to_suppliers = false });
        using var missing = await client.PatchAsJsonAsync($"{Rfqs}/{rfq}/attachments/{attachment}", new { });
        using var unknown = await client.PatchAsJsonAsync($"{Rfqs}/{rfq}/attachments/{Guid.NewGuid()}", new { is_visible_to_suppliers = true });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False((await response.ReadJsonAsync()).GetProperty("data").GetProperty("is_visible_to_suppliers").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(["is_visible_to_suppliers"], await missing.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Destroy_Returns204AndThenNotFound()
    {
        var (_, http, rfq) = await SeedAsync("RfqAttDestroy");
        using var client = http;
        var attachment = await client.UploadAttachmentAsync(rfq);

        using var first = await client.DeleteAsync($"{Rfqs}/{rfq}/attachments/{attachment}");
        using var second = await client.DeleteAsync($"{Rfqs}/{rfq}/attachments/{attachment}");

        Assert.Equal(HttpStatusCode.NoContent, first.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, second.StatusCode);
        Assert.Equal(0, (await factory.RfqStateAsync(rfq)).Attachments);
    }

    [Fact]
    public async Task Download_ReturnsTheStoredBytesWithTheFileName()
    {
        var (_, http, rfq) = await SeedAsync("RfqAttDownload");
        using var client = http;
        var attachment = await client.UploadAttachmentAsync(rfq, "spec.pdf", "%PDF-1.4 spec body");

        using var response = await client.GetAtAsync($"{Rfqs}/{rfq}/attachments/{attachment}/download");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("%PDF-1.4 spec body", await response.Content.ReadAsStringAsync());
        Assert.Equal("spec.pdf", response.Content.Headers.ContentDisposition?.FileName?.Trim('"'));
        Assert.Contains("nosniff", response.Headers.GetValues("X-Content-Type-Options"));
    }

    [Fact]
    public async Task Download_ReturnsNotFoundForAnUnknownAttachment()
    {
        var (_, http, rfq) = await SeedAsync("RfqAttDownloadMissing");
        using var client = http;

        using var response = await client.GetAtAsync($"{Rfqs}/{rfq}/attachments/{Guid.NewGuid()}/download");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Attachments_OfAnotherTenant_AreInvisibleAndUntouchable()
    {
        var (_, http, rfq) = await SeedAsync("RfqAttTenancy");
        var foreign = await factory.SeedProcurementWorldAsync("RfqAttTenancyOther");
        using var owner = http;
        var attachment = await owner.UploadAttachmentAsync(rfq);
        using var other = await factory.CreateBearerClientAsync(foreign.OwnerEmail);

        using var download = await other.GetAtAsync($"{Rfqs}/{rfq}/attachments/{attachment}/download");
        using var patch = await other.PatchAsJsonAsync($"{Rfqs}/{rfq}/attachments/{attachment}", new { is_visible_to_suppliers = false });
        using var delete = await other.DeleteAsync($"{Rfqs}/{rfq}/attachments/{attachment}");
        using var store = await other.PostAsync($"{Rfqs}/{rfq}/attachments", Form("a.pdf", "x"));

        Assert.All([download, patch, delete, store], response => Assert.Equal(HttpStatusCode.NotFound, response.StatusCode));
        Assert.Equal(1, (await factory.RfqStateAsync(rfq)).Attachments);
    }

    [Fact]
    public async Task ReadOnlyUser_CanDownloadButNotChangeAttachments()
    {
        var (world, http, rfq) = await SeedAsync("RfqAttReader");
        using var owner = http;
        var attachment = await owner.UploadAttachmentAsync(rfq);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var download = await reader.GetAtAsync($"{Rfqs}/{rfq}/attachments/{attachment}/download");
        using var store = await reader.PostAsync($"{Rfqs}/{rfq}/attachments", Form("a.pdf", "x"));
        using var patch = await reader.PatchAsJsonAsync($"{Rfqs}/{rfq}/attachments/{attachment}", new { is_visible_to_suppliers = false });
        using var delete = await reader.DeleteAsync($"{Rfqs}/{rfq}/attachments/{attachment}");

        Assert.Equal(HttpStatusCode.OK, download.StatusCode);
        Assert.All([store, patch, delete], response => Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode));
        Assert.Equal(1, (await factory.RfqStateAsync(rfq)).Attachments);
    }

    private async Task<(ProcurementWorld World, HttpClient Http, Guid Rfq)> SeedAsync(string label)
    {
        var world = await factory.SeedProcurementWorldAsync(label);
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        return (world, http, await http.CreateRfqAsync([supplier]));
    }
}
