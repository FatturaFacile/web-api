// <copyright file="RateSelector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Settings;

namespace FatturaFacile.Application.Currencies.Rates;

/// <summary>
/// Picks the rate that applies on a day: the pair itself, its inverse or the cross through the euro, the freshest of them within
/// five days (the whole month for the monthly tax rate). A contract rate is used whatever its age.
/// </summary>
/// <param name="rates">The rates.</param>
public sealed class RateSelector(IRepository<ExchangeRate> rates)
{
    /// <summary>The days an older rate stays usable.</summary>
    public const int WindowDays = 5;

    private const string Pivot = "EUR";

    private const int Precision = 10;

    /// <summary>Selects the rate.</summary>
    /// <param name="from">The source currency, upper case.</param>
    /// <param name="to">The target currency, upper case.</param>
    /// <param name="date">The day.</param>
    /// <param name="rateType">The kind.</param>
    /// <param name="contractReference">The contract, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rate.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">No rate applies.</exception>
    public async Task<ResolvedRateDto> SelectAsync(string from, string to, DateOnly date, string rateType, string? contractReference, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(from);
        ArgumentException.ThrowIfNullOrWhiteSpace(to);
        ArgumentException.ThrowIfNullOrWhiteSpace(rateType);
        if (string.Equals(from, to, StringComparison.Ordinal))
        {
            return new ResolvedRateDto(from, to, RateFormat.Text(1m), rateType, "manual", date, date, IsDerived: false, IsContract: false, IsFallbackDate: false, RateId: null);
        }

        if (Is(rateType, ExchangeRateTypes.Contract) || contractReference is not null)
        {
            var contract = await ContractAsync(from, to, date, contractReference, cancellationToken).ConfigureAwait(false);
            if (contract is not null)
            {
                return contract;
            }

            if (Is(rateType, ExchangeRateTypes.Contract))
            {
                throw CurrencyRateErrors.Missing(from, to, date);
            }

            rateType = ExchangeRateTypes.Mid;
        }

        var start = Is(rateType, ExchangeRateTypes.VatEstvMonthly) ? new DateOnly(date.Year, date.Month, 1) : date.AddDays(-WindowDays);
        var window = await rates.ListAsync(r => r.EffectiveDate >= start && r.EffectiveDate <= date, cancellationToken).ConfigureAwait(false);
        var table = window.Where(r => r.SupersededBy is null && Is(r.RateType, rateType)).ToList();

        // At equal days the order direct, inverse, cross is kept.
        var best = new[] { Direct(table, from, to), Inverse(table, from, to), ViaPivot(table, from, to) }
            .OfType<Candidate>()
            .OrderByDescending(c => c.ValidOn)
            .FirstOrDefault() ?? throw CurrencyRateErrors.Missing(from, to, date);
        return Resolve(from, to, date, best, isContract: false);
    }

    private static bool Is(string left, string right) => string.Equals(left, right, StringComparison.Ordinal);

    private static bool IsContractOf(ExchangeRate rate, string? reference) =>
        rate.SupersededBy is null && Is(rate.RateType, ExchangeRateTypes.Contract) && (reference is null || string.Equals(rate.ContractReference, reference, StringComparison.Ordinal));

    private static ResolvedRateDto Resolve(string from, string to, DateOnly date, Candidate c, bool isContract) =>
        new(from, to, RateFormat.Text(c.Rate), c.RateType, c.Source, c.ValidOn, date, c.IsDerived, isContract, c.ValidOn != date, c.RateId);

    private static ExchangeRate? Latest(IEnumerable<ExchangeRate> table, string source, string target) =>
        table.Where(r => Is(r.Source, source) && Is(r.Target, target)).OrderByDescending(r => r.EffectiveDate).ThenByDescending(r => r.CreatedAt).ThenByDescending(r => r.Version).FirstOrDefault();

    private static Candidate? Direct(IEnumerable<ExchangeRate> table, string from, string to) =>
        Latest(table, from, to) is { } rate ? new Candidate(rate.Rate, rate.RateType, rate.RateSource, rate.EffectiveDate, rate.IsDerived, rate.Id) : null;

    private static Candidate? Inverse(IEnumerable<ExchangeRate> table, string from, string to) =>
        Latest(table, source: to, target: from) is { } rate
            ? new Candidate(Math.Round(1m / rate.Rate, Precision, MidpointRounding.AwayFromZero), rate.RateType, rate.RateSource, rate.EffectiveDate, IsDerived: true, rate.Id)
            : null;

    /// <summary>The cross through the pivot; both legs must be of the same day.</summary>
    /// <param name="table">The rates of the window.</param>
    /// <param name="from">The source currency.</param>
    /// <param name="to">The target currency.</param>
    /// <returns>The cross, when both legs exist.</returns>
    private static Candidate? ViaPivot(IReadOnlyList<ExchangeRate> table, string from, string to)
    {
        if (Is(from, Pivot) || Is(to, Pivot))
        {
            return null;
        }

        foreach (var day in table.GroupBy(r => r.EffectiveDate).OrderByDescending(g => g.Key))
        {
            var first = Direct(day, from, Pivot) ?? Inverse(day, from, Pivot);
            var second = Direct(day, to, Pivot) ?? Inverse(day, to, Pivot);
            if (first is not null && second is not null)
            {
                var source = Is(first.Source, second.Source) ? first.Source : "manual";
                return new Candidate(Math.Round(first.Rate / second.Rate, Precision, MidpointRounding.AwayFromZero), first.RateType, source, day.Key, IsDerived: true, RateId: null);
            }
        }

        return null;
    }

    private async Task<ResolvedRateDto?> ContractAsync(string from, string to, DateOnly date, string? reference, CancellationToken cancellationToken)
    {
        var stored = await rates.ListAsync(r => r.EffectiveDate <= date, cancellationToken).ConfigureAwait(false);
        var table = stored
            .Where(r => IsContractOf(r, reference))
            .ToList();
        var found = Direct(table, from, to) ?? Inverse(table, from, to);
        return found is null ? null : Resolve(from, to, date, found, isContract: true);
    }

    private sealed record Candidate(decimal Rate, string RateType, string Source, DateOnly ValidOn, bool IsDerived, Guid? RateId);
}
