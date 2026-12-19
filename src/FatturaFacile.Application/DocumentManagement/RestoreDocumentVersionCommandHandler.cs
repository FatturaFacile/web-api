// <copyright file="RestoreDocumentVersionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>
/// Handles <see cref="RestoreDocumentVersionCommand"/>: the file of the old version is read from the vault and stored again as the next version,
/// unless the version is the current one or the document is frozen or locked by another user.
/// </summary>
/// <param name="documents">The documents.</param>
/// <param name="access">Who may do what.</param>
/// <param name="finder">The document finder.</param>
/// <param name="versionFinder">The version finder.</param>
/// <param name="reader">The vault reader.</param>
/// <param name="library">The library.</param>
/// <param name="audit">The audit writer.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RestoreDocumentVersionCommandHandler(
    IRepository<DmsDocument> documents,
    DmsAccess access,
    DmsDocumentFinder finder,
    DmsVersionFinder versionFinder,
    DmsFileReader reader,
    DmsLibrary library,
    DmsAudit audit,
    IMapper mapper,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RestoreDocumentVersionCommand, DmsDocumentVersionDto>
{
    /// <inheritdoc/>
    public Task<DmsDocumentVersionDto> Handle(RestoreDocumentVersionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsDocumentVersionDto> HandleCoreAsync(RestoreDocumentVersionCommand request, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var document = await finder.RequireVisibleAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        var old = await versionFinder.RequireAsync(document.Id, request.VersionId, cancellationToken).ConfigureAwait(false);
        if (document.LegalHold)
        {
            throw DmsDocumentErrors.LegalHold();
        }

        if (DmsLocks.HeldByOther(document, viewer, clock.UtcNow) && !viewer.IsManager)
        {
            throw DmsDocumentErrors.CheckedOutByOther();
        }

        if (old.VersionNumber == document.CurrentVersion)
        {
            throw DmsDocumentErrors.VersionIsCurrent();
        }

        var file = await reader.ReadAsync(old, cancellationToken).ConfigureAwait(false);
        try
        {
            var version = await library.AddVersionAsync(
                document,
                new DmsUpload(file.FileName, file.Content),
                file.ContentType,
                new DmsVersionInfo(request.Comment, DmsSources.Restore),
                cancellationToken).ConfigureAwait(false);
            version.RestoredFromVersion = old.VersionNumber;
            documents.Update(document);
            await audit.AppendAsync(
                DmsAudit.VersionRestored,
                document,
                before: null,
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["version"] = version.VersionNumber, ["restored_from_version"] = old.VersionNumber, ["sha256"] = version.Sha256 },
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
