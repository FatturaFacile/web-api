// <copyright file="EmptyCreditCollectionActivity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Dashboard;

/// <summary>
/// The collection side while the cases, promises, disputes and insurance policies are not ported: nothing is open and the
/// worklist is empty.
/// </summary>
public sealed class EmptyCreditCollectionActivity : ICreditCollectionActivity
{
    private static readonly string[] CaseStatuses = ["open", "in_dunning", "promised", "disputed", "escalated", "resolved", "written_off"];

    /// <inheritdoc/>
    public Task<CollectionActivitySnapshot> SnapshotAsync(DateOnly today, CancellationToken cancellationToken) =>
        Task.FromResult(new CollectionActivitySnapshot(
            new CreditDashboardCasesDto { ByStatus = CaseStatuses.ToDictionary(status => status, _ => 0, StringComparer.Ordinal) },
            new CreditDashboardPromisesDto(),
            new CreditDashboardDisputesDto(),
            new CreditDashboardInsuranceDto()));

    /// <inheritdoc/>
    public Task<IReadOnlyList<WorklistItemDto>> WorklistAsync(DateOnly today, Guid? collectorId, bool dueOnly, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<WorklistItemDto>>([]);
}
