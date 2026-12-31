// <copyright file="ListStaffAuthorizationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Associations.MemberArea;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Handles <see cref="ListStaffAuthorizationsQuery"/>.</summary>
/// <remarks>The newest first.</remarks>
/// <param name="gate">The capabilities.</param>
/// <param name="members">The people.</param>
/// <param name="protector">The field protection.</param>
/// <param name="authorizations">The authorizations.</param>
public sealed class ListStaffAuthorizationsQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMember> members,
    ISecretProtector protector,
    IRepository<AssociationAuthorization> authorizations)
    : IRequestHandler<ListStaffAuthorizationsQuery, IReadOnlyList<AreaAuthorizationDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<AreaAuthorizationDto>> Handle(ListStaffAuthorizationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<AreaAuthorizationDto>> HandleCoreAsync(ListStaffAuthorizationsQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var member = await members.GetByIdAsync(request.MemberId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Member not found.");
        var rows = await authorizations.ListAsync(a => a.MinorMemberId == member.Id, cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows.OrderByDescending(a => a.CreatedAt).Select(a => new AreaAuthorizationDto(
                a.Id, a.MinorMemberId, a.Title, a.Body, a.Status, a.ValidUntil, a.SignedAt, protector.Reveal(a.SignedNameProtected), a.RevokedAt)),
        ];
    }
}
