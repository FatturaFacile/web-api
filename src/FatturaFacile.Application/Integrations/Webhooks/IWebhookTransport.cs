// <copyright file="IWebhookTransport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>
/// Reaches the servers of the tenants. It refuses every address that is not public, at the moment of the connection and
/// on the very address that was checked, and never follows redirects.
/// </summary>
public interface IWebhookTransport
{
    /// <summary>Tells whether every address of a host is public.</summary>
    /// <param name="host">The host.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns><see langword="true"/> when the host may be called.</returns>
    public Task<bool> IsPublicHostAsync(string host, CancellationToken cancellationToken);

    /// <summary>Posts a JSON document. A failure to reach the server is part of the result, not an exception.</summary>
    /// <param name="url">The URL.</param>
    /// <param name="body">The exact body.</param>
    /// <param name="headers">The headers.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The outcome.</returns>
    public Task<WebhookResponse> PostAsync(Uri url, string body, IReadOnlyDictionary<string, string> headers, CancellationToken cancellationToken);
}
