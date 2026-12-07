// <copyright file="UsTaxNexusPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.UsTax;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The body of a sales tax nexus (Laravel "UsTaxController@storeNexus" and "updateNexus"): "state", "nexus_type", "established_on", "ended_on", "registration_number", "sales_threshold" and "transactions_threshold".
/// </summary>
public sealed class UsTaxNexusPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SaveUsTaxNexusCommand _command;

    private UsTaxNexusPayload(JsonFieldReader reader, SaveUsTaxNexusCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the body; a field of the wrong JSON type is kept as a type error.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static UsTaxNexusPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new SaveUsTaxNexusCommand
        {
            State = reader.ReadString(body, "state"),
            NexusType = reader.ReadString(body, "nexus_type"),
            EstablishedOn = reader.ReadDateOnly(body, "established_on"),
            EndedOn = reader.ReadDateOnly(body, "ended_on"),
            RegistrationNumber = reader.ReadString(body, "registration_number"),
            SalesThreshold = reader.ReadDecimal(body, "sales_threshold"),
            TransactionsThreshold = reader.ReadInt(body, "transactions_threshold"),
        };
        return new UsTaxNexusPayload(reader, command);
    }

    /// <summary>
    /// Builds the command, failing with the type errors and the rule violations together.
    /// </summary>
    /// <param name="id">The row to update, or <see langword="null"/> to create one.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveUsTaxNexusCommand> ToCommandAsync(Guid? id, IValidator<SaveUsTaxNexusCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command with { Id = id }, validator, cancellationToken);
}
