// <copyright file="DmsDocumentOcrTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The text recognition and the field extraction of a document over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DmsDocumentOcrTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Route = DmsDocumentTestSupport.Documents;

    /// <summary>The text of a plain text file is read, kept in the job and shown on request.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Ocr_ReadsTextFiles()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsOcrText");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = await member.UploadTextAsync("Note", "Hello ocr");

        using var before = await reader.GetAsync($"{Route}/{id}/ocr");
        using var queued = await member.PostAsync(new Uri($"{Route}/{id}/ocr", UriKind.Relative), content: null);
        var job = (await queued.ReadJsonAsync()).GetProperty("data");
        using var again = await member.PostAsync(new Uri($"{Route}/{id}/ocr", UriKind.Relative), content: null);
        using var plain = await reader.GetAsync($"{Route}/{id}/ocr");
        var hidden = (await plain.ReadJsonAsync()).GetProperty("data");
        using var withText = await reader.GetAsync($"{Route}/{id}/ocr?include_text=true");
        var shown = (await withText.ReadJsonAsync()).GetProperty("data");
        using var numeric = await reader.GetAsync($"{Route}/{id}/ocr?include_text=1");
        using var document = await reader.GetAsync($"{Route}/{id}");
        var version = (await document.ReadJsonAsync()).GetProperty("data").GetProperty("versions")[0];
        var stored = await factory.StoredDocumentAsync(id);

        Assert.Equal(HttpStatusCode.NotFound, before.StatusCode);
        Assert.Equal(HttpStatusCode.OK, queued.StatusCode);
        Assert.Equal("completed", job.GetProperty("status").GetString());
        Assert.Equal("plain-text", job.GetProperty("engine").GetString());
        Assert.Equal(1, job.GetProperty("page_count").GetInt32());
        Assert.Equal(1, job.GetProperty("attempts").GetInt32());
        Assert.Equal(JsonValueKind.Null, job.GetProperty("text_content").ValueKind);
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal(2, hidden.GetProperty("attempts").GetInt32());
        Assert.Equal(JsonValueKind.Null, hidden.GetProperty("text_content").ValueKind);
        Assert.Equal("Hello ocr", shown.GetProperty("text_content").GetString());
        Assert.Equal("Hello ocr", (await numeric.ReadJsonAsync()).GetProperty("data").GetProperty("text_content").GetString());
        Assert.Equal("completed", version.GetProperty("ocr_status").GetString());
        Assert.Equal("Hello ocr", stored.OcrText);
    }

    /// <summary>Files the built-in engine cannot read give a failed job with the reason.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Ocr_ReportsWhatItCannotRead()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsOcrFail");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var scan = await member.UploadedAsync("Scan", "ocr-scan");
        var picture = await member.UploadFileAsync("Picture", "a.png", DmsDocumentTestSupport.Png("ocr-picture"));
        var purged = await member.UploadTextAsync("Purged", "Will be purged");
        await factory.DetachBlobAsync((await factory.StoredVersionsAsync(purged))[0].Id);

        using var pdf = await member.PostAsync(new Uri($"{Route}/{scan}/ocr", UriKind.Relative), content: null);
        using var png = await member.PostAsync(new Uri($"{Route}/{picture}/ocr", UriKind.Relative), content: null);
        using var gone = await member.PostAsync(new Uri($"{Route}/{purged}/ocr", UriKind.Relative), content: null);

        var first = (await pdf.ReadJsonAsync()).GetProperty("data");
        var second = (await png.ReadJsonAsync()).GetProperty("data");
        var third = (await gone.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("failed", first.GetProperty("status").GetString());
        Assert.Equal("no_text_layer", first.GetProperty("failure_reason").GetString());
        Assert.Equal("failed", second.GetProperty("status").GetString());
        Assert.Equal("no_ocr_engine", second.GetProperty("failure_reason").GetString());
        Assert.Equal("failed", third.GetProperty("status").GetString());
        Assert.Equal("file_missing", third.GetProperty("failure_reason").GetString());
    }

    /// <summary>The rules of the OCR routes: a file is needed, the rights are checked, and a hidden document is not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Ocr_AppliesTheRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsOcrRules");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = await member.UploadTextAsync("Note", "Rules");
        var empty = await factory.SeedDocumentAsync(world.Tenant, "No file");
        var hidden = await factory.SeedDocumentAsync(world.Tenant, "Hidden", confidential: true);

        using var noFile = await member.PostAsync(new Uri($"{Route}/{empty}/ocr", UriKind.Relative), content: null);
        using var noFileExtraction = await member.PostAsync(new Uri($"{Route}/{empty}/extractions", UriKind.Relative), content: null);
        using var readOnly = await reader.PostAsync(new Uri($"{Route}/{id}/ocr", UriKind.Relative), content: null);
        using var readOnlyExtraction = await reader.PostAsync(new Uri($"{Route}/{id}/extractions", UriKind.Relative), content: null);
        using var invisible = await member.PostAsync(new Uri($"{Route}/{hidden}/ocr", UriKind.Relative), content: null);
        using var invisibleRead = await member.GetAsync($"{Route}/{hidden}/ocr");
        using var invisibleExtractions = await member.GetAsync($"{Route}/{hidden}/extractions");
        using var missing = await member.GetAsync($"{Route}/{Guid.NewGuid()}/extractions");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noFile.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noFileExtraction.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnlyExtraction.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, invisible.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, invisibleRead.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, invisibleExtractions.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    /// <summary>The fields of an invoice are proposed from its text and listed, newest first.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Extractions_ProposeTheFields()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsOcrExtract");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = await member.UploadTextAsync("Invoice", "ACME SA CHE-123.456.789 MWST\nInvoice no. 2026-0042 of 12.03.2026\nTotal CHF 1'234.50\n");

        using var first = await member.PostAsync(new Uri($"{Route}/{id}/extractions", UriKind.Relative), content: null);
        var data = (await first.ReadJsonAsync()).GetProperty("data");
        using var second = await member.PostAsync(new Uri($"{Route}/{id}/extractions", UriKind.Relative), content: null);
        using var listed = await reader.GetAsync($"{Route}/{id}/extractions");
        var rows = (await listed.ReadJsonAsync()).GetProperty("data");
        var fields = data.GetProperty("proposed_fields");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("proposed", data.GetProperty("status").GetString());
        Assert.Equal("rules", data.GetProperty("driver").GetString());
        Assert.Equal("2026-0042", fields.GetProperty("invoice_number").GetString());
        Assert.Equal("2026-03-12", fields.GetProperty("document_date").GetString());
        Assert.Equal("1234.50", fields.GetProperty("total_amount").GetString());
        Assert.Equal("CHF", fields.GetProperty("currency").GetString());
        Assert.Equal("CHE-123.456.789", fields.GetProperty("vat_number").GetString());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("confirmed_fields").ValueKind);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal(2, rows.GetArrayLength());
        Assert.Equal((await second.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid(), rows[0].GetProperty("id").GetGuid());
    }

    /// <summary>A file without text gives a failed extraction that says why.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Extractions_FailWithoutText()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsOcrExtractFail");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var id = await member.UploadedAsync("Scan", "extract-scan");

        using var response = await member.PostAsync(new Uri($"{Route}/{id}/extractions", UriKind.Relative), content: null);
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("failed", data.GetProperty("status").GetString());
        Assert.Equal("no_text_layer", data.GetProperty("failure_reason").GetString());
        Assert.Empty(data.GetProperty("proposed_fields").EnumerateObject());
    }
}
