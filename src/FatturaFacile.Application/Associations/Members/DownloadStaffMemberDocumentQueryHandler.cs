// <copyright file="DownloadStaffMemberDocumentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Handles <see cref="DownloadStaffMemberDocumentQuery"/>.</summary>
/// <remarks>Reads the file from the private store.</remarks>
/// <param name="gate">The capabilities.</param>
/// <param name="documents">The documents.</param>
/// <param name="files">The file store.</param>
public sealed class DownloadStaffMemberDocumentQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMemberDocument> documents,
    IAssociationFileStore files)
    : IRequestHandler<DownloadStaffMemberDocumentQuery, AssociationFileDto>
{
    /// <inheritdoc/>
    public Task<AssociationFileDto> Handle(DownloadStaffMemberDocumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssociationFileDto> HandleCoreAsync(DownloadStaffMemberDocumentQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var document = await documents.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Document not found.");
        var content = await files.ReadAsync(document.Path, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("File not found.");
        return new AssociationFileDto(content, document.MimeType ?? "application/octet-stream", document.OriginalName);
    }
}
