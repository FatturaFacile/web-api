// <copyright file="ListStaffMemberDocumentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Handles <see cref="ListStaffMemberDocumentsQuery"/>.</summary>
/// <param name="gate">The capabilities.</param>
/// <param name="members">The people.</param>
/// <param name="documents">The documents.</param>
public sealed class ListStaffMemberDocumentsQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMember> members,
    IRepository<AssociationMemberDocument> documents)
    : IRequestHandler<ListStaffMemberDocumentsQuery, IReadOnlyList<MemberDocumentDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<MemberDocumentDto>> Handle(ListStaffMemberDocumentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<MemberDocumentDto>> HandleCoreAsync(ListStaffMemberDocumentsQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var member = await members.GetByIdAsync(request.MemberId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Member not found.");
        var rows = await documents.ListAsync(d => d.MemberId == member.Id, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(d => d.CreatedAt).ThenByDescending(d => d.Id).Select(MemberDocumentMapping.ToDto)];
    }
}
