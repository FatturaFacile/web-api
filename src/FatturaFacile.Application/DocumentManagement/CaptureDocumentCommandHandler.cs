// <copyright file="CaptureDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DocumentManagement;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="CaptureDocumentCommand"/>: the scan is filed as a new document, linked to the record it names, if any.</summary>
/// <param name="writer">The document writer.</param>
/// <param name="linkWriter">The link writer.</param>
/// <param name="clock">The clock.</param>
public sealed class CaptureDocumentCommandHandler(DmsDocumentWriter writer, DmsLinkWriter linkWriter, IDateTimeProvider clock) : IRequestHandler<CaptureDocumentCommand, DmsDocumentDto>
{
    /// <inheritdoc/>
    public Task<DmsDocumentDto> Handle(CaptureDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsDocumentDto> HandleCoreAsync(CaptureDocumentCommand request, CancellationToken cancellationToken)
    {
        var upload = request.File!;
        var title = string.IsNullOrWhiteSpace(request.Title)
            ? string.Create(CultureInfo.InvariantCulture, $"Scan {clock.UtcNow:yyyy-MM-dd HH:mm}")
            : request.Title;
        var link = request is { LinkableType: { } type, LinkableId: { } id } ? new DmsLinkRequest(type.Trim(), id) : null;
        var label = link is null ? null : await linkWriter.RequireAsync(link, cancellationToken).ConfigureAwait(false);
        var document = await writer.CreateAsync(
            new DmsNewDocument(
                title,
                request.DocumentType,
                request.FolderId,
                request.IsConfidential,
                request.AllowDuplicate == true,
                upload,
                DmsFileRules.ContentTypeOf(upload, DmsFileRules.Capture)!,
                new DmsVersionInfo(Comment: null, DmsSources.Capture, AttachmentId: null, DmsCaptureJson.Write(request.Capture)),
                DmsAudit.Captured,
                request.TagIds?.Select(t => t!.Value).ToList()),
            cancellationToken).ConfigureAwait(false);
        if (link is null)
        {
            return document;
        }

        var created = await linkWriter.AttachAsync(document.Id, link, cancellationToken).ConfigureAwait(false);
        return document with { Links = [created], LinkLabels = [label!] };
    }
}
