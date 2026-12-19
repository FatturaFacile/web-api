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
        var command = ReadTrip(reader, body);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdateTripCommand"/>.</summary>
    /// <param name="id">The trip.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateTripCommand> TripUpdateAsync(Guid id, JsonElement body, IValidator<UpdateTripCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateTripCommand(id, ReadTrip(reader, body));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="MarkAdvancePaidCommand"/>.</summary>
    /// <param name="id">The trip.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<MarkAdvancePaidCommand> AdvancePaidAsync(Guid id, JsonElement body, IValidator<MarkAdvancePaidCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new MarkAdvancePaidCommand(id, reader.ReadDateOnly(body, "paid_at").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="ApproveTripCommand"/>.</summary>
    /// <param name="id">The trip.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ApproveTripCommand> ApproveAsync(Guid id, JsonElement body, IValidator<ApproveTripCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ApproveTripCommand(id, reader.ReadDecimal(body, "advance_amount").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="LinkTripExpenseCommand"/>.</summary>
    /// <param name="id">The trip.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<LinkTripExpenseCommand> LinkExpenseAsync(Guid id, JsonElement body, IValidator<LinkTripExpenseCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new LinkTripExpenseCommand(id, reader.ReadGuid(body, "expense_id").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveLegCommand"/>.</summary>
    /// <param name="tripId">The trip.</param>
    /// <param name="legId">The leg to replace, or null to add one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveLegCommand> LegAsync(Guid tripId, Guid? legId, JsonElement body, IValidator<SaveLegCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveLegCommand
        {
            TripId = tripId,
            LegId = legId,
            LegType = reader.ReadString(body, "leg_type").Value,
            Sequence = reader.ReadInt(body, "sequence").Value,
            FromLocation = reader.ReadString(body, "from_location").Value,
            ToLocation = reader.ReadString(body, "to_location").Value,
            DepartsAt = reader.ReadDate(body, "departs_at").Value,
            ArrivesAt = reader.ReadDate(body, "arrives_at").Value,
            Provider = reader.ReadString(body, "provider").Value,
            BookingReference = reader.ReadString(body, "booking_reference").Value,
            BookingStatus = reader.ReadString(body, "booking_status").Value,
            BookedCost = reader.ReadDecimal(body, "booked_cost").Value,
            Currency = reader.ReadString(body, "currency").Value,
            Notes = reader.ReadString(body, "notes").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateMileageClaimCommand"/>.</summary>
    /// <param name="tripId">The trip.</param>
    /// <param name="claimId">The claim to replace, or null to add one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateMileageClaimCommand> MileageClaimAsync(Guid tripId, Guid? claimId, JsonElement body, IValidator<CreateMileageClaimCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateMileageClaimCommand
        {
            TripId = tripId,
            ClaimId = claimId,
            TravelDate = reader.ReadDateOnly(body, "travel_date").Value,
            FromLocation = reader.ReadString(body, "from_location").Value,
            ToLocation = reader.ReadString(body, "to_location").Value,
            VehicleType = reader.ReadString(body, "vehicle_type").Value,
            RoundTrip = reader.ReadBoolean(body, "round_trip").Value,
            DistanceKm = reader.ReadDecimal(body, "distance_km").Value,
            Notes = reader.ReadString(body, "notes").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="RejectTripCommand"/>.</summary>
    /// <param name="id">The trip.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RejectTripCommand> RejectAsync(Guid id, JsonElement body, IValidator<RejectTripCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RejectTripCommand(id, reader.ReadString(body, "reason").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CalculatePerDiemCommand"/>.</summary>
    /// <param name="id">The trip.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CalculatePerDiemCommand> PerDiemAsync(Guid id, JsonElement body, IValidator<CalculatePerDiemCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var days = reader.ReadArray(body, "days").Value?.Select((item, index) =>
        {
            var path = $"days.{index.ToString(System.Globalization.CultureInfo.InvariantCulture)}";
            return new TravelPerDiemDayInput(
                reader.ReadDateOnly(item, "day", $"{path}.day").Value,
                reader.ReadBoolean(item, "breakfast_provided", $"{path}.breakfast_provided").Value,
                reader.ReadBoolean(item, "lunch_provided", $"{path}.lunch_provided").Value,
                reader.ReadBoolean(item, "dinner_provided", $"{path}.dinner_provided").Value,
                reader.ReadBoolean(item, "lodging_provided", $"{path}.lodging_provided").Value);
        }).ToList();
        var command = new CalculatePerDiemCommand(id, days);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static CreateTripCommand ReadTrip(JsonFieldReader reader, JsonElement body)
    {
        return new CreateTripCommand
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
    }
}
