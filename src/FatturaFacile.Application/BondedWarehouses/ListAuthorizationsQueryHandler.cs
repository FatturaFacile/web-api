// <copyright file="ListAuthorizationsQueryHandler.cs" company="Fattura Facile">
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
/// Handles <see cref="ListAuthorizationsQuery"/>.
/// </summary>
/// <param name="authorizations">The authorizations.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListAuthorizationsQueryHandler(IRepository<CustomsWarehouseAuthorization> authorizations, IQueryExecutor executor, IMapper mapper)
    : IRequestHandler<ListAuthorizationsQuery, GridPagedResult<AuthorizationDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<AuthorizationDto>> Handle(ListAuthorizationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<AuthorizationDto>> HandleCoreAsync(ListAuthorizationsQuery request, CancellationToken cancellationToken)
    {
        var query = authorizations.Query();
        if (!string.IsNullOrEmpty(request.RegimeType))
        {
            query = query.Where(a => a.RegimeType == request.RegimeType);
        }

        if (!string.IsNullOrEmpty(request.AeoStatus))
        {
            query = query.Where(a => a.AeoStatus == request.AeoStatus);
        }

        if (request.IsActive is { } active)
        {
            query = query.Where(a => a.IsActive == active);
        }

        if (!string.IsNullOrEmpty(request.Search))
        {
            var needle = request.Search.ToUpperInvariant();
#pragma warning disable CA1304, CA1311, CA1862, MA0011 // Translated to SQL: culture and comparison overloads are not translatable.
            query = query.Where(a => (a.AuthorizationCode + "|" + a.CustomsOfficeCode + "|" + (a.CguGuaranteeReference ?? string.Empty) + "|" + (a.AeoCertificateNumber ?? string.Empty))
                .ToUpper()
                .Contains(needle));
#pragma warning restore CA1304, CA1311, CA1862, MA0011
        }

        var total = await executor.CountAsync(query, cancellationToken).ConfigureAwait(false);
        var rows = await executor.ToListAsync(
            query.OrderBy(a => a.AuthorizationCode).Skip((request.Page - 1) * request.PerPage).Take(request.PerPage),
            cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<AuthorizationDto>(mapper.Map<List<AuthorizationDto>>(rows), total, request.Page, request.PerPage);
    }
}
