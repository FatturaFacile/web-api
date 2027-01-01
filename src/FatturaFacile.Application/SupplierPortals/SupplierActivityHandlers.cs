// <copyright file="SupplierActivityHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.SupplierCatalogs;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Reads the activity log.</summary>
/// <param name="logs">The log.</param>
/// <param name="paging">The paging.</param>
/// <param name="sessions">The supplier sessions.</param>
public sealed class SupplierActivityHandlers(IRepository<SupplierActivityLog> logs, CatalogPaging paging, SupplierPortalSessions sessions)
    : IRequestHandler<ListSupplierActivityQuery, GridPagedResult<SupplierActivityDto>>,
      IRequestHandler<ListOwnSupplierActivityQuery, IReadOnlyList<SupplierActivityDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<SupplierActivityDto>> Handle(ListSupplierActivityQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var query = logs.Query();
        if (request.SupplierId is { } supplierId)
        {
            query = query.Where(l => l.SupplierId == supplierId);
        }

        if (!string.IsNullOrWhiteSpace(request.Action))
        {
            query = query.Where(l => l.Action == request.Action);
        }

        if (!string.IsNullOrWhiteSpace(request.ActorType))
        {
            query = query.Where(l => l.ActorType == request.ActorType);
        }

        return paging.PageAsync<SupplierActivityLog, SupplierActivityDto>(
            query.OrderByDescending(l => l.CreatedAt).ThenByDescending(l => l.Id),
            request.Page,
            request.PerPage,
            rows => Task.FromResult<IReadOnlyList<SupplierActivityDto>>(
                [.. rows.Select(ToDto)]),
            cancellationToken);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<SupplierActivityDto>> Handle(ListOwnSupplierActivityQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static SupplierActivityDto ToDto(SupplierActivityLog l) =>
        new(l.Id, l.SupplierId, l.ActorType, l.ActorId, l.Action, l.SubjectType, l.SubjectId, l.IpAddress, l.UserAgent, l.CreatedAt);

    private async Task<IReadOnlyList<SupplierActivityDto>> HandleCoreAsync(ListOwnSupplierActivityQuery request, CancellationToken cancellationToken)
    {
        var supplierId = (await sessions.ResolveAsync(request.Bearer, cancellationToken).ConfigureAwait(false)).Supplier.Id;
        var rows = logs.Query().Where(l => l.SupplierId == supplierId).OrderByDescending(l => l.CreatedAt).Take(100);
        var page = await paging.PageAsync<SupplierActivityLog, SupplierActivityDto>(
            rows,
            page: 1,
            perPage: 100,
            found => Task.FromResult<IReadOnlyList<SupplierActivityDto>>([.. found.Select(ToDto)]),
            cancellationToken).ConfigureAwait(false);
        return page.Items;
    }
}
