// <copyright file="ProjectExpensePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProjectManagement.Expenses;
using FluentValidation;

namespace FatturaFacile.Api.ProjectManagement;

/// <summary>Reads the bodies of expense reports.</summary>
public static class ProjectExpensePayload
{
    /// <summary>Reads a report with its lines.</summary>
    /// <param name="id">The report to change; none to create one.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveExpenseReportCommand> SaveAsync(Guid? id, JsonElement body, IValidator<SaveExpenseReportCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var items = reader.ReadArray(body, "items");
        var command = new SaveExpenseReportCommand
        {
            Id = id,
            Title = reader.ReadString(body, "title"),
            PeriodStart = reader.ReadDateOnly(body, "period_start"),
            PeriodEnd = reader.ReadDateOnly(body, "period_end"),
            Currency = reader.ReadString(body, "currency"),
            HasItems = items.Value is not null ? new Optional<bool?>(value: true) : default,
            Items = [.. items.Value?.Select((row, index) => ReadLine(reader, row, string.Create(CultureInfo.InvariantCulture, $"items.{index}."))) ?? []],
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a rejection.</summary>
    /// <param name="id">The report.</param>
    /// <param name="body">The optional body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RejectExpenseReportCommand> RejectAsync(Guid id, JsonElement? body, IValidator<RejectExpenseReportCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RejectExpenseReportCommand
        {
            Id = id,
            Reason = body is { } sent ? reader.ReadString(sent, "reason") : default,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads an uploaded receipt into memory, never more than one byte past the size limit.</summary>
    /// <param name="reportId">The report.</param>
    /// <param name="itemId">The line.</param>
    /// <param name="file">The uploaded file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static async Task<UploadExpenseReceiptCommand> ReceiptAsync(Guid reportId, Guid itemId, IFormFile? file, CancellationToken cancellationToken)
    {
        ReceiptUpload? upload = null;
        if (file is not null)
        {
            var buffer = new byte[(int)Math.Min(file.Length, (ReceiptRules.MaxKilobytes * 1024L) + 1L)];
            var stream = file.OpenReadStream();
            await using (stream.ConfigureAwait(false))
            {
                await stream.ReadExactlyAsync(buffer, cancellationToken).ConfigureAwait(false);
            }

            upload = new ReceiptUpload(file.FileName, buffer);
        }

        return new UploadExpenseReceiptCommand { ReportId = reportId, ItemId = itemId, File = upload };
    }

    private static ExpenseLineInput ReadLine(JsonFieldReader reader, JsonElement row, string at) => new()
    {
        Id = reader.ReadGuid(row, "id", at + "id"),
        ExpenseDate = reader.ReadDateOnly(row, "expense_date", at + "expense_date"),
        ProjectId = reader.ReadGuid(row, "project_id", at + "project_id"),
        WbsNodeId = reader.ReadGuid(row, "wbs_node_id", at + "wbs_node_id"),
        CategoryCode = reader.ReadString(row, "category_code", at + "category_code"),
        Description = reader.ReadString(row, "description", at + "description"),
        Amount = reader.ReadDecimal(row, "amount", at + "amount"),
        Currency = reader.ReadString(row, "currency", at + "currency"),
        ExchangeRate = reader.ReadDecimal(row, "exchange_rate", at + "exchange_rate"),
        VatRate = reader.ReadDecimal(row, "vat_rate", at + "vat_rate"),
        IsBillable = reader.ReadBoolean(row, "is_billable", at + "is_billable"),
        IsReimbursable = reader.ReadBoolean(row, "is_reimbursable", at + "is_reimbursable"),
        MileageKm = reader.ReadDecimal(row, "mileage_km", at + "mileage_km"),
        MileageRate = reader.ReadDecimal(row, "mileage_rate", at + "mileage_rate"),
    };
}
