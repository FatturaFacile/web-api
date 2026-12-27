// <copyright file="GetProfilePermissionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>Handles <see cref="GetProfilePermissionsQuery"/>.</summary>
/// <param name="access">The caller.</param>
public sealed class GetProfilePermissionsQueryHandler(RoleAccess access) : IRequestHandler<GetProfilePermissionsQuery, ProfilePermissionsDto>
{
    /// <inheritdoc/>
    public async Task<ProfilePermissionsDto> Handle(GetProfilePermissionsQuery request, CancellationToken cancellationToken)
    {
        var held = await access.ReadAsync(cancellationToken).ConfigureAwait(false);
        return new ProfilePermissionsDto(held.Permissions, held.FieldPolicies, access.CompanyId, new ImpersonationStateDto(Active: false, ActorId: null, ExpiresAt: null));
    }
}
