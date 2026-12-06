// <copyright file="DisputeReceivableItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Opens or closes the dispute of a receivable item (credit managers only).
/// </summary>
/// <param name="guard">The credit manager guard.</param>
/// <param name="reconciler">The reconciler.</param>
/// <param name="settlements">The allocation repository.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class DisputeReceivableItemCommandHandler(
    CreditManagerGuard guard,
    ReceivableReconciler reconciler,
    IRepository<ReceivableSettlement> settlements,
    ITenantCalendar calendar)
    : IRequestHandler<DisputeReceivableItemCommand, ReceivableItemDto>
{
    /// <inheritdoc />
    public Task<ReceivableItemDto> Handle(DisputeReceivableItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ReceivableItemDto> HandleCoreAsync(DisputeReceivableItemCommand request, CancellationToken cancellationToken)
    {

        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var item = await reconciler.SetDisputedAsync(request.ItemId, request.Disputed.Value == true, request.Reason.Value, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return await ReceivableItemViews.DetailAsync(settlements, item, today, cancellationToken).ConfigureAwait(false);
    }
}
