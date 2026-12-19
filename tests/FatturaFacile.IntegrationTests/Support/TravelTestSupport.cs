// <copyright file="TravelTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Travel;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Helpers of the travel expense HTTP tests.</summary>
public static class TravelTestSupport
{
    /// <summary>The route of the trips.</summary>
    public const string Trips = "/api/v1/travel/trips";

    /// <summary>The route of the mileage rates.</summary>
    public const string MileageRates = "/api/v1/travel/rates/mileage";

    /// <summary>Builds the body of a trip request.</summary>
    /// <param name="purpose">The purpose.</param>
    /// <param name="start">The first day.</param>
    /// <param name="end">The last day.</param>
    /// <param name="jurisdiction">The jurisdiction of the rates.</param>
    /// <param name="budget">The estimated budget.</param>
    /// <param name="advance">The advance.</param>
    /// <param name="userId">The employee.</param>
    /// <returns>The body.</returns>
    public static object TripBody(string purpose, string start, string end, string jurisdiction = "IT", decimal? budget = null, decimal? advance = null, Guid? userId = null) => new
    {
        purpose,
        destination_city = "Milan",
        destination_country = "IT",
        start_date = start,
        end_date = end,
        rate_jurisdiction = jurisdiction,
        estimated_budget = budget,
        advance_amount = advance,
        user_id = userId,
    };

    /// <summary>Changes the status of a trip directly in the database.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="id">The trip.</param>
    /// <param name="status">The new status.</param>
    /// <returns>A task.</returns>
    public static Task SetTripStatusAsync(this ApiFactory factory, string id, string status)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var trip = await db.Set<TravelTrip>().IgnoreQueryFilters().FirstAsync(x => x.Id == Guid.Parse(id));
            trip.Status = status;
            return await db.SaveChangesAsync();
        });
    }

    /// <summary>Changes the advance of a trip directly in the database.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="id">The trip.</param>
    /// <param name="advance">The new advance.</param>
    /// <returns>A task.</returns>
    public static Task SetTripAdvanceAsync(this ApiFactory factory, string id, decimal advance)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var trip = await db.Set<TravelTrip>().IgnoreQueryFilters().FirstAsync(x => x.Id == Guid.Parse(id));
            trip.AdvanceAmount = advance;
            return await db.SaveChangesAsync();
        });
    }

    /// <summary>Reads the identifier of a user.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="email">The e-mail of the user.</param>
    /// <returns>The identifier.</returns>
    public static Task<Guid> TravelUserIdAsync(this ApiFactory factory, string email)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db => (await db.Users.FirstAsync(x => x.Email == email)).Id);
    }

    /// <summary>Counts the rows of a travel table, deleted ones included.</summary>
    /// <typeparam name="T">The entity.</typeparam>
    /// <param name="factory">The API factory.</param>
    /// <param name="tripId">The trip.</param>
    /// <param name="deleted">True to count the deleted rows, false to count the live ones.</param>
    /// <returns>The count.</returns>
    public static Task<int> CountTripRowsAsync<T>(this ApiFactory factory, string tripId, bool deleted)
        where T : class, FatturaFacile.Domain.Primitives.IEntity, FatturaFacile.Domain.Primitives.ISoftDeletable
    {
        ArgumentNullException.ThrowIfNull(factory);
        var id = Guid.Parse(tripId);
        return factory.InGlobalScopeAsync(async db =>
        {
            var rows = await db.Set<T>().IgnoreQueryFilters().ToListAsync();
            return rows.Count(r => r.IsDeleted == deleted && TripOf(r) == id);
        });
    }

    private static Guid TripOf(object row) => row switch
    {
        TravelLeg leg => leg.TripId,
        TravelMileageClaim claim => claim.TripId,
        TravelTripExpense link => link.TripId,
        TravelPerDiemDay day => day.TripId,
        _ => Guid.Empty,
    };
}
