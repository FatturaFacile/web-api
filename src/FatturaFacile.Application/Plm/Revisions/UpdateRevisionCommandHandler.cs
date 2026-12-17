// <copyright file="UpdateRevisionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.Revisions;

/// <summary>Changes a draft revision.</summary>
/// <param name="revisions">The revisions.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateRevisionCommandHandler(IRepository<ItemRevision> revisions, RevisionReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateRevisionCommand, RevisionDto>
{
    /// <inheritdoc/>
    public Task<RevisionDto> Handle(UpdateRevisionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RevisionDto> HandleCoreAsync(UpdateRevisionCommand request, CancellationToken cancellationToken)
    {
        var revision = await revisions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PlmErrors.RevisionNotFound();
        if (!string.Equals(revision.Status, PlmVocabulary.Draft, StringComparison.Ordinal))
        {
            throw PlmErrors.RevisionNotDraft();
        }

        if (request.Revision.Value is { } label
            && await revisions.AnyAsync(r => r.ItemId == revision.ItemId && r.Revision == label && r.Id != revision.Id, cancellationToken).ConfigureAwait(false))
        {
            throw PlmErrors.RevisionExists(label);
        }

        if (request.LifecycleState.Value is { } state)
        {
            if (!PlmVocabulary.CanTransition(revision.LifecycleState, state))
            {
                throw PlmErrors.InvalidTransition();
            }

            revision.LifecycleState = state;
            revision.Status = PlmVocabulary.StatusOf(state);
        }

        RevisionWriter.Apply(revision, request);
        revisions.Update(revision);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(revision, cancellationToken).ConfigureAwait(false);
    }
}
