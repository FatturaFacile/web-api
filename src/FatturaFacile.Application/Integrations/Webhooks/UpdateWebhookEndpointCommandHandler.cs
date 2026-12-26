// <copyright file="UpdateWebhookEndpointCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Handles <see cref="UpdateWebhookEndpointCommand"/>.</summary>
/// <param name="endpoints">The endpoints.</param>
/// <param name="gate">The endpoint lookup and URL checks.</param>
/// <param name="audit">The audit.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateWebhookEndpointCommandHandler(
    IRepository<WebhookEndpoint> endpoints,
    WebhookEndpointGate gate,
    WebhookAudit audit,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<UpdateWebhookEndpointCommand, WebhookEndpointDto>
{
    /// <inheritdoc/>
    public Task<WebhookEndpointDto> Handle(UpdateWebhookEndpointCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WebhookEndpointDto> HandleCoreAsync(UpdateWebhookEndpointCommand request, CancellationToken cancellationToken)
    {
        var endpoint = await gate.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (request.Url is not null && !string.Equals(request.Url, endpoint.Url, StringComparison.Ordinal))
        {
            if (await gate.UrlProblemAsync(request.Url, cancellationToken).ConfigureAwait(false) is { } problem)
            {
                throw WebhookErrors.UnsafeUrl(problem);
            }

            endpoint.Url = request.Url;
        }

        endpoint.Name = request.Name?.Trim() ?? endpoint.Name;
        if (request.Description is not null)
        {
            endpoint.Description = request.Description.Length == 0 ? null : request.Description;
        }

        if (request.Events is not null)
        {
            endpoint.Events = [.. request.Events];
        }

        endpoint.PayloadVersion = request.PayloadVersion ?? endpoint.PayloadVersion;
        endpoints.Update(endpoint);
        await audit.EndpointAsync("INTEGRATIONS_WEBHOOK_ENDPOINT_UPDATED", endpoint, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<WebhookEndpointDto>(endpoint);
    }
}
