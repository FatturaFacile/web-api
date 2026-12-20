// <copyright file="GetPreservationDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Counts the batches, the documents, the checks and the dossiers of the company.</summary>
/// <param name="batches">The batches.</param>
/// <param name="packages">The packages.</param>
/// <param name="checks">The periodic checks.</param>
/// <param name="dossiers">The procedure dossiers.</param>
/// <param name="store">The configuration store.</param>
public sealed class GetPreservationDashboardQueryHandler(
    IRepository<PreservationBatch> batches,
    IRepository<PreservationPackage> packages,
    IRepository<PreservationPeriodicCheck> checks,
    IRepository<PreservationProcedureDossier> dossiers,
    PreservationConfigurationStore store)
    : IRequestHandler<GetPreservationDashboardQuery, PreservationDashboardDto>
{
    /// <inheritdoc/>
    public Task<PreservationDashboardDto> Handle(GetPreservationDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private static int Count(IReadOnlyList<PreservationBatch> rows, string status) => rows.Count(b => string.Equals(b.Status, status, StringComparison.Ordinal));

    private async Task<PreservationDashboardDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await batches.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var packageIds = rows.Select(b => b.PackageId).ToArray();
        var kept = await packages.ListAsync(p => packageIds.Contains(p.Id), cancellationToken).ConfigureAwait(false);
        var runs = await checks.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var versions = await dossiers.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var configuration = PreservationConfigurationPresenter.Present(await store.FindAsync(cancellationToken).ConfigureAwait(false));
        var lastSealed = rows.Where(b => b.SealedAt is not null).OrderByDescending(b => b.SealedAt).ThenBy(b => b.Id).FirstOrDefault();
        var lastCheck = runs.OrderByDescending(c => c.PerformedAt).ThenBy(c => c.Id).FirstOrDefault();
        var inForce = versions.Where(d => string.Equals(d.Status, PreservationDossierStatuses.Approved, StringComparison.Ordinal)).OrderByDescending(d => d.Version).FirstOrDefault();
        return new PreservationDashboardDto(
            rows.Count,
            Count(rows, PreservationBatchStatuses.Draft),
            Count(rows, PreservationBatchStatuses.Sealed),
            Count(rows, PreservationBatchStatuses.Dispatched),
            kept.Sum(p => p.ItemsCount),
            kept.Sum(p => p.TotalBytes),
            lastSealed?.BatchNumber,
            lastSealed?.SealedAt,
            rows.Max(b => b.DispatchedAt),
            runs.Count,
            runs.Count(c => !c.Passed),
            lastCheck?.PerformedAt,
            lastCheck?.Passed,
            configuration.Jurisdiction,
            configuration.Provider,
            configuration.IsActive,
            inForce?.Version,
            versions.Count(d => string.Equals(d.Status, PreservationDossierStatuses.Draft, StringComparison.Ordinal)));
    }
}
