// <copyright file="ICreditCollectionActivity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Dashboard;

/// <summary>
/// The collection side of the credit management as the dashboard and the worklist read it: the cases, the promises to pay, the
/// disputes and the credit insurance. The collection cases, promises, disputes and insurance policies are ported after the
/// dashboard (T1-89 and T1-90), which replace <see cref="EmptyCreditCollectionActivity"/> with their readers.
/// </summary>
public interface ICreditCollectionActivity
{
    /// <summary>Counts what the collection side holds on a day.</summary>
    /// <param name="today">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures of the dashboard.</returns>
    public Task<CollectionActivitySnapshot> SnapshotAsync(DateOnly today, CancellationToken cancellationToken);

    /// <summary>Lists the cases still being worked, the ones with an action due first, then by priority and amount.</summary>
    /// <param name="today">The day.</param>
    /// <param name="collectorId">The collector whose cases to keep, or <see langword="null"/> for every collector.</param>
    /// <param name="dueOnly">Whether to keep only the cases with an action due today or earlier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The worklist.</returns>
    public Task<IReadOnlyList<WorklistItemDto>> WorklistAsync(DateOnly today, Guid? collectorId, bool dueOnly, CancellationToken cancellationToken);
}
