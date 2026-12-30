// <copyright file="DmsDocumentTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net.Http.Headers;
using System.Text;
using FatturaFacile.Domain.DocumentManagement;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Helpers of the document tests: uploads, seeded locks and stored rows.</summary>
public static class DmsDocumentTestSupport
{
    /// <summary>The route of the documents.</summary>
    public const string Documents = DmsTestSupport.Root + "/documents";

    /// <summary>Builds the content of a small PDF; the seed makes its hash unique.</summary>
    /// <param name="seed">The text that makes the file unique.</param>
    /// <returns>The bytes.</returns>
    public static byte[] Pdf(string seed) => Encoding.ASCII.GetBytes("%PDF-1.4\n" + seed + "\n%%EOF");

    /// <summary>Builds the content of a small PNG; the seed makes its hash unique.</summary>
    /// <param name="seed">The text that makes the file unique.</param>
    /// <returns>The bytes.</returns>
    public static byte[] Png(string seed) => [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, .. Encoding.ASCII.GetBytes(seed)];

    /// <summary>Builds a multipart form with a file and text fields.</summary>
    /// <param name="fileName">The name of the file.</param>
    /// <param name="content">The content; empty sends no file.</param>
    /// <param name="fields">The text fields.</param>
    /// <returns>The form.</returns>
    public static MultipartFormDataContent Form(string fileName, byte[]? content, params (string Key, string Value)[] fields)
    {
        var form = new MultipartFormDataContent();
        if (content is not null)
        {
            var file = new ByteArrayContent(content);
            file.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            form.Add(file, "file", fileName);
        }

        foreach (var (key, value) in fields)
        {
            form.Add(new StringContent(value), key);
        }

        return form;
    }

    /// <summary>Uploads a PDF as a new document.</summary>
    /// <param name="client">The client.</param>
    /// <param name="title">The title.</param>
    /// <param name="seed">The text that makes the file unique.</param>
    /// <param name="fields">More form fields.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> UploadAsync(this HttpClient client, string title, string seed, params (string Key, string Value)[] fields)
    {
        ArgumentNullException.ThrowIfNull(client);
        return UploadCoreAsync(client, title, seed, fields);
    }

    /// <summary>Uploads a PDF and returns the identifier of the new document.</summary>
    /// <param name="client">The client.</param>
    /// <param name="title">The title.</param>
    /// <param name="seed">The text that makes the file unique.</param>
    /// <returns>The document.</returns>
    public static async Task<Guid> UploadedAsync(this HttpClient client, string title, string seed)
    {
        // The argument name picks this overload: with two strings alone the payment import upload would win
        using var response = await client.UploadAsync(title, seed, fields: []);
        return (await response.ReadJsonSucceedingAsync()).GetProperty("data").GetProperty("id").GetGuid();
    }

    /// <summary>Changes a stored document.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="id">The document.</param>
    /// <param name="change">The change.</param>
    /// <returns>A task.</returns>
    public static Task ChangeDocumentAsync(this ApiFactory factory, Guid id, Action<DmsDocument> change)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(change);
        return factory.InGlobalScopeAsync(async db =>
        {
            var document = await db.Set<DmsDocument>().IgnoreQueryFilters().FirstAsync(d => d.Id == id);
            change(document);
            _ = await db.SaveChangesAsync();
            return 0;
        });
    }

    /// <summary>Reads a document back.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="id">The document.</param>
    /// <returns>The stored document.</returns>
    public static Task<DmsDocument> StoredDocumentAsync(this ApiFactory factory, Guid id)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(db => db.Set<DmsDocument>().IgnoreQueryFilters().FirstAsync(d => d.Id == id));
    }

    /// <summary>Reads the live versions of a document.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="id">The document.</param>
    /// <returns>The versions, oldest first.</returns>
    public static Task<IReadOnlyList<DmsDocumentVersion>> StoredVersionsAsync(this ApiFactory factory, Guid id)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<IReadOnlyList<DmsDocumentVersion>>(async db =>
            await db.Set<DmsDocumentVersion>().IgnoreQueryFilters().Where(v => v.DocumentId == id).OrderBy(v => v.VersionNumber).ToListAsync());
    }

    /// <summary>Reads the vault file rows of a company.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <returns>The rows.</returns>
    public static Task<IReadOnlyList<DmsBlob>> StoredBlobsAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<IReadOnlyList<DmsBlob>>(async db =>
            await db.Set<DmsBlob>().IgnoreQueryFilters().Where(b => EF.Property<Guid?>(b, "TenantId") == tenantId).ToListAsync());
    }

    /// <summary>Sets the storage quota of a company.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="bytes">The quota.</param>
    /// <returns>A task.</returns>
    public static Task SetQuotaAsync(this ApiFactory factory, Guid tenantId, long bytes)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var setting = new DmsStorageSetting { QuotaBytes = bytes };
            setting.AssignTenant(tenantId);
            _ = db.Set<DmsStorageSetting>().Add(setting);
            _ = await db.SaveChangesAsync();
            return 0;
        });
    }

    private static async Task<HttpResponseMessage> UploadCoreAsync(HttpClient client, string title, string seed, (string Key, string Value)[] fields)
    {
        using var form = Form(seed + ".pdf", Pdf(seed), [("title", title), .. fields]);
        return await client.PostAsync(new Uri(Documents, UriKind.Relative), form);
    }
}
