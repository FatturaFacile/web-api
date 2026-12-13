// <copyright file="ListSddBatchesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>Handles <see cref="ListSddBatchesQuery"/>.</summary>
/// <param name="batches">The batches.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListSddBatchesQueryHandler(IRepository<SddCollectionBatch> batches, IMapper mapper)
    : IRequestHandler<ListSddBatchesQuery, IReadOnlyList<SddCollectionBatchDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<SddCollectionBatchDto>> Handle(ListSddBatchesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<SddCollectionBatchDto>> HandleCoreAsync(ListSddBatchesQuery request, CancellationToken cancellationToken)
    {
        var status = string.IsNullOrWhiteSpace(request.Status) ? null : request.Status;
        var rows = await batches.ListAsync(b => status == null || b.Status == status, cancellationToken).ConfigureAwait(false);
        return mapper.Map<IReadOnlyList<SddCollectionBatchDto>>(rows.OrderByDescending(b => b.CollectionDate).ThenByDescending(b => b.CreatedAt).ThenByDescending(b => b.Id).ToList());
    }
}
