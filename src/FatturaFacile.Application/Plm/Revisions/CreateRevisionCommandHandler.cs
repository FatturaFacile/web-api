// <copyright file="CreateRevisionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.Revisions;

/// <summary>Creates a draft revision.</summary>
/// <param name="revisions">The revisions.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateRevisionCommandHandler(IRepository<ItemRevision> revisions, RevisionReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateRevisionCommand, RevisionDto>
{
    /// <inheritdoc/>
    public Task<RevisionDto> Handle(CreateRevisionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RevisionDto> HandleCoreAsync(CreateRevisionCommand request, CancellationToken cancellationToken)
    {
        var itemId = request.MfgItemId.Value!.Value;
        var label = request.Revision.Value!;
        if (await revisions.AnyAsync(r => r.ItemId == itemId && r.Revision == label, cancellationToken).ConfigureAwait(false))
        {
            throw PlmErrors.RevisionExists(label);
        }

        var state = request.LifecycleState.Value ?? PlmVocabulary.InDesignPrototype;
        if (!string.Equals(PlmVocabulary.StatusOf(state), PlmVocabulary.Draft, StringComparison.Ordinal))
        {
            throw PlmErrors.InvalidInitialState();
        }

        var revision = new ItemRevision { ItemId = itemId, LifecycleState = state };
        RevisionWriter.Apply(revision, request);
        await revisions.AddAsync(revision, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(revision, cancellationToken).ConfigureAwait(false);
    }
}
