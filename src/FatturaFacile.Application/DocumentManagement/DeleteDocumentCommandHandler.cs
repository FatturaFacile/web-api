// <copyright file="DeleteDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="DeleteDocumentCommand"/>.</summary>
/// <param name="documents">The documents.</param>
/// <param name="versions">The versions.</param>
/// <param name="links">The links.</param>
/// <param name="ocrJobs">The OCR jobs.</param>
/// <param name="extractions">The extractions.</param>
/// <param name="access">The access rules.</param>
/// <param name="finder">The document finder.</param>
/// <param name="audit">The audit writer.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteDocumentCommandHandler(
    IRepository<DmsDocument> documents,
    IRepository<DmsDocumentVersion> versions,
    IRepository<DmsDocumentLink> links,
    IRepository<DmsOcrJob> ocrJobs,
    IRepository<DmsExtraction> extractions,
    DmsAccess access,
    DmsDocumentFinder finder,
    DmsAudit audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteDocumentCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteDocumentCommand request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var document = await finder.RequireVisibleAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        if (document.LegalHold)
        {
            throw DmsDocumentErrors.LegalHold();
        }

        if (document.RetentionUntil is { } until && until > DateOnly.FromDateTime(now))
        {
            throw DmsDocumentErrors.RetentionActive();
        }

        if (DmsLocks.HeldByOther(document, viewer, now) && !viewer.IsManager)
        {
            throw DmsDocumentErrors.CheckedOutByOther();
        }

        foreach (var version in await versions.ListAsync(v => v.DocumentId == document.Id, cancellationToken).ConfigureAwait(false))
        {
            versions.Remove(version);
        }

        foreach (var link in await links.ListAsync(l => l.DocumentId == document.Id, cancellationToken).ConfigureAwait(false))
        {
            links.Remove(link);
        }

        foreach (var job in await ocrJobs.ListAsync(j => j.DocumentId == document.Id, cancellationToken).ConfigureAwait(false))
        {
            ocrJobs.Remove(job);
        }

        foreach (var extraction in await extractions.ListAsync(e => e.DocumentId == document.Id, cancellationToken).ConfigureAwait(false))
        {
            extractions.Remove(extraction);
        }

        documents.Remove(document);
        await audit.AppendAsync(
            DmsAudit.Deleted,
            document,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["title"] = document.Title, ["current_version"] = document.CurrentVersion },
            after: null,
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
