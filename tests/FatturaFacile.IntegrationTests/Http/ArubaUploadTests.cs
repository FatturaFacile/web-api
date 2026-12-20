// <copyright file="ArubaUploadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The upload of invoice files made elsewhere, and their checks, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ArubaUploadTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Uploads = ArubaTestSupport.Root + "/uploads";
    private const string FileName = "IT09876543210_00001.xml";

    /// <summary>A valid file goes to Aruba and is kept as an issued invoice that the lists, the file and the summary show.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Upload_HandsTheFileToArubaAndKeepsATransmission()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaUpload");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await PostFileAsync(client, Uploads + "/unsigned", FileName, Invoice("UP-1"), ("sender_vat", "IT09876543210"), ("queue", "1"));
        var data = await response.DataAsync(HttpStatusCode.Created);
        using var listed = await client.GetAtAsync(ArubaTestSupport.Root + "/invoices-out");
        using var file = await client.GetAtAsync($"{ArubaTestSupport.Root}/invoices-out/{data.GetProperty("id").GetGuid()}/xml");
        using var summary = await client.GetAtAsync(ArubaTestSupport.Root + "/summary");

        Assert.Equal("out", data.GetProperty("direction").GetString());
        Assert.StartsWith("SIM-OUT-", data.GetProperty("aruba_id").GetString(), StringComparison.Ordinal);
        Assert.Equal(FileName, data.GetProperty("filename").GetString());
        Assert.Equal("processing", data.GetProperty("status").GetString());
        Assert.Equal("upload", data.GetProperty("source").GetString());
        Assert.Equal("UP-1", data.GetProperty("invoice_number").GetString());
        Assert.Equal("TD01", data.GetProperty("invoice_type").GetString());
        Assert.Equal("IT09876543210", data.GetProperty("sender").GetProperty("vat_code").GetString());
        Assert.False(data.GetProperty("is_signed").GetBoolean());
        Assert.True(data.GetProperty("has_xml").GetBoolean());
        Assert.Equal(data.GetProperty("id").GetGuid(), Assert.Single((await listed.DataAsync()).EnumerateArray()).GetProperty("id").GetGuid());
        Assert.Contains("UP-1", await file.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(1, (await summary.DataAsync()).GetProperty("out_pending").GetInt32());
    }

    /// <summary>A signed file is kept as signed, and the options may come from the query string.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Upload_AcceptsASignedFileAndTheOptionsOfTheQueryString()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaUploadSigned");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var signed = await PostFileAsync(client, Uploads + "/signed", FileName + ".p7m", Invoice("UP-2"));
        using var dryRun = await PostFileAsync(client, Uploads + "/unsigned?dry_run=true", FileName, Invoice("UP-3"));
        using var listed = await client.GetAtAsync(ArubaTestSupport.Root + "/invoices-out");

        Assert.True((await signed.DataAsync(HttpStatusCode.Created)).GetProperty("is_signed").GetBoolean());
        Assert.Single((await listed.DataAsync()).EnumerateArray());
        Assert.True((await dryRun.DataAsync()).GetProperty("valid").GetBoolean());
    }

    /// <summary>A dry run checks the file and sends nothing.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Upload_DryRunOnlyChecksTheFile()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaUploadDry");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await PostFileAsync(client, Uploads + "/unsigned", FileName, Invoice("UP-4"), ("dry_run", "1"));
        using var listed = await client.GetAtAsync(ArubaTestSupport.Root + "/invoices-out");

        var data = await response.DataAsync();
        Assert.True(data.GetProperty("valid").GetBoolean());
        Assert.Empty(data.GetProperty("problems").EnumerateArray());
        Assert.Empty((await listed.DataAsync()).EnumerateArray());
    }

    /// <summary>A file with problems is refused with every problem, and nothing is kept.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Upload_RefusesAFileWithProblems()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaUploadBad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var wrongName = await PostFileAsync(client, Uploads + "/unsigned", "invoice.txt", Invoice("UP-5"));
        using var notAnInvoice = await PostFileAsync(client, Uploads + "/unsigned", FileName, "<root/>");
        using var wrongSender = await PostFileAsync(client, Uploads + "/unsigned", FileName, Invoice("UP-6"), ("sender_vat", "11111111111"));
        using var listed = await client.GetAtAsync(ArubaTestSupport.Root + "/invoices-out");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongName.StatusCode);
        Assert.Contains(".xml extension", (await wrongName.ReadJsonAsync()).GetProperty("errors").GetProperty("file")[0].GetString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notAnInvoice.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongSender.StatusCode);
        Assert.Contains("sender VAT", (await wrongSender.ReadJsonAsync()).GetProperty("errors").GetProperty("file")[0].GetString(), StringComparison.Ordinal);
        Assert.Empty((await listed.DataAsync()).EnumerateArray());
    }

    /// <summary>The kind must exist, the file must be there, the options must be booleans and the connection must be on.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Upload_ChecksTheRequest()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaUploadRequest");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var unknown = await PostFileAsync(client, Uploads + "/sealed", FileName, Invoice("UP-7"));
        using var noFile = await client.PostAsync(new Uri(Uploads + "/unsigned", UriKind.Relative), new MultipartFormDataContent { { new StringContent("1"), "dry_run" } });
        using var flag = await PostFileAsync(client, Uploads + "/unsigned", FileName, Invoice("UP-8"), ("dry_run", "maybe"));
        using var longVat = await PostFileAsync(client, Uploads + "/unsigned", FileName, Invoice("UP-9"), ("sender_vat", new string('1', 21)));
        using var denied = await PostFileAsync(reader, Uploads + "/unsigned", FileName, Invoice("UP-10"));
        using var off = await client.PutAsJsonAsync("/api/v1/settings/aruba", new { environment = "demo", enabled = false });
        using var disabled = await PostFileAsync(client, Uploads + "/unsigned", FileName, Invoice("UP-11"));

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noFile.StatusCode);
        Assert.True((await noFile.ReadJsonAsync()).GetProperty("errors").TryGetProperty("file", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, flag.StatusCode);
        Assert.True((await flag.ReadJsonAsync()).GetProperty("errors").TryGetProperty("dry_run", out _));
        Assert.True((await longVat.ReadJsonAsync()).GetProperty("errors").TryGetProperty("sender_vat", out _));
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.OK, off.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, disabled.StatusCode);
    }

    /// <summary>The preflight answers with the problems of the file instead of failing, and an unknown kind is a 404.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Preflight_ReportsTheProblemsOfTheFile()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaPreflight");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var valid = await PostFileAsync(client, Uploads + "/unsigned/preflight", FileName, Invoice("PF-1"));
        using var signedName = await PostFileAsync(client, Uploads + "/signed/preflight", FileName, Invoice("PF-2"));
        using var broken = await PostFileAsync(client, Uploads + "/unsigned/preflight", new string('a', 60) + " é.xml", "not xml at all");
        using var empty = await PostFileAsync(client, Uploads + "/unsigned/preflight", FileName, string.Empty);
        using var sender = await PostFileAsync(client, Uploads + "/unsigned/preflight", FileName, Invoice("PF-3"), ("sender_vat", "99999999999"), ("skip_extra_schema", "1"));
        using var matching = await PostFileAsync(client, Uploads + "/unsigned/preflight", FileName, Invoice("PF-4"), ("sender_vat", " it09876543210 "));
        using var unknown = await PostFileAsync(client, Uploads + "/sealed/preflight", FileName, Invoice("PF-5"));
        using var noFile = await client.PostAsync(new Uri(Uploads + "/unsigned/preflight", UriKind.Relative), new MultipartFormDataContent());

        Assert.True((await valid.DataAsync()).GetProperty("valid").GetBoolean());
        var signed = await signedName.DataAsync();
        Assert.False(signed.GetProperty("valid").GetBoolean());
        Assert.Contains(".p7m", signed.GetProperty("problems")[0].GetString(), StringComparison.Ordinal);
        var problems = (await broken.DataAsync()).GetProperty("problems").EnumerateArray().Select(p => p.GetString()).ToList();
        Assert.Contains(problems, p => p!.Contains("longer than 50", StringComparison.Ordinal));
        Assert.Contains(problems, p => p!.Contains("may only contain", StringComparison.Ordinal));
        Assert.True(problems.Count >= 3);
        Assert.Contains("empty", (await empty.DataAsync()).GetProperty("problems")[0].GetString(), StringComparison.Ordinal);
        Assert.Contains("sender VAT", (await sender.DataAsync()).GetProperty("problems")[0].GetString(), StringComparison.Ordinal);
        Assert.True((await matching.DataAsync()).GetProperty("valid").GetBoolean());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noFile.StatusCode);
    }

    private static string Invoice(string number) => ArubaSimulatedInvoiceXml.Build("IT", "01234567890", null, number, new DateOnly(2026, 3, 1));

    private static Task<HttpResponseMessage> PostFileAsync(HttpClient client, string path, string name, string content, params (string Key, string Value)[] fields)
    {
        var form = new MultipartFormDataContent();
        var file = new ByteArrayContent(Encoding.UTF8.GetBytes(content));
        file.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/xml");
        form.Add(file, "file", name);
        foreach (var (key, value) in fields)
        {
            form.Add(new StringContent(value), key);
        }

        return client.PostAsync(new Uri(path, UriKind.Relative), form);
    }
}
