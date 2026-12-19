// <copyright file="AddDocumentVersionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="AddDocumentVersionCommand"/>: the file becomes the current version, unless it is the current file or the document is frozen or locked.</summary>
/// <param name="documents">The documents.</param>
/// <param name="versions">The versions.</param>
/// <param name="access">Who may do what.</param>
/// <param name="finder">The document finder.</param>
/// <param name="library">The library.</param>
/// <param name="audit">The audit writer.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AddDocumentVersionCommandHandler(
    IRepository<DmsDocument> documents,
    IRepository<DmsDocumentVersion> versions,
    DmsAccess access,
    DmsDocumentFinder finder,
    DmsLibrary library,
    DmsAudit audit,
    IMapper mapper,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AddDocumentVersionCommand, DmsDocumentVersionDto>
{
    /// <inheritdoc/>
    public Task<DmsDocumentVersionDto> Handle(AddDocumentVersionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsDocumentVersionDto> HandleCoreAsync(AddDocumentVersionCommand request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var document = await finder.RequireVisibleAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        if (document.LegalHold)
        {
            throw DmsDocumentErrors.LegalHold();
        }

        if (DmsLocks.HeldByOther(document, viewer, clock.UtcNow) && !viewer.IsManager)
        {
            throw DmsDocumentErrors.CheckedOutByOther();
        }

        var upload = request.File!;
        var sha256 = DmsLibrary.Hash(upload);
        if (await versions.AnyAsync(v => v.DocumentId == document.Id && v.VersionNumber == document.CurrentVersion && v.Sha256 == sha256, cancellationToken).ConfigureAwait(false))
        {
            throw DmsDocumentErrors.Duplicate();
        }

        try
        {
            var version = await library.AddVersionAsync(
                document,
                upload,
                DmsFileRules.ContentTypeOf(upload, DmsFileRules.Library)!,
                new DmsVersionInfo(request.Comment, DmsSources.Web),
                cancellationToken).ConfigureAwait(false);
            documents.Update(document);
            await audit.AppendAsync(
                DmsAudit.VersionAdded,
                document,
                before: null,
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["version"] = version.VersionNumber, ["sha256"] = version.Sha256, ["size_bytes"] = version.SizeBytes },
                cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return mapper.Map<DmsDocumentVersionDto>(version);
        }
        catch
        {
            await library.DiscardAsync().ConfigureAwait(false);
            throw;
        }
    }
}
