// <copyright file="DownloadSddBatchQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>Handles <see cref="DownloadSddBatchQuery"/>.</summary>
/// <param name="store">The batch store.</param>
public sealed class DownloadSddBatchQueryHandler(SddBatchStore store) : IRequestHandler<DownloadSddBatchQuery, SddBatchFileDto>
{
    /// <inheritdoc/>
    public Task<SddBatchFileDto> Handle(DownloadSddBatchQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SddBatchFileDto> HandleCoreAsync(DownloadSddBatchQuery request, CancellationToken cancellationToken)
    {
        var batch = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return batch.XmlContent is null
            ? throw SddCollectionErrors.NotExported()
            : new SddBatchFileDto(batch.BatchReference + ".xml", batch.XmlContent, batch.XmlSha256 ?? string.Empty);
    }
}
