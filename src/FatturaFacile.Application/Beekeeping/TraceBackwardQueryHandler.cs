// <copyright file="TraceBackwardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="TraceBackwardQuery"/>.
/// </summary>
/// <param name="runs">The jarring runs.</param>
/// <param name="batches">The batches.</param>
/// <param name="reader">The trace nodes.</param>
public sealed class TraceBackwardQueryHandler(
    IRepository<JarringRun> runs,
    IRepository<ExtractionBatch> batches,
    TraceabilityReader reader)
    : IRequestHandler<TraceBackwardQuery, TraceabilityDto>
{
    /// <inheritdoc/>
    public Task<TraceabilityDto> Handle(TraceBackwardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TraceabilityDto> HandleCoreAsync(TraceBackwardQuery request, CancellationToken cancellationToken)
    {
        var code = request.JarLotCode;
        var run = (await runs.ListAsync(r => r.JarLotCode == code, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw BeekeepingErrors.JarLotNotFound();
        var batch = await batches.GetByIdAsync(run.ExtractionBatchId, cancellationToken).ConfigureAwait(false)
            ?? throw BeekeepingErrors.JarLotNotFound();

        return new TraceabilityDto("backward")
        {
            JarLot = TraceabilityReader.JarLot(run),
            Batch = await reader.BatchAsync(batch, withTreatments: true, cancellationToken).ConfigureAwait(false),
        };
    }
}
