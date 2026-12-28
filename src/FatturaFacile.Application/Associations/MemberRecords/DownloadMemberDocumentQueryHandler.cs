// <copyright file="DownloadMemberDocumentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.MemberRecords;

/// <summary>Handles <see cref="DownloadMemberDocumentQuery"/>.</summary>
/// <param name="areaTokens">The area token service.</param>
/// <param name="documents">The documents.</param>
/// <param name="files">The file store.</param>
public sealed class DownloadMemberDocumentQueryHandler(
    AssociationAreaTokenService areaTokens,
    IRepository<AssociationMemberDocument> documents,
    IAssociationFileStore files)
    : IRequestHandler<DownloadMemberDocumentQuery, AssociationFileDto>
{
    /// <inheritdoc/>
    public Task<AssociationFileDto> Handle(DownloadMemberDocumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssociationFileDto> HandleCoreAsync(DownloadMemberDocumentQuery request, CancellationToken cancellationToken)
    {
        var access = await areaTokens.ResolveAccessAsync(request.AreaToken, isUnsafeMethod: false, cancellationToken).ConfigureAwait(false);
        var memberId = access.Subject(request.MemberId).Id;
        var found = await documents.ListAsync(d => d.Id == request.DocumentId && d.MemberId == memberId && d.VisibleToMember, cancellationToken).ConfigureAwait(false);
        var document = found.Count > 0 ? found[0] : throw AssociationErrors.NotFound("Document not found.");
        var content = await files.ReadAsync(document.Path, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("File not found.");
        return new AssociationFileDto(content, document.MimeType ?? "application/octet-stream", document.OriginalName);
    }
}
