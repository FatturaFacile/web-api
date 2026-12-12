// <copyright file="ListCashClosingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.CashRegisters;

/// <summary>
/// Handles <see cref="ListCashClosingsQuery"/>: the closings of a register, the latest day first.
/// </summary>
/// <param name="registers">The cash registers.</param>
/// <param name="closings">The closings.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListCashClosingsQueryHandler(IRepository<CashRegister> registers, IRepository<CashClosing> closings, IGridQuery gridQuery)
    : IRequestHandler<ListCashClosingsQuery, GridResult<CashClosingDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CashClosingDto>> Handle(ListCashClosingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CashClosingDto>> HandleCoreAsync(ListCashClosingsQuery request, CancellationToken cancellationToken)
    {
        var registerId = request.CashRegisterId;
        if (!await registers.AnyAsync(r => r.Id == registerId, cancellationToken).ConfigureAwait(false))
        {
            throw TreasuryErrors.CashRegisterNotFound();
        }

        var source = closings.Query().Where(c => c.CashRegisterId == registerId).OrderByDescending(c => c.ClosingDate).ThenBy(c => c.Id);
        var result = await gridQuery.ExecuteAsync(source, CashRegisterGridColumns.Closings, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<CashClosingDto>(values);
        }

        var page = result.Page!;
        var items = page.Items.Select(CashRegisterPresenter.Present).ToList();
        return GridResult.FromPage(new GridPagedResult<CashClosingDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
