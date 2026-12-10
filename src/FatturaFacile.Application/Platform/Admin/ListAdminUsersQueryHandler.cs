// <copyright file="ListAdminUsersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Handles <see cref="ListAdminUsersQuery"/>.
/// </summary>
/// <param name="directory">The platform directory.</param>
public sealed class ListAdminUsersQueryHandler(IPlatformAdminDirectory directory)
    : IRequestHandler<ListAdminUsersQuery, GridPagedResult<AdminUserDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<AdminUserDto>> Handle(ListAdminUsersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var search = string.IsNullOrWhiteSpace(request.Search) ? null : request.Search.Trim();
        return directory.SearchUsersAsync(search, Math.Max(1, request.Page ?? 1), request.PerPage ?? ListAdminUsersQuery.DefaultPerPage, cancellationToken);
    }
}
