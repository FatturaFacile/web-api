// <copyright file="RevokeSddMandateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>Revokes the mandate and logs why.</summary>
/// <param name="mandates">The mandates.</param>
/// <param name="store">The mandate reader and log.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="time">The clock.</param>
public sealed class RevokeSddMandateCommandHandler(IRepository<SddMandate> mandates, SddMandateStore store, IUnitOfWork unitOfWork, TimeProvider time) : IRequestHandler<RevokeSddMandateCommand, SddMandateDto>
{
    /// <inheritdoc/>
    public Task<SddMandateDto> Handle(RevokeSddMandateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SddMandateDto> HandleCoreAsync(RevokeSddMandateCommand request, CancellationToken cancellationToken)
    {
        var mandate = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!mandate.IsInForce)
        {
            throw SddMandateErrors.NotInForce();
        }

        mandate.Status = SddMandateStatuses.Revoked;
        mandate.RevokedAt = time.GetUtcNow().UtcDateTime;
        mandate.RevocationReason = request.Reason.Value;
        await store.LogAsync(mandate, SddMandateEventTypes.Revoked, new { reason = request.Reason.Value }, cancellationToken).ConfigureAwait(false);
        mandates.Update(mandate);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await store.PresentAsync(mandate, cancellationToken).ConfigureAwait(false);
    }
}
