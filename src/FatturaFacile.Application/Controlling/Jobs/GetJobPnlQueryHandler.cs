// <copyright file="GetJobPnlQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Controlling.Jobs;

/// <summary>Handles <see cref="GetJobPnlQuery"/>.</summary>
/// <param name="jobs">The jobs.</param>
/// <param name="entries">The postings of the analytical ledger.</param>
/// <param name="executor">The query executor.</param>
public sealed class GetJobPnlQueryHandler(IRepository<ControllingJob> jobs, IRepository<ControllingLedgerEntry> entries, IQueryExecutor executor)
    : IRequestHandler<GetJobPnlQuery, JobPnlDto>
{
    /// <inheritdoc/>
    public Task<JobPnlDto> Handle(GetJobPnlQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JobPnlDto> HandleCoreAsync(GetJobPnlQuery request, CancellationToken cancellationToken)
    {
        var job = await jobs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ControllingErrors.JobNotFound();
        var postings = await executor.ToListAsync(
            entries.Query().Where(e => e.JobId == job.Id).Select(e => new JobPosting(e.NatureType, e.SourceType, e.Amount, e.Quantity)),
            cancellationToken).ConfigureAwait(false);
        return JobPnlCalculator.Compute(job, postings);
    }
}
