// <copyright file="QualitySpcCharacteristicPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Quality.Spc;
using FluentValidation;

namespace FatturaFacile.Api.Quality;

/// <summary>Reads the bodies of the SPC characteristic requests.</summary>
public static class QualitySpcCharacteristicPayload
{
    /// <summary>Reads the body of a creation.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateSpcCharacteristicCommand> CreationAsync(JsonElement body, IValidator<CreateSpcCharacteristicCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateSpcCharacteristicCommand
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Unit = reader.ReadString(body, "unit"),
            LowerSpecLimit = reader.ReadDecimal(body, "lower_spec_limit"),
            UpperSpecLimit = reader.ReadDecimal(body, "upper_spec_limit"),
            Target = reader.ReadDecimal(body, "target"),
            SubgroupSize = reader.ReadInt(body, "subgroup_size"),
            InstrumentId = reader.ReadGuid(body, "instrument_id"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a change.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateSpcCharacteristicCommand> ChangeAsync(Guid id, JsonElement body, IValidator<UpdateSpcCharacteristicCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateSpcCharacteristicCommand
        {
            Id = id,
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Unit = reader.ReadString(body, "unit"),
            LowerSpecLimit = reader.ReadDecimal(body, "lower_spec_limit"),
            UpperSpecLimit = reader.ReadDecimal(body, "upper_spec_limit"),
            Target = reader.ReadDecimal(body, "target"),
            SubgroupSize = reader.ReadInt(body, "subgroup_size"),
            InstrumentId = reader.ReadGuid(body, "instrument_id"),
            Notes = reader.ReadString(body, "notes"),
            Status = reader.ReadString(body, "status"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
