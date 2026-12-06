// <copyright file="GetReceivableItemQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Reads one receivable item with its allocations (live and reversed).
/// </summary>
/// <param name="items">The receivable item repository.</param>
/// <param name="settlements">The allocation repository.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class GetReceivableItemQueryHandler(
    IRepository<ReceivableOpenItem> items,
    IRepository<ReceivableSettlement> settlements,
    ITenantCalendar calendar)
    : IRequestHandler<GetReceivableItemQuery, ReceivableItemDto>
{
    /// <inheritdoc />
    public Task<ReceivableItemDto> Handle(GetReceivableItemQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ReceivableItemDto> HandleCoreAsync(GetReceivableItemQuery request, CancellationToken cancellationToken)
    {

        var item = await items.GetByIdAsync(request.ItemId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(ReceivableOpenItem), request.ItemId);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return await ReceivableItemViews.DetailAsync(settlements, item, today, cancellationToken).ConfigureAwait(false);
    }
}
