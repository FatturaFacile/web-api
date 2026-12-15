// <copyright file="ComputeFxExposureCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Settings;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.FxRisk;

/// <summary>
/// Handles <see cref="ComputeFxExposureCommand"/> (Laravel "ForeignExchangeRiskService::computeCurrencyExposure"): one position per foreign
/// currency of the active bank accounts and unpaid invoices that has a published rate; a currency without one is left out.
/// </summary>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="invoices">The customer invoices.</param>
/// <param name="lines">The payments.</param>
/// <param name="rates">The exchange rates.</param>
/// <param name="positions">The positions.</param>
/// <param name="accountingCurrency">The accounting currency.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ComputeFxExposureCommandHandler(
    IRepository<BankAccount> bankAccounts,
    IRepository<Invoice> invoices,
    IRepository<PaymentLine> lines,
    IRepository<ExchangeRate> rates,
    IRepository<FxPosition> positions,
    AccountingCurrency accountingCurrency,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ComputeFxExposureCommand, IReadOnlyDictionary<string, FxPositionDto>>
{
    private const int VolatilityWindow = 30;
    private const string CustomerRecipient = "customer";

    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, FxPositionDto>> Handle(ComputeFxExposureCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static FxPositionDto Present(FxPosition p) => new(
        p.Id, p.CompanyId, p.Currency, p.AsOfDate, p.BaseCurrency, p.TotalCashHoldings, p.OpenArExposure, p.OpenApExposure, p.NetExposure, p.LatestSpotRate, p.Var95Daily);

    private async Task<IReadOnlyDictionary<string, FxPositionDto>> HandleCoreAsync(ComputeFxExposureCommand command, CancellationToken cancellationToken)
    {
        var date = IsoDate.TryParse(command.AsOfDate, out var asked) ? asked : await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        Guid? company = Guid.TryParse(command.CompanyId, out var parsed) ? parsed : null;
        var baseCurrency = await accountingCurrency.CodeAsync(cancellationToken).ConfigureAwait(false);
        var accounts = await bankAccounts.ListAsync(a => a.IsActive && a.Currency != baseCurrency, cancellationToken).ConfigureAwait(false);
        var unpaid = await invoices.ListAsync(i => i.PaymentStatus != InvoiceStatuses.Paid && i.Currency != baseCurrency, cancellationToken).ConfigureAwait(false);
        var pending = await lines.ListAsync(
            l => (l.Status == PaymentLineStatuses.Pending || l.Status == PaymentBatchStatuses.Approved) && l.Currency != baseCurrency,
            cancellationToken).ConfigureAwait(false);
        var existing = (await positions.ListAsync(p => p.AsOfDate == date, cancellationToken).ConfigureAwait(false))
            .ToDictionary(p => p.Currency, StringComparer.Ordinal);
        var result = new SortedDictionary<string, FxPositionDto>(StringComparer.Ordinal);
        foreach (var currency in accounts.Select(a => a.Currency).Concat(unpaid.Select(i => i.Currency)).Distinct(StringComparer.Ordinal))
        {
            var history = (await rates.ListAsync(r => r.Source == baseCurrency && r.Target == currency && r.EffectiveDate <= date, cancellationToken).ConfigureAwait(false)).Where(r => r.IsReferenceRate)
                .OrderByDescending(r => r.EffectiveDate)
                .Take(VolatilityWindow + 1)
                .Select(r => r.Rate)
                .ToList();
            if (history.Count == 0)
            {
                continue;
            }

            var cash = accounts.Where(a => string.Equals(a.Currency, currency, StringComparison.Ordinal)).Sum(a => a.CurrentBalance);
            var receivable = unpaid
                .Where(i => string.Equals(i.Currency, currency, StringComparison.Ordinal)
                    && string.Equals(i.Status, InvoiceStatuses.Posted, StringComparison.Ordinal)
                    && !i.IsProforma
                    && !i.IsCreditNote)
                .Sum(i => i.TotalGross - i.TotalPaid);
            var payable = pending
                .Where(l => string.Equals(l.Currency, currency, StringComparison.Ordinal) && !string.Equals(l.RecipientType, CustomerRecipient, StringComparison.Ordinal))
                .Sum(l => l.Amount);
            var isNew = !existing.TryGetValue(currency, out var position);
            position ??= new FxPosition(currency, date, baseCurrency);
            position.Measure(company, cash, receivable, payable, history[0], ValueAtRisk.At95(cash + receivable - payable, history));
            if (isNew)
            {
                await positions.AddAsync(position, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                positions.Update(position);
            }

            result[currency] = Present(position);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return result;
    }
}
