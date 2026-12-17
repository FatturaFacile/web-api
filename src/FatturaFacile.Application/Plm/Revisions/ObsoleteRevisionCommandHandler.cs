// <copyright file="ObsoleteRevisionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.Revisions;

/// <summary>Retires a released revision.</summary>
/// <param name="revisions">The revisions.</param>
/// <param name="reader">The reader.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ObsoleteRevisionCommandHandler(IRepository<ItemRevision> revisions, RevisionReader reader, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<ObsoleteRevisionCommand, RevisionDto>
{
    /// <inheritdoc/>
    public Task<RevisionDto> Handle(ObsoleteRevisionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RevisionDto> HandleCoreAsync(ObsoleteRevisionCommand request, CancellationToken cancellationToken)
    {
        var revision = await revisions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PlmErrors.RevisionNotFound();
        if (!string.Equals(revision.Status, PlmVocabulary.Released, StringComparison.Ordinal))
        {
            throw PlmErrors.RevisionNotReleased();
        }

        revision.Status = PlmVocabulary.Obsolete;
        revision.LifecycleState = PlmVocabulary.ObsoleteBlocked;
        revision.ObsoletedAt = clock.UtcNow;
        revision.MesDrawingObsoleteWatermark = true;
        revisions.Update(revision);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(revision, cancellationToken).ConfigureAwait(false);
    }
}
