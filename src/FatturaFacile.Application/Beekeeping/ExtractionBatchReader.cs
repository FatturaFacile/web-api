// <copyright file="ExtractionBatchReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Loads the detailed view of an extraction batch.
/// </summary>
/// <param name="intakes">The intakes.</param>
/// <param name="runs">The jarring runs.</param>
public sealed class ExtractionBatchReader(IRepository<SuperIntake> intakes, IRepository<JarringRun> runs)
{
    /// <summary>Builds the view of a batch with its intakes and jarring runs.</summary>
    /// <param name="batch">The batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<ExtractionBatchDto> DetailAsync(ExtractionBatch batch, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(batch);
        return DetailCoreAsync(batch, cancellationToken);
    }

    private async Task<ExtractionBatchDto> DetailCoreAsync(ExtractionBatch batch, CancellationToken cancellationToken)
    {
        var batchId = batch.Id;
        var held = await intakes.ListAsync(i => i.ExtractionBatchId == batchId, cancellationToken).ConfigureAwait(false);
        var jarred = await runs.ListAsync(r => r.ExtractionBatchId == batchId, cancellationToken).ConfigureAwait(false);
        return HoneyViews.ToBatchView(batch, jarred, held);
    }
}
