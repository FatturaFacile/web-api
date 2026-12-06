// <copyright file="RemindProcurementOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Sends a manual reminder about an overdue order (Laravel "OverdueOrderReminderService::remindOrder").
/// </summary>
/// <param name="access">The order access.</param>
/// <param name="finder">The finder of the overdue orders.</param>
/// <param name="sender">The sender of the reminders.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RemindProcurementOrderCommandHandler(
    PurchaseOrderAccess access,
    OverdueOrderFinder finder,
    OrderReminderSender sender,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RemindProcurementOrderCommand, PurchaseOrderReminderDto>
{
    /// <inheritdoc/>
    public Task<PurchaseOrderReminderDto> Handle(RemindProcurementOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PurchaseOrderReminderDto> HandleCoreAsync(RemindProcurementOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        PurchaseOrderFulfilmentGuard.RequireRemindable(order);
        var finding = await finder.FindOneAsync(order.Id, cancellationToken).ConfigureAwait(false)
            ?? throw ProcurementErrors.RuleViolation("status", "The order has no overdue open lines.");
        var reminder = await sender.SendAsync(order, finding, PurchaseOrderReminder.ManualTrigger, currentUser.UserId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return FulfilmentPresenter.MapReminder(reminder);
    }
}
