// <copyright file="ListOrderRemindersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Lists the reminders sent about an order, the latest first.
/// </summary>
/// <param name="access">The order access.</param>
/// <param name="reminders">The reminders.</param>
public sealed class ListOrderRemindersQueryHandler(
    PurchaseOrderAccess access,
    IRepository<PurchaseOrderReminder> reminders)
    : IRequestHandler<ListOrderRemindersQuery, IReadOnlyList<PurchaseOrderReminderDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PurchaseOrderReminderDto>> Handle(ListOrderRemindersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<PurchaseOrderReminderDto>> HandleCoreAsync(ListOrderRemindersQuery request, CancellationToken cancellationToken)
    {
        var order = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var rows = await reminders.ListAsync(r => r.PurchaseOrderId == order.Id, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(r => r.SentAt).ThenByDescending(r => r.Id).Select(FulfilmentPresenter.MapReminder)];
    }
}
