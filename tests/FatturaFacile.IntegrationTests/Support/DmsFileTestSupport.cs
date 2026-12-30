// <copyright file="DmsFileTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Helpers of the file routes of the document manager: versions, downloads, text recognition, links.</summary>
public static class DmsFileTestSupport
{
    /// <summary>Uploads a file as a new document.</summary>
    /// <param name="client">The signed-in client.</param>
    /// <param name="title">The title.</param>
    /// <param name="fileName">The file name, which decides the type.</param>
    /// <param name="content">The content.</param>
    /// <returns>The identifier of the document.</returns>
    public static Task<Guid> UploadFileAsync(this HttpClient client, string title, string fileName, byte[] content)
    {
        ArgumentNullException.ThrowIfNull(client);
        return UploadFileCoreAsync(client, title, fileName, content);
    }

    /// <summary>Uploads a plain text file as a new document.</summary>
    /// <param name="client">The signed-in client.</param>
    /// <param name="title">The title.</param>
    /// <param name="text">The text.</param>
    /// <returns>The identifier of the document.</returns>
    public static Task<Guid> UploadTextAsync(this HttpClient client, string title, string text) =>
        client.UploadFileAsync(title, "note.txt", Encoding.UTF8.GetBytes(text));

    /// <summary>Posts a file to the versions of a document.</summary>
    /// <param name="client">The signed-in client.</param>
    /// <param name="id">The document.</param>
    /// <param name="fileName">The file name.</param>
    /// <param name="content">The content; none sends no file.</param>
    /// <param name="fields">More form fields.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> PostVersionAsync(this HttpClient client, Guid id, string fileName, byte[]? content, params (string Key, string Value)[] fields)
    {
        ArgumentNullException.ThrowIfNull(client);
        return PostVersionCoreAsync(client, id, fileName, content, fields);
    }

    /// <summary>Lists the actions of the audit trail of a document, newest first.</summary>
    /// <param name="client">The client of an owner.</param>
    /// <param name="id">The document.</param>
    /// <returns>The actions.</returns>
    public static Task<IReadOnlyList<string?>> AuditActionsAsync(this HttpClient client, Guid id)
    {
        ArgumentNullException.ThrowIfNull(client);
        return AuditActionsCoreAsync(client, id);
    }

    /// <summary>Forgets the vault file of a version, as if it had been purged.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="versionId">The version.</param>
    /// <returns>A task.</returns>
    public static Task DetachBlobAsync(this ApiFactory factory, Guid versionId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var version = await db.Set<DmsDocumentVersion>().IgnoreQueryFilters().FirstAsync(v => v.Id == versionId);
            version.BlobId = null;
            _ = await db.SaveChangesAsync();
            return 0;
        });
    }

    /// <summary>Counts the rows of a table of a document, deleted or not.</summary>
    /// <typeparam name="TEntity">The entity.</typeparam>
    /// <param name="factory">The API factory.</param>
    /// <returns>The number of live rows.</returns>
    public static Task<int> CountRowsAsync<TEntity>(this ApiFactory factory)
        where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(db => db.Set<TEntity>().IgnoreQueryFilters([QueryFilterNames.Tenant]).CountAsync());
    }

    private static async Task<Guid> UploadFileCoreAsync(HttpClient client, string title, string fileName, byte[] content)
    {
        using var form = DmsDocumentTestSupport.Form(fileName, content, ("title", title));
        using var response = await client.PostAsync(new Uri(DmsDocumentTestSupport.Documents, UriKind.Relative), form);
        return (await response.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid();
    }

    private static async Task<HttpResponseMessage> PostVersionCoreAsync(HttpClient client, Guid id, string fileName, byte[]? content, (string Key, string Value)[] fields)
    {
        using var form = DmsDocumentTestSupport.Form(fileName, content, fields);
        return await client.PostAsync(new Uri($"{DmsDocumentTestSupport.Documents}/{id}/versions", UriKind.Relative), form);
    }

    private static async Task<IReadOnlyList<string?>> AuditActionsCoreAsync(HttpClient client, Guid id)
    {
        using var response = await client.GetAsync(new Uri($"{DmsDocumentTestSupport.Documents}/{id}/audit-trail", UriKind.Relative));
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(e => e.GetProperty("action").GetString())];
    }
}
