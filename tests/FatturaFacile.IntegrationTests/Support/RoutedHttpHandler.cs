// <copyright file="RoutedHttpHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// An HTTP handler that answers from a routing function and records the requests it received.
/// </summary>
/// <param name="route">Maps a request to its response.</param>
public sealed class RoutedHttpHandler(Func<HttpRequestMessage, HttpResponseMessage> route) : HttpMessageHandler
{
    private readonly List<string> _requests = [];

    public IReadOnlyList<string> Requests => _requests;

    public string? LastBody { get; private set; }

    public System.Net.Http.Headers.AuthenticationHeaderValue? LastAuthorization { get; private set; }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return RecordAndRouteAsync(request, cancellationToken);
    }

    private async Task<HttpResponseMessage> RecordAndRouteAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        _requests.Add(request.Method + " " + request.RequestUri);
        if (request.Content is not null)
        {
            LastAuthorization = request.Headers.Authorization;
            LastBody = await request.Content.ReadAsStringAsync(cancellationToken);
        }

        return route(request);
    }
}
