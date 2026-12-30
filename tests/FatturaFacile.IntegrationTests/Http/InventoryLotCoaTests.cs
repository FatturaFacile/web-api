// <copyright file="InventoryLotCoaTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryLotCoaTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root + "/lots";

    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x01, 0x02];

    private static readonly byte[] Jpeg = [0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10, 0x4A, 0x46];

    [Fact]
    public async Task Upload_StoresTheCertificate_AndTheLotServesItBack()
    {
        var world = await factory.SeedInventoryWorldAsync("CoaUpload");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await UploadAsync(owner, stock.Lot, InventorySafetySheetSupport.PdfBytes, "coa lot 1.pdf", ("coa_reference", "COA-1"), ("certification_scheme", "ISO 22000"), ("certification_date", "2026-02-03"));
        using var download = await owner.GetAtAsync($"{Root}/{stock.Lot}/coa");
        using var show = await owner.GetAtAsync($"{Root}/{stock.Lot}");
        using var graph = await owner.GetAtAsync($"{Root}/{stock.Lot}/graph");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var lot = await response.DataAsync();
        Assert.Equal((true, "coa_lot_1.pdf", "COA-1", "ISO 22000", "2026-02-03"), (lot.GetProperty("has_coa").GetBoolean(), lot.GetProperty("coa_original_name").GetString(), lot.GetProperty("coa_reference").GetString(), lot.GetProperty("certification_scheme").GetString(), lot.GetProperty("certification_date").GetString()));
        var stored = await factory.CoaOfAsync(stock.Lot);
        Assert.Equal(("application/pdf", InventorySafetySheetSupport.PdfBytes.Length), (stored.MimeType, stored.Size));
        Assert.Contains("/" + stock.Lot + "/", stored.Path, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, download.StatusCode);
        Assert.Equal("application/pdf", download.Content.Headers.ContentType?.MediaType);
        Assert.Contains("coa_lot_1.pdf", download.Content.Headers.ContentDisposition?.ToString(), StringComparison.Ordinal);
        Assert.Equal(InventorySafetySheetSupport.PdfBytes, await download.Content.ReadAsByteArrayAsync());
        Assert.True((await show.DataAsync()).GetProperty("has_coa").GetBoolean());
        var node = (await graph.DataAsync()).GetProperty("nodes").EnumerateArray().First(n => string.Equals(n.GetProperty("direction").GetString(), "root", StringComparison.Ordinal));
        Assert.True(node.GetProperty("has_coa").GetBoolean());
    }

    [Fact]
    public async Task Upload_ReplacesTheFile_AndKeepsTheReferencesThatAreNotSent()
    {
        var world = await factory.SeedInventoryWorldAsync("CoaReplace");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var first = await UploadAsync(owner, stock.Lot, InventorySafetySheetSupport.PdfBytes, "first.pdf", ("coa_reference", "COA-KEEP"), ("certification_scheme", "BRC"));
        var before = await factory.CoaOfAsync(stock.Lot);

        using var png = await UploadAsync(owner, stock.Lot, Png, "second.PNG");
        var afterPng = await factory.CoaOfAsync(stock.Lot);
        using var jpeg = await UploadAsync(owner, stock.Lot, Jpeg, "third.jpeg");
        var afterJpeg = await factory.CoaOfAsync(stock.Lot);

        var lot = await png.DataAsync();
        Assert.Equal(("COA-KEEP", "BRC", "second.PNG"), (lot.GetProperty("coa_reference").GetString(), lot.GetProperty("certification_scheme").GetString(), lot.GetProperty("coa_original_name").GetString()));
        Assert.Equal(("image/png", Png.Length), (afterPng.MimeType, afterPng.Size));
        Assert.Equal(("image/jpeg", "third.jpeg"), (afterJpeg.MimeType, afterJpeg.Name));
        Assert.NotEqual(before.Path, afterPng.Path);
        Assert.NotEqual(afterPng.Path, afterJpeg.Path);
        using var download = await owner.GetAtAsync($"{Root}/{stock.Lot}/coa");
        Assert.Equal("image/jpeg", download.Content.Headers.ContentType?.MediaType);
        Assert.Equal(Jpeg, await download.Content.ReadAsByteArrayAsync());
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
    }

    [Fact]
    public async Task Upload_ValidatesTheFile_AndTheFields()
    {
        var world = await factory.SeedInventoryWorldAsync("CoaRules");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var missing = await UploadAsync(owner, stock.Lot, null, "none.pdf");
        using var wrongType = await UploadAsync(owner, stock.Lot, [.. "plain text"u8], "notes.txt");
        using var fake = await UploadAsync(owner, stock.Lot, Png, "image.pdf");
        using var oversized = await UploadAsync(owner, stock.Lot, [.. "%PDF-"u8, .. new byte[(10 * 1024 * 1024) + 1]], "huge.pdf");
        using var fields = await UploadAsync(owner, stock.Lot, InventorySafetySheetSupport.PdfBytes, "ok.pdf", ("coa_reference", new string('r', 151)), ("certification_scheme", new string('s', 101)), ("certification_date", "not a date"));

        Assert.True((await missing.ReadJsonAsync()).GetProperty("errors").TryGetProperty("file", out _));
        Assert.True((await wrongType.ReadJsonAsync()).GetProperty("errors").TryGetProperty("file", out _));
        Assert.True((await fake.ReadJsonAsync()).GetProperty("errors").TryGetProperty("file", out _));
        Assert.True((await oversized.ReadJsonAsync()).GetProperty("errors").TryGetProperty("file", out _));
        var fieldErrors = (await fields.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "coa_reference", "certification_scheme", "certification_date" })
        {
            Assert.True(fieldErrors.TryGetProperty(field, out _), field);
        }

        Assert.Null((await factory.CoaOfAsync(stock.Lot)).Path);
    }

    [Fact]
    public async Task Download_WithoutACertificate_Is404_AndTheAccessRulesApply()
    {
        var world = await factory.SeedInventoryWorldAsync("CoaAccess");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var foreign = await factory.SeedInventoryWorldAsync("CoaForeign");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var stranger = await factory.CreateBearerClientAsync(foreign.OwnerEmail);

        using var none = await owner.GetAtAsync($"{Root}/{stock.Lot}/coa");
        using var unknown = await owner.GetAtAsync($"{Root}/{Guid.NewGuid()}/coa");
        using var readerUpload = await UploadAsync(reader, stock.Lot, InventorySafetySheetSupport.PdfBytes, "coa.pdf");
        using var ownerUpload = await UploadAsync(owner, stock.Lot, InventorySafetySheetSupport.PdfBytes, "coa.pdf");
        using var readerDownload = await reader.GetAtAsync($"{Root}/{stock.Lot}/coa");
        using var deniedDownload = await denied.GetAtAsync($"{Root}/{stock.Lot}/coa");
        using var strangerDownload = await stranger.GetAtAsync($"{Root}/{stock.Lot}/coa");
        using var strangerUpload = await UploadAsync(stranger, stock.Lot, InventorySafetySheetSupport.PdfBytes, "coa.pdf");
        using var unknownUpload = await UploadAsync(owner, Guid.NewGuid(), InventorySafetySheetSupport.PdfBytes, "coa.pdf");

        Assert.Equal(HttpStatusCode.NotFound, none.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerUpload.StatusCode);
        Assert.Equal(HttpStatusCode.OK, ownerUpload.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerDownload.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedDownload.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, strangerDownload.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, strangerUpload.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownUpload.StatusCode);
        Assert.Equal(JsonValueKind.Object, (await ownerUpload.ReadJsonAsync()).GetProperty("data").ValueKind);
    }

    private static async Task<HttpResponseMessage> UploadAsync(HttpClient client, Guid lot, byte[]? file, string fileName, params (string Name, string Value)[] fields)
    {
        using var content = new MultipartFormDataContent();
        foreach (var (name, value) in fields)
        {
            content.Add(new StringContent(value), name);
        }

        if (file is not null)
        {
            content.Add(new ByteArrayContent(file), "file", fileName);
        }

        return await client.PostAsync(new Uri($"{Root}/{lot}/coa", UriKind.Relative), content.Readable());
    }
}
