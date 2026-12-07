// <copyright file="UsTaxJurisdictionPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.UsTax;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The body of a sales tax jurisdiction (Laravel "UsTaxController@storeJurisdiction" and "updateJurisdiction"): "code", "name", "state", "level", "county", "city", "zip_prefix" and "is_active".
/// </summary>
public sealed class UsTaxJurisdictionPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SaveUsTaxJurisdictionCommand _command;

    private UsTaxJurisdictionPayload(JsonFieldReader reader, SaveUsTaxJurisdictionCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the body; a field of the wrong JSON type is kept as a type error.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static UsTaxJurisdictionPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new SaveUsTaxJurisdictionCommand
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            State = reader.ReadString(body, "state"),
            Level = reader.ReadString(body, "level"),
            County = reader.ReadString(body, "county"),
            City = reader.ReadString(body, "city"),
            ZipPrefix = reader.ReadString(body, "zip_prefix"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return new UsTaxJurisdictionPayload(reader, command);
    }

    /// <summary>
    /// Builds the command, failing with the type errors and the rule violations together.
    /// </summary>
    /// <param name="id">The row to update, or <see langword="null"/> to create one.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveUsTaxJurisdictionCommand> ToCommandAsync(Guid? id, IValidator<SaveUsTaxJurisdictionCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command with { Id = id }, validator, cancellationToken);
}
