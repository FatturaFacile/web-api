// <copyright file="RotateWebhookSecretCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Handles <see cref="RotateWebhookSecretCommand"/>.</summary>
/// <param name="endpoints">The endpoints.</param>
/// <param name="gate">The endpoint lookup.</param>
/// <param name="secrets">The secrets.</param>
/// <param name="audit">The audit.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RotateWebhookSecretCommandHandler(
    IRepository<WebhookEndpoint> endpoints,
    WebhookEndpointGate gate,
    WebhookSecrets secrets,
    WebhookAudit audit,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<RotateWebhookSecretCommand, WebhookEndpointDto>
{
    /// <inheritdoc/>
    public Task<WebhookEndpointDto> Handle(RotateWebhookSecretCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WebhookEndpointDto> HandleCoreAsync(RotateWebhookSecretCommand request, CancellationToken cancellationToken)
    {
        var endpoint = await gate.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var secret = secrets.Issue(endpoint, request.OverlapHours ?? WebhookPolicy.DefaultSecretOverlapHours);
        endpoints.Update(endpoint);
        await audit.EndpointAsync("INTEGRATIONS_WEBHOOK_SECRET_ROTATED", endpoint, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<WebhookEndpointDto>(endpoint) with { Secret = secret };
    }
}
