// <copyright file="ListAdminTenantsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Handles <see cref="ListAdminTenantsQuery"/>.
/// </summary>
/// <param name="tenants">The tenant repository.</param>
/// <param name="gridQuery">The grid executor (used for the paging only).</param>
public sealed class ListAdminTenantsQueryHandler(IRepository<Tenant> tenants, IGridQuery gridQuery)
    : IRequestHandler<ListAdminTenantsQuery, GridPagedResult<AdminTenantDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<AdminTenantDto>> Handle(ListAdminTenantsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<AdminTenantDto>> HandleCoreAsync(ListAdminTenantsQuery request, CancellationToken cancellationToken)
    {
        var search = string.IsNullOrWhiteSpace(request.Search) ? null : request.Search.Trim();
        var source = search is null ? tenants.Query() : tenants.Query().Where(t => t.Name.Contains(search));
        var result = await gridQuery.ExecuteAsync(
            source.OrderBy(t => t.Name),
            new GridColumnMap<Tenant>(),
            new GridRequest(Math.Max(1, request.Page ?? 1), request.PerPage ?? ListAdminTenantsQuery.DefaultPerPage),
            query => query.Select(t => new AdminTenantDto { Id = t.Id, Name = t.Name }),
            cancellationToken).ConfigureAwait(false);
        return result.Page!;
    }
}
