// <copyright file="CalculatedMeasurePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.BusinessIntelligence;
using FluentValidation;

namespace FatturaFacile.Api.BusinessIntelligence;

/// <summary>Reads the bodies of the calculated measure requests.</summary>
public static class CalculatedMeasurePayload
{
    /// <summary>Reads a new calculated measure.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateCalculatedMeasureCommand> ReadCreateAsync(
        JsonElement body,
        IValidator<CreateCalculatedMeasureCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateCalculatedMeasureCommand(
            reader.ReadString(body, "dataset").Value,
            reader.ReadString(body, "key").Value,
            reader.ReadString(body, "label").Value,
            reader.ReadString(body, "formula").Value,
            reader.ReadString(body, "unit").Value,
            reader.ReadInt(body, "scale").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the changes of a calculated measure.</summary>
    /// <param name="body">The body.</param>
    /// <param name="id">The identifier.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateCalculatedMeasureCommand> ReadUpdateAsync(
        JsonElement body,
        Guid id,
        IValidator<UpdateCalculatedMeasureCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateCalculatedMeasureCommand(
            id,
            reader.ReadString(body, "label"),
            reader.ReadString(body, "formula"),
            reader.ReadString(body, "unit"),
            reader.ReadInt(body, "scale"));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
