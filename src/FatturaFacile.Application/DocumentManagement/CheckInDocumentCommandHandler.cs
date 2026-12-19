// <copyright file="CheckInDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="CheckInDocumentCommand"/>.</summary>
/// <param name="documents">The documents.</param>
/// <param name="versions">The versions.</param>
/// <param name="access">The access rules.</param>
/// <param name="finder">The document finder.</param>
/// <param name="library">The library of files.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="audit">The audit writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CheckInDocumentCommandHandler(
    IRepository<DmsDocument> documents,
    IRepository<DmsDocumentVersion> versions,
    DmsAccess access,
    DmsDocumentFinder finder,
    DmsLibrary library,
    DmsDocumentPresenter presenter,
    DmsAudit audit,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CheckInDocumentCommand, DmsDocumentDto>
{
    /// <inheritdoc/>
    public Task<DmsDocumentDto> Handle(CheckInDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsDocumentDto> HandleCoreAsync(CheckInDocumentCommand request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var document = await finder.RequireVisibleAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        if (document.CheckedOutBy is not { } holder)
        {
            throw DmsDocumentErrors.NotCheckedOut();
        }

        if (holder != viewer.UserId && !viewer.IsManager)
        {
            throw DmsDocumentErrors.CannotReleaseLock();
        }

        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["checked_out_by"] = holder };
        try
        {
            if (request.File is { } upload)
            {
                if (document.LegalHold)
                {
                    throw DmsDocumentErrors.LegalHold();
                }

                var sha256 = DmsLibrary.Hash(upload);
                var current = await versions.AnyAsync(v => v.DocumentId == document.Id && v.VersionNumber == document.CurrentVersion && v.Sha256 == sha256, cancellationToken).ConfigureAwait(false);
                if (current)
                {
                    throw DmsDocumentErrors.Duplicate();
                }

                var version = await library.AddVersionAsync(
                    document,
                    upload,
                    DmsFileRules.ContentTypeOf(upload, DmsFileRules.Library)!,
                    new DmsVersionInfo(request.Comment, DmsSources.Web),
                    cancellationToken).ConfigureAwait(false);
                details["version"] = version.VersionNumber;
                details["sha256"] = version.Sha256;
            }

            DmsLocks.Release(document);
            documents.Update(document);
            await audit.AppendAsync(DmsAudit.CheckedIn, document, before: null, details, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch
        {
            await library.DiscardAsync().ConfigureAwait(false);
            throw;
        }

        return await presenter.PresentOneAsync(document, cancellationToken).ConfigureAwait(false);
    }
}
