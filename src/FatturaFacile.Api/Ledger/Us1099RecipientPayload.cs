// <copyright file="Us1099RecipientPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.Us1099;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The body of a 1099 recipient (Laravel "Us1099Controller@storeRecipient" and "updateRecipient"): "name", "business_name",
/// "contact_id", "tin_type", "tin", "address_line", "city", "state", "zip", "default_form", "is_exempt" and "w9_received_on".
/// </summary>
public sealed class Us1099RecipientPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SaveUs1099RecipientCommand _command;

    private Us1099RecipientPayload(JsonFieldReader reader, SaveUs1099RecipientCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the body; a field of the wrong JSON type is kept as a type error.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static Us1099RecipientPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new SaveUs1099RecipientCommand
        {
            Name = reader.ReadString(body, "name"),
            BusinessName = reader.ReadString(body, "business_name"),
            ContactId = reader.ReadGuid(body, "contact_id"),
            TinType = reader.ReadString(body, "tin_type"),
            Tin = reader.ReadString(body, "tin"),
            AddressLine = reader.ReadString(body, "address_line"),
            City = reader.ReadString(body, "city"),
            State = reader.ReadString(body, "state"),
            Zip = reader.ReadString(body, "zip"),
            DefaultForm = reader.ReadString(body, "default_form"),
            IsExempt = reader.ReadBoolean(body, "is_exempt"),
            W9ReceivedOn = reader.ReadDateOnly(body, "w9_received_on"),
        };
        return new Us1099RecipientPayload(reader, command);
    }

    /// <summary>
    /// Builds the command, failing with the type errors and the rule violations together.
    /// </summary>
    /// <param name="id">The row to update, or <see langword="null"/> to create one.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveUs1099RecipientCommand> ToCommandAsync(Guid? id, IValidator<SaveUs1099RecipientCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command with { Id = id }, validator, cancellationToken);
}
