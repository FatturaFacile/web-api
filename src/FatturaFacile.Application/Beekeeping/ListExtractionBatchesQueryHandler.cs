// <copyright file="ListExtractionBatchesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="ListExtractionBatchesQuery"/>.
/// </summary>
/// <param name="batches">The batches.</param>
/// <param name="runs">The jarring runs.</param>
public sealed class ListExtractionBatchesQueryHandler(IRepository<ExtractionBatch> batches, IRepository<JarringRun> runs)
    : IRequestHandler<ListExtractionBatchesQuery, IReadOnlyList<ExtractionBatchDto>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<ExtractionBatchDto>> Handle(ListExtractionBatchesQuery request, CancellationToken cancellationToken)
    {
        var rows = await batches.ListAsync(_ => true, cancellationToken).ConfigureAwait(false);
        var jarred = (await runs.ListAsync(_ => true, cancellationToken).ConfigureAwait(false)).ToLookup(r => r.ExtractionBatchId);

        return
        [
            .. rows.OrderByDescending(b => b.ExtractedOn)
                .ThenByDescending(b => b.LotCode, StringComparer.Ordinal)
                .Select(b => HoneyViews.ToBatchView(b, [.. jarred[b.Id]], intakes: null)),
        ];
    }
}
