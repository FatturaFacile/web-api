// <copyright file="GetSddBatchQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>Handles <see cref="GetSddBatchQuery"/>.</summary>
/// <param name="store">The batch store.</param>
public sealed class GetSddBatchQueryHandler(SddBatchStore store) : IRequestHandler<GetSddBatchQuery, SddCollectionBatchDto>
{
    /// <inheritdoc/>
    public Task<SddCollectionBatchDto> Handle(GetSddBatchQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SddCollectionBatchDto> HandleCoreAsync(GetSddBatchQuery request, CancellationToken cancellationToken)
    {
        var batch = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await store.PresentAsync(batch, cancellationToken).ConfigureAwait(false);
    }
}
