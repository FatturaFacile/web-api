// <copyright file="BeekeepingHoneyPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Beekeeping;
using FluentValidation;

namespace FatturaFacile.Api.Beekeeping;

/// <summary>
/// Parses the JSON bodies of the honey room routes into validated commands.
/// </summary>
public static class BeekeepingHoneyPayload
{
    /// <summary>Reads <see cref="RecordSuperIntakeCommand"/> from JSON.</summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordSuperIntakeCommand> IntakeAsync(JsonElement body, IValidator<RecordSuperIntakeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordSuperIntakeCommand(
            reader.ReadGuid(body, "apiary_id").Value,
            reader.ReadDateOnly(body, "harvested_on").Value,
            reader.ReadString(body, "botanical_origin").Value,
            reader.ReadInt(body, "supers_count").Value,
            reader.ReadDecimal(body, "gross_weight_kg").Value,
            reader.ReadDecimal(body, "net_weight_kg").Value,
            reader.ReadString(body, "notes").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads <see cref="CreateExtractionBatchCommand"/> from JSON.</summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateExtractionBatchCommand> BatchAsync(JsonElement body, IValidator<CreateExtractionBatchCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateExtractionBatchCommand(
            reader.ReadNullableGuidList(body, "intake_ids").Value,
            reader.ReadDateOnly(body, "extracted_on").Value,
            reader.ReadString(body, "botanical_origin").Value,
            reader.ReadDecimal(body, "extracted_kg").Value,
            reader.ReadInt(body, "hives_harvested").Value,
            reader.ReadString(body, "tank_code").Value,
            reader.ReadString(body, "process_notes").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads <see cref="RecordBatchAnalysisCommand"/> from JSON.</summary>
    /// <param name="id">The batch.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordBatchAnalysisCommand> AnalysisAsync(Guid id, JsonElement body, IValidator<RecordBatchAnalysisCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordBatchAnalysisCommand
        {
            Id = id,
            TankCode = reader.ReadString(body, "tank_code"),
            DecantedOn = reader.ReadDateOnly(body, "decanted_on"),
            MoisturePct = reader.ReadDecimal(body, "moisture_pct"),
            HmfMgKg = reader.ReadDecimal(body, "hmf_mg_kg"),
            OrganolepticNotes = reader.ReadString(body, "organoleptic_notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads <see cref="RecordJarringRunCommand"/> from JSON.</summary>
    /// <param name="batchId">The batch.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordJarringRunCommand> JarringAsync(Guid batchId, JsonElement body, IValidator<RecordJarringRunCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordJarringRunCommand(
            batchId,
            reader.ReadDateOnly(body, "jarred_on").Value,
            reader.ReadInt(body, "jar_format_g").Value,
            reader.ReadInt(body, "jars_count").Value,
            reader.ReadString(body, "origin_country").Value,
            reader.ReadGuid(body, "warehouse_id").Value,
            reader.ReadGuid(body, "jar_product_id").Value,
            reader.ReadGuid(body, "cap_product_id").Value,
            reader.ReadGuid(body, "label_product_id").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
