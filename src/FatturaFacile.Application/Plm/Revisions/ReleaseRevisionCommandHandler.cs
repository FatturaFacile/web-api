// <copyright file="ReleaseRevisionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.Revisions;

/// <summary>Releases a draft revision while the item has no released one; later revisions are released by change orders.</summary>
/// <param name="revisions">The revisions.</param>
/// <param name="reader">The reader.</param>
/// <param name="gate">The extra conditions.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReleaseRevisionCommandHandler(IRepository<ItemRevision> revisions, RevisionReader reader, IRevisionReleaseGate gate, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<ReleaseRevisionCommand, RevisionDto>
{
    /// <inheritdoc/>
    public Task<RevisionDto> Handle(ReleaseRevisionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RevisionDto> HandleCoreAsync(ReleaseRevisionCommand request, CancellationToken cancellationToken)
    {
        var revision = await revisions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PlmErrors.RevisionNotFound();
        if (!string.Equals(revision.Status, PlmVocabulary.Draft, StringComparison.Ordinal))
        {
            throw PlmErrors.RevisionNotDraft();
        }

        if (await revisions.AnyAsync(r => r.ItemId == revision.ItemId && r.Status == PlmVocabulary.Released, cancellationToken).ConfigureAwait(false))
        {
            throw PlmErrors.ChangeOrderRequired();
        }

        await gate.EnsureReleasableAsync(revision.Id, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        revision.Status = PlmVocabulary.Released;
        revision.LifecycleState = PlmVocabulary.ReleasedForProduction;
        revision.ReleasedAt = now;
        revision.EffectiveFrom ??= DateOnly.FromDateTime(now);
        revision.MesDrawingObsoleteWatermark = false;
        revisions.Update(revision);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(revision, cancellationToken).ConfigureAwait(false);
    }
}
