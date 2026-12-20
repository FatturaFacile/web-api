// <copyright file="ArubaDownloadsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;
using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The download requests of the Aruba e-invoicing module over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ArubaDownloadsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Downloads = ArubaTestSupport.Root + "/downloads";

    /// <summary>A request is sent to Aruba, the archive is stored when a read finds the job done, and the file is served.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Download_IsRequestedPolledAndServed()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaDownload");
        var first = await factory.AddTransmissionAsync(world.Tenant);
        var second = await factory.AddTransmissionAsync(world.Tenant);
        factory.Gateway().Publish("in", first.ArubaId, "xml", "<fatturapa/>"u8.ToArray());
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostJsonAsync(Downloads, new { direction = "in", ids = new[] { first.Id, second.Id, first.Id }, types = new[] { "xml", "pdd", "xml" } });
        var requested = await created.DataAsync();
        var id = requested.Id();
        using var early = await client.GetAtAsync($"{Downloads}/{id}/file");
        using var shown = await client.GetAtAsync($"{Downloads}/{id}");
        var ready = await shown.DataAsync();
        using var again = await client.GetAtAsync($"{Downloads}/{id}");
        using var file = await client.GetAtAsync($"{Downloads}/{id}/file");
        using var list = await client.GetAtAsync(Downloads);

        Assert.Equal("requested", requested.GetProperty("status").GetString());
        Assert.False(requested.GetProperty("ready").GetBoolean());
        Assert.StartsWith("SIM-JOB-", requested.GetProperty("job_id").GetString(), StringComparison.Ordinal);
        Assert.Equal(2, requested.GetProperty("invoice_ids").GetArrayLength());
        Assert.Equal(["xml", "pdd"], requested.GetProperty("types").EnumerateArray().Select(t => t.GetString()));
        Assert.Equal(JsonValueKind.Null, requested.GetProperty("completed_at").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, early.StatusCode);
        Assert.Equal("aruba_file_not_found", (await early.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("ready", ready.GetProperty("status").GetString());
        Assert.True(ready.GetProperty("ready").GetBoolean());
        Assert.NotEqual(JsonValueKind.Null, ready.GetProperty("completed_at").ValueKind);
        Assert.Equal("ready", (await again.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, file.StatusCode);
        Assert.Equal("application/zip", file.Content.Headers.ContentType!.MediaType);
        await using var archive = new ZipArchive(new MemoryStream(await file.Content.ReadAsByteArrayAsync()));
        Assert.Equal(4, archive.Entries.Count);
        await using var content = await archive.GetEntry($"{first.ArubaId}/xml")!.OpenAsync();
        using var entry = new StreamReader(content, Encoding.UTF8);
        Assert.Equal("<fatturapa/>", await entry.ReadToEndAsync());
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    /// <summary>The request is checked: direction, invoices of the company with the direction and known to Aruba, and documents.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Download_ValidatesTheRequest()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaDownloadInvalid");
        var mine = await factory.AddTransmissionAsync(world.Tenant);
        var issued = await factory.AddTransmissionAsync(world.Tenant, ArubaDirections.Out);
        var unknown = await factory.AddTransmissionAsync(world.Tenant, configure: t => t.ArubaId = null);
        var foreign = await factory.AddTransmissionAsync(world.Foreign);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostJsonAsync(Downloads, new { });
        using var typed = await client.PostJsonAsync(Downloads, new { direction = "up", ids = new[] { mine.Id }, types = new[] { "xml", "csv" } });
        using var many = await client.PostJsonAsync(Downloads, new { direction = "in", ids = Enumerable.Range(0, 101).Select(_ => Guid.NewGuid()), types = new[] { "xml" } });
        using var otherDirection = await client.PostJsonAsync(Downloads, new { direction = "in", ids = new[] { issued.Id }, types = new[] { "xml" } });
        using var withoutArubaId = await client.PostJsonAsync(Downloads, new { direction = "in", ids = new[] { unknown.Id }, types = new[] { "xml" } });
        using var otherCompany = await client.PostJsonAsync(Downloads, new { direction = "in", ids = new[] { foreign.Id }, types = new[] { "xml" } });
        using var notAnId = await client.PostJsonAsync(Downloads, new { direction = "in", ids = new[] { "nope" }, types = new[] { "xml" } });

        var emptyBody = await empty.ReadJsonAsync();
        var typedBody = await typed.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(emptyBody.HasError("direction") && emptyBody.HasError("ids") && emptyBody.HasError("types"));
        Assert.True(typedBody.HasError("direction") && typedBody.HasError("types.1"));
        Assert.True((await many.ReadJsonAsync()).HasError("ids"));
        Assert.True((await otherDirection.ReadJsonAsync()).HasError("ids"));
        Assert.True((await withoutArubaId.ReadJsonAsync()).HasError("ids"));
        Assert.True((await otherCompany.ReadJsonAsync()).HasError("ids"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notAnId.StatusCode);
    }

    /// <summary>A job that Aruba does not know, or a request without a job, fails and has no file.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Download_FailsWhenTheJobIsMissing()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaDownloadFailed");
        var withoutJob = await factory.AddDownloadAsync(world.Tenant);
        var unknownJob = await factory.AddDownloadAsync(world.Tenant, d => d.JobId = "not-a-job");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var withoutJobResponse = await client.GetAtAsync($"{Downloads}/{withoutJob}");
        using var unknownJobResponse = await client.GetAtAsync($"{Downloads}/{unknownJob}");
        using var file = await client.GetAtAsync($"{Downloads}/{unknownJob}/file");
        var first = await withoutJobResponse.DataAsync();
        var second = await unknownJobResponse.DataAsync();

        Assert.Equal("failed", first.GetProperty("status").GetString());
        Assert.Equal("The request has no job at Aruba.", first.GetProperty("error").GetString());
        Assert.Equal("failed", second.GetProperty("status").GetString());
        Assert.Equal("Unknown job.", second.GetProperty("error").GetString());
        Assert.False(second.GetProperty("ready").GetBoolean());
        Assert.Equal(HttpStatusCode.NotFound, file.StatusCode);
    }

    /// <summary>A failure of Aruba is reported as a bad gateway and nothing is stored.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Download_ReportsAnArubaOutage()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaDownloadOutage");
        var invoice = await factory.AddTransmissionAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        factory.Gateway().Outage = "Aruba is down.";

        try
        {
            using var response = await client.PostJsonAsync(Downloads, new { direction = "in", ids = new[] { invoice.Id }, types = new[] { "zip" } });
            using var list = await client.GetAtAsync(Downloads);

            Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
            Assert.Equal("aruba_unavailable", (await response.ReadJsonAsync()).GetProperty("code").GetString());
            Assert.Equal(0, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        }
        finally
        {
            factory.Gateway().Outage = null;
        }
    }

    /// <summary>The routes need a session and the invoicing module, writes need write access, and another company's rows are not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Downloads_AreProtected()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaDownloadAccess");
        var foreign = await factory.AddDownloadAsync(world.Foreign);
        var deniedEmail = await factory.AddInvoicingDeniedMemberAsync(world.Tenant);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new { direction = "in", ids = new[] { Guid.NewGuid() }, types = new[] { "xml" } };

        using var unauthenticated = await anonymous.GetAtAsync(Downloads);
        using var forbidden = await denied.GetAtAsync(Downloads);
        using var forbiddenWrite = await denied.PostJsonAsync(Downloads, body);
        using var readOnly = await reader.PostJsonAsync(Downloads, body);
        using var read = await reader.GetAtAsync(Downloads);
        using var otherCompany = await owner.GetAtAsync($"{Downloads}/{foreign}");
        using var otherCompanyFile = await owner.GetAtAsync($"{Downloads}/{foreign}/file");
        using var missing = await owner.GetAtAsync($"{Downloads}/{Guid.NewGuid()}");
        using var missingFile = await owner.GetAtAsync($"{Downloads}/{Guid.NewGuid()}/file");
        using var values = await owner.GetAtAsync($"{Downloads}?grid_values=status");

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherCompany.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherCompanyFile.StatusCode);
        Assert.Equal("aruba_download_not_found", (await missing.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missingFile.StatusCode);
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }

}
