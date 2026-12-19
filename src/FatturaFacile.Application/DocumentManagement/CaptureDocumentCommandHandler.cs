// <copyright file="CaptureDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DocumentManagement;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="CaptureDocumentCommand"/>.</summary>
/// <param name="writer">The document writer.</param>
/// <param name="clock">The clock.</param>
public sealed class CaptureDocumentCommandHandler(DmsDocumentWriter writer, IDateTimeProvider clock) : IRequestHandler<CaptureDocumentCommand, DmsDocumentDto>
{
    /// <inheritdoc/>
    public Task<DmsDocumentDto> Handle(CaptureDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var upload = request.File!;
        var title = string.IsNullOrWhiteSpace(request.Title)
            ? string.Create(CultureInfo.InvariantCulture, $"Scan {clock.UtcNow:yyyy-MM-dd HH:mm}")
            : request.Title;
        return writer.CreateAsync(
            new DmsNewDocument(
                title,
                request.DocumentType,
                request.FolderId,
                request.IsConfidential,
                request.AllowDuplicate == true,
                upload,
                DmsFileRules.ContentTypeOf(upload, DmsFileRules.Capture)!,
                new DmsVersionInfo(Comment: null, DmsSources.Capture, AttachmentId: null, DmsCaptureJson.Write(request.Capture)),
                DmsAudit.Captured),
            cancellationToken);
    }
}
