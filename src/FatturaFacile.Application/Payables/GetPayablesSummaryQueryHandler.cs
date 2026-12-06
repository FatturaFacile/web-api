// <copyright file="GetPayablesSummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Totals of the supplier ledger in one currency (Laravel "OpenItemService::summary"): what is open on the invoices, what is
/// overdue, the discount that can still be earned and how many items are held.
/// </summary>
/// <param name="items">The open items.</param>
/// <param name="reader">The item reader.</param>
/// <param name="synchronizer">The synchronization with the received documents.</param>
/// <param name="settings">The settings of the tenant.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class GetPayablesSummaryQueryHandler(
    IRepository<PayableOpenItem> items,
    PayableItemReader reader,
    PayableOpenItemSynchronizer synchronizer,
    ReceivablesSettings settings,
    ITenantCalendar calendar)
    : IRequestHandler<GetPayablesSummaryQuery, PayablesSummaryDto>
{
    /// <inheritdoc />
    public Task<PayablesSummaryDto> Handle(GetPayablesSummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal Sum(IEnumerable<PayableItemRow> rows, Func<PayableItemRow, decimal> amount) =>
        rows.Aggregate(0m, (total, row) => PayableAmounts.Add(total, amount(row)));

    private async Task<PayablesSummaryDto> HandleCoreAsync(GetPayablesSummaryQuery request, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        await synchronizer.EnsureAsync(supplierId: null, cancellationToken).ConfigureAwait(false);
        var asked = PayableInputs.Text(request.Filter.Currency);
        var currency = (asked ?? await settings.DefaultCurrencyAsync(cancellationToken).ConfigureAwait(false)).ToUpperInvariant();
        var open = await items.ListAsync(i => i.Currency == currency && i.OpenAmount > 0m, cancellationToken).ConfigureAwait(false);
        var rows = await reader.DecorateAsync(open, today, cancellationToken).ConfigureAwait(false);
        var invoices = rows.Where(r => !r.Item.IsCreditNote).ToList();
        return new PayablesSummaryDto(
            Sum(invoices, r => r.Item.OpenAmount),
            Sum(invoices.Where(r => r.Item.DaysPastDue(today) > 0), r => r.Item.OpenAmount),
            Sum(invoices, r => r.Skonto.SavingsAmount),
            rows.Count(r => r.Item.IsHeld),
            currency);
    }
}
