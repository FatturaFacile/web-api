// <copyright file="RetryExportJobCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DataExport;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DataExport;

/// <summary>Queues a failed export again; it then runs with the permissions of who retried it.</summary>
/// <param name="jobs">The exports.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="audit">The audit.</param>
/// <param name="presenter">The presenter.</param>
public sealed class RetryExportJobCommandHandler(IRepository<DataExportJob> jobs, ICurrentUserService currentUser, DataExportAudit audit, ExportJobPresenter presenter)
    : IRequestHandler<RetryExportJobCommand, ExportJobDto>
{
    /// <inheritdoc/>
    public Task<ExportJobDto> Handle(RetryExportJobCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<ExportJobDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var job = await jobs.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw DataExportErrors.JobNotFound();
        if (!string.Equals(job.Status, DataExportStatuses.Failed, StringComparison.Ordinal))
        {
            throw DataExportErrors.NotFailed();
        }

        job.UserId = currentUser.UserId ?? job.UserId;
        job.Status = DataExportStatuses.Queued;
        job.Error = null;
        job.StartedAt = null;
        job.CompletedAt = null;
        jobs.Update(job);
        await audit.AppendAsync(DataExportAudit.Retried, job.Id.ToString("D"), details: null, cancellationToken).ConfigureAwait(false);
        return presenter.Present(job);
    }
}
