// <copyright file="ListMrnProposalsQueryHandler.cs" company="Fattura Facile">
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
/// Handles <see cref="ListMrnProposalsQuery"/>.
/// </summary>
/// <param name="proposals">The proposals.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListMrnProposalsQueryHandler(IRepository<BondedMrnLotProposal> proposals, IQueryExecutor executor, IMapper mapper)
    : IRequestHandler<ListMrnProposalsQuery, GridPagedResult<MrnLotProposalDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<MrnLotProposalDto>> Handle(ListMrnProposalsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<MrnLotProposalDto>> HandleCoreAsync(ListMrnProposalsQuery request, CancellationToken cancellationToken)
    {
        var query = proposals.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            query = query.Where(p => p.Status == request.Status);
        }

        if (!string.IsNullOrEmpty(request.Mrn))
        {
            var mrn = request.Mrn.ToUpperInvariant();
            query = query.Where(p => p.Mrn == mrn);
        }

        var total = await executor.CountAsync(query, cancellationToken).ConfigureAwait(false);
        var rows = await executor.ToListAsync(
            query.OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id).Skip((request.Page - 1) * request.PerPage).Take(request.PerPage),
            cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<MrnLotProposalDto>(mapper.Map<List<MrnLotProposalDto>>(rows), total, request.Page, request.PerPage);
    }
}
