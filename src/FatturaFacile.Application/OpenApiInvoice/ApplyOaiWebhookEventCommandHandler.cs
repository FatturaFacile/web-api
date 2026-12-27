// <copyright file="ApplyOaiWebhookEventCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="ApplyOaiWebhookEventCommand"/>.</summary>
/// <param name="events">The callbacks.</param>
/// <param name="callbacks">The application of a callback.</param>
/// <param name="companies">The active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApplyOaiWebhookEventCommandHandler(
    IRepository<OaiWebhookEvent> events,
    OaiCallbacks callbacks,
    ICompanyBranchProvider companies,
    IUnitOfWork unitOfWork) : IRequestHandler<ApplyOaiWebhookEventCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(ApplyOaiWebhookEventCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var row = await events.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (row is not { IsDeleted: false, Status: OaiWebhookStatuses.Received or OaiWebhookStatuses.Failed })
        {
            return false;
        }

        companies.SetCompanyScope(row.CompanyId, allowedCompanyIds: null);
        if (!await callbacks.ApplyAsync(row, force: false, cancellationToken).ConfigureAwait(false))
        {
            return false;
        }

        row.Attempts++;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
