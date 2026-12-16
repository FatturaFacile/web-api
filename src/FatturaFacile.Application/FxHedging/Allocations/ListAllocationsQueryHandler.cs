// <copyright file="ListAllocationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Allocations;

/// <summary>Handles <see cref="ListAllocationsQuery"/>.</summary>
/// <param name="contracts">The contracts.</param>
/// <param name="allocations">The allocations.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListAllocationsQueryHandler(
    IRepository<FxDerivativeContract> contracts,
    IRepository<FxContractAllocation> allocations,
    IQueryExecutor executor,
    IMapper mapper) : IRequestHandler<ListAllocationsQuery, IReadOnlyList<AllocationDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<AllocationDto>> Handle(ListAllocationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<AllocationDto>> HandleCoreAsync(ListAllocationsQuery request, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(request.ContractId, cancellationToken).ConfigureAwait(false) ?? throw FxHedgingErrors.ContractNotFound();
        var query = allocations.Query().Where(a => a.ContractId == contract.Id).OrderBy(a => a.CreatedAt);
        var rows = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(mapper.Map<AllocationDto>)];
    }
}
