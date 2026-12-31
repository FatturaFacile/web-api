// <copyright file="EnableWebhookEndpointCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Handles <see cref="EnableWebhookEndpointCommand"/>; the URL must still be acceptable.</summary>
/// <param name="endpoints">The endpoints.</param>
/// <param name="gate">The endpoint lookup and URL checks.</param>
/// <param name="audit">The audit.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class EnableWebhookEndpointCommandHandler(
    IRepository<WebhookEndpoint> endpoints,
    WebhookEndpointGate gate,
    WebhookAudit audit,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<EnableWebhookEndpointCommand, WebhookEndpointDto>
{
    /// <inheritdoc/>
    public Task<WebhookEndpointDto> Handle(EnableWebhookEndpointCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<WebhookEndpointDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var endpoint = await gate.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        if (await gate.UrlProblemAsync(endpoint.Url, cancellationToken).ConfigureAwait(false) is { } problem)
        {
            throw WebhookErrors.UnsafeUrl(problem);
        }

        endpoint.Status = WebhookEndpointStatuses.Active;
        endpoint.ConsecutiveFailures = 0;
        endpoint.DisabledAt = null;
        endpoint.DisabledReason = null;
        endpoints.Update(endpoint);
        await audit.EndpointAsync("INTEGRATIONS_WEBHOOK_ENDPOINT_ENABLED", endpoint, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<WebhookEndpointDto>(endpoint);
    }
}
