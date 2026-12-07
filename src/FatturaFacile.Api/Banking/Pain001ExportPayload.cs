// <copyright file="Pain001ExportPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Banking.Iso20022;
using FluentValidation;

namespace FatturaFacile.Api.Banking;

/// <summary>
/// Reads the JSON body of the pain.001 export ("invoice_ids", "version", "scheme", "execution_date", "bank_account_id"), reporting
/// the fields of the wrong JSON type together with the rule violations of the other fields.
/// </summary>
public sealed class Pain001ExportPayload
{
    private readonly JsonFieldReader _reader;
    private readonly ExportPain001Command _template;

    private Pain001ExportPayload(JsonFieldReader reader, ExportPain001Command template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads a body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static Pain001ExportPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new ExportPain001Command(
            reader.ReadStringList(body, "invoice_ids").Value,
            reader.ReadString(body, "version").Value,
            reader.ReadString(body, "scheme").Value,
            reader.ReadDateOnly(body, "execution_date").Value,
            reader.ReadGuid(body, "bank_account_id").Value);
        return new Pain001ExportPayload(reader, template);
    }

    /// <summary>
    /// Builds the command, failing at once when the payload has type errors.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<ExportPain001Command> EnsureTypesAsync(IValidator<ExportPain001Command> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template, validator, cancellationToken);
}
