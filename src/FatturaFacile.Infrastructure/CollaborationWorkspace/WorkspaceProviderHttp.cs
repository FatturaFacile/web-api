// <copyright file="WorkspaceProviderHttp.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace FatturaFacile.Infrastructure.CollaborationWorkspace;

/// <summary>Calls the platforms and reads their JSON answers. A request is never repeated and nothing is logged.</summary>
/// <param name="clients">The HTTP clients.</param>
public sealed class WorkspaceProviderHttp(IHttpClientFactory clients)
{
    /// <summary>The name of the HTTP client.</summary>
    public const string ClientName = "collaboration-workspace";

    /// <summary>Appends a path to a configured root, with or without a trailing slash.</summary>
    /// <param name="root">The root.</param>
    /// <param name="path">The path.</param>
    /// <returns>The address.</returns>
    public static Uri Join(Uri root, string path)
    {
        ArgumentNullException.ThrowIfNull(root);
        ArgumentNullException.ThrowIfNull(path);
        return new Uri(string.Join('/', root.AbsoluteUri.TrimEnd('/'), path.TrimStart('/')));
    }

    /// <summary>Reads a text member of an object.</summary>
    /// <param name="element">The object.</param>
    /// <param name="name">The member.</param>
    /// <returns>The text, or null.</returns>
    public static string? Text(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    /// <summary>Posts a form.</summary>
    /// <param name="address">The address.</param>
    /// <param name="form">The fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The status (0 when unreachable) and the body.</returns>
    public Task<(int Status, JsonElement Body)> SubmitAsync(Uri address, IReadOnlyDictionary<string, string> form, CancellationToken cancellationToken) =>
        SendAsync(HttpMethod.Post, address, bearer: null, form, cancellationToken);

    /// <summary>Gets a document.</summary>
    /// <param name="address">The address.</param>
    /// <param name="bearer">The bearer token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The status (0 when unreachable) and the body.</returns>
    public Task<(int Status, JsonElement Body)> ReadAsync(Uri address, string? bearer, CancellationToken cancellationToken) =>
        SendAsync(HttpMethod.Get, address, bearer, form: null, cancellationToken);

    /// <summary>Posts without a body.</summary>
    /// <param name="address">The address.</param>
    /// <param name="bearer">The bearer token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The status (0 when unreachable) and the body.</returns>
    public Task<(int Status, JsonElement Body)> InvokeAsync(Uri address, string bearer, CancellationToken cancellationToken) =>
        SendAsync(HttpMethod.Post, address, bearer, form: null, cancellationToken);

    /// <summary>Calls an API with a JSON body.</summary>
    /// <param name="method">The method.</param>
    /// <param name="address">The address.</param>
    /// <param name="bearer">The bearer token.</param>
    /// <param name="body">The body; null sends none.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The status (0 when unreachable) and the parsed body.</returns>
    public async Task<(int Status, JsonElement Body)> SendJsonAsync(HttpMethod method, Uri address, string? bearer, JsonNode? body, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, address);
        if (body is not null)
        {
            request.Content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json");
        }

        return await DispatchAsync(request, bearer, cancellationToken).ConfigureAwait(false);
    }

    private static JsonElement Parse(string body)
    {
        try
        {
            using var document = JsonDocument.Parse(body);
            return document.RootElement.Clone();
        }
        catch (JsonException)
        {
            // A body that is not JSON carries no detail.
            return default;
        }
    }

    private async Task<(int Status, JsonElement Body)> SendAsync(HttpMethod method, Uri address, string? bearer, IReadOnlyDictionary<string, string>? form, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, address);
        if (form is not null)
        {
            request.Content = new FormUrlEncodedContent(form);
        }

        return await DispatchAsync(request, bearer, cancellationToken).ConfigureAwait(false);
    }

    private async Task<(int Status, JsonElement Body)> DispatchAsync(HttpRequestMessage request, string? bearer, CancellationToken cancellationToken)
    {
        if (bearer is not null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearer);
        }

        try
        {
            using var client = clients.CreateClient(ClientName);
            using var response = await client.SendAsync(request, cancellationToken).ConfigureAwait(false);
            var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            return ((int)response.StatusCode, Parse(body));
        }
        catch (HttpRequestException)
        {
            return (0, default);
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return (0, default);
        }
    }
}
