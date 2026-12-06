// <copyright file="RunOrderRemindersCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Sends the automatic reminders that are due (Laravel "OverdueOrderReminderService::sendDue"): one at most every seven days, up to the third level.
/// </summary>
/// <param name="finder">The finder of the overdue orders.</param>
/// <param name="access">The order access.</param>
/// <param name="sender">The sender of the reminders.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RunOrderRemindersCommandHandler(
    OverdueOrderFinder finder,
    PurchaseOrderAccess access,
    OrderReminderSender sender,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RunOrderRemindersCommand, OrderReminderRunDto>
{
    /// <inheritdoc/>
    public Task<OrderReminderRunDto> Handle(RunOrderRemindersCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<OrderReminderRunDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var sent = 0;
        foreach (var finding in await finder.FindAllAsync(cancellationToken).ConfigureAwait(false))
        {
            if (!finding.NextReminderDue || finding.Order.ReminderCount >= OrderReminderSender.MaxAutomaticLevel)
            {
                continue;
            }

            var order = await access.RequireAsync(finding.Order.Id, cancellationToken).ConfigureAwait(false);
            _ = await sender.SendAsync(order, finding, PurchaseOrderReminder.AutoTrigger, sentBy: null, cancellationToken).ConfigureAwait(false);
            sent++;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new OrderReminderRunDto(sent);
    }
}
