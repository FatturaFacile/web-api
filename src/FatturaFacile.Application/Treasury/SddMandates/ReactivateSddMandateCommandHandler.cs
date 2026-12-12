// <copyright file="ReactivateSddMandateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>Reactivates the mandate.</summary>
/// <param name="mandates">The mandates.</param>
/// <param name="store">The mandate reader and log.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReactivateSddMandateCommandHandler(IRepository<SddMandate> mandates, SddMandateStore store, IUnitOfWork unitOfWork) : IRequestHandler<ReactivateSddMandateCommand, SddMandateDto>
{
    /// <inheritdoc/>
    public Task<SddMandateDto> Handle(ReactivateSddMandateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SddMandateDto> HandleCoreAsync(ReactivateSddMandateCommand request, CancellationToken cancellationToken)
    {
        var mandate = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(mandate.Status, SddMandateStatuses.Suspended, StringComparison.Ordinal))
        {
            throw SddMandateErrors.NotSuspended();
        }

        mandate.Status = SddMandateStatuses.Active;
        mandate.SuspendedAt = null;
        await store.LogAsync(mandate, SddMandateEventTypes.Reactivated, new { }, cancellationToken).ConfigureAwait(false);
        mandates.Update(mandate);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await store.PresentAsync(mandate, cancellationToken).ConfigureAwait(false);
    }
}
