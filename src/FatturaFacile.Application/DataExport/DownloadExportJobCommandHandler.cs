// <copyright file="DownloadExportJobCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DataExport;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DataExport;

/// <summary>Reads a stored export inside the tenant named by the signature.</summary>
/// <param name="jobs">The exports.</param>
/// <param name="links">The links.</param>
/// <param name="files">The files.</param>
/// <param name="tenants">The tenant.</param>
/// <param name="audit">The audit.</param>
/// <param name="time">The clock.</param>
public sealed class DownloadExportJobCommandHandler(
    IRepository<DataExportJob> jobs,
    DataExportLinks links,
    IDataExportFileStore files,
    ITenantProvider tenants,
    DataExportAudit audit,
    TimeProvider time)
    : IRequestHandler<DownloadExportJobCommand, DataExportFile>
{
    /// <inheritdoc/>
    public Task<DataExportFile> Handle(DownloadExportJobCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DataExportFile> HandleCoreAsync(DownloadExportJobCommand request, CancellationToken cancellationToken)
    {
        var tenantId = links.Validate(request.Id, request.Signature) ?? throw DataExportErrors.LinkInvalid();
        tenants.SetTenant(tenantId);
        var job = await jobs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (job is null || job.TenantId != tenantId || !job.IsDownloadable(time.GetUtcNow().UtcDateTime))
        {
            throw DataExportErrors.FileGone();
        }

        var content = await files.ReadAsync(job.StoragePath!, cancellationToken).ConfigureAwait(false) ?? throw DataExportErrors.FileGone();
        await audit.AppendAsync(DataExportAudit.Downloaded, job.Id.ToString("D"), details: null, cancellationToken).ConfigureAwait(false);
        return new DataExportFile(job.FileName!, job.ContentType!, content, job.RowCount ?? 0);
    }
}
