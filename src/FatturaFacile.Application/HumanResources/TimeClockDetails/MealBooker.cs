// <copyright file="MealBooker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.TimeClockDetails;

/// <summary>Books meals: once per user, local day and kind of meal. A meal is not a time event and changes no working period.</summary>
/// <param name="meals">The meal bookings.</param>
public sealed class MealBooker(IRepository<MealBooking> meals)
{
    private readonly Dictionary<(Guid User, DateOnly Day, string Type), MealBooking> _booked = [];

    /// <summary>Books a meal, or returns the booking that already exists.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="occurredAt">The instant, in UTC.</param>
    /// <param name="mealType">The kind of meal.</param>
    /// <param name="source">The source.</param>
    /// <param name="note">The note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The booking.</returns>
    public Task<MealBooking> BookAsync(Guid userId, DateTime occurredAt, string mealType, string source, string? note, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(mealType);
        return BookCoreAsync(userId, occurredAt, mealType, source, note, cancellationToken);
    }

    private async Task<MealBooking> BookCoreAsync(Guid userId, DateTime occurredAt, string mealType, string source, string? note, CancellationToken cancellationToken)
    {
        var day = TimeClock.LocalDay(occurredAt);
        var key = (userId, day, mealType);
        if (_booked.TryGetValue(key, out var known))
        {
            return known;
        }

        var existing = (await meals.ListAsync(x => x.UserId == userId && x.MealDate == day && x.MealType == mealType, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (existing is null)
        {
            existing = new MealBooking { UserId = userId, MealDate = day, MealType = mealType, OccurredAt = occurredAt, Source = source, Note = note };
            await meals.AddAsync(existing, cancellationToken).ConfigureAwait(false);
        }

        _booked[key] = existing;
        return existing;
    }
}
