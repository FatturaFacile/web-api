// <copyright file="ApiClientExtensions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Authentication helpers of the HTTP tests.
/// </summary>
public static class ApiClientExtensions
{
    public const string XsrfHeader = "X-XSRF-TOKEN";

    public static async Task<JsonElement> LoginBearerAsync(this HttpClient client, string email, string password = TestData.Password)
    {
        using var response = await client.PostAsJsonAsync("/api/v1/auth/login", new { email, password });
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }

    public static async Task<HttpClient> AuthorizeAsync(this HttpClient client, string email, string password = TestData.Password)
    {
        var tokens = await client.LoginBearerAsync(email, password);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens.GetProperty("accessToken").GetString());
        return client;
    }

    public static async Task<string> FetchXsrfTokenAsync(this HttpClient client)
    {
        using var response = await client.GetAsync(new Uri("/api/v1/auth/csrf-cookie", UriKind.Relative));
        response.EnsureSuccessStatusCode();
        var cookie = response.Headers.GetValues("Set-Cookie").First(c => c.StartsWith("XSRF-TOKEN=", StringComparison.Ordinal));
        return Uri.UnescapeDataString(cookie["XSRF-TOKEN=".Length..cookie.IndexOf(';', StringComparison.Ordinal)]);
    }

    public static async Task<string> LoginWithCookieAsync(this HttpClient client, string email, string password = TestData.Password)
    {
        var token = await client.FetchXsrfTokenAsync();
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/login?useCookies=true") { Content = JsonContent.Create(new { email, password }) };
        request.Headers.Add(XsrfHeader, token);
        using var response = await client.SendAsync(request);
        response.EnsureSuccessStatusCode();
        return await client.FetchXsrfTokenAsync();
    }

    public static Task<JsonElement> ReadJsonAsync(this HttpResponseMessage response)
    {
        ArgumentNullException.ThrowIfNull(response);
        return ReadJsonCoreAsync(response);
    }

    /// <summary>Reads the JSON body of a response, failing with the status and the body when the status is not the expected one.</summary>
    /// <param name="response">The response.</param>
    /// <param name="expected">The expected status.</param>
    /// <returns>The body.</returns>
    public static Task<JsonElement> ReadJsonExpectingAsync(this HttpResponseMessage response, HttpStatusCode expected)
    {
        ArgumentNullException.ThrowIfNull(response);
        return ReadJsonExpectingCoreAsync(response, expected);
    }

    /// <summary>Reads the JSON body of a response, failing with the status and the body when the status is not a success.</summary>
    /// <param name="response">The response.</param>
    /// <returns>The body.</returns>
    public static Task<JsonElement> ReadJsonSucceedingAsync(this HttpResponseMessage response)
    {
        ArgumentNullException.ThrowIfNull(response);
        return ReadJsonExpectingCoreAsync(response, expected: null);
    }

    private static async Task<JsonElement> ReadJsonExpectingCoreAsync(HttpResponseMessage response, HttpStatusCode? expected)
    {
        var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        var ok = expected is null ? response.IsSuccessStatusCode : response.StatusCode == expected;
        Assert.True(ok, $"Unexpected status {((int)response.StatusCode).ToString(CultureInfo.InvariantCulture)} {response.StatusCode} (expected {(expected is null ? "a success" : expected.ToString())}): {json}");
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    private static async Task<JsonElement> ReadJsonCoreAsync(HttpResponseMessage response)
    {
        var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }
}
