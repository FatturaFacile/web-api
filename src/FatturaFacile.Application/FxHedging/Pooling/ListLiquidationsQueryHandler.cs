// <copyright file="ListLiquidationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.FxHedging.CashPools;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>Handles <see cref="ListLiquidationsQuery"/> (Laravel "CashPoolController::liquidations").</summary>
/// <param name="reader">The pool reader.</param>
/// <param name="liquidations">The liquidations.</param>
/// <param name="lines">The notes of the liquidations.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListLiquidationsQueryHandler(
    CashPoolReader reader,
    IRepository<FxCashPoolLiquidation> liquidations,
    IRepository<FxCashPoolLiquidationLine> lines,
    IQueryExecutor executor,
    IMapper mapper) : IRequestHandler<ListLiquidationsQuery, IReadOnlyList<LiquidationDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<LiquidationDto>> Handle(ListLiquidationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<LiquidationDto>> HandleCoreAsync(ListLiquidationsQuery request, CancellationToken cancellationToken)
    {
        var pool = await reader.FindAsync(request.PoolId, cancellationToken).ConfigureAwait(false);
        var poolId = pool.Id;
        var rows = await executor.ToListAsync(
            liquidations.Query().Where(l => l.PoolId == poolId).OrderByDescending(l => l.FiscalYear).ThenByDescending(l => l.Quarter),
            cancellationToken).ConfigureAwait(false);
        var ids = rows.Select(l => l.Id).ToList();
        var notes = ids.Count == 0
            ? []
            : await executor.ToListAsync(lines.Query().Where(l => ids.Contains(l.LiquidationId)).OrderBy(l => l.NoteNumber), cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows.Select(liquidation => mapper.Map<LiquidationDto>(liquidation) with
            {
                Lines = [.. notes.Where(n => n.LiquidationId == liquidation.Id).Select(mapper.Map<LiquidationLineDto>)],
            }),
        ];
    }
}
