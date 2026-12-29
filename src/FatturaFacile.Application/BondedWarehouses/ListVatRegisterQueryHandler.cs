// <copyright file="ListVatRegisterQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.BondedWarehouses;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Handles <see cref="ListVatRegisterQuery"/>.
/// </summary>
/// <param name="rows">The rows.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListVatRegisterQueryHandler(IRepository<VatDepotRegisterEntry> rows, IQueryExecutor executor, IMapper mapper)
    : IRequestHandler<ListVatRegisterQuery, GridPagedResult<VatRegisterDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<VatRegisterDto>> Handle(ListVatRegisterQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<VatRegisterDto>> HandleCoreAsync(ListVatRegisterQuery request, CancellationToken cancellationToken)
    {
        var query = rows.Query();
        if (request.AuthorizationId is { } authorizationId)
        {
            query = query.Where(r => r.AuthorizationId == authorizationId);
        }

        if (!string.IsNullOrEmpty(request.MovementType))
        {
            query = query.Where(r => r.MovementType == request.MovementType);
        }

        if (request.ProductId is { } productId)
        {
            query = query.Where(r => r.ProductId == productId);
        }

        if (request.DateFrom is { } from)
        {
            query = query.Where(r => r.MovementDate >= from);
        }

        if (request.DateTo is { } to)
        {
            query = query.Where(r => r.MovementDate <= to);
        }

        var total = await executor.CountAsync(query, cancellationToken).ConfigureAwait(false);
        var page = await executor.ToListAsync(
            query.OrderBy(r => r.AuthorizationId).ThenBy(r => r.RegisterProgressiveNumber).Skip((request.Page - 1) * request.PerPage).Take(request.PerPage),
            cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<VatRegisterDto>(mapper.Map<List<VatRegisterDto>>(page), total, request.Page, request.PerPage);
    }
}
