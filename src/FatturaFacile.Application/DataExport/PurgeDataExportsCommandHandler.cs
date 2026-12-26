// <copyright file="PurgeDataExportsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DataExport;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DataExport;

/// <summary>Cleans up the exports of the current tenant.</summary>
/// <param name="jobs">The exports.</param>
/// <param name="files">The file store.</param>
/// <param name="time">The clock.</param>
public sealed class PurgeDataExportsCommandHandler(IRepository<DataExportJob> jobs, IDataExportFileStore files, TimeProvider time)
    : IRequestHandler<PurgeDataExportsCommand, int>
{
    private static readonly TimeSpan StaleAfter = TimeSpan.FromHours(1);

    /// <inheritdoc/>
    public async Task<int> Handle(PurgeDataExportsCommand request, CancellationToken cancellationToken)
    {
        var now = time.GetUtcNow().UtcDateTime;
        var stale = now - StaleAfter;
        var expired = await jobs.ListAsync(j => j.StoragePath != null && j.ExpiresAt < now, cancellationToken).ConfigureAwait(false);
        foreach (var job in expired)
        {
            await files.DeleteAsync(job.StoragePath!, cancellationToken).ConfigureAwait(false);
            job.StoragePath = null;
            jobs.Update(job);
        }

        var stuck = await jobs.ListAsync(j => j.Status == DataExportStatuses.Running && j.StartedAt < stale, cancellationToken).ConfigureAwait(false);
        foreach (var job in stuck)
        {
            job.Status = DataExportStatuses.Failed;
            job.Error = "The export was interrupted.";
            job.CompletedAt = now;
            jobs.Update(job);
        }

        return expired.Count;
    }
}
