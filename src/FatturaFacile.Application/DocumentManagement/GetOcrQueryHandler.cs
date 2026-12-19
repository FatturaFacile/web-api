// <copyright file="GetOcrQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="GetOcrQuery"/>.</summary>
/// <param name="jobs">The OCR jobs.</param>
/// <param name="versions">The versions.</param>
/// <param name="access">Who may do what.</param>
/// <param name="finder">The document finder.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetOcrQueryHandler(
    IRepository<DmsOcrJob> jobs,
    IRepository<DmsDocumentVersion> versions,
    DmsAccess access,
    DmsDocumentFinder finder,
    IMapper mapper)
    : IRequestHandler<GetOcrQuery, DmsOcrJobDto>
{
    /// <inheritdoc/>
    public Task<DmsOcrJobDto> Handle(GetOcrQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsOcrJobDto> HandleCoreAsync(GetOcrQuery request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var document = await finder.RequireVisibleAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        var rows = await jobs.ListAsync(j => j.DocumentId == document.Id, cancellationToken).ConfigureAwait(false);
        var current = (await versions.ListAsync(v => v.DocumentId == document.Id && v.VersionNumber == document.CurrentVersion, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var job = rows.FirstOrDefault(j => current is not null && j.DocumentVersionId == current.Id)
            ?? rows.OrderByDescending(j => j.FinishedAt).FirstOrDefault()
            ?? throw DmsDocumentErrors.OcrNotFound();
        var dto = mapper.Map<DmsOcrJobDto>(job);
        return request.IncludeText ? dto : dto with { TextContent = null };
    }
}
