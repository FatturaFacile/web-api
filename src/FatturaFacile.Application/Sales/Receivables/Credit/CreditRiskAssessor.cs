// <copyright file="CreditRiskAssessor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Composite credit risk of a customer (Laravel "CreditRiskService"): a score from 0 (safe) to 100 (critical) made of six
/// factors, scored by <see cref="CreditRiskCalculator"/> from the credit status and the payment lateness of the last twelve months.
/// </summary>
/// <param name="statusReader">The credit status reader.</param>
/// <param name="items">The receivable open item repository.</param>
public sealed class CreditRiskAssessor(CreditStatusReader statusReader, IRepository<ReceivableOpenItem> items)
{
    /// <summary>
    /// Assesses the credit risk of a customer, which must exist.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The risk score, rating and factors.</returns>
    public async Task<CreditRiskDto> AssessAsync(Guid customerId, CancellationToken cancellationToken)
    {
        var status = await statusReader.StatusAsync(customerId, cancellationToken).ConfigureAwait(false);
        var lateness = await AverageDaysLateAsync(customerId, status.AsOf, cancellationToken).ConfigureAwait(false);
        var exposure = new CreditExposure(
            status.Exposure.OpenInvoices,
            status.Exposure.UnbilledDeliveryNotes,
            status.Exposure.ConfirmedOrders,
            status.Exposure.UnreconciledPayments,
            status.Exposure.TotalExposure,
            status.Exposure.OverdueAmount,
            status.Exposure.OverdueItems,
            status.Exposure.MaxDaysPastDue);
        decimal? utilization = status.UtilizationPercent is { } text ? decimal.Parse(text, NumberStyles.Number, CultureInfo.InvariantCulture) : null;
        var inputs = CreditRiskCalculator.BuildInputs(exposure, utilization, lateness, status.UninsuredExposure, status.IsBlocked);
        var score = CreditRiskCalculator.Assess(inputs);
        return new CreditRiskDto(
            customerId,
            score.Score,
            score.Rating.ToWire(),
            [.. score.Factors.Select(factor => new RiskFactorDto(factor.Key, factor.Value, factor.Points))],
            score.Blocked);
    }

    private async Task<decimal> AverageDaysLateAsync(Guid customerId, DateOnly today, CancellationToken cancellationToken)
    {
        var paid = ReceivableStatus.Paid.ToWire();
        var since = today.AddYears(-1);
        var rows = await items.ListAsync(i => i.CustomerId == customerId && i.Status == paid && i.ValueDate != null && i.ValueDate >= since, cancellationToken).ConfigureAwait(false);
        if (rows.Count == 0)
        {
            return 0m;
        }

        var days = rows.Sum(item => item.ValueDate!.Value > item.DueDate ? item.ValueDate.Value.DayNumber - item.DueDate.DayNumber : 0);
        return (decimal)days / rows.Count;
    }
}
