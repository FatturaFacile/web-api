// <copyright file="SuspendSddMandateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>Suspends the mandate and logs why.</summary>
/// <param name="mandates">The mandates.</param>
/// <param name="store">The mandate reader and log.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="time">The clock.</param>
public sealed class SuspendSddMandateCommandHandler(IRepository<SddMandate> mandates, SddMandateStore store, IUnitOfWork unitOfWork, TimeProvider time) : IRequestHandler<SuspendSddMandateCommand, SddMandateDto>
{
    /// <inheritdoc/>
    public Task<SddMandateDto> Handle(SuspendSddMandateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SddMandateDto> HandleCoreAsync(SuspendSddMandateCommand request, CancellationToken cancellationToken)
    {
        var mandate = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(mandate.Status, SddMandateStatuses.Active, StringComparison.Ordinal))
        {
            throw SddMandateErrors.NotActive();
        }

        mandate.Status = SddMandateStatuses.Suspended;
        mandate.SuspendedAt = time.GetUtcNow().UtcDateTime;
        await store.LogAsync(mandate, SddMandateEventTypes.Suspended, new { reason = request.Reason.Value }, cancellationToken).ConfigureAwait(false);
        mandates.Update(mandate);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await store.PresentAsync(mandate, cancellationToken).ConfigureAwait(false);
    }
}
