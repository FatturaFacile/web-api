// <copyright file="AsyncHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Networking;

/// <summary>An HTTP handler that answers from an asynchronous script, which can wait until the call is given up.</summary>
/// <param name="respond">Maps a request to its response.</param>
public sealed class AsyncHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> respond) : HttpMessageHandler
{
    /// <summary>A handler that never answers.</summary>
    /// <returns>The handler.</returns>
    public static AsyncHandler Silent() => new(async (_, token) =>
    {
        await Task.Delay(Timeout.Infinite, token);
        return new HttpResponseMessage();
    });

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => respond(request, cancellationToken);
}
