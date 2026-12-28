// <copyright file="DownloadExportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Analytics;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>Reads a stored file inside the company named by the signature.</summary>
/// <param name="runs">The runs.</param>
/// <param name="links">The links.</param>
/// <param name="files">The files.</param>
/// <param name="tenants">The tenant.</param>
public sealed class DownloadExportQueryHandler(
    IRepository<ExportRun> runs,
    ExportDownloadLinks links,
    IReportFileStore files,
    ITenantProvider tenants)
    : IRequestHandler<DownloadExportQuery, AnalyticsExport>
{
    /// <inheritdoc/>
    public Task<AnalyticsExport> Handle(DownloadExportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AnalyticsExport> HandleCoreAsync(DownloadExportQuery request, CancellationToken cancellationToken)
    {
        var tenantId = links.Validate(request.RunId, request.Signature) ?? throw AnalyticsErrors.DownloadLinkInvalid();
        tenants.SetTenant(tenantId);
        var run = await runs.GetByIdAsync(request.RunId, cancellationToken).ConfigureAwait(false);
        if (run is not { StoragePath: { } path, FileName: { } name } || run.TenantId != tenantId)
        {
            throw AnalyticsErrors.ExportFileNotFound();
        }

        var content = await files.ReadAsync(path, cancellationToken).ConfigureAwait(false) ?? throw AnalyticsErrors.ExportFileNotFound();
        return new AnalyticsExport(name, content, run.Truncated, run.RowCount);
    }
}
