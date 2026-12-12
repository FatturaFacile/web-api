// <copyright file="ListCashRegistersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.CashRegisters;

/// <summary>
/// Handles <see cref="ListCashRegistersQuery"/>: the registers, by code.
/// </summary>
/// <param name="registers">The cash registers.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListCashRegistersQueryHandler(IRepository<CashRegister> registers, IGridQuery gridQuery)
    : IRequestHandler<ListCashRegistersQuery, GridResult<CashRegisterDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CashRegisterDto>> Handle(ListCashRegistersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CashRegisterDto>> HandleCoreAsync(ListCashRegistersQuery request, CancellationToken cancellationToken)
    {
        var source = registers.Query().OrderBy(r => r.Code).ThenBy(r => r.Id);
        var result = await gridQuery.ExecuteAsync(source, CashRegisterGridColumns.Registers, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<CashRegisterDto>(values);
        }

        var page = result.Page!;
        var items = page.Items.Select(CashRegisterPresenter.Present).ToList();
        return GridResult.FromPage(new GridPagedResult<CashRegisterDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
