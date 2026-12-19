// <copyright file="CreateDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="CreateDocumentCommand"/>.</summary>
/// <param name="writer">The document writer.</param>
public sealed class CreateDocumentCommandHandler(DmsDocumentWriter writer) : IRequestHandler<CreateDocumentCommand, DmsDocumentDto>
{
    /// <inheritdoc/>
    public Task<DmsDocumentDto> Handle(CreateDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var upload = request.File!;
        return writer.CreateAsync(
            new DmsNewDocument(
                request.Title!,
                DocumentType: null,
                FolderId: null,
                request.IsConfidential,
                request.AllowDuplicate == true,
                upload,
                DmsFileRules.ContentTypeOf(upload, DmsFileRules.Library)!,
                new DmsVersionInfo(request.Comment, DmsSources.Web),
                DmsAudit.Created),
            cancellationToken);
    }
}
