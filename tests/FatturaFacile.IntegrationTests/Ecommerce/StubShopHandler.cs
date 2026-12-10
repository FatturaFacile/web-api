// <copyright file="StubShopHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;

namespace FatturaFacile.IntegrationTests.Ecommerce;

/// <summary>
/// An HTTP handler that records the requests of a shop driver and answers the scripted replies in order.
/// </summary>
public sealed class StubShopHandler : HttpMessageHandler
{
    private readonly Queue<Func<HttpResponseMessage>> _replies = new();

    /// <summary>Gets the requests received so far, with their bodies read.</summary>
    public IList<(HttpMethod Method, Uri? Uri, string? Authorization, string Body, HttpRequestMessage Request)> Calls { get; } = [];

    /// <summary>Queues a reply with a status and a body.</summary>
    /// <param name="status">The status.</param>
    /// <param name="body">The body.</param>
    /// <param name="headers">Extra response headers.</param>
    /// <returns>The same handler, for chaining.</returns>
    public StubShopHandler Reply(HttpStatusCode status, string body, params (string Name, string Value)[] headers)
    {
        _replies.Enqueue(() =>
        {
            var response = new HttpResponseMessage(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
            foreach (var (name, value) in headers)
            {
                _ = response.Headers.TryAddWithoutValidation(name, value);
            }

            return response;
        });
        return this;
    }

    /// <summary>Queues a failure of the connection.</summary>
    /// <returns>The same handler, for chaining.</returns>
    public StubShopHandler Fail()
    {
        _replies.Enqueue(() => throw new HttpRequestException("The connection was refused."));
        return this;
    }

    /// <inheritdoc/>
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var body = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
        Calls.Add((request.Method, request.RequestUri, request.Headers.Authorization?.ToString(), body, request));
        return _replies.Count > 0
            ? _replies.Dequeue()()
            : new HttpResponseMessage(HttpStatusCode.NotFound) { Content = new StringContent("{}", Encoding.UTF8, "application/json") };
    }
}
