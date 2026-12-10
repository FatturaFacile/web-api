// <copyright file="ListMobileTenantsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Platform.Admin;
using MediatR;

namespace FatturaFacile.Application.Mobile.Tenants;

/// <summary>
/// Handles <see cref="ListMobileTenantsQuery"/>: the memberships of the signed-in user, by company name.
/// </summary>
/// <param name="reader">The reader of the companies of a user.</param>
/// <param name="user">The signed-in user.</param>
public sealed class ListMobileTenantsQueryHandler(UserTenantAccessReader reader, ICurrentUserService user)
    : IRequestHandler<ListMobileTenantsQuery, IReadOnlyList<UserTenantAccessDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<UserTenantAccessDto>> Handle(ListMobileTenantsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return reader.TenantsOfAsync(user.UserId ?? throw new UnauthenticatedException(), cancellationToken);
    }
}
