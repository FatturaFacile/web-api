// <copyright file="CollectionRemittanceBatchesPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Application.CollectionRemittances.Remittances;
using FatturaFacile.Application.CollectionRemittances.Unpaids;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Api.CollectionRemittances;

/// <summary>Reads the bodies of the remittance and unpaid forms, reporting values of the wrong type with the validation errors.</summary>
public static class CollectionRemittanceBatchesPayload
{
    private const long MaxFileBytes = 10L * 1024 * 1024;

    /// <summary>Reads a remittance.</summary>
    /// <param name="body">The body.</param>
    /// <returns>The remittance.</returns>
    public static RemittanceInput Remittance(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var input = new RemittanceInput
        {
            BankAccountId = reader.ReadGuid(body, "company_bank_account_id").Value,
            BatchType = reader.ReadString(body, "batch_type").Value,
            AccountingMode = reader.ReadString(body, "accounting_mode").Value,
            InstallmentIds = [.. (reader.ReadStringList(body, "installment_ids").Value ?? []).Select(v => Guid.TryParse(v, out var id) ? id : Guid.Empty)],
            RemittanceDate = reader.ReadDateOnly(body, "remittance_date").Value,
            ExecutionDate = reader.ReadDateOnly(body, "execution_date").Value,
            AdvancePercentage = reader.ReadDecimal(body, "advance_percentage").Value,
            CreditLineId = reader.ReadGuid(body, "bank_credit_line_id").Value,
            GraceDays = reader.ReadInt(body, "grace_days").Value,
            Pain008Version = reader.ReadString(body, "pain008_version").Value,
            SiaCode = reader.ReadString(body, "sia_code").Value,
            FactorName = reader.ReadString(body, "factor_name").Value,
            FactorIban = reader.ReadString(body, "factor_iban").Value,
        };
        Throw(reader);
        return input;
    }

    /// <summary>Reads a settlement request.</summary>
    /// <param name="body">The body.</param>
    /// <returns>The command.</returns>
    public static SettleMaturedRemittancesCommand Settlement(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new SettleMaturedRemittancesCommand(reader.ReadDateOnly(body, "as_of").Value, reader.ReadGuid(body, "batch_id").Value);
        Throw(reader);
        return command;
    }

    /// <summary>Reads a return file (multipart) or typed unpaids (JSON).</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    /// <exception cref="ValidationException">A value has the wrong type or the file is too large.</exception>
    public static Task<ProcessUnpaidReturnsCommand> UnpaidsAsync(HttpRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return request.HasFormContentType ? FileAsync(request, cancellationToken) : TypedAsync(request, cancellationToken);
    }

    private static async Task<ProcessUnpaidReturnsCommand> FileAsync(HttpRequest request, CancellationToken cancellationToken)
    {
        var form = await request.ReadFormAsync(cancellationToken).ConfigureAwait(false);
        string? content = null;
        if (form.Files.GetFile("file") is { } file)
        {
            if (file.Length > MaxFileBytes)
            {
                throw Invalid("file", "The file field must not be greater than 10240 kilobytes.");
            }

            var stream = file.OpenReadStream();
            await using (stream.ConfigureAwait(false))
            {
                using var reader = new StreamReader(stream, Encoding.UTF8);
                content = await reader.ReadToEndAsync(cancellationToken).ConfigureAwait(false);
            }
        }

        return new ProcessUnpaidReturnsCommand
        {
            Preview = form["preview"].ToString().IsAnyOf("1", "true"),
            Format = form["format"],
            Content = content,
            ReturnDate = Day(form["return_date"], "return_date"),
            DefaultBankCharges = Amount(form["default_bank_charges"], "default_bank_charges"),
            DefaultPenaltyRebill = Amount(form["default_penalty_rebill"], "default_penalty_rebill"),
        };
    }

    private static async Task<ProcessUnpaidReturnsCommand> TypedAsync(HttpRequest request, CancellationToken cancellationToken)
    {
        JsonElement body;
        try
        {
            using var document = await JsonDocument.ParseAsync(request.Body, default, cancellationToken).ConfigureAwait(false);
            body = document.RootElement.Clone();
        }
        catch (JsonException)
        {
            throw Invalid("entries", "The body is not valid JSON.");
        }

        var reader = new JsonFieldReader();
        var entries = (reader.ReadArray(body, "entries").Value ?? []).Select((e, index) =>
        {
            var key = string.Create(CultureInfo.InvariantCulture, $"entries.{index}.");
            return new UnpaidEntry
            {
                ItemId = reader.ReadGuid(e, "item_id", key + "item_id").Value,
                EndToEndId = reader.ReadString(e, "end_to_end_id", key + "end_to_end_id").Value,
                ReasonCode = reader.ReadString(e, "reason_code", key + "reason_code").Value,
                ReasonSource = reader.ReadString(e, "reason_source", key + "reason_source").Value,
                ReturnDate = reader.ReadDateOnly(e, "return_date", key + "return_date").Value,
                BankCharges = reader.ReadDecimal(e, "bank_charges", key + "bank_charges").Value,
                PenaltyRebill = reader.ReadDecimal(e, "penalty_rebill", key + "penalty_rebill").Value,
                RTransaction = reader.ReadString(e, "r_transaction", key + "r_transaction").Value,
            };
        }).ToList();
        var command = new ProcessUnpaidReturnsCommand
        {
            Preview = reader.ReadBoolean(body, "preview").Value ?? false,
            Entries = entries,
            ReturnDate = reader.ReadDateOnly(body, "return_date").Value,
            DefaultBankCharges = reader.ReadDecimal(body, "default_bank_charges").Value ?? 0m,
            DefaultPenaltyRebill = reader.ReadDecimal(body, "default_penalty_rebill").Value ?? 0m,
        };
        Throw(reader);
        return command;
    }

    private static DateOnly? Day(string? value, string field)
    {
        DateOnly? none = null;
        return string.IsNullOrEmpty(value) ? none : ParseDay(value, field);
    }

    private static DateOnly ParseDay(string value, string field) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day)
            ? day
            : throw Invalid(field, "The field must match the format Y-m-d.");

    private static decimal Amount(string? value, string field) => string.IsNullOrEmpty(value) ? 0m : ParseAmount(value, field);

    private static decimal ParseAmount(string value, string field) =>
        decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var amount) ? amount : throw Invalid(field, "The field must be a number.");

    private static ValidationException Invalid(string field, string message) => new([new ValidationFailure(field, message)]);

    private static void Throw(JsonFieldReader reader)
    {
        if (reader.TypeErrors.Count > 0)
        {
            throw new ValidationException(reader.TypeErrors.SelectMany(e => e.Value.Select(m => new ValidationFailure(e.Key, m))));
        }
    }
}
