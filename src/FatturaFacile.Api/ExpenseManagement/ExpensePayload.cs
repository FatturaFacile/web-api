// <copyright file="ExpensePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ExpenseManagement;
using FatturaFacile.Application.ProjectManagement.Expenses;
using FluentValidation;

namespace FatturaFacile.Api.ExpenseManagement;

/// <summary>Reads the bodies of the expense management endpoints.</summary>
public static class ExpensePayload
{
    /// <summary>Reads the body of <see cref="ImportCardTransactionsCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ImportCardTransactionsCommand> ImportAsync(JsonElement body, IValidator<ImportCardTransactionsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var accountId = reader.ReadGuid(body, "card_account_id").Value;
        var rows = reader.ReadArray(body, "transactions").Value?.Select((item, index) =>
        {
            var path = $"transactions.{index.ToString(CultureInfo.InvariantCulture)}";
            return new ExpenseCardTransactionInput(
                reader.ReadString(item, "external_id", $"{path}.external_id").Value,
                reader.ReadString(item, "merchant_name", $"{path}.merchant_name").Value,
                reader.ReadDateOnly(item, "transaction_date", $"{path}.transaction_date").Value,
                reader.ReadDateOnly(item, "posting_date", $"{path}.posting_date").Value,
                reader.ReadDecimal(item, "amount", $"{path}.amount").Value,
                reader.ReadString(item, "currency", $"{path}.currency").Value);
        }).ToList();
        return reader.EnsureTypesAsync(new ImportCardTransactionsCommand(accountId, rows), validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="ReconcileCardTransactionCommand"/>.</summary>
    /// <param name="id">The statement line.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReconcileCardTransactionCommand> ReconcileAsync(Guid id, JsonElement body, IValidator<ReconcileCardTransactionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var action = reader.ReadString(body, "action").Value;
        var matches = reader.ReadArray(body, "matches").Value?.Select((item, index) =>
        {
            var path = $"matches.{index.ToString(CultureInfo.InvariantCulture)}";
            return new ExpenseCardMatchInput(
                reader.ReadGuid(item, "expense_line_id", $"{path}.expense_line_id").Value,
                reader.ReadDecimal(item, "amount", $"{path}.amount").Value);
        }).ToList();
        return reader.EnsureTypesAsync(new ReconcileCardTransactionCommand(id, action, matches), validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="QuoteMileageQuery"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<QuoteMileageQuery> QuoteAsync(JsonElement body, IValidator<QuoteMileageQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new QuoteMileageQuery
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
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="PreviewPerDiemQuery"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<PreviewPerDiemQuery> PerDiemAsync(JsonElement body, IValidator<PreviewPerDiemQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new PreviewPerDiemQuery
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
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateReportCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateReportCommand> CreateReportAsync(JsonElement body, IValidator<CreateReportCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateReportCommand(
            reader.ReadString(body, "title").Value,
            reader.ReadGuid(body, "employee_id").Value,
            reader.ReadGuid(body, "cost_center_id").Value,
            reader.ReadDateOnly(body, "period_start").Value,
            reader.ReadDateOnly(body, "period_end").Value,
            reader.ReadString(body, "currency").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdateReportCommand"/>.</summary>
    /// <param name="id">The report.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateReportCommand> UpdateReportAsync(Guid id, JsonElement body, IValidator<UpdateReportCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateReportCommand(
            id,
            reader.ReadString(body, "title").Value,
            reader.ReadGuid(body, "employee_id").Value,
            reader.ReadGuid(body, "cost_center_id").Value,
            reader.ReadDateOnly(body, "period_start").Value,
            reader.ReadDateOnly(body, "period_end").Value,
            reader.ReadString(body, "currency").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="ApproveReportCommand"/>.</summary>
    /// <param name="id">The report.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ApproveReportCommand> ApproveAsync(Guid id, JsonElement body, IValidator<ApproveReportCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ApproveReportCommand(
            id,
            reader.ReadDecimal(body, "approved_amount").Value,
            reader.ReadString(body, "comment").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="ExportPayoutCommand"/>.</summary>
    /// <param name="id">The report.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ExportPayoutCommand> ExportPayoutAsync(Guid id, JsonElement body, IValidator<ExportPayoutCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ExportPayoutCommand(
            id,
            reader.ReadString(body, "channel").Value,
            reader.ReadDateOnly(body, "execution_date").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the form of <see cref="ScanReceiptCommand"/>.</summary>
    /// <param name="file">The uploaded file.</param>
    /// <param name="ocrText">The text the client read from the receipt.</param>
    /// <param name="reportId">The report, as sent.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static async Task<ScanReceiptCommand> ScanAsync(IFormFile? file, string? ocrText, string? reportId, CancellationToken cancellationToken)
    {
        ReceiptUpload? upload = null;
        if (file is not null)
        {
            var buffer = new byte[(int)Math.Min(file.Length, (ExpenseReceiptRules.MaxKilobytes * 1024L) + 1L)];
            var stream = file.OpenReadStream();
            await using (stream.ConfigureAwait(false))
            {
                await stream.ReadExactlyAsync(buffer, cancellationToken).ConfigureAwait(false);
            }

            upload = new ReceiptUpload(file.FileName, buffer);
        }

        Guid? report = null;
        if (!string.IsNullOrWhiteSpace(reportId))
        {
            report = Guid.TryParseExact(reportId.Trim(), "D", out var parsed) ? parsed : Guid.Empty;
        }

        return new ScanReceiptCommand(upload, string.IsNullOrWhiteSpace(ocrText) ? null : ocrText, report);
    }
}
