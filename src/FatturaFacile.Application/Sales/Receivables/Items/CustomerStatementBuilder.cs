// <copyright file="CustomerStatementBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Builds the customer statement (Laravel "CustomerStatementService::build"): the opening balance, the movements of the
/// period, the closing balance, the open items, the aging and the credit position.
/// </summary>
/// <param name="parties">The tenant and the customer.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="settings">The receivables settings.</param>
/// <param name="sync">The item synchronization.</param>
/// <param name="ledgerReader">The receivables ledger.</param>
/// <param name="aging">The aging reader.</param>
/// <param name="credit">The credit status reader.</param>
public sealed class CustomerStatementBuilder(
    StatementParties parties,
    ITenantCalendar calendar,
    ReceivablesSettings settings,
    ReceivablesSync sync,
    ReceivableLedgerReader ledgerReader,
    ReceivableAgingReader aging,
    CreditStatusReader credit)
{
    /// <summary>
    /// The months before the end of the period when the start is omitted.
    /// </summary>
    public const int DefaultMonths = 3;

    /// <summary>
    /// Builds the statement of a customer.
    /// </summary>
    /// <param name="customerId">The customer (it must exist in the tenant).</param>
    /// <param name="from">The first day; three months before <paramref name="to"/> by default.</param>
    /// <param name="to">The last day; today of the tenant by default.</param>
    /// <param name="currency">The currency; the default currency of the tenant when omitted.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statement.</returns>
    public async Task<CustomerStatementDto> BuildAsync(Guid customerId, DateOnly? from, DateOnly? to, string? currency, CancellationToken cancellationToken)
    {
        var party = await parties.LoadAsync(customerId, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var end = to ?? today;
        var start = from ?? end.AddMonths(-DefaultMonths);
        var code = currency ?? await settings.DefaultCurrencyAsync(cancellationToken).ConfigureAwait(false);
        await sync.EnsureAsync(customerId, cancellationToken).ConfigureAwait(false);
        var ledger = await ledgerReader.LoadAsync(customerId, new ReceivableLedgerFilter(Currency: code), cancellationToken).ConfigureAwait(false);
        var opening = ledger.Movements.LastOrDefault(m => m.Date < start)?.Balance ?? 0m;
        List<LedgerMovementDto> movements = [.. ledger.Movements.Where(m => m.Date >= start && m.Date <= end)];
        var closing = movements.Count > 0 ? movements[^1].Balance : opening;
        var open = await OpenItemsAsync(customerId, code, today, cancellationToken).ConfigureAwait(false);
        var agingDto = await aging.AgingAsync(today, customerId, code, cancellationToken).ConfigureAwait(false);
        var status = await credit.StatusAsync(customerId, cancellationToken).ConfigureAwait(false);
        return new CustomerStatementDto(
            party.Tenant,
            party.Customer,
            code,
            new StatementPeriodDto(start, end),
            today,
            opening,
            movements,
            closing,
            open,
            ReceivablesMath.Round(open.Sum(i => i.OpenAmount)),
            ReceivablesMath.Round(open.Where(i => i.IsOverdue).Sum(i => i.OpenAmount)),
            agingDto,
            new StatementCreditDto(ReceivablesText.MoneyOrNull(status.Limit?.GrantedLimit), status.Exposure.TotalExposure, status.AvailableCredit));
    }

    private static StatementOpenItemDto ToDto(ReceivableOpenItem item, DateOnly today) => new(
        item.Id,
        item.DocumentType,
        item.DocumentNumber,
        item.IssueDate,
        item.DueDate,
        item.OriginalAmount,
        item.OpenAmount,
        item.DaysPastDue(today),
        item.DueDate < today,
        item.EffectiveStatus(today));

    private async Task<List<StatementOpenItemDto>> OpenItemsAsync(Guid customerId, string currency, DateOnly today, CancellationToken cancellationToken)
    {
        var items = await aging.OpenItemsAsync(customerId, cancellationToken).ConfigureAwait(false);
        return
        [
            .. items
                .Where(i => i.OpenAmount > 0m && string.Equals(i.Currency, currency, StringComparison.Ordinal))
                .OrderBy(i => i.DueDate)
                .ThenBy(i => i.DocumentNumber, StringComparer.Ordinal)
                .Select(i => ToDto(i, today)),
        ];
    }
}
