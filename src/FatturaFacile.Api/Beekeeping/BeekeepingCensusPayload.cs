// <copyright file="BeekeepingCensusPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Beekeeping;
using FluentValidation;

namespace FatturaFacile.Api.Beekeeping;

/// <summary>
/// Parses the JSON bodies of the census routes into validated commands.
/// </summary>
public static class BeekeepingCensusPayload
{
    /// <summary>Reads <see cref="GenerateCensusDeclarationCommand"/> from JSON.</summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<GenerateCensusDeclarationCommand> GenerateAsync(JsonElement body, IValidator<GenerateCensusDeclarationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new GenerateCensusDeclarationCommand(
            reader.ReadInt(body, "census_year").Value,
            reader.ReadString(body, "country").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads <see cref="SubmitCensusDeclarationCommand"/> from JSON.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SubmitCensusDeclarationCommand> SubmitAsync(Guid id, JsonElement body, IValidator<SubmitCensusDeclarationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SubmitCensusDeclarationCommand(id, reader.ReadString(body, "submission_reference").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
