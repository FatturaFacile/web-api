// <copyright file="GetWebhookEndpointQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Handles <see cref="GetWebhookEndpointQuery"/>.</summary>
/// <param name="gate">The endpoint lookup.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetWebhookEndpointQueryHandler(WebhookEndpointGate gate, IMapper mapper)
    : IRequestHandler<GetWebhookEndpointQuery, WebhookEndpointDto>
{
    /// <inheritdoc/>
    public Task<WebhookEndpointDto> Handle(GetWebhookEndpointQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<WebhookEndpointDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken) =>
        mapper.Map<WebhookEndpointDto>(await gate.RequireAsync(id, cancellationToken).ConfigureAwait(false));
}
