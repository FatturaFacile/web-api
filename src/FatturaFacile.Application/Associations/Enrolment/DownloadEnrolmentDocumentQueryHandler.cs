// <copyright file="DownloadEnrolmentDocumentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Enrolment;

/// <summary>Handles <see cref="DownloadEnrolmentDocumentQuery"/>.</summary>
/// <param name="resolver">The form resolver.</param>
/// <param name="documents">The documents.</param>
/// <param name="files">The file store.</param>
public sealed class DownloadEnrolmentDocumentQueryHandler(
    EnrolmentFormResolver resolver,
    IRepository<AssociationEnrolmentFormDocument> documents,
    IAssociationFileStore files)
    : IRequestHandler<DownloadEnrolmentDocumentQuery, AssociationFileDto>
{
    /// <inheritdoc/>
    public Task<AssociationFileDto> Handle(DownloadEnrolmentDocumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssociationFileDto> HandleCoreAsync(DownloadEnrolmentDocumentQuery request, CancellationToken cancellationToken)
    {
        var (form, _) = await resolver.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var found = await documents.ListAsync(d => d.Id == request.DocumentId && d.FormId == form.Id, cancellationToken).ConfigureAwait(false);
        var document = found.Count > 0 ? found[0] : throw AssociationErrors.NotFound("Document not found.");
        var content = document.Path is null ? null : await files.ReadAsync(document.Path, cancellationToken).ConfigureAwait(false);
        return content is null
            ? throw AssociationErrors.NotFound("File not found.")
            : new AssociationFileDto(content, "application/octet-stream", document.OriginalName ?? document.Title);
    }
}
