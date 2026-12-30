// <copyright file="DownloadChildcareFamilyDocumentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="DownloadChildcareFamilyDocumentQuery"/>.</summary>
/// <param name="family">The family behind the token.</param>
/// <param name="documents">The documents.</param>
/// <param name="files">The files.</param>
public sealed class DownloadChildcareFamilyDocumentQueryHandler(
    ChildcareFamilyAccess family,
    IRepository<ChildcareChildDocument> documents,
    ChildcareDocumentFiles files)
    : IRequestHandler<DownloadChildcareFamilyDocumentQuery, ChildcareFileDto>
{
    /// <inheritdoc/>
    public Task<ChildcareFileDto> Handle(DownloadChildcareFamilyDocumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareFileDto> HandleCoreAsync(DownloadChildcareFamilyDocumentQuery request, CancellationToken cancellationToken)
    {
        var guardian = await family.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var document = await documents.GetByIdAsync(request.DocumentId, cancellationToken).ConfigureAwait(false)
            ?? throw ChildcareErrors.NotFound();
        _ = await family.ChildAsync(guardian.Id, document.ChildId, cancellationToken).ConfigureAwait(false);
        return await files.OpenAsync(document, cancellationToken).ConfigureAwait(false);
    }
}
