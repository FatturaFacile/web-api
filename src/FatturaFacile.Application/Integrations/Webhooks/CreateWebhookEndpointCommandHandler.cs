// <copyright file="CreateWebhookEndpointCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Handles <see cref="CreateWebhookEndpointCommand"/>.</summary>
/// <param name="endpoints">The endpoints.</param>
/// <param name="secrets">The secrets.</param>
/// <param name="audit">The audit.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateWebhookEndpointCommandHandler(
    IRepository<WebhookEndpoint> endpoints,
    WebhookSecrets secrets,
    WebhookAudit audit,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<CreateWebhookEndpointCommand, WebhookEndpointDto>
{
    /// <inheritdoc/>
    public Task<WebhookEndpointDto> Handle(CreateWebhookEndpointCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WebhookEndpointDto> HandleCoreAsync(CreateWebhookEndpointCommand request, CancellationToken cancellationToken)
    {
        if (await endpoints.CountAsync(predicate: null, cancellationToken).ConfigureAwait(false) >= WebhookPolicy.MaxEndpointsPerTenant)
        {
            throw RequestValidationException.ForField("url", "No more than 20 webhook endpoints are allowed.");
        }

        var endpoint = new WebhookEndpoint
        {
            Name = request.Name!.Trim(),
            Url = request.Url!,
            Description = request.Description,
            Events = [.. request.Events!],
            PayloadVersion = request.PayloadVersion ?? WebhookPolicy.PayloadVersion,
        };
        var secret = secrets.Issue(endpoint, overlapHours: 0);
        await endpoints.AddAsync(endpoint, cancellationToken).ConfigureAwait(false);
        await audit.EndpointAsync("INTEGRATIONS_WEBHOOK_ENDPOINT_CREATED", endpoint, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<WebhookEndpointDto>(endpoint) with { Secret = secret };
    }
}
