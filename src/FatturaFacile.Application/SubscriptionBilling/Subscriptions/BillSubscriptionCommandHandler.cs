// <copyright file="BillSubscriptionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.SubscriptionBilling.Common;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Handles <see cref="BillSubscriptionCommand"/> (Laravel "SubscriptionController::bill"): bills the periods due today with the sales
/// invoice engine; the billing stops at the first failure, which is reported with the periods invoiced before it.
/// </summary>
/// <param name="loader">The subscription loader.</param>
/// <param name="biller">The recurring billing.</param>
/// <param name="reader">The presenter of the billed periods.</param>
/// <param name="calendar">The calendar of the active company.</param>
public sealed class BillSubscriptionCommandHandler(SubscriptionLoader loader, SubscriptionBiller biller, InvoiceScheduleReader reader, ITenantCalendar calendar)
    : IRequestHandler<BillSubscriptionCommand, BillResultDto>
{
    /// <inheritdoc/>
    public Task<BillResultDto> Handle(BillSubscriptionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BillResultDto> HandleCoreAsync(BillSubscriptionCommand command, CancellationToken cancellationToken)
    {
        var context = await loader.LoadAsync(command.SubscriptionId, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var outcome = await biller.BillAsync(context, today, today, billingRunId: null, cancellationToken).ConfigureAwait(false);
        var invoices = await reader.PresentAsync(outcome.Schedules, withInvoices: false, cancellationToken).ConfigureAwait(false);
        return new BillResultDto(invoices, outcome.Error);
    }
}
