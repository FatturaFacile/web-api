// <copyright file="DisableWebhookEndpointCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Handles <see cref="DisableWebhookEndpointCommand"/>.</summary>
/// <param name="gate">The endpoint lookup.</param>
/// <param name="disabler">The disabler.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class DisableWebhookEndpointCommandHandler(
    WebhookEndpointGate gate,
    WebhookEndpointDisabler disabler,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<DisableWebhookEndpointCommand, WebhookEndpointDto>
{
    /// <inheritdoc/>
    public Task<WebhookEndpointDto> Handle(DisableWebhookEndpointCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<WebhookEndpointDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var endpoint = await gate.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        await disabler.DisableAsync(endpoint, "Disabled by a user.", "INTEGRATIONS_WEBHOOK_ENDPOINT_DISABLED", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<WebhookEndpointDto>(endpoint);
    }
}
