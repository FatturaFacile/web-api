// <copyright file="DmsDossierTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net.Http.Headers;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Helpers of the dossier HTTP tests.</summary>
public static class DmsDossierTestSupport
{
    /// <summary>The route of the dossiers.</summary>
    public const string Dossiers = DmsTestSupport.Root + "/dossiers";

    /// <summary>Adds a customer.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="name">The legal name.</param>
    /// <returns>The identifier of the contact.</returns>
    public static Task<Guid> SeedContactAsync(this ApiFactory factory, Guid tenantId, string name)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var customer = new Contact(ContactTypes.Customer, "IT");
            customer.AssignTenant(tenantId);
            customer.SetLegalProfile(null, name, null, null);
            _ = ctx.Contacts.Add(customer);
            _ = await ctx.SaveChangesAsync();
            return customer.Id;
        });
    }

    /// <summary>Builds a form with several files in the field "files".</summary>
    /// <param name="files">The files: name and content.</param>
    /// <param name="fields">The text fields.</param>
    /// <returns>The form.</returns>
    public static MultipartFormDataContent FilesForm(IEnumerable<(string Name, byte[] Content)> files, params (string Key, string Value)[] fields)
    {
        ArgumentNullException.ThrowIfNull(files);
        var form = new MultipartFormDataContent();
        foreach (var (name, content) in files)
        {
            var file = new ByteArrayContent(content);
            file.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            form.Add(file, "files", name);
        }

        foreach (var (key, value) in fields)
        {
            form.Add(new StringContent(value), key);
        }

        return form;
    }

    /// <summary>Posts files to a dossier.</summary>
    /// <param name="client">The signed-in client.</param>
    /// <param name="type">The type of the record.</param>
    /// <param name="id">The record.</param>
    /// <param name="files">The files: name and content.</param>
    /// <param name="fields">The text fields.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> PostDossierAsync(this HttpClient client, string type, Guid id, IEnumerable<(string Name, byte[] Content)> files, params (string Key, string Value)[] fields)
    {
        ArgumentNullException.ThrowIfNull(client);
        return PostDossierCoreAsync(client, type, id, files, fields);
    }

    private static async Task<HttpResponseMessage> PostDossierCoreAsync(HttpClient client, string type, Guid id, IEnumerable<(string Name, byte[] Content)> files, (string Key, string Value)[] fields)
    {
        using var form = FilesForm(files, fields);
        return await client.PostAsync(new Uri($"{Dossiers}/{type}/{id}/documents", UriKind.Relative), form);
    }
}
