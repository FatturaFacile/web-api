// <copyright file="ScimTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net.Http.Headers;
using System.Text.Json;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Helpers of the SCIM HTTP tests: token issuing, a client that authenticates with the SCIM token and SCIM bodies.
/// </summary>
public static class ScimTestSupport
{
    public const string Settings = "/api/v1/settings/security/scim";

    public const string Root = "/api/v1/scim/v2";

    public static Task<string> IssueScimTokenAsync(this ApiFactory factory, string ownerEmail)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return IssueScimTokenCoreAsync(factory, ownerEmail);
    }

    public static HttpClient CreateScimClient(this ApiFactory factory, string? token)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var client = factory.CreateHttpsClient(handleCookies: false);
        if (token is not null)
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return client;
    }

    /// <summary>Builds a SCIM body. Attribute names keep their case ("Operations"): the camel case default of the web serializer would rename them.</summary>
    /// <param name="body">The body.</param>
    /// <returns>The content.</returns>
    public static JsonContent ScimBody(object body) => JsonContent.Create(body, new MediaTypeHeaderValue("application/scim+json"), JsonSerializerOptions.Default);

    public static object UserBody(string email, bool active = true) => new
    {
        schemas = new[] { "urn:ietf:params:scim:schemas:core:2.0:User" },
        userName = email,
        displayName = "Provisioned " + email,
        emails = new[] { new { value = email, primary = true } },
        active,
    };

    public static object PatchBody(string path, object value) => new
    {
        schemas = new[] { "urn:ietf:params:scim:api:messages:2.0:PatchOp" },
        Operations = new[] { new { op = "replace", path, value } },
    };

    public static Task<JsonElement> GetJsonAtAsync(this HttpClient client, string path)
    {
        ArgumentNullException.ThrowIfNull(client);
        return GetJsonAtCoreAsync(client, path);
    }

    public static Task<JsonElement> CreateScimUserAsync(this HttpClient scim, string email)
    {
        ArgumentNullException.ThrowIfNull(scim);
        return CreateScimUserCoreAsync(scim, email);
    }

    private static async Task<string> IssueScimTokenCoreAsync(ApiFactory factory, string ownerEmail)
    {
        using var owner = await factory.CreateBearerClientAsync(ownerEmail);
        using var response = await owner.PostAsJsonAsync(Settings + "/token", new { });
        response.EnsureSuccessStatusCode();
        return (await response.ReadJsonAsync()).GetProperty("data").GetProperty("token").GetString()!;
    }

    private static async Task<JsonElement> GetJsonAtCoreAsync(HttpClient client, string path)
    {
        using var response = await client.GetAtAsync(path);
        return (await response.ReadJsonAsync()).Clone();
    }

    private static async Task<JsonElement> CreateScimUserCoreAsync(HttpClient scim, string email)
    {
        using var response = await scim.PostAsync(new Uri(Root + "/Users", UriKind.Relative), ScimBody(UserBody(email)));
        Assert.Equal(System.Net.HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).Clone();
    }
}
