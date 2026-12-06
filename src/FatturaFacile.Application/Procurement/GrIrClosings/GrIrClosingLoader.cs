// <copyright file="GrIrClosingLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// Finds the closings of the tenant with their lines.
/// </summary>
/// <param name="runs">The closings.</param>
/// <param name="lines">The lines of the closings.</param>
public sealed class GrIrClosingLoader(IRepository<GrIrClosingRun> runs, IRepository<GrIrClosingLine> lines)
{
    /// <summary>
    /// Finds a closing by its identifier.
    /// </summary>
    /// <param name="id">The closing.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked closing, or <see langword="null"/>.</returns>
    public Task<GrIrClosingRun?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        runs.GetByIdAsync(id, cancellationToken);

    /// <summary>
    /// Finds the closing of a period.
    /// </summary>
    /// <param name="periodKey">The period, as "yyyy-MM".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked closing, or <see langword="null"/>.</returns>
    public async Task<GrIrClosingRun?> FindByPeriodAsync(string periodKey, CancellationToken cancellationToken) =>
        (await runs.ListAsync(r => r.PeriodKey == periodKey, cancellationToken).ConfigureAwait(false)).FirstOrDefault();

    /// <summary>
    /// Lists the lines of a closing.
    /// </summary>
    /// <param name="runId">The closing.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines ordered by order and order line.</returns>
    public async Task<IReadOnlyList<GrIrClosingLine>> LinesAsync(Guid runId, CancellationToken cancellationToken) =>
        [.. (await lines.ListAsync(l => l.RunId == runId, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.PurchaseOrderId).ThenBy(l => l.PurchaseOrderLineId)];
}
