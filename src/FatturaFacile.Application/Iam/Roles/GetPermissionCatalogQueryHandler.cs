// <copyright file="GetPermissionCatalogQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using MediatR;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>Handles <see cref="GetPermissionCatalogQuery"/>.</summary>
/// <param name="access">The caller.</param>
public sealed class GetPermissionCatalogQueryHandler(RoleAccess access) : IRequestHandler<GetPermissionCatalogQuery, PermissionCatalogDto>
{
    /// <inheritdoc/>
    public async Task<PermissionCatalogDto> Handle(GetPermissionCatalogQuery request, CancellationToken cancellationToken)
    {
        _ = await access.RequireAsync(PermissionCatalog.RolesView, cancellationToken).ConfigureAwait(false);
        var catalog = PermissionCatalog.Keys
            .Select(k => k.Split('.'))
            .GroupBy(p => p[0], StringComparer.Ordinal)
            .ToDictionary(
                module => module.Key,
                module => (IReadOnlyDictionary<string, IReadOnlyList<string>>)module
                    .GroupBy(p => p[1], StringComparer.Ordinal)
                    .ToDictionary(resource => resource.Key, resource => (IReadOnlyList<string>)[.. resource.Select(p => p[2])], StringComparer.Ordinal),
                StringComparer.Ordinal);
        return new PermissionCatalogDto(catalog);
    }
}
