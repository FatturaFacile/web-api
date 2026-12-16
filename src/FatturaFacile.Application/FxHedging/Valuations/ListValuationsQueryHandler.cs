// <copyright file="ListValuationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Valuations;

/// <summary>Handles <see cref="ListValuationsQuery"/>.</summary>
/// <param name="contracts">The contracts.</param>
/// <param name="valuations">The valuations.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListValuationsQueryHandler(
    IRepository<FxDerivativeContract> contracts,
    IRepository<FxValuation> valuations,
    IQueryExecutor executor,
    IMapper mapper) : IRequestHandler<ListValuationsQuery, IReadOnlyList<ValuationDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ValuationDto>> Handle(ListValuationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ValuationDto>> HandleCoreAsync(ListValuationsQuery request, CancellationToken cancellationToken)
    {
        var contract = await contracts.GetByIdAsync(request.ContractId, cancellationToken).ConfigureAwait(false) ?? throw FxHedgingErrors.ContractNotFound();
        var query = valuations.Query().Where(v => v.ContractId == contract.Id).OrderByDescending(v => v.ValuationDate);
        var rows = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(mapper.Map<ValuationDto>)];
    }
}
