// <copyright file="PreloadUsSalesTaxPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.UsTax;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The body of the preload of the state rates (Laravel "UsTaxController@preload"): the optional list "states".
/// </summary>
public sealed class PreloadUsSalesTaxPayload
{
    private readonly JsonFieldReader _reader;
    private readonly PreloadUsSalesTaxCommand _command;

    private PreloadUsSalesTaxPayload(JsonFieldReader reader, PreloadUsSalesTaxCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the body; a field of the wrong JSON type is kept as a type error.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static PreloadUsSalesTaxPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new PreloadUsSalesTaxCommand { States = reader.ReadStringList(body, "states").Value };
        return new PreloadUsSalesTaxPayload(reader, command);
    }

    /// <summary>
    /// Builds the command, failing with the type errors and the rule violations together.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<PreloadUsSalesTaxCommand> ToCommandAsync(IValidator<PreloadUsSalesTaxCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
