// <copyright file="GetOaiWebhookEventQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="GetOaiWebhookEventQuery"/>.</summary>
/// <param name="events">The callbacks.</param>
/// <param name="store">The rows of the company.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetOaiWebhookEventQueryHandler(IRepository<OaiWebhookEvent> events, OaiStore store, IMapper mapper)
    : IRequestHandler<GetOaiWebhookEventQuery, OaiWebhookEventDto>
{
    /// <inheritdoc/>
    public Task<OaiWebhookEventDto> Handle(GetOaiWebhookEventQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiWebhookEventDto> HandleCoreAsync(GetOaiWebhookEventQuery request, CancellationToken cancellationToken)
    {
        var row = await events.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return row is { IsDeleted: false } && row.CompanyId == store.CompanyId
            ? mapper.Map<OaiWebhookEventDto>(row)
            : throw OaiErrors.WebhookEventNotFound();
    }
}
