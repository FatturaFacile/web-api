// <copyright file="ListExpiringMemberDocumentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Handles <see cref="ListExpiringMemberDocumentsQuery"/>.</summary>
/// <remarks>Ordered by expiry, the oldest first.</remarks>
/// <param name="gate">The capabilities.</param>
/// <param name="documents">The documents.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class ListExpiringMemberDocumentsQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMemberDocument> documents,
    IGridQuery grid,
    TimeProvider timeProvider)
    : IRequestHandler<ListExpiringMemberDocumentsQuery, GridResult<MemberDocumentDto>>
{
    private const int DefaultDays = 30;

    private const int MaximumDays = 36500;

    private static readonly GridColumnMap<AssociationMemberDocument> Columns = new GridColumnMap<AssociationMemberDocument>()
        .Add("expires_on", x => x.ExpiresOn)
        .Add("title", x => x.Title)
        .Add("category", x => x.Category)
        .Add("member_id", x => x.MemberId);

    /// <inheritdoc/>
    public Task<GridResult<MemberDocumentDto>> Handle(ListExpiringMemberDocumentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<MemberDocumentDto>> HandleCoreAsync(ListExpiringMemberDocumentsQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var limit = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime).AddDays(Math.Clamp(request.Days ?? DefaultDays, 0, MaximumDays));
        var result = await grid.ExecuteAsync(
            documents.Query().Where(d => d.ExpiresOn != null && d.ExpiresOn <= limit).OrderBy(d => d.ExpiresOn).ThenBy(d => d.Id),
            Columns,
            request.Grid,
            page => page,
            cancellationToken).ConfigureAwait(false);
        return result.Map(d => new MemberDocumentDto(d.Id, d.MemberId, d.Title, d.Category, d.OriginalName, d.MimeType, d.Size, d.ExpiresOn, d.VisibleToMember, d.UploadedBy, d.CreatedAt));
    }
}
