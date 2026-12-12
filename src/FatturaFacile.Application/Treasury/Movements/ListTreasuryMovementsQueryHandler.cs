// <copyright file="ListTreasuryMovementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Movements;

/// <summary>
/// Handles <see cref="ListTreasuryMovementsQuery"/>: the movements, the latest day first.
/// </summary>
/// <param name="movements">The movements.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListTreasuryMovementsQueryHandler(IRepository<TreasuryBankMovement> movements, IGridQuery gridQuery)
    : IRequestHandler<ListTreasuryMovementsQuery, GridResult<TreasuryMovementDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<TreasuryMovementDto>> Handle(ListTreasuryMovementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<TreasuryBankMovement> Narrow(IQueryable<TreasuryBankMovement> query, ListTreasuryMovementsQuery request)
    {
        if (!string.IsNullOrEmpty(request.MovementType))
        {
            var type = request.MovementType;
            query = query.Where(m => m.MovementType == type);
        }

        if (Guid.TryParse(request.BankAccountId, out var accountId))
        {
            query = query.Where(m => m.BankAccountId == accountId || m.CounterBankAccountId == accountId);
        }

        return query;
    }

    private async Task<GridResult<TreasuryMovementDto>> HandleCoreAsync(ListTreasuryMovementsQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(movements.Query(), request).OrderByDescending(m => m.MovementDate).ThenByDescending(m => m.CreatedAt).ThenBy(m => m.Id);
        var result = await gridQuery.ExecuteAsync(source, TreasuryMovementGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<TreasuryMovementDto>(values);
        }

        var page = result.Page!;
        var items = page.Items.Select(TreasuryPresenter.Present).ToList();
        return GridResult.FromPage(new GridPagedResult<TreasuryMovementDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
