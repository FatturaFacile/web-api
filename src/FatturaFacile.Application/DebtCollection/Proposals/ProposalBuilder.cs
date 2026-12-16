// <copyright file="ProposalBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.DebtCollection.Proposals;

/// <summary>
/// The automatic dunning proposal: scans the open items, finds the policy of each customer and the next level due from the days
/// overdue, the waiting time since the last notice and the deadline it granted, prices interest and fee to the cent, and leaves out (but
/// still lists, flagged) what must not be dunned: items in dispute, holds (exclusions and payment plans) and amounts under the threshold.
/// Interest already posted to the customer ledger by an earlier notice is deducted, so it is never charged twice (Laravel "ProposalService").
/// </summary>
/// <param name="loader">The loader of the data.</param>
/// <param name="policies">The policy resolver.</param>
/// <param name="rates">The interest rate resolver.</param>
public sealed class ProposalBuilder(ProposalDataLoader loader, PolicyResolver policies, InterestRateResolver rates)
{
    private const string BelowThreshold = "below_threshold";

    /// <summary>Prices the interest due on an open item up to a day, less what an earlier notice already posted.</summary>
    /// <param name="principal">The open amount.</param>
    /// <param name="dueDate">The due date.</param>
    /// <param name="asOf">The day the interest is calculated to.</param>
    /// <param name="policy">The policy.</param>
    /// <param name="periods">The rate periods of the jurisdiction.</param>
    /// <param name="alreadyPosted">The interest already posted.</param>
    /// <returns>The interest still to charge.</returns>
    public static PricedInterest PriceInterest(decimal principal, DateOnly dueDate, DateOnly asOf, DunningPolicy policy, IReadOnlyList<InterestRatePeriod> periods, decimal alreadyPosted)
    {
        ArgumentNullException.ThrowIfNull(policy);
        ArgumentNullException.ThrowIfNull(periods);
        var result = InterestCalculator.Calculate(InterestCalculator.Round2(principal), dueDate, asOf, policy.InterestBasis, periods, policy.ContractualRatePercent);
        var interest = result.Interest - alreadyPosted;
        return new PricedInterest(interest < 0m ? 0m : InterestCalculator.Round2(interest), result.Days, result.RatePercent);
    }

    /// <summary>Builds the proposal.</summary>
    /// <param name="filters">What narrows it.</param>
    /// <param name="asOf">The day it is built for.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The items and the groups.</returns>
    public Task<ProposalDto> BuildAsync(ProposalFilters filters, DateOnly asOf, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return BuildCoreAsync(filters, asOf, cancellationToken);
    }

    private static bool Keeps(ProposalFilters filters, ProposalItemDto row)
    {
        if (!string.IsNullOrEmpty(filters.Jurisdiction) && !string.Equals(row.Jurisdiction, filters.Jurisdiction, StringComparison.Ordinal))
        {
            return false;
        }

        if (filters.Level is { } level && row.ProposedLevel != level)
        {
            return false;
        }

        var hidden = string.Equals(row.Status, ProposalItemDto.Excluded, StringComparison.Ordinal) && !filters.IncludeExcluded;
        return !hidden
            && (string.IsNullOrEmpty(filters.Search) || (row.CustomerName + " " + row.DocumentNumber).Contains(filters.Search, StringComparison.OrdinalIgnoreCase));
    }

    private static DateOnly? WaitingUntil(DunningCase? current, DunningPolicyLevel next)
    {
        if (current?.LastNoticeOn is not { } last)
        {
            return null;
        }

        var until = last.AddDays(next.WaitDays);
        return current.DeadlineOn is { } deadline && deadline.AddDays(1) > until ? deadline.AddDays(1) : until;
    }

    private static string? ExclusionReason(ProposalData data, ReceivableOpenItem item)
    {
        var disputed = string.Equals(item.Status, ReceivableStatus.Disputed.ToWire(), StringComparison.Ordinal);
        return disputed ? "dispute" : data.Holds.FirstOrDefault(h => h.Covers(item.CustomerId, item.Id))?.Reason;
    }

    private async Task<ProposalDto> BuildCoreAsync(ProposalFilters filters, DateOnly asOf, CancellationToken cancellationToken)
    {
        var data = await loader.LoadAsync(filters, asOf, cancellationToken).ConfigureAwait(false);
        var cache = new Caches();
        var rows = new List<ProposalItemDto>();
        foreach (var item in data.Items)
        {
            if (!data.Contacts.TryGetValue(item.CustomerId, out var contact))
            {
                continue;
            }

            var row = await EvaluateAsync(data, cache, item, contact, cancellationToken).ConfigureAwait(false);
            if (row is not null && Keeps(filters, row))
            {
                rows.Add(row);
            }
        }

        return new ProposalDto { Items = rows, Groups = await GroupsAsync(data, cache, rows, cancellationToken).ConfigureAwait(false) };
    }

    private async Task<ProposalItemDto?> EvaluateAsync(ProposalData data, Caches cache, ReceivableOpenItem item, Contact contact, CancellationToken cancellationToken)
    {
        var jurisdiction = DebtJurisdictionResolver.Of(contact.Country, data.CompanyCountry);
        var policy = await cache.PolicyAsync(policies, jurisdiction, item.Currency, item.CustomerId, cancellationToken).ConfigureAwait(false);
        var daysOverdue = data.AsOf.DayNumber - item.DueDate.DayNumber;
        _ = data.Cases.TryGetValue(item.Id, out var current);
        var open = InterestCalculator.Round2(item.OpenAmount);
        var row = new ProposalItemDto
        {
            ReceivableItemId = item.Id,
            CaseId = current?.Id,
            CustomerId = item.CustomerId,
            CustomerName = CustomerNames.Of(contact),
            DocumentNumber = item.DocumentNumber ?? string.Empty,
            DueDate = item.DueDate,
            Currency = item.Currency,
            Jurisdiction = jurisdiction,
            OpenAmount = open,
            DaysOverdue = daysOverdue,
            CurrentLevel = current?.CurrentLevel,
            Status = ProposalItemDto.Waiting,
            Total = open,
            PolicyId = policy?.Policy.Id,
        };
        if (policy is null)
        {
            return null;
        }

        var next = policy.Levels.FirstOrDefault(l => l.Level > (current?.CurrentLevel ?? -1));
        var due = next is not null && daysOverdue >= next.MinDaysOverdue;
        if (!due && daysOverdue <= 0)
        {
            return null;
        }

        row = row with { ProposedLevel = next?.Level };
        var reason = ExclusionReason(data, item) ?? (item.OpenAmount < policy.Policy.MinOverdueAmount ? BelowThreshold : null);
        if (reason is not null)
        {
            return row with { Status = ProposalItemDto.Excluded, ExclusionReason = reason };
        }

        if (next is null || !due)
        {
            return null;
        }

        var waiting = WaitingUntil(current, next);
        return waiting is { } until && until > data.AsOf
            ? row with { WaitingUntil = until }
            : await ProposeAsync(data, cache, row, next, policy.Policy, item, cancellationToken).ConfigureAwait(false);
    }

    private async Task<ProposalItemDto> ProposeAsync(ProposalData data, Caches cache, ProposalItemDto row, DunningPolicyLevel next, DunningPolicy policy, ReceivableOpenItem item, CancellationToken cancellationToken)
    {
        var interest = 0m;
        var days = 0;
        var rate = 0m;
        if (next.ChargeInterest && row.DaysOverdue > 0)
        {
            var periods = await cache.PeriodsAsync(rates, row.Jurisdiction, cancellationToken).ConfigureAwait(false);
            var priced = PriceInterest(item.OpenAmount, item.DueDate, data.AsOf, policy, periods, data.Posted.GetValueOrDefault(item.Id));
            interest = priced.Interest;
            days = priced.Days;
            rate = priced.RatePercent;
        }

        return row with
        {
            Status = ProposalItemDto.Proposed,
            InterestAmount = interest,
            InterestDays = days,
            InterestRatePercent = rate,
            FeeAmount = InterestCalculator.Round2(next.FeeAmount),
            Total = InterestCalculator.Round2(row.OpenAmount + interest),
        };
    }

    private async Task<IReadOnlyList<ProposalGroupDto>> GroupsAsync(ProposalData data, Caches cache, List<ProposalItemDto> rows, CancellationToken cancellationToken)
    {
        var groups = new Dictionary<string, ProposalGroupDto>(StringComparer.Ordinal);
        foreach (var row in rows.Where(r => string.Equals(r.Status, ProposalItemDto.Proposed, StringComparison.Ordinal)))
        {
            var key = string.Create(CultureInfo.InvariantCulture, $"{row.CustomerId:D}:{row.Currency}:{row.ProposedLevel}");
            if (!groups.TryGetValue(key, out var group))
            {
                group = await NewGroupAsync(data, cache, row, key, cancellationToken).ConfigureAwait(false);
            }

            groups[key] = group with
            {
                ReceivableItemIds = [.. group.ReceivableItemIds, row.ReceivableItemId],
                Principal = InterestCalculator.Round2(group.Principal + row.OpenAmount),
                Interest = InterestCalculator.Round2(group.Interest + row.InterestAmount),
            };
        }

        return [.. groups.Values.Select(g => g with { Total = InterestCalculator.Round2(g.Principal + g.Interest + g.Fee) })];
    }

    private async Task<ProposalGroupDto> NewGroupAsync(ProposalData data, Caches cache, ProposalItemDto row, string key, CancellationToken cancellationToken)
    {
        var policy = await cache.PolicyAsync(policies, row.Jurisdiction, row.Currency, row.CustomerId, cancellationToken).ConfigureAwait(false);
        var level = policy?.Levels.FirstOrDefault(l => l.Level == row.ProposedLevel);
        var contact = data.Contacts[row.CustomerId];
        return new ProposalGroupDto
        {
            Key = key,
            CustomerId = row.CustomerId,
            CustomerName = row.CustomerName,
            Currency = row.Currency,
            Jurisdiction = row.Jurisdiction,
            Level = row.ProposedLevel ?? 0,
            Fee = InterestCalculator.Round2(level?.FeeAmount ?? 0m),
            NewDueDate = data.AsOf.AddDays(level?.DeadlineDays ?? 0),
            Channels = DunningChannels.Split(level?.Channels),
            HasPec = !string.IsNullOrWhiteSpace(contact.Pec),
            HasEmail = !string.IsNullOrWhiteSpace(contact.Email),
            HasPhone = !string.IsNullOrWhiteSpace(contact.Phone),
        };
    }

    private sealed class Caches
    {
        private readonly Dictionary<(string Jurisdiction, string Currency, Guid CustomerId), ResolvedPolicy?> _policies = [];
        [SuppressMessage("Style", "IDE0028:Simplify collection initialization", Justification = "The dictionary needs the ordinal comparer (MA0002).")]
        private readonly Dictionary<string, IReadOnlyList<InterestRatePeriod>> _periods = new(StringComparer.Ordinal);

        public async Task<ResolvedPolicy?> PolicyAsync(PolicyResolver resolver, string jurisdiction, string currency, Guid customerId, CancellationToken cancellationToken)
        {
            var key = (jurisdiction, currency, customerId);
            if (!_policies.TryGetValue(key, out var policy))
            {
                policy = await resolver.ResolveAsync(jurisdiction, currency, customerId, cancellationToken).ConfigureAwait(false);
                _policies[key] = policy;
            }

            return policy;
        }

        public async Task<IReadOnlyList<InterestRatePeriod>> PeriodsAsync(InterestRateResolver resolver, string jurisdiction, CancellationToken cancellationToken)
        {
            if (!_periods.TryGetValue(jurisdiction, out var periods))
            {
                periods = await resolver.PeriodsAsync(jurisdiction, cancellationToken).ConfigureAwait(false);
                _periods[jurisdiction] = periods;
            }

            return periods;
        }
    }
}
