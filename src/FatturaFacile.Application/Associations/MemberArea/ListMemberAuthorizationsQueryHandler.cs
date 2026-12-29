// <copyright file="ListMemberAuthorizationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Handles <see cref="ListMemberAuthorizationsQuery"/>.
/// </summary>
/// <param name="areaTokens">The area token service.</param>
/// <param name="protector">The field protection.</param>
/// <param name="authorizations">The authorization repository.</param>
public sealed class ListMemberAuthorizationsQueryHandler(
    AssociationAreaTokenService areaTokens,
    ISecretProtector protector,
    IRepository<AssociationAuthorization> authorizations)
    : IRequestHandler<ListMemberAuthorizationsQuery, IReadOnlyList<AreaAuthorizationDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<AreaAuthorizationDto>> Handle(ListMemberAuthorizationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<AreaAuthorizationDto>> HandleCoreAsync(ListMemberAuthorizationsQuery request, CancellationToken cancellationToken)
    {
        var access = await areaTokens.ResolveAccessAsync(request.AreaToken, isUnsafeMethod: false, cancellationToken).ConfigureAwait(false);
        var member = access.Subject(request.MemberId);
        if (!access.IsGuardianOf(member.Id))
        {
            throw AssociationErrors.NotFound("Member not found.");
        }

        var rows = await authorizations.ListAsync(a => a.MinorMemberId == member.Id, cancellationToken).ConfigureAwait(false);
        return rows
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => new AreaAuthorizationDto(
                a.Id,
                a.MinorMemberId,
                a.Title,
                a.Body,
                a.Status,
                a.ValidUntil,
                a.SignedAt,
                protector.Reveal(a.SignedNameProtected),
                a.RevokedAt))
            .ToList();
    }
}
