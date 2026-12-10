// <copyright file="GetRecurringContractMetricsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.RecurringContracts.Contracts;

/// <summary>
/// Handles <see cref="GetRecurringContractMetricsQuery"/>: the counts per state and the monthly and annual recurring revenue of
/// the active contracts, summed per currency (CHF, and EUR for every other currency).
/// </summary>
/// <param name="contracts">The contracts.</param>
/// <param name="lines">The contract lines.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
public sealed class GetRecurringContractMetricsQueryHandler(
    IRepository<RecurringContract> contracts,
    IRepository<RecurringContractLine> lines,
    ITenantCalendar calendar) : IRequestHandler<GetRecurringContractMetricsQuery, RecurringContractMetricsDto>
{
    private const int ExpiringDays = 30;
    private const int MonthsPerYear = 12;

    /// <inheritdoc/>
    public Task<RecurringContractMetricsDto> Handle(GetRecurringContractMetricsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<RecurringContractMetricsDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var limit = today.AddDays(ExpiringDays);
        var active = await contracts.ListAsync(c => c.Status == RecurringContractStatuses.Active, cancellationToken).ConfigureAwait(false);
        var activeIds = active.Select(c => c.Id).ToList();
        var lineRows = (await lines.ListAsync(l => activeIds.Contains(l.RecurringContractId), cancellationToken).ConfigureAwait(false))
            .ToLookup(l => l.RecurringContractId);
        var draft = await contracts.CountAsync(c => c.Status == RecurringContractStatuses.Draft, cancellationToken).ConfigureAwait(false);
        var suspended = await contracts.CountAsync(c => c.Status == RecurringContractStatuses.Suspended, cancellationToken).ConfigureAwait(false);

        var chf = 0m;
        var eur = 0m;
        foreach (var contract in active)
        {
            var monthly = ContractAmounts.Truncate(
                ContractAmounts.Subtotal(lineRows[contract.Id]) * ContractAmounts.MonthlyFactor(contract.BillingFrequency, contract.CustomIntervalDays),
                scale: 4);
            if (string.Equals(contract.Currency, "CHF", StringComparison.Ordinal))
            {
                chf += monthly;
            }
            else
            {
                eur += monthly;
            }
        }

        return new RecurringContractMetricsDto(
            active.Count,
            draft,
            suspended,
            active.Count(c => c.NextBillingDate <= today),
            active.Count(c => c.EndDate is { } end && end >= today && end <= limit),
            new ContractRevenueDto(ContractAmounts.Format4(chf), ContractAmounts.Format4(eur)),
            new ContractRevenueDto(ContractAmounts.Format4(chf * MonthsPerYear), ContractAmounts.Format4(eur * MonthsPerYear)));
    }
}
