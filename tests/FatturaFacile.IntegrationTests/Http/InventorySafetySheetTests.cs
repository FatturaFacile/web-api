// <copyright file="InventorySafetySheetTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventorySafetySheetTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root + "/safety-sheets";

    [Fact]
    public async Task Create_StoresTheSheetOfAProductInOneLanguage()
    {
        var world = await factory.SeedInventoryWorldAsync("SafetySheet");
        var product = await factory.AddProductAsync(world.Tenant, "SOLV-1");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync(Root, new { product_id = product, language = "it", title = "Solvente" });
        using var otherLanguage = await owner.PostAsJsonAsync(Root, new { product_id = product, language = "de", title = "Lösungsmittel" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = await response.DataAsync();
        Assert.Equal((product.ToString(), "it", "Solvente"), (data.GetProperty("product_id").GetString(), data.GetProperty("language").GetString(), data.GetProperty("title").GetString()));
        Assert.Equal(JsonValueKind.Null, data.GetProperty("current_version_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("current_version").ValueKind);
        Assert.Equal(HttpStatusCode.Created, otherLanguage.StatusCode);
    }

    [Fact]
    public async Task Create_AcceptsAProductOfTheGlobalCatalogue()
    {
        var world = await factory.SeedInventoryWorldAsync("SafetySheet");
        var global = await factory.AddProductAsync(null, $"GLOB-{Guid.NewGuid():N}");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync(Root, new { product_id = global, language = "en", title = "Global" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Create_ValidatesTheBody_AndOneSheetPerProductAndLanguage()
    {
        var world = await factory.SeedInventoryWorldAsync("SafetySheet");
        var other = await factory.SeedInventoryWorldAsync("SafetySheetOther");
        var product = await factory.AddProductAsync(world.Tenant, "SOLV-2");
        var foreign = await factory.AddProductAsync(other.Tenant, "FOREIGN-1");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        _ = await owner.CreateSheetAsync(product, "it", "Solvente");

        using var empty = await owner.PostAsJsonAsync(Root, new { });
        using var invalid = await owner.PostAsJsonAsync(Root, new { product_id = Guid.NewGuid(), language = "toolong", title = new string('t', 201) });
        using var foreignProduct = await owner.PostAsJsonAsync(Root, new { product_id = foreign, language = "it", title = "X" });
        using var duplicate = await owner.PostAsJsonAsync(Root, new { product_id = product, language = "it", title = "Again" });
        using var blank = await owner.PostAsJsonAsync(Root, new { product_id = product, language = " ", title = " " });
        using var typed = await owner.PostAsJsonAsync(Root, new { product_id = "x", language = 5, title = 6 });
        using var readOnly = await reader.PostAsJsonAsync(Root, new { product_id = product, language = "fr", title = "Solvant" });

        var emptyErrors = (await empty.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "product_id", "language", "title" })
        {
            Assert.True(emptyErrors.TryGetProperty(field, out _), field);
        }

        var invalidErrors = (await invalid.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "product_id", "language", "title" })
        {
            Assert.True(invalidErrors.TryGetProperty(field, out _), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignProduct.StatusCode);
        Assert.True((await foreignProduct.ReadJsonAsync()).GetProperty("errors").TryGetProperty("product_id", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.True((await duplicate.ReadJsonAsync()).GetProperty("errors").TryGetProperty("language", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blank.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
    }

    [Fact]
    public async Task AddVersion_StoresTheNumberedRevision_AndMakesItTheCurrentOne()
    {
        var world = await factory.SeedInventoryWorldAsync("SafetySheet");
        var product = await factory.AddProductAsync(world.Tenant, "SOLV-3");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sheet = await owner.CreateSheetAsync(product, "it", "Solvente");

        using var first = await owner.UploadVersionAsync(sheet, [("revision_date", "2026-01-15"), ("hazard_classes[]", "Flam. Liq. 2"), ("hazard_classes[]", "Eye Irrit. 2"), ("signal_word", "Danger"), ("notes", "Initial")], InventorySafetySheetSupport.PdfBytes, "My sheet (v1).pdf");
        using var second = await owner.UploadVersionAsync(sheet, [("revision_date", "2026-06-01"), ("hazard_classes[0]", "Skin Irrit. 2")], InventorySafetySheetSupport.PdfBytes);
        using var empty = await owner.UploadVersionAsync(sheet, [("revision_date", "2026-07-01"), ("hazard_classes", "[]")], InventorySafetySheetSupport.PdfBytes);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        var one = await first.DataAsync();
        Assert.Equal((sheet.ToString(), 1, "2026-01-15", "Danger", "Initial"), (one.GetProperty("safety_data_sheet_id").GetString(), one.GetProperty("version_number").GetInt32(), one.GetProperty("revision_date").GetString(), one.GetProperty("signal_word").GetString(), one.GetProperty("notes").GetString()));
        string[] classes = [.. one.GetProperty("hazard_classes").EnumerateArray().Select(c => c.GetString()!)];
        Assert.Equal(["Flam. Liq. 2", "Eye Irrit. 2"], classes);
        Assert.Equal(("My_sheet__v1_.pdf", "application/pdf", InventorySafetySheetSupport.PdfBytes.Length), (one.GetProperty("original_name").GetString(), one.GetProperty("mime_type").GetString(), one.GetProperty("size").GetInt64()));
        Assert.False(one.TryGetProperty("storage_path", out _));
        var two = await second.DataAsync();
        Assert.Equal((2, "Skin Irrit. 2"), (two.GetProperty("version_number").GetInt32(), two.GetProperty("hazard_classes")[0].GetString()));
        Assert.Equal(HttpStatusCode.Created, empty.StatusCode);
        Assert.Equal(0, (await empty.DataAsync()).GetProperty("hazard_classes").GetArrayLength());

        using var list = await owner.GetAtAsync($"{Root}?product_id={product}");
        var sheets = (await list.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, sheets.GetArrayLength());
        Assert.Equal(3, sheets[0].GetProperty("current_version").GetProperty("version_number").GetInt32());
        Assert.Equal((await empty.DataAsync()).GetProperty("id").GetString(), sheets[0].GetProperty("current_version_id").GetString());
    }

    [Fact]
    public async Task Versions_ListsTheRevisionsLatestFirst_AndTheFileComesBack()
    {
        var world = await factory.SeedInventoryWorldAsync("SafetySheet");
        var product = await factory.AddProductAsync(world.Tenant, "SOLV-4");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var sheet = await owner.CreateSheetAsync(product, "fr", "Solvant");
        using var first = await owner.UploadVersionAsync(sheet, [("revision_date", "2026-01-15"), ("hazard_classes[]", "A")], InventorySafetySheetSupport.PdfBytes, "one.pdf");
        using var second = await owner.UploadVersionAsync(sheet, [("revision_date", "2026-02-15"), ("hazard_classes[]", "B")], [.. InventorySafetySheetSupport.PdfBytes, 33], "two.pdf");
        var firstId = (await first.DataAsync()).GetProperty("id").GetString()!;
        var secondId = (await second.DataAsync()).GetProperty("id").GetString()!;

        using var versions = await reader.GetAtAsync($"{Root}/{sheet}/versions");
        using var file = await reader.GetAtAsync($"{Root}/versions/{secondId}/file");
        using var firstFile = await reader.GetAtAsync($"{Root}/versions/{firstId}/file");

        var data = (await versions.ReadJsonAsync()).GetProperty("data");
        string[] order = [.. data.EnumerateArray().Select(v => v.GetProperty("id").GetString()!)];
        Assert.Equal([secondId, firstId], order);
        Assert.Equal(HttpStatusCode.OK, file.StatusCode);
        Assert.Equal("application/pdf", file.Content.Headers.ContentType?.MediaType);
        Assert.Equal("two.pdf", file.Content.Headers.ContentDisposition?.FileName);
        Assert.Equal([.. InventorySafetySheetSupport.PdfBytes, 33], await file.Content.ReadAsByteArrayAsync());
        Assert.Equal(InventorySafetySheetSupport.PdfBytes, await firstFile.Content.ReadAsByteArrayAsync());
        Assert.True(file.Headers.Contains("X-Content-Type-Options"));
    }

    [Fact]
    public async Task AddVersion_ValidatesTheForm()
    {
        var world = await factory.SeedInventoryWorldAsync("SafetySheet");
        var product = await factory.AddProductAsync(world.Tenant, "SOLV-5");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sheet = await owner.CreateSheetAsync(product, "it", "Solvente");
        var valid = new[] { ("revision_date", "2026-01-15"), ("hazard_classes[]", "A") };

        using var nothing = await owner.UploadVersionAsync(sheet, [], null);
        using var noFile = await owner.UploadVersionAsync(sheet, valid, null);
        using var notPdf = await owner.UploadVersionAsync(sheet, valid, "plain text"u8.ToArray(), "sheet.txt");
        using var fakePdf = await owner.UploadVersionAsync(sheet, valid, [1, 2, 3], "sheet.pdf");
        using var tooBig = await owner.UploadVersionAsync(sheet, valid, [.. InventorySafetySheetSupport.PdfBytes, .. new byte[(20480 * 1024) + 1]]);
        using var longFields = await owner.UploadVersionAsync(sheet, [("revision_date", "2026-01-15"), ("hazard_classes[]", new string('h', 101)), ("signal_word", new string('s', 51)), ("notes", new string('n', 2001))], InventorySafetySheetSupport.PdfBytes);
        using var badDate = await owner.UploadVersionAsync(sheet, [("revision_date", "yesterday"), ("hazard_classes[]", "A")], InventorySafetySheetSupport.PdfBytes);
        using var noClasses = await owner.UploadVersionAsync(sheet, [("revision_date", "2026-01-15")], InventorySafetySheetSupport.PdfBytes);
        using var textClasses = await owner.UploadVersionAsync(sheet, [("revision_date", "2026-01-15"), ("hazard_classes", "not an array")], InventorySafetySheetSupport.PdfBytes);

        var nothingErrors = (await nothing.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "file", "revision_date", "hazard_classes" })
        {
            Assert.True(nothingErrors.TryGetProperty(field, out _), field);
        }

        foreach (var response in new[] { noFile, notPdf, fakePdf, tooBig, longFields, badDate, noClasses, textClasses })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.True((await noFile.ReadJsonAsync()).GetProperty("errors").TryGetProperty("file", out _));
        Assert.True((await notPdf.ReadJsonAsync()).GetProperty("errors").TryGetProperty("file", out _));
        Assert.True((await fakePdf.ReadJsonAsync()).GetProperty("errors").TryGetProperty("file", out _));
        Assert.True((await tooBig.ReadJsonAsync()).GetProperty("errors").TryGetProperty("file", out _));
        var longErrors = (await longFields.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "hazard_classes.0", "signal_word", "notes" })
        {
            Assert.True(longErrors.TryGetProperty(field, out _), field);
        }

        Assert.True((await badDate.ReadJsonAsync()).GetProperty("errors").TryGetProperty("revision_date", out _));
        Assert.True((await noClasses.ReadJsonAsync()).GetProperty("errors").TryGetProperty("hazard_classes", out _));
        Assert.True((await textClasses.ReadJsonAsync()).GetProperty("errors").TryGetProperty("hazard_classes", out _));
    }

    [Fact]
    public async Task Sheets_AreLimitedToTheTenantAndTheModule()
    {
        var world = await factory.SeedInventoryWorldAsync("SafetySheet");
        var other = await factory.SeedInventoryWorldAsync("SafetySheetOther");
        var product = await factory.AddProductAsync(world.Tenant, "SOLV-6");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var sheet = await owner.CreateSheetAsync(product, "it", "Solvente");
        using var uploaded = await owner.UploadVersionAsync(sheet, [("revision_date", "2026-01-15"), ("hazard_classes[]", "A")], InventorySafetySheetSupport.PdfBytes);
        var version = (await uploaded.DataAsync()).GetProperty("id").GetString();
        var missing = Guid.NewGuid();

        using var foreignList = await stranger.GetAtAsync(Root);
        using var foreignVersions = await stranger.GetAtAsync($"{Root}/{sheet}/versions");
        using var foreignFile = await stranger.GetAtAsync($"{Root}/versions/{version}/file");
        using var foreignUpload = await stranger.UploadVersionAsync(sheet, [("revision_date", "2026-01-15"), ("hazard_classes[]", "A")], InventorySafetySheetSupport.PdfBytes);
        using var missingVersions = await owner.GetAtAsync($"{Root}/{missing}/versions");
        using var missingFile = await owner.GetAtAsync($"{Root}/versions/{missing}/file");
        using var missingUpload = await owner.UploadVersionAsync(missing, [("revision_date", "2026-01-15"), ("hazard_classes[]", "A")], InventorySafetySheetSupport.PdfBytes);
        using var readerUpload = await reader.UploadVersionAsync(sheet, [("revision_date", "2026-01-15"), ("hazard_classes[]", "A")], InventorySafetySheetSupport.PdfBytes);
        using var readerList = await reader.GetAtAsync(Root);
        using var deniedList = await denied.GetAtAsync(Root);
        using var badFilter = await owner.GetAtAsync($"{Root}?product_id=nope");
        using var allSheets = await owner.GetAtAsync(Root);

        Assert.Equal(0, (await foreignList.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, foreignVersions.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignFile.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignUpload.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingVersions.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingFile.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingUpload.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerUpload.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFilter.StatusCode);
        Assert.Equal(1, (await allSheets.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task List_SortsByTitle_AndFiltersByProduct()
    {
        var world = await factory.SeedInventoryWorldAsync("SafetySheet");
        var first = await factory.AddProductAsync(world.Tenant, "SOLV-7");
        var second = await factory.AddProductAsync(world.Tenant, "SOLV-8");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var zinc = await owner.CreateSheetAsync(first, "it", "Zinc");
        var acid = await owner.CreateSheetAsync(second, "it", "Acid");
        var acidFr = await owner.CreateSheetAsync(second, "fr", "Acide");

        using var all = await owner.GetAtAsync(Root);
        using var forFirst = await owner.GetAtAsync($"{Root}?product_id={first}");
        using var forSecond = await owner.GetAtAsync($"{Root}?product_id={second}");

        Assert.Equal([acid, acidFr, zinc], Ids(await all.ReadJsonAsync()));
        Assert.Equal([zinc], Ids(await forFirst.ReadJsonAsync()));
        Assert.Equal([acid, acidFr], Ids(await forSecond.ReadJsonAsync()));
    }

    private static List<Guid> Ids(JsonElement envelope) =>
        [.. envelope.GetProperty("data").EnumerateArray().Select(s => Guid.Parse(s.GetProperty("id").GetString()!))];
}
