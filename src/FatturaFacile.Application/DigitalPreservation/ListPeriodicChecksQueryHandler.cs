// <copyright file="ListPeriodicChecksQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Handles <see cref="ListPeriodicChecksQuery"/>.</summary>
/// <param name="loader">The loader of the batches.</param>
/// <param name="checks">The periodic checks.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPeriodicChecksQueryHandler(PreservationBatchLoader loader, IRepository<PreservationPeriodicCheck> checks, IMapper mapper)
    : IRequestHandler<ListPeriodicChecksQuery, IReadOnlyList<PreservationPeriodicCheckDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PreservationPeriodicCheckDto>> Handle(ListPeriodicChecksQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<PreservationPeriodicCheckDto>> HandleCoreAsync(ListPeriodicChecksQuery request, CancellationToken cancellationToken)
    {
        var loaded = await loader.LoadAsync(request.BatchId, cancellationToken).ConfigureAwait(false);
        var batchId = loaded.Batch.Id;
        var rows = await checks.ListAsync(c => c.BatchId == batchId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(c => c.PerformedAt).ThenByDescending(c => c.Id).Select(mapper.Map<PreservationPeriodicCheckDto>)];
    }
}
