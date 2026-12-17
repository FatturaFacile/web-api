// <copyright file="DeleteRevisionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.Revisions;

/// <summary>Deletes a draft revision.</summary>
/// <param name="revisions">The revisions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteRevisionCommandHandler(IRepository<ItemRevision> revisions, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteRevisionCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteRevisionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteRevisionCommand request, CancellationToken cancellationToken)
    {
        var revision = await revisions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PlmErrors.RevisionNotFound();
        if (!string.Equals(revision.Status, PlmVocabulary.Draft, StringComparison.Ordinal))
        {
            throw PlmErrors.RevisionNotDraft();
        }

        revisions.Remove(revision);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
