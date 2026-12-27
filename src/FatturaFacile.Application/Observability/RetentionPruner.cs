// <copyright file="RetentionPruner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Observability;

/// <summary>Deletes the diagnostics older than the retention period.</summary>
/// <param name="samples">The request samples.</param>
/// <param name="captures">The statement captures.</param>
/// <param name="checks">The connector probes.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="settings">The thresholds.</param>
/// <param name="clock">The clock.</param>
public sealed class RetentionPruner(
    IRepository<EndpointSample> samples,
    IRepository<SlowQueryCapture> captures,
    IRepository<ConnectorCheck> checks,
    IUnitOfWork unitOfWork,
    ProfilerSettingsStore settings,
    IDateTimeProvider clock)
{
    private const int ConnectorDays = 35;

    private const int Batch = 5000;

    /// <summary>Removes one batch of expired rows of each kind.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of rows removed.</returns>
    public async Task<int> PruneAsync(CancellationToken cancellationToken)
    {
        var days = (await settings.GetAsync(cancellationToken).ConfigureAwait(false)).RetentionDays;
        var limit = clock.UtcNow.AddDays(-days);
        var connectorLimit = clock.UtcNow.AddDays(-Math.Max(ConnectorDays, days));
        var removed = 0;
        foreach (var row in samples.Query().Where(s => s.CapturedAt < limit).Take(Batch).ToList())
        {
            samples.Remove(row);
            removed++;
        }

        foreach (var row in captures.Query().Where(s => s.CapturedAt < limit).Take(Batch).ToList())
        {
            captures.Remove(row);
            removed++;
        }

        foreach (var row in checks.Query().Where(s => s.CheckedAt < connectorLimit).Take(Batch).ToList())
        {
            checks.Remove(row);
            removed++;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return removed;
    }
}
