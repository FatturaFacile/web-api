// <copyright file="ListCashMovementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.CashRegisters;

/// <summary>
/// Handles <see cref="ListCashMovementsQuery"/>: the movements of a register, the latest day first.
/// </summary>
/// <param name="registers">The cash registers.</param>
/// <param name="movements">The movements.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListCashMovementsQueryHandler(IRepository<CashRegister> registers, IRepository<CashMovement> movements, IGridQuery gridQuery)
    : IRequestHandler<ListCashMovementsQuery, GridResult<CashMovementDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CashMovementDto>> Handle(ListCashMovementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CashMovementDto>> HandleCoreAsync(ListCashMovementsQuery request, CancellationToken cancellationToken)
    {
        var registerId = request.CashRegisterId;
        if (!await registers.AnyAsync(r => r.Id == registerId, cancellationToken).ConfigureAwait(false))
        {
            throw TreasuryErrors.CashRegisterNotFound();
        }

        var source = movements.Query()
            .Where(m => m.CashRegisterId == registerId)
            .OrderByDescending(m => m.MovementDate)
            .ThenByDescending(m => m.CreatedAt)
            .ThenBy(m => m.Id);
        var result = await gridQuery.ExecuteAsync(source, CashRegisterGridColumns.Movements, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<CashMovementDto>(values);
        }

        var page = result.Page!;
        var items = page.Items.Select(CashRegisterPresenter.Present).ToList();
        return GridResult.FromPage(new GridPagedResult<CashMovementDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
