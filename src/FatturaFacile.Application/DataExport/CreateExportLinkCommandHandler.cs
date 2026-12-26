// <copyright file="CreateExportLinkCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DataExport;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DataExport;

/// <summary>Issues the download link of an export of the current tenant.</summary>
/// <param name="jobs">The exports.</param>
/// <param name="links">The links.</param>
/// <param name="audit">The audit.</param>
/// <param name="time">The clock.</param>
public sealed class CreateExportLinkCommandHandler(IRepository<DataExportJob> jobs, DataExportLinks links, DataExportAudit audit, TimeProvider time)
    : IRequestHandler<CreateExportLinkCommand, ExportLinkDto>
{
    /// <inheritdoc/>
    public Task<ExportLinkDto> Handle(CreateExportLinkCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<ExportLinkDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var job = await jobs.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw DataExportErrors.JobNotFound();
        if (!job.IsDownloadable(time.GetUtcNow().UtcDateTime))
        {
            throw DataExportErrors.NotDownloadable();
        }

        await audit.AppendAsync(DataExportAudit.LinkCreated, job.Id.ToString("D"), details: null, cancellationToken).ConfigureAwait(false);
        return new ExportLinkDto(links.Create(job.TenantId!.Value, job.Id), DataExportLinks.LifetimeMinutes);
    }
}
