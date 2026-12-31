// <copyright file="SyncPreservationStatesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Handles <see cref="SyncPreservationStatesCommand"/>.</summary>
/// <param name="messages">The messages.</param>
/// <param name="batches">The preservation batches.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SyncPreservationStatesCommandHandler(
    IRepository<CertifiedMessage> messages,
    IRepository<PreservationBatch> batches,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SyncPreservationStatesCommand, int>
{
    /// <inheritdoc/>
    public async Task<int> Handle(SyncPreservationStatesCommand request, CancellationToken cancellationToken)
    {
        var waiting = await messages.ListAsync(
            m => m.PreservationState == CertifiedMailVocabulary.PreservationBatched,
            cancellationToken).ConfigureAwait(false);
        var updated = 0;
        foreach (var message in waiting)
        {
            var batch = message.PreservationBatchId is { } id ? await batches.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
            if (batch is null || !string.Equals(batch.Status, PreservationBatchStatuses.Dispatched, StringComparison.Ordinal))
            {
                continue;
            }

            message.PreservationState = CertifiedMailVocabulary.PreservationPreserved;
            message.PreservedAt = batch.DispatchedAt;
            messages.Update(message);
            updated++;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return updated;
    }
}
