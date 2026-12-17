// <copyright file="QualitySpcSamplePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Quality.Spc;
using FluentValidation;

namespace FatturaFacile.Api.Quality;

/// <summary>Reads the body of an SPC sample.</summary>
public static class QualitySpcSamplePayload
{
    /// <summary>Reads the body.</summary>
    /// <param name="characteristicId">The characteristic.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordSpcSampleCommand> RecordAsync(Guid characteristicId, JsonElement body, IValidator<RecordSpcSampleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordSpcSampleCommand
        {
            CharacteristicId = characteristicId,
            Measurements = reader.ReadDecimalList(body, "measurements"),
            SampledAt = reader.ReadDate(body, "sampled_at"),
            Lot = reader.ReadString(body, "lot"),
            InstrumentId = reader.ReadGuid(body, "instrument_id"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
