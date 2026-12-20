// <copyright file="GetOcrSourceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.OcrExtraction;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Handles <see cref="GetOcrSourceQuery"/>.</summary>
/// <param name="jobs">The cross-tenant reader of the job, found only by its identifier behind a signed link.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="versions">The versions of the documents.</param>
/// <param name="reader">The vault reader.</param>
public sealed class GetOcrSourceQueryHandler(
    ICrossTenantReader<OcrExtractionJob> jobs,
    ITenantProvider tenants,
    IRepository<DmsDocumentVersion> versions,
    DmsFileReader reader)
    : IRequestHandler<GetOcrSourceQuery, DmsFileDto>
{
    /// <inheritdoc/>
    public Task<DmsFileDto> Handle(GetOcrSourceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsFileDto> HandleCoreAsync(GetOcrSourceQuery request, CancellationToken cancellationToken)
    {
        var jobId = request.JobId;
        var job = (await jobs.ListAsync(j => j.Id == jobId, cancellationToken).ConfigureAwait(false)).FirstOrDefault() ?? throw OcrErrors.SourceNotFound();
        tenants.SetTenant(job.TenantId);
        var documentId = job.DmsDocumentId;
        var version = (await versions.ListAsync(v => v.DocumentId == documentId, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(v => v.VersionNumber)
            .FirstOrDefault() ?? throw OcrErrors.SourceNotFound();
        try
        {
            return await reader.ReadAsync(version, cancellationToken).ConfigureAwait(false);
        }
        catch (EntityNotFoundException)
        {
            throw OcrErrors.SourceNotFound();
        }
    }
}
