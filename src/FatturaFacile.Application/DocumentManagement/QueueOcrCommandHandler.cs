// <copyright file="QueueOcrCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="QueueOcrCommand"/>: the engine runs at once and the job keeps the result; asking again reads the file again.</summary>
/// <param name="access">Who may do what.</param>
/// <param name="finder">The document finder.</param>
/// <param name="versionFinder">The version finder.</param>
/// <param name="runner">The OCR runner.</param>
/// <param name="audit">The audit writer.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class QueueOcrCommandHandler(
    DmsAccess access,
    DmsDocumentFinder finder,
    DmsVersionFinder versionFinder,
    DmsOcrRunner runner,
    DmsAudit audit,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<QueueOcrCommand, DmsOcrJobDto>
{
    /// <inheritdoc/>
    public Task<DmsOcrJobDto> Handle(QueueOcrCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsOcrJobDto> HandleCoreAsync(QueueOcrCommand request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var document = await finder.RequireVisibleAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        var version = await versionFinder.RequireCurrentAsync(document, cancellationToken).ConfigureAwait(false);
        var job = await runner.RunAsync(document, version, cancellationToken).ConfigureAwait(false);
        await audit.AppendAsync(
            DmsAudit.OcrRun,
            document,
            before: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["version"] = version.VersionNumber, ["status"] = job.Status, ["engine"] = job.Engine },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<DmsOcrJobDto>(job) with { TextContent = null };
    }
}
