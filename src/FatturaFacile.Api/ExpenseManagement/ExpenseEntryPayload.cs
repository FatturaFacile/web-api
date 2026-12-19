// <copyright file="ExpenseEntryPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ExpenseManagement;
using FluentValidation;

namespace FatturaFacile.Api.ExpenseManagement;

/// <summary>Reads the bodies of the lines, mileage claims, allowances and decisions of an expense report; the type of every field is checked before the command is validated.</summary>
public static class ExpenseEntryPayload
{
    /// <summary>Reads a line to add or to replace.</summary>
    /// <param name="reportId">The report.</param>
    /// <param name="lineId">The line to replace, null to add one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveLineCommand> LineAsync(Guid reportId, Guid? lineId, JsonElement body, IValidator<SaveLineCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var input = new ExpenseLineInput(
            reader.ReadDateOnly(body, "expense_date").Value,
            reader.ReadGuid(body, "category_id").Value,
            reader.ReadString(body, "merchant_name").Value,
            reader.ReadString(body, "merchant_tax_id").Value,
            reader.ReadString(body, "description").Value,
            reader.ReadDecimal(body, "original_amount").Value,
            reader.ReadString(body, "original_currency").Value,
            reader.ReadDecimal(body, "exchange_rate").Value,
            reader.ReadDateOnly(body, "exchange_rate_date").Value,
            reader.ReadDecimal(body, "vat_rate").Value,
            reader.ReadDecimal(body, "vat_amount").Value,
            reader.ReadString(body, "payment_method").Value,
            reader.ReadGuid(body, "corporate_card_transaction_id").Value,
            reader.ReadBoolean(body, "is_traceable_payment").Value,
            reader.ReadGuid(body, "project_id").Value,
            reader.ReadBoolean(body, "billable_to_customer").Value,
            reader.ReadGuid(body, "receipt_id").Value);
        return reader.EnsureTypesAsync(new SaveLineCommand(reportId, lineId, input), validator, cancellationToken);
    }

    /// <summary>Reads a mileage claim.</summary>
    /// <param name="reportId">The report.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateMileageClaimCommand> MileageAsync(Guid reportId, JsonElement body, IValidator<CreateMileageClaimCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var claim = new QuoteMileageQuery
        {
            ExpenseDate = reader.ReadDateOnly(body, "expense_date").Value,
            OnDate = reader.ReadDateOnly(body, "on_date").Value,
            OriginAddress = reader.ReadString(body, "origin_address").Value,
            DestinationAddress = reader.ReadString(body, "destination_address").Value,
            WaypointAddresses = reader.ReadStringList(body, "waypoint_addresses").Value,
            DistanceKm = reader.ReadDecimal(body, "distance_km").Value,
            IsRoundTrip = reader.ReadBoolean(body, "is_round_trip").Value,
            VehicleId = reader.ReadGuid(body, "vehicle_id").Value,
            VehicleClassCode = reader.ReadString(body, "vehicle_class_code").Value,
            VehicleMakeModel = reader.ReadString(body, "vehicle_make_model").Value,
            CalculationSource = reader.ReadString(body, "calculation_source").Value,
            AnnualKmBracket = reader.ReadInt(body, "annual_km_bracket").Value,
            Description = reader.ReadString(body, "description").Value,
            ProjectId = reader.ReadGuid(body, "project_id").Value,
            BillableToCustomer = reader.ReadBoolean(body, "billable_to_customer").Value,
        };
        return reader.EnsureTypesAsync(new CreateMileageClaimCommand(reportId, claim), validator, cancellationToken);
    }

    /// <summary>Reads a per-diem allowance.</summary>
    /// <param name="reportId">The report.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreatePerDiemCommand> PerDiemAsync(Guid reportId, JsonElement body, IValidator<CreatePerDiemCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var trip = new PreviewPerDiemQuery
        {
            CountryCode = reader.ReadString(body, "country_code").Value,
            DestinationType = reader.ReadString(body, "destination_type").Value,
            AllowanceMethod = reader.ReadString(body, "allowance_method").Value,
            TripStartAt = reader.ReadDate(body, "trip_start_at").Value,
            TripEndAt = reader.ReadDate(body, "trip_end_at").Value,
            AllowanceRatePerDay = reader.ReadDecimal(body, "allowance_rate_per_day").Value,
            LodgingReimbursed = reader.ReadBoolean(body, "lodging_reimbursed").Value,
            MealsReimbursed = reader.ReadBoolean(body, "meals_reimbursed").Value,
        };
        return reader.EnsureTypesAsync(new CreatePerDiemCommand(reportId, trip), validator, cancellationToken);
    }

    /// <summary>Reads the decision of a manager who rejects a report.</summary>
    /// <param name="reportId">The report.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RejectReportCommand> RejectAsync(Guid reportId, JsonElement body, IValidator<RejectReportCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RejectReportCommand(
            reportId,
            reader.ReadString(body, "reason").Value,
            reader.ReadString(body, "comment").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
