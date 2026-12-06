// <copyright file="OpenItemPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Payables;
using FluentValidation;

namespace FatturaFacile.Api.Payables;

/// <summary>
/// The body of the manual open item registration: supplier_id, kind, document_number, document_date, due_date, currency, amount,
/// creditor_iban, skonto_percentage, skonto_days and notes.
/// </summary>
public sealed class OpenItemPayload
{
    private readonly JsonFieldReader _reader;
    private readonly CreateOpenItemCommand _command;

    private OpenItemPayload(JsonFieldReader reader, CreateOpenItemCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static OpenItemPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new CreateOpenItemCommand
        {
            SupplierId = reader.ReadGuid(body, "supplier_id"),
            Kind = reader.ReadString(body, "kind"),
            DocumentNumber = reader.ReadString(body, "document_number"),
            DocumentDate = reader.ReadString(body, "document_date"),
            DueDate = reader.ReadString(body, "due_date"),
            Currency = reader.ReadString(body, "currency"),
            Amount = reader.ReadDecimal(body, "amount"),
            CreditorIban = reader.ReadString(body, "creditor_iban"),
            SkontoPercentage = reader.ReadDecimal(body, "skonto_percentage"),
            SkontoDays = reader.ReadInt(body, "skonto_days"),
            Notes = reader.ReadString(body, "notes"),
        };
        return new OpenItemPayload(reader, command);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreateOpenItemCommand> EnsureTypesAsync(IValidator<CreateOpenItemCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
