// <copyright file="IntegrationsTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Helpers of the API key and public API tests.</summary>
public static class IntegrationsTestSupport
{
    /// <summary>The route of the key management.</summary>
    public const string Keys = "/api/v1/integrations/api-keys";

    /// <summary>The route of the public API.</summary>
    public const string Public = "/api/v1/public";

    /// <summary>Creates a key and returns the response data.</summary>
    /// <param name="client">The signed-in client.</param>
    /// <param name="scopes">The scopes.</param>
    /// <returns>The key with its token.</returns>
    public static Task<JsonElement> CreateKeyAsync(this HttpClient client, params string[] scopes) =>
        client.CreateAsync(Keys, new { name = "Shop", scopes });

    /// <summary>Sends a request authenticated with an API key.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="token">The key.</param>
    /// <param name="path">The path.</param>
    /// <param name="body">The body of a POST; a GET without it.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> WithKeyAsync(this ApiFactory factory, string? token, string path, object? body = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SendWithKeyAsync(factory, token, path, body);
    }

    /// <summary>Gets a path and reads the data after checking the status.</summary>
    /// <param name="client">The client.</param>
    /// <param name="path">The path.</param>
    /// <param name="expected">The expected status.</param>
    /// <returns>The data.</returns>
    public static Task<JsonElement> DataOfAsync(this HttpClient client, string path, HttpStatusCode expected = HttpStatusCode.OK)
    {
        ArgumentNullException.ThrowIfNull(client);
        return GetDataAsync(client, path, expected);
    }

    /// <summary>Adds a customer.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenant">The tenant.</param>
    /// <param name="name">The company name.</param>
    /// <returns>The customer.</returns>
    public static Task<Guid> AddClientAsync(this ApiFactory factory, Guid tenant, string name)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var contact = new Contact(ContactTypes.Customer, "IT");
            contact.SetLegalProfile(LegalTypes.Company, name, null, null);
            contact.AssignTenant(tenant);
            _ = ctx.Contacts.Add(contact);
            _ = await ctx.SaveChangesAsync();
            return contact.Id;
        });
    }

    /// <summary>Adds an F24 form.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenant">The tenant.</param>
    /// <param name="date">The payment date.</param>
    /// <param name="status">The status.</param>
    /// <returns>A task.</returns>
    public static Task<int> AddF24Async(this ApiFactory factory, Guid tenant, DateOnly date, string status)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var form = new F24Delegation { PaymentDate = date, Status = status, TaxpayerName = "Acme", TotalDebit = 100m, TotalPayable = 100m };
            form.AssignTenant(tenant);
            _ = ctx.Add(form);
            return await ctx.SaveChangesAsync();
        });
    }

    private static async Task<JsonElement> GetDataAsync(HttpClient client, string path, HttpStatusCode expected)
    {
        using var response = await client.GetAtAsync(path);
        return await response.DataAsync(expected);
    }

    private static async Task<HttpResponseMessage> SendWithKeyAsync(ApiFactory factory, string? token, string path, object? body)
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);
        using var request = new HttpRequestMessage(body is null ? HttpMethod.Get : HttpMethod.Post, path);
        if (body is not null)
        {
            request.Content = JsonContent.Create(body);
        }

        if (token is not null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return await client.SendAsync(request);
    }
}
