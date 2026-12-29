// <copyright file="ListAeoAuditsQueryHandler.cs" company="Fattura Facile">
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
/// Handles <see cref="ListAeoAuditsQuery"/>.
/// </summary>
/// <param name="rows">The rows.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListAeoAuditsQueryHandler(IRepository<AeoComplianceAudit> rows, IQueryExecutor executor, IMapper mapper)
    : IRequestHandler<ListAeoAuditsQuery, GridPagedResult<AeoAuditDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<AeoAuditDto>> Handle(ListAeoAuditsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<AeoAuditDto>> HandleCoreAsync(ListAeoAuditsQuery request, CancellationToken cancellationToken)
    {
        var query = rows.Query();
        if (request.AuthorizationId is { } authorizationId)
        {
            query = query.Where(r => r.AuthorizationId == authorizationId);
        }

        if (!string.IsNullOrEmpty(request.AuditType))
        {
            query = query.Where(r => r.AuditType == request.AuditType);
        }

        if (!string.IsNullOrEmpty(request.DiscrepancyStatus))
        {
            query = query.Where(r => r.DiscrepancyStatus == request.DiscrepancyStatus);
        }

        if (request.DateFrom is { } from)
        {
            query = query.Where(r => r.AuditDate >= from);
        }

        if (request.DateTo is { } to)
        {
            query = query.Where(r => r.AuditDate <= to);
        }

        var total = await executor.CountAsync(query, cancellationToken).ConfigureAwait(false);
        var page = await executor.ToListAsync(
            query.OrderByDescending(r => r.AuditDate).ThenByDescending(r => r.CreatedAt).Skip((request.Page - 1) * request.PerPage).Take(request.PerPage),
            cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<AeoAuditDto>(mapper.Map<List<AeoAuditDto>>(page), total, request.Page, request.PerPage);
    }
}
