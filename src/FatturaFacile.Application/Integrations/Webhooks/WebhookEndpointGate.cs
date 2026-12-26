// <copyright file="WebhookEndpointGate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Finds the endpoints of the tenant and checks that a URL may be called.</summary>
/// <param name="endpoints">The endpoints.</param>
/// <param name="transport">The transport.</param>
public sealed class WebhookEndpointGate(IRepository<WebhookEndpoint> endpoints, IWebhookTransport transport)
{
    /// <summary>The message of a host with a non-public address.</summary>
    public const string PrivateHostMessage = "The host must resolve to public addresses only.";

    /// <summary>Finds an endpoint.</summary>
    /// <param name="id">The endpoint.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The tracked endpoint of the tenant.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The tenant has no such endpoint.</exception>
    public async Task<WebhookEndpoint> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await endpoints.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw WebhookErrors.EndpointNotFound();

    /// <summary>Tells why a URL may not be called.</summary>
    /// <param name="url">The URL.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The reason, or null.</returns>
    public async Task<string?> UrlProblemAsync(string? url, CancellationToken cancellationToken)
    {
        var problem = WebhookUrlRules.Problem(url, out var parsed);
        return problem
            ?? (await transport.IsPublicHostAsync(parsed!.IdnHost, cancellationToken).ConfigureAwait(false) ? null : PrivateHostMessage);
    }
}
