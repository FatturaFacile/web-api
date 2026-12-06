// <copyright file="JournalPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The fields of a journal request body (Laravel "StoreJournalEntryRequest"), keeping the JSON type mistakes for the validation step.
/// </summary>
public sealed class JournalPayload
{
    private readonly JsonFieldReader _reader;
    private readonly CreateJournalCommand _command;

    private JournalPayload(JsonFieldReader reader, CreateJournalCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static JournalPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new CreateJournalCommand
        {
            FiscalPeriodId = reader.ReadGuid(body, "fiscal_period_id").Value,
            BatchId = reader.ReadGuid(body, "batch_id").Value,
            PostingDate = reader.ReadDateOnly(body, "posting_date").Value,
            DocumentDate = reader.ReadDateOnly(body, "document_date").Value,
            AutoReverseOn = reader.ReadDateOnly(body, "auto_reverse_on").Value,
            LedgerType = reader.ReadString(body, "ledger_type").Value,
            PostToLedgers = reader.ReadStringList(body, "post_to_ledgers").Value,
            JournalType = reader.ReadString(body, "journal_type").Value,
            Description = reader.ReadString(body, "description").Value,
            SourceDocumentType = reader.ReadString(body, "source_document_type").Value,
            SourceDocumentId = reader.ReadGuid(body, "source_document_id").Value,
            Status = reader.ReadString(body, "status").Value,
            Lines = ReadLines(reader, body).Value,
        };
        return new JournalPayload(reader, command);
    }

    /// <summary>
    /// Reads the "lines" array of a body (shared with the recurring journals).
    /// </summary>
    /// <param name="reader">The field reader.</param>
    /// <param name="body">The JSON body.</param>
    /// <returns>The optional line inputs.</returns>
    public static Optional<IReadOnlyList<JournalLineRequest>?> ReadLines(JsonFieldReader reader, JsonElement body)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return reader.ReadArray(body, "lines").Select((line, index) => ReadLine(reader, line, index));
    }

    /// <summary>
    /// Builds the create command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreateJournalCommand> EnsureTypesAsync(IValidator<CreateJournalCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);

    private static JournalLineRequest ReadLine(JsonFieldReader reader, JsonElement line, int index)
    {
        var key = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
        return new JournalLineRequest(
            reader.ReadGuid(line, "account_id", key + "account_id").Value,
            reader.ReadDecimal(line, "debit_amount", key + "debit_amount").Value,
            reader.ReadDecimal(line, "credit_amount", key + "credit_amount").Value,
            reader.ReadString(line, "description", key + "description").Value,
            reader.ReadGuid(line, "cost_center_id", key + "cost_center_id").Value,
            reader.ReadGuid(line, "profit_center_id", key + "profit_center_id").Value,
            reader.ReadString(line, "partner_type", key + "partner_type").Value,
            reader.ReadGuid(line, "partner_id", key + "partner_id").Value,
            reader.ReadGuid(line, "project_id", key + "project_id").Value,
            reader.ReadDateOnly(line, "competence_start_date", key + "competence_start_date").Value,
            reader.ReadDateOnly(line, "competence_end_date", key + "competence_end_date").Value);
    }
}
