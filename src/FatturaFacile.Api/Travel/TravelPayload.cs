// <copyright file="TravelPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Travel;
using FluentValidation;

namespace FatturaFacile.Api.Travel;

/// <summary>Reads the bodies of the travel expense endpoints.</summary>
public static class TravelPayload
{
    /// <summary>Reads the body of <see cref="SavePerDiemRateCommand"/>.</summary>
    /// <param name="id">The rate to replace, or null to create one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SavePerDiemRateCommand> PerDiemRateAsync(Guid? id, JsonElement body, IValidator<SavePerDiemRateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SavePerDiemRateCommand
        {
            Id = id,
            Jurisdiction = reader.ReadString(body, "jurisdiction").Value,
            Year = reader.ReadInt(body, "year").Value,
            Scope = reader.ReadString(body, "scope").Value,
            Country = reader.ReadString(body, "country").Value,
            Currency = reader.ReadString(body, "currency").Value,
            DailyAmount = reader.ReadDecimal(body, "daily_amount").Value,
            TaxFreeDailyAmount = reader.ReadDecimal(body, "tax_free_daily_amount").Value,
            LodgingDeductionPercent = reader.ReadDecimal(body, "lodging_deduction_percent").Value,
            BreakfastDeductionPercent = reader.ReadDecimal(body, "breakfast_deduction_percent").Value,
            MealDeductionPercent = reader.ReadDecimal(body, "meal_deduction_percent").Value,
            DeductEachMeal = reader.ReadBoolean(body, "deduct_each_meal").Value,
            HalfDayMinHours = reader.ReadInt(body, "half_day_min_hours").Value,
            FullDayMinHours = reader.ReadInt(body, "full_day_min_hours").Value,
            Notes = reader.ReadString(body, "notes").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveMileageRateCommand"/>.</summary>
    /// <param name="id">The rate to replace, or null to create one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveMileageRateCommand> MileageRateAsync(Guid? id, JsonElement body, IValidator<SaveMileageRateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveMileageRateCommand
        {
            Id = id,
            Jurisdiction = reader.ReadString(body, "jurisdiction").Value,
            Year = reader.ReadInt(body, "year").Value,
            VehicleType = reader.ReadString(body, "vehicle_type").Value,
            Currency = reader.ReadString(body, "currency").Value,
            RatePerKm = reader.ReadDecimal(body, "rate_per_km").Value,
            Notes = reader.ReadString(body, "notes").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SeedTravelRatesCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SeedTravelRatesCommand> SeedAsync(JsonElement body, IValidator<SeedTravelRatesCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SeedTravelRatesCommand
        {
            Jurisdiction = reader.ReadString(body, "jurisdiction").Value,
            Year = reader.ReadInt(body, "year").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateTripCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateTripCommand> TripAsync(JsonElement body, IValidator<CreateTripCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateTripCommand
        {
            UserId = reader.ReadGuid(body, "user_id").Value,
            Purpose = reader.ReadString(body, "purpose").Value,
            DestinationCity = reader.ReadString(body, "destination_city").Value,
            DestinationCountry = reader.ReadString(body, "destination_country").Value,
            StartDate = reader.ReadDateOnly(body, "start_date").Value,
            EndDate = reader.ReadDateOnly(body, "end_date").Value,
            DepartureTime = reader.ReadString(body, "departure_time").Value,
            ReturnTime = reader.ReadString(body, "return_time").Value,
            Currency = reader.ReadString(body, "currency").Value,
            RateJurisdiction = reader.ReadString(body, "rate_jurisdiction").Value,
            EstimatedBudget = reader.ReadDecimal(body, "estimated_budget").Value,
            AdvanceAmount = reader.ReadDecimal(body, "advance_amount").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
