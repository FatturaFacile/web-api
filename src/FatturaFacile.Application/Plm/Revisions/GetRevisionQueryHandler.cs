// <copyright file="GetRevisionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.Revisions;

/// <summary>Reads a revision.</summary>
/// <param name="revisions">The revisions.</param>
/// <param name="reader">The reader.</param>
public sealed class GetRevisionQueryHandler(IRepository<ItemRevision> revisions, RevisionReader reader)
    : IRequestHandler<GetRevisionQuery, RevisionDto>
{
    /// <inheritdoc/>
    public Task<RevisionDto> Handle(GetRevisionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RevisionDto> HandleCoreAsync(GetRevisionQuery request, CancellationToken cancellationToken)
    {
        var revision = await revisions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PlmErrors.RevisionNotFound();
        return await reader.DescribeAsync(revision, cancellationToken).ConfigureAwait(false);
    }
}
