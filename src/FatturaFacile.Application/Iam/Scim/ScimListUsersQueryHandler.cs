// <copyright file="ScimListUsersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Handles <see cref="ScimListUsersQuery"/>.
/// </summary>
/// <param name="directory">The user directory.</param>
/// <param name="tenantProvider">The tenant context.</param>
public sealed class ScimListUsersQueryHandler(IScimUserDirectory directory, ITenantProvider tenantProvider) : IRequestHandler<ScimListUsersQuery, ScimUserPage>
{
    /// <inheritdoc/>
    public Task<ScimUserPage> Handle(ScimListUsersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var tenantId = ScimTenantGuard.Require(tenantProvider);
        var userName = ScimFilter.ParseEquals(request.Filter, "userName", "emails.value");
        return directory.ListAsync(tenantId, userName, Math.Max(1, request.StartIndex), Math.Clamp(request.Count, 0, ScimListUsersQuery.MaxPageSize), cancellationToken);
    }
}
