// <copyright file="CalculateWorkingCapitalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Treasury.Kpis;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Liquidity;

/// <summary>
/// Handles <see cref="CalculateWorkingCapitalCommand"/> (Laravel "LiquidityManagementService::calculateWorkingCapital"): the figures come from
/// the treasury KPIs of the last 365 days. The inventory is not derived (zero), so the quick ratio equals the current ratio, the cash and the
/// receivables over the payables, and a ratio without payables is zero.
/// </summary>
/// <param name="sender">The sender of the KPI query.</param>
/// <param name="metrics">The stored metrics.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CalculateWorkingCapitalCommandHandler(ISender sender, IRepository<WorkingCapitalMetric> metrics, ITenantCalendar calendar, IUnitOfWork unitOfWork)
    : IRequestHandler<CalculateWorkingCapitalCommand, WorkingCapitalDto>
{
    private const int KpiPeriodDays = 365;

    /// <inheritdoc/>
    public Task<WorkingCapitalDto> Handle(CalculateWorkingCapitalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal Round(decimal value, int places) => Math.Round(value, places, MidpointRounding.AwayFromZero);

    private static WorkingCapitalDto Present(WorkingCapitalMetric metric) =>
        new(
            metric.Id,
            metric.CompanyId,
            metric.MetricDate,
            metric.AccountsReceivableTotal,
            metric.AccountsPayableTotal,
            metric.InventoryValuationTotal,
            metric.Trailing12MRevenue,
            metric.Trailing12MCogs,
            metric.DsoDays,
            metric.DpoDays,
            metric.DioDays,
            metric.CashConversionCycleDays,
            metric.CurrentRatio,
            metric.QuickRatio,
            metric.CreatedAt,
            metric.UpdatedAt);

    private async Task<WorkingCapitalDto> HandleCoreAsync(CalculateWorkingCapitalCommand command, CancellationToken cancellationToken)
    {
        var date = string.IsNullOrEmpty(command.MetricDate)
            ? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false)
            : DateOnly.ParseExact(command.MetricDate, CalculateWorkingCapitalCommandValidator.DateFormat, CultureInfo.InvariantCulture);
        var kpis = await sender.Send(
            new GetTreasuryKpisQuery(date.ToString(CalculateWorkingCapitalCommandValidator.DateFormat, CultureInfo.InvariantCulture), KpiPeriodDays.ToString(CultureInfo.InvariantCulture), Currency: null),
            cancellationToken).ConfigureAwait(false);
        var ratio = kpis.OpenPayables > 0m ? Round((kpis.Cash + kpis.OpenReceivables) / kpis.OpenPayables, 3) : 0m;
        var stored = (await metrics.ListAsync(m => m.MetricDate == date, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var metric = stored ?? new WorkingCapitalMetric(date);
        metric.Recalculate(
            Guid.TryParse(command.CompanyId, out var companyId) ? companyId : null,
            kpis.OpenReceivables,
            kpis.OpenPayables,
            kpis.Sales,
            kpis.Purchases,
            Round(kpis.DsoDays ?? 0m, 2),
            Round(kpis.DpoDays ?? 0m, 2),
            Round(kpis.CashConversionCycleDays ?? 0m, 2),
            ratio);
        if (stored is null)
        {
            await metrics.AddAsync(metric, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            metrics.Update(metric);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Present(metric);
    }
}
