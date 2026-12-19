// <copyright file="TravelListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Travel;

namespace FatturaFacile.Application.Travel;

/// <summary>The grid columns of the travel expense listings.</summary>
public static class TravelListing
{
    /// <summary>Gets the per-diem rate columns.</summary>
    public static GridColumnMap<TravelPerDiemRate> PerDiemRates { get; } = new GridColumnMap<TravelPerDiemRate>()
        .Add("id", x => x.Id)
        .Add("jurisdiction", x => x.Jurisdiction)
        .Add("year", x => x.Year)
        .Add("scope", x => x.Scope)
        .Add("country", x => x.Country)
        .Add("currency", x => x.Currency);

    /// <summary>Gets the mileage rate columns.</summary>
    public static GridColumnMap<TravelMileageRate> MileageRates { get; } = new GridColumnMap<TravelMileageRate>()
        .Add("id", x => x.Id)
        .Add("jurisdiction", x => x.Jurisdiction)
        .Add("year", x => x.Year)
        .Add("vehicle_type", x => x.VehicleType)
        .Add("currency", x => x.Currency);

    /// <summary>Gets the trip columns.</summary>
    public static GridColumnMap<TravelTrip> Trips { get; } = new GridColumnMap<TravelTrip>()
        .Add("id", x => x.Id)
        .Add("number", x => x.Number)
        .Add("user_id", x => x.UserId)
        .Add("destination_city", x => x.DestinationCity)
        .Add("destination_country", x => x.DestinationCountry)
        .Add("start_date", x => x.StartDate)
        .Add("end_date", x => x.EndDate)
        .Add("status", x => x.Status);
}
