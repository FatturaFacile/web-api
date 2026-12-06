// <copyright file="PayrollLedgerPostingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Payroll;

/// <summary>
/// A payroll run and its state towards the ledger (the model of Laravel "PayrollLedgerPosting" as the API returns it).
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="PayrollRunId">The payroll run.</param>
/// <param name="Status">The status.</param>
/// <param name="RunDate">The date the run is posted on.</param>
/// <param name="Currency">The currency of the run.</param>
/// <param name="Payload">What the closed run told the ledger.</param>
/// <param name="JournalEntryId">The entry, once posted.</param>
/// <param name="LastError">The reason the run waits, if it does.</param>
/// <param name="CreatedAt">The creation instant.</param>
/// <param name="UpdatedAt">The last update instant.</param>
public sealed record PayrollLedgerPostingDto(
    Guid Id,
    Guid PayrollRunId,
    string Status,
    string RunDate,
    string Currency,
    JsonElement Payload,
    Guid? JournalEntryId,
    string? LastError,
    string? CreatedAt,
    string? UpdatedAt)
{
    /// <summary>
    /// Builds the DTO of a posting.
    /// </summary>
    /// <param name="posting">The posting.</param>
    /// <returns>The DTO.</returns>
    public static PayrollLedgerPostingDto From(PayrollLedgerPosting posting)
    {
        ArgumentNullException.ThrowIfNull(posting);
        return new PayrollLedgerPostingDto(
            posting.Id,
            posting.PayrollRunId,
            posting.Status,
            LedgerDateFormat.Day(posting.RunDate),
            posting.Currency,
            ParsePayload(posting.Payload),
            posting.JournalEntryId,
            posting.LastError,
            LedgerDateFormat.Instant(posting.CreatedAt),
            LedgerDateFormat.Instant(posting.UpdatedAt));
    }

    private static JsonElement ParsePayload(string json)
    {
        using var document = JsonDocument.Parse(string.IsNullOrWhiteSpace(json) ? "null" : json);
        return document.RootElement.Clone();
    }
}
