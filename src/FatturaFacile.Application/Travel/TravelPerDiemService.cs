// <copyright file="TravelPerDiemService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;

namespace FatturaFacile.Application.Travel;

/// <summary>
/// Calculates the per-diem days of a trip from the rate table of the company. Calculating again replaces the days; the meals and
/// lodging provided by the employer are kept per day unless the caller sends them. The caller saves the unit of work.
/// </summary>
/// <param name="days">The per-diem days.</param>
/// <param name="rates">The per-diem rates.</param>
public sealed class TravelPerDiemService(IRepository<TravelPerDiemDay> days, IRepository<TravelPerDiemRate> rates)
{
    /// <summary>The scope of the allowance: domestic when the destination is the country of the jurisdiction.</summary>
    /// <param name="trip">The trip.</param>
    /// <returns>The scope.</returns>
    public static string ScopeOf(TravelTrip trip)
    {
        ArgumentNullException.ThrowIfNull(trip);
        return string.Equals(trip.DestinationCountry, trip.RateJurisdiction, StringComparison.OrdinalIgnoreCase) ? TravelRateScopes.Domestic : TravelRateScopes.Abroad;
    }

    /// <summary>
    /// Finds the rate of a day: the table of the latest year not after the day, the destination country over the generic row of
    /// the scope.
    /// </summary>
    /// <param name="trip">The trip.</param>
    /// <param name="year">The year of the day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rate, or null when the company has no matching row.</returns>
    public Task<TravelPerDiemRate?> FindRateAsync(TravelTrip trip, int year, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(trip);
        return FindRateCoreAsync(trip, year, cancellationToken);
    }

    /// <summary>Lists the stored days of a trip in calendar order.</summary>
    /// <param name="tripId">The trip.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The days.</returns>
    public async Task<IReadOnlyList<TravelPerDiemDay>> ListAsync(Guid tripId, CancellationToken cancellationToken) =>
        [.. (await days.ListAsync(d => d.TripId == tripId, cancellationToken).ConfigureAwait(false)).OrderBy(d => d.Day)];

    /// <summary>Removes the calculated days of a trip.</summary>
    /// <param name="tripId">The trip.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task ClearAsync(Guid tripId, CancellationToken cancellationToken)
    {
        foreach (var day in await days.ListAsync(d => d.TripId == tripId, cancellationToken).ConfigureAwait(false))
        {
            days.Remove(day);
        }
    }

    /// <summary>Calculates the days of a trip again, replacing the stored ones.</summary>
    /// <param name="trip">The trip, which must be a draft, approved or completed one.</param>
    /// <param name="providedByDay">The meals and lodging provided by day; null keeps the stored ones.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new days in calendar order.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">A rule of the calculation is broken.</exception>
    public Task<IReadOnlyList<TravelPerDiemDay>> CalculateAsync(TravelTrip trip, IReadOnlyDictionary<DateOnly, TravelProvidedMeals>? providedByDay, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(trip);
        return CalculateCoreAsync(trip, providedByDay, cancellationToken);
    }

    private static TravelProvidedMeals ProvidedOn(DateOnly date, IReadOnlyDictionary<DateOnly, TravelProvidedMeals>? providedByDay, IReadOnlyList<TravelPerDiemDay> stored)
    {
        if (providedByDay is not null)
        {
            return providedByDay.TryGetValue(date, out var sent) ? sent : TravelProvidedMeals.None;
        }

        var old = stored.FirstOrDefault(d => d.Day == date);
        return old is null ? TravelProvidedMeals.None : new TravelProvidedMeals(old.BreakfastProvided, old.LunchProvided, old.DinnerProvided, old.LodgingProvided);
    }

    private async Task<TravelPerDiemRate?> FindRateCoreAsync(TravelTrip trip, int year, CancellationToken cancellationToken)
    {
        var scope = ScopeOf(trip);
        var country = trip.DestinationCountry;
        var table = await rates.ListAsync(r => r.Jurisdiction == trip.RateJurisdiction && r.Scope == scope && r.Year <= year, cancellationToken).ConfigureAwait(false);
        var candidates = table.Where(r => r.Country is null || string.Equals(r.Country, country, StringComparison.Ordinal)).ToList();
        if (candidates.Count == 0)
        {
            return null;
        }

        var best = candidates.Max(r => r.Year);
        var ofYear = candidates.Where(r => r.Year == best).ToList();
        return ofYear.Find(r => string.Equals(r.Country, country, StringComparison.Ordinal)) ?? ofYear.Find(r => r.Country is null);
    }

    private async Task<IReadOnlyList<TravelPerDiemDay>> CalculateCoreAsync(TravelTrip trip, IReadOnlyDictionary<DateOnly, TravelProvidedMeals>? providedByDay, CancellationToken cancellationToken)
    {
        if (!TravelTripStatuses.IsWorking(trip.Status))
        {
            throw TravelErrors.TripNotEditable();
        }

        var hoursPerDay = TravelPerDiemCalculator.HoursPerDay(trip.StartDate, trip.EndDate, trip.DepartureTime, trip.ReturnTime);
        if (providedByDay?.Keys.Any(d => hoursPerDay.All(h => h.Key != d)) == true)
        {
            throw TravelErrors.PerDiemDayOutsideTrip();
        }

        var stored = await days.ListAsync(d => d.TripId == trip.Id, cancellationToken).ConfigureAwait(false);
        var calculated = new List<TravelPerDiemDay>(hoursPerDay.Count);
        foreach (var (date, hours) in hoursPerDay)
        {
            var rate = await FindRateAsync(trip, date.Year, cancellationToken).ConfigureAwait(false)
                ?? throw TravelErrors.PerDiemRateMissing(trip.RateJurisdiction, date.Year);
            if (!string.Equals(rate.Currency, trip.Currency, StringComparison.Ordinal))
            {
                throw TravelErrors.PerDiemCurrencyMismatch(rate.Currency, trip.Currency);
            }

            var provided = ProvidedOn(date, providedByDay, stored);
            var line = TravelPerDiemCalculator.CalculateDay(rate, hours, provided);
            calculated.Add(new TravelPerDiemDay
            {
                TripId = trip.Id,
                RateId = rate.Id,
                Day = date,
                HoursAway = line.HoursAway,
                DayFactor = line.DayFactor,
                BreakfastProvided = provided.Breakfast,
                LunchProvided = provided.Lunch,
                DinnerProvided = provided.Dinner,
                LodgingProvided = provided.Lodging,
                Currency = rate.Currency,
                GrossAmount = line.GrossAmount,
                DeductionAmount = line.DeductionAmount,
                Amount = line.Amount,
                TaxFreeAmount = line.TaxFreeAmount,
                TaxableAmount = line.TaxableAmount,
            });
        }

        foreach (var old in stored)
        {
            days.Remove(old);
        }

        foreach (var day in calculated)
        {
            await days.AddAsync(day, cancellationToken).ConfigureAwait(false);
        }

        return calculated;
    }
}
