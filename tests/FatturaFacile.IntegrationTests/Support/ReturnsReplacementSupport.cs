// <copyright file="ReturnsReplacementSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using static FatturaFacile.IntegrationTests.Support.ReturnsTestSupport;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Calls what the advance replacement and grading tests need.
/// </summary>
public static class ReturnsReplacementSupport
{
    /// <summary>
    /// Ships an advance replacement and returns its data.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="body">The body.</param>
    /// <returns>The advance replacement.</returns>
    public static Task<JsonElement> ShipReplacementAsync(this HttpClient client, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return SendAsync(client, Root + "/advance-replacements", System.Net.HttpStatusCode.Created, body);
    }

    /// <summary>
    /// Posts to an advance replacement and returns its data.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="id">The advance replacement to act on.</param>
    /// <param name="action">The action.</param>
    /// <param name="body">The body.</param>
    /// <returns>The advance replacement after the action.</returns>
    public static Task<JsonElement> DoReplacementAsync(this HttpClient client, string id, string action, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return SendAsync(client, $"{Root}/advance-replacements/{id}/{action}", System.Net.HttpStatusCode.OK, body);
    }

    /// <summary>
    /// Records a grading inspection and returns its data.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="body">The body.</param>
    /// <returns>The inspection.</returns>
    public static Task<JsonElement> GradeAsync(this HttpClient client, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return SendAsync(client, Root + "/grading-inspections", System.Net.HttpStatusCode.Created, body);
    }

    private static async Task<JsonElement> SendAsync(HttpClient client, string path, System.Net.HttpStatusCode expected, object body)
    {
        using var response = await client.PostAsJsonAsync(path, body);
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }
}
