// <copyright file="AnalyticalEntryPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.AnalyticalAccounting.Entries;
using FluentValidation;

namespace FatturaFacile.Api.AnalyticalAccounting;

/// <summary>Reads the JSON bodies and the query strings of the analytical entries, reporting values of the wrong type with the validation errors.</summary>
public static class AnalyticalEntryPayload
{
    /// <summary>Reads a manual adjustment.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<PostEntryCommand> EntryAsync(JsonElement body, IValidator<PostEntryCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new PostEntryCommand
        {
            PostingDate = reader.ReadDateOnly(body, "posting_date"),
            Description = reader.ReadString(body, "description"),
            Currency = reader.ReadString(body, "currency"),
            GlJournalEntryId = reader.ReadGuid(body, "gl_journal_entry_id"),
            InvoiceId = reader.ReadGuid(body, "invoice_id"),
            Lines = reader.ReadArray(body, "lines").Select((line, index) => ReadLine(reader, line, index)),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the reversal of an entry; the body is optional.</summary>
    /// <param name="id">The entry.</param>
    /// <param name="request">The request.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<ReverseEntryCommand> ReverseAsync(Guid id, HttpRequest request, IValidator<ReverseEntryCommand> validator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ReverseCoreAsync(id, request, validator, cancellationToken);
    }

    /// <summary>Reads the filters of the list of entries from the query string.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The filters; an absent or blank filter is null, an identifier that is not a UUID matches nothing.</returns>
    public static EntryFilter Filter(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new EntryFilter(
            AnalyticalPayload.Value(query, "entry_type"),
            AnalyticalPayload.Value(query, "period_key"),
            AnalyticalPayload.Value(query, "source_type"),
            Identifier(query, "source_id"),
            Identifier(query, "apportionment_run_id"),
            Identifier(query, "gl_journal_entry_id"),
            Identifier(query, "invoice_id"),
            Identifier(query, "cost_center_id"),
            Identifier(query, "profit_center_id"),
            Identifier(query, "project_id"),
            Identifier(query, "product_line_id"));
    }

    private static async Task<ReverseEntryCommand> ReverseCoreAsync(Guid id, HttpRequest request, IValidator<ReverseEntryCommand> validator, CancellationToken cancellationToken)
    {
        var body = await ReadBodyAsync(request, cancellationToken).ConfigureAwait(false);
        var reader = new JsonFieldReader();
        var command = new ReverseEntryCommand { Id = id, Reason = reader.ReadString(body, "reason") };
        return await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false);
    }

    private static Guid? Identifier(IQueryCollection query, string name)
    {
        var text = AnalyticalPayload.Value(query, name);
        Guid? parsed = null;
        if (text is not null)
        {
            parsed = Guid.TryParse(text, CultureInfo.InvariantCulture, out var id) ? id : Guid.Empty;
        }

        return parsed;
    }

    private static async Task<JsonElement> ReadBodyAsync(HttpRequest request, CancellationToken cancellationToken)
    {
        if (request.ContentLength is not > 0 || !request.HasJsonContentType())
        {
            return default;
        }

        try
        {
            using var document = await JsonDocument.ParseAsync(request.Body, cancellationToken: cancellationToken).ConfigureAwait(false);
            return document.RootElement.Clone();
        }
        catch (JsonException)
        {
            return default;
        }
    }

    private static EntryLineInput ReadLine(JsonFieldReader reader, JsonElement line, int index)
    {
        var key = "lines." + index.ToString(CultureInfo.InvariantCulture);
        var vectors = reader.ReadArray(line, "vectors", key + ".vectors").Select((vector, position) => ReadVector(reader, vector, key + ".vectors." + position.ToString(CultureInfo.InvariantCulture)));
        return new EntryLineInput(
            reader.ReadDecimal(line, "amount", key + ".amount").Value,
            reader.ReadString(line, "cost_element_type", key + ".cost_element_type").Value,
            reader.ReadGuid(line, "cost_center_id", key + ".cost_center_id").Value,
            reader.ReadGuid(line, "profit_center_id", key + ".profit_center_id").Value,
            reader.ReadGuid(line, "project_id", key + ".project_id").Value,
            reader.ReadGuid(line, "product_line_id", key + ".product_line_id").Value,
            reader.ReadGuid(line, "account_id", key + ".account_id").Value,
            reader.ReadGuid(line, "accounting_cause_id", key + ".accounting_cause_id").Value,
            reader.ReadGuid(line, "product_id", key + ".product_id").Value,
            reader.ReadGuid(line, "product_category_id", key + ".product_category_id").Value,
            reader.ReadString(line, "description", key + ".description").Value,
            vectors.Value);
    }

    private static EntryVectorInput ReadVector(JsonFieldReader reader, JsonElement vector, string key) =>
        new(
            reader.ReadGuid(vector, "cost_center_id", key + ".cost_center_id"),
            reader.ReadGuid(vector, "profit_center_id", key + ".profit_center_id"),
            reader.ReadGuid(vector, "project_id", key + ".project_id"),
            reader.ReadGuid(vector, "product_line_id", key + ".product_line_id"),
            reader.ReadString(vector, "cost_element_type", key + ".cost_element_type"),
            reader.ReadDecimal(vector, "percentage", key + ".percentage").Value,
            reader.ReadDecimal(vector, "amount", key + ".amount").Value);
}
