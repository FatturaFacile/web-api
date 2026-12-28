// <copyright file="ListMemberDocumentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.MemberRecords;

/// <summary>Handles <see cref="ListMemberDocumentsQuery"/>.</summary>
/// <param name="areaTokens">The area token service.</param>
/// <param name="documents">The documents.</param>
public sealed class ListMemberDocumentsQueryHandler(
    AssociationAreaTokenService areaTokens,
    IRepository<AssociationMemberDocument> documents)
    : IRequestHandler<ListMemberDocumentsQuery, IReadOnlyList<AreaDocumentDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<AreaDocumentDto>> Handle(ListMemberDocumentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<AreaDocumentDto>> HandleCoreAsync(ListMemberDocumentsQuery request, CancellationToken cancellationToken)
    {
        var access = await areaTokens.ResolveAccessAsync(request.AreaToken, isUnsafeMethod: false, cancellationToken).ConfigureAwait(false);
        var memberId = access.Subject(request.MemberId).Id;
        var rows = await documents.ListAsync(d => d.MemberId == memberId && d.VisibleToMember, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(d => d.CreatedAt).Select(d => new AreaDocumentDto(d.Id, d.Title, d.Category, d.OriginalName, d.MimeType, d.Size, d.ExpiresOn))];
    }
}
