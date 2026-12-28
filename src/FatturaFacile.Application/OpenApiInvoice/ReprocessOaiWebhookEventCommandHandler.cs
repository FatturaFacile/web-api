// <copyright file="ReprocessOaiWebhookEventCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="ReprocessOaiWebhookEventCommand"/>.</summary>
/// <param name="events">The callbacks.</param>
/// <param name="callbacks">The application of a callback.</param>
/// <param name="store">The rows of the company.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReprocessOaiWebhookEventCommandHandler(
    IRepository<OaiWebhookEvent> events,
    OaiCallbacks callbacks,
    OaiStore store,
    IMapper mapper,
    IUnitOfWork unitOfWork) : IRequestHandler<ReprocessOaiWebhookEventCommand, OaiWebhookEventDto>
{
    /// <inheritdoc/>
    public Task<OaiWebhookEventDto> Handle(ReprocessOaiWebhookEventCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<OaiWebhookEventDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var company = store.CompanyId;
        var row = await events.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (row is not { IsDeleted: false } || row.CompanyId != company)
        {
            throw OaiErrors.WebhookEventNotFound();
        }

        _ = await callbacks.ApplyAsync(row, force: true, cancellationToken).ConfigureAwait(false);
        row.Attempts++;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<OaiWebhookEventDto>(row);
    }
}
