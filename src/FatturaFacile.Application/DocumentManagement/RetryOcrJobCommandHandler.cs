// <copyright file="RetryOcrJobCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="RetryOcrJobCommand"/>: the engine runs again on the version of the job and every run counts as an attempt.</summary>
/// <param name="versions">The versions.</param>
/// <param name="access">Who may do what.</param>
/// <param name="finder">The OCR job finder.</param>
/// <param name="runner">The OCR runner.</param>
/// <param name="audit">The audit writer.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RetryOcrJobCommandHandler(
    IRepository<DmsDocumentVersion> versions,
    DmsAccess access,
    DmsOcrJobFinder finder,
    DmsOcrRunner runner,
    DmsAudit audit,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RetryOcrJobCommand, DmsOcrJobDto>
{
    /// <inheritdoc/>
    public Task<DmsOcrJobDto> Handle(RetryOcrJobCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsOcrJobDto> HandleCoreAsync(RetryOcrJobCommand request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var (job, document) = await finder.RequireAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        var version = await versions.GetByIdAsync(job.DocumentVersionId, cancellationToken).ConfigureAwait(false) ?? throw DmsDocumentErrors.VersionNotFound();
        var run = await runner.RunAsync(document, version, cancellationToken).ConfigureAwait(false);
        await audit.AppendAsync(
            DmsAudit.OcrRun,
            document,
            before: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["version"] = version.VersionNumber, ["status"] = run.Status, ["engine"] = run.Engine },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<DmsOcrJobDto>(run) with { TextContent = null };
    }
}
