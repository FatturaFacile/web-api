// <copyright file="UploadDossierDocumentsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Exceptions;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>
/// Handles <see cref="UploadDossierDocumentsCommand"/>: every file becomes a document linked to the record, in the order sent.
/// A file whose content is already stored is reported as a duplicate (unless duplicates are allowed) and the others still go through.
/// </summary>
/// <param name="writer">The document writer.</param>
/// <param name="linkWriter">The link writer.</param>
/// <param name="finder">The dossier finder.</param>
/// <param name="quota">The storage quota.</param>
public sealed class UploadDossierDocumentsCommandHandler(DmsDocumentWriter writer, DmsLinkWriter linkWriter, DmsDossierFinder finder, DmsQuota quota)
    : IRequestHandler<UploadDossierDocumentsCommand, IReadOnlyList<DmsDossierUploadResultDto>>
{
    private const int MaxTitleLength = 255;

    /// <inheritdoc/>
    public Task<IReadOnlyList<DmsDossierUploadResultDto>> Handle(UploadDossierDocumentsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string TitleOf(DmsUpload file)
    {
        var name = DmsFileRules.NameOf(file.FileName);
        var title = Path.GetFileNameWithoutExtension(name);
        title = string.IsNullOrWhiteSpace(title) ? name : title;
        return title.Length > MaxTitleLength ? title[..MaxTitleLength] : title;
    }

    private async Task<IReadOnlyList<DmsDossierUploadResultDto>> HandleCoreAsync(UploadDossierDocumentsCommand request, CancellationToken cancellationToken)
    {
        var files = request.Files!;
        var label = await finder.RequireAsync(request.Type, request.Id, cancellationToken).ConfigureAwait(false);
        await quota.EnsureRoomAsync(files.Sum(f => (long)f.Content.Length), cancellationToken).ConfigureAwait(false);
        var link = new DmsLinkRequest(request.Type, request.Id);
        var results = new List<DmsDossierUploadResultDto>(files.Count);
        foreach (var file in files)
        {
            try
            {
                var document = await writer.CreateAsync(
                    new DmsNewDocument(
                        TitleOf(file),
                        request.DocumentType,
                        request.FolderId,
                        request.IsConfidential,
                        request.AllowDuplicate == true,
                        file,
                        DmsFileRules.ContentTypeOf(file, DmsFileRules.Library)!,
                        new DmsVersionInfo(request.Comment, DmsSources.Web),
                        DmsAudit.DossierUploaded,
                        request.TagIds?.Select(t => t!.Value).ToList()),
                    cancellationToken).ConfigureAwait(false);
                var created = await linkWriter.AttachAsync(document.Id, link, cancellationToken).ConfigureAwait(false);
                results.Add(new DmsDossierUploadResultDto(file.FileName, DmsDossierUploadResultDto.Created, document with { Links = [created], LinkLabels = [label] }));
            }
            catch (ConflictException)
            {
                results.Add(new DmsDossierUploadResultDto(file.FileName, DmsDossierUploadResultDto.Duplicate, Document: null));
            }
        }

        return results;
    }
}
