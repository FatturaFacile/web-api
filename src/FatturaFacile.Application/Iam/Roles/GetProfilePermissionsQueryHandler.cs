// <copyright file="GetProfilePermissionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>Handles <see cref="GetProfilePermissionsQuery"/>.</summary>
/// <param name="access">The caller.</param>
/// <param name="impersonation">The impersonation.</param>
public sealed class GetProfilePermissionsQueryHandler(RoleAccess access, IImpersonationContext impersonation) : IRequestHandler<GetProfilePermissionsQuery, ProfilePermissionsDto>
{
    /// <inheritdoc/>
    public async Task<ProfilePermissionsDto> Handle(GetProfilePermissionsQuery request, CancellationToken cancellationToken)
    {
        var held = await access.ReadAsync(cancellationToken).ConfigureAwait(false);
        return new ProfilePermissionsDto(held.Permissions, held.FieldPolicies, access.CompanyId, new ImpersonationStateDto(impersonation.ActorId is not null, impersonation.ActorId, impersonation.ExpiresAt));
    }
}
