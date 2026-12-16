// <copyright file="CreditExposureReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.CreditManagement.Insurance;
using FatturaFacile.Application.CreditManagement.Scoring;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.CreditManagement.Exposure;

/// <summary>
/// Reads the credit exposure and the ageing of the receivables (Laravel "ExposureService"). The exposure is the one of the
/// sales credit check, set against the credit limit in force (zero means no limit) and the insured limit: the covers granted under
/// the policies in force, or the insured limit of the credit limit when the customer has no cover. Amounts are added without
/// currency conversion.
/// </summary>
/// <param name="synchronizer">Keeps the open items aligned with the invoices.</param>
/// <param name="items">The reader of the open items.</param>
/// <param name="calculator">The credit exposure calculator of the sales credit check.</param>
/// <param name="limits">The credit limits.</param>
/// <param name="source">The customer reader.</param>
/// <param name="history">The stored scores.</param>
/// <param name="insurance">The credit insurance figures.</param>
/// <param name="settings">The settings of the company.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the one reader, injected.")]
public sealed class CreditExposureReader(
    ReceivableItemSynchronizer synchronizer,
    ReceivableAgingReader items,
    CreditExposureCalculator calculator,
    CreditLimitCatalog limits,
    CustomerScoringSource source,
    ScoreHistory history,
    CreditInsuranceLedger insurance,
    ReceivablesSettings settings)
{
    /// <summary>Reads the exposure of a customer on a day.</summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="today">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The exposure.</returns>
    public async Task<ExposureDto> ForCustomerAsync(Guid customerId, DateOnly today, CancellationToken cancellationToken)
    {
        var position = await calculator.CalculateAsync(customerId, today, excludeOrderId: null, synchronize: true, cancellationToken).ConfigureAwait(false);
        var limit = await limits.EffectiveAsync(customerId, today, cancellationToken).ConfigureAwait(false);
        var score = await history.LatestAsync(customerId, cancellationToken).ConfigureAwait(false);
        var names = await source.NamesAsync([customerId], cancellationToken).ConfigureAwait(false);
        var currency = limit?.Currency ?? await settings.DefaultCurrencyAsync(cancellationToken).ConfigureAwait(false);
        var covers = await insurance.InsuredLimitsAsync([customerId], today, cancellationToken).ConfigureAwait(false);
        return Build(customerId, names.GetValueOrDefault(customerId), currency, position, limit, score, covers.GetValueOrDefault(customerId));
    }

    /// <summary>Reads the exposure of every customer with open receivables, the highest first.</summary>
    /// <param name="today">The day.</param>
    /// <param name="overLimitOnly">Whether to keep only the customers above their limit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The exposures.</returns>
    public async Task<IReadOnlyList<ExposureDto>> ListAsync(DateOnly today, bool overLimitOnly, CancellationToken cancellationToken)
    {
        await synchronizer.SyncAsync(customerId: null, cancellationToken).ConfigureAwait(false);
        var customers = (await items.OpenItemsAsync(customerId: null, cancellationToken).ConfigureAwait(false)).Select(i => i.CustomerId).Distinct().ToList();
        var names = await source.NamesAsync(customers, cancellationToken).ConfigureAwait(false);
        var scores = await history.LatestByCustomerAsync(cancellationToken).ConfigureAwait(false);
        var fallback = await settings.DefaultCurrencyAsync(cancellationToken).ConfigureAwait(false);
        var covers = await insurance.InsuredLimitsAsync(customers, today, cancellationToken).ConfigureAwait(false);
        var rows = new List<ExposureDto>();
        foreach (var customerId in customers)
        {
            var position = await calculator.CalculateAsync(customerId, today, excludeOrderId: null, synchronize: false, cancellationToken).ConfigureAwait(false);
            var limit = await limits.EffectiveAsync(customerId, today, cancellationToken).ConfigureAwait(false);
            var row = Build(customerId, names.GetValueOrDefault(customerId), limit?.Currency ?? fallback, position, limit, scores.GetValueOrDefault(customerId), covers.GetValueOrDefault(customerId));
            if (!overLimitOnly || row.IsOverLimit)
            {
                rows.Add(row);
            }
        }

        return [.. rows.OrderByDescending(r => r.Exposure)];
    }

    /// <summary>Reads the ageing of the open receivables on a day.</summary>
    /// <param name="today">The day.</param>
    /// <param name="customerId">The customer to keep, or <see langword="null"/> for every customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ageing.</returns>
    public async Task<CreditAgingDto> AgingAsync(DateOnly today, Guid? customerId, CancellationToken cancellationToken)
    {
        await synchronizer.SyncAsync(customerId, cancellationToken).ConfigureAwait(false);
        var open = await items.OpenItemsAsync(customerId, cancellationToken).ConfigureAwait(false);
        var lines = open.Select(i => (i.CustomerId, Key: CreditAgingBuckets.KeyFor(CreditAgingBuckets.DaysOverdue(i.DueDate, today)), i.OpenAmount)).ToList();
        var names = await source.NamesAsync([.. lines.Select(l => l.CustomerId).Distinct()], cancellationToken).ConfigureAwait(false);
        var customers = lines
            .GroupBy(l => l.CustomerId)
            .Select(group => CustomerRow(group.Key, names.GetValueOrDefault(group.Key), group.Select(l => (l.Key, l.OpenAmount))))
            .OrderByDescending(c => c.Total)
            .ToList();
        return new CreditAgingDto
        {
            AsOf = today,
            Buckets = [.. CreditAgingBuckets.Keys.Select(key => Bucket(key, [.. lines.Where(l => string.Equals(l.Key, key, StringComparison.Ordinal))]))],
            Total = ReceivablesMath.Round(lines.Sum(l => l.OpenAmount)),
            Customers = customers,
        };
    }

    private static CreditAgingBucketDto Bucket(string key, List<(Guid CustomerId, string Key, decimal OpenAmount)> lines) =>
        new() { Key = key, Amount = ReceivablesMath.Round(lines.Sum(l => l.OpenAmount)), InvoicesCount = lines.Count };

    private static CreditAgingCustomerDto CustomerRow(Guid customerId, string? name, IEnumerable<(string Key, decimal OpenAmount)> lines)
    {
        var rows = lines.ToList();
        return new CreditAgingCustomerDto
        {
            CustomerId = customerId,
            CustomerName = name,
            Buckets = CreditAgingBuckets.Keys.ToDictionary(
                key => key,
                key => ReceivablesMath.Round(rows.Where(l => string.Equals(l.Key, key, StringComparison.Ordinal)).Sum(l => l.OpenAmount)),
                StringComparer.Ordinal),
            Total = ReceivablesMath.Round(rows.Sum(l => l.OpenAmount)),
        };
    }

    private static ExposureDto Build(Guid customerId, string? name, string currency, CreditExposure position, CreditLimit? limit, CreditScore? score, decimal covered)
    {
        var granted = limit?.GrantedLimit ?? 0m;
        var hasLimit = granted > 0m;
        var insured = covered > 0m ? covered : limit?.InsuredLimit ?? 0m;
        return new ExposureDto
        {
            CustomerId = customerId,
            CustomerName = name,
            Currency = currency,
            CreditLimit = granted,
            OpenInvoices = position.OpenInvoices,
            OverdueAmount = position.OverdueAmount,
            OverdueInvoicesCount = position.OverdueItems,
            MaxDaysOverdue = position.MaxDaysPastDue,
            UnbilledDeliveryNotes = position.UnbilledDeliveryNotes,
            OpenOrders = position.ConfirmedOrders,
            UnreconciledPayments = position.UnreconciledPayments,
            Exposure = position.TotalExposure,
            AvailableCredit = hasLimit ? ReceivablesMath.Round(granted - position.TotalExposure) : null,
            UtilisationPercent = hasLimit ? ReceivablesMath.Round(position.TotalExposure / granted * 100m) : null,
            IsOverLimit = hasLimit && position.TotalExposure > granted,
            InsuredLimit = insured,
            UninsuredExposure = Math.Max(0m, ReceivablesMath.Round(position.TotalExposure - insured)),
            Rating = score?.Rating,
            Score = score?.Score,
        };
    }
}
