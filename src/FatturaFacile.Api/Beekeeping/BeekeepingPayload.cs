// <copyright file="BeekeepingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Beekeeping;
using FluentValidation;

namespace FatturaFacile.Api.Beekeeping;

/// <summary>
/// Parses JSON request bodies into validated beekeeping commands.
/// </summary>
public static class BeekeepingPayload
{
    /// <summary>Reads <see cref="SaveApiaryCommand"/> from JSON.</summary>
    /// <param name="id">The apiary when updating.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveApiaryCommand> ApiaryAsync(Guid? id, JsonElement body, IValidator<SaveApiaryCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveApiaryCommand
        {
            Id = id,
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Country = reader.ReadString(body, "country"),
            Municipality = reader.ReadString(body, "municipality"),
            ProvinceCanton = reader.ReadString(body, "province_canton"),
            RegistryCode = reader.ReadString(body, "registry_code"),
            ApiaryType = reader.ReadString(body, "apiary_type"),
            Latitude = reader.ReadDecimal(body, "latitude"),
            Longitude = reader.ReadDecimal(body, "longitude"),
            AltitudeM = reader.ReadInt(body, "altitude_m"),
            ForagingRadiusM = reader.ReadInt(body, "foraging_radius_m"),
            FloraNotes = reader.ReadString(body, "flora_notes"),
            BloomingCalendar = reader.ReadString(body, "blooming_calendar"),
            WeatherNotes = reader.ReadString(body, "weather_notes"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };

        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads <see cref="SaveHiveCommand"/> from JSON.</summary>
    /// <param name="id">The hive when updating.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveHiveCommand> HiveAsync(Guid? id, JsonElement body, IValidator<SaveHiveCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveHiveCommand
        {
            Id = id,
            ApiaryId = reader.ReadGuid(body, "apiary_id"),
            Code = reader.ReadString(body, "code"),
            HiveType = reader.ReadString(body, "hive_type"),
            Origin = reader.ReadString(body, "origin"),
            Status = reader.ReadString(body, "status"),
            QueenYear = reader.ReadInt(body, "queen_year"),
            QueenClipped = reader.ReadBoolean(body, "queen_clipped"),
            QueenGeneticLine = reader.ReadString(body, "queen_genetic_line"),
            QueenBreeder = reader.ReadString(body, "queen_breeder"),
            QueenPedigreeRef = reader.ReadString(body, "queen_pedigree_ref"),
            QueenStatus = reader.ReadString(body, "queen_status"),
            BroodFrames = reader.ReadInt(body, "brood_frames"),
            StoreFrames = reader.ReadInt(body, "store_frames"),
            SupersCount = reader.ReadInt(body, "supers_count"),
            StrengthScore = reader.ReadInt(body, "strength_score"),
            Temperament = reader.ReadString(body, "temperament"),
            InstalledOn = reader.ReadDateOnly(body, "installed_on"),
            Notes = reader.ReadString(body, "notes"),
        };

        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads <see cref="RecordHiveInspectionCommand"/> from JSON.</summary>
    /// <param name="hiveId">The hive.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordHiveInspectionCommand> InspectionAsync(Guid hiveId, JsonElement body, IValidator<RecordHiveInspectionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordHiveInspectionCommand(hiveId, Input(reader, body));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads <see cref="RecordInspectionBatchCommand"/> from JSON.</summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordInspectionBatchCommand> BatchAsync(JsonElement body, IValidator<RecordInspectionBatchCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordInspectionBatchCommand(
            reader.ReadGuid(body, "apiary_id").Value,
            reader.ReadNullableGuidList(body, "hive_ids").Value,
            Input(reader, body));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static InspectionInput Input(JsonFieldReader reader, JsonElement body) => new()
    {
        InspectedAt = reader.ReadDate(body, "inspected_at"),
        Weather = reader.ReadString(body, "weather"),
        TemperatureC = reader.ReadDecimal(body, "temperature_c"),
        QueenSeen = reader.ReadBoolean(body, "queen_seen"),
        EggsPresent = reader.ReadBoolean(body, "eggs_present"),
        LarvaePresent = reader.ReadBoolean(body, "larvae_present"),
        CappedBroodPresent = reader.ReadBoolean(body, "capped_brood_present"),
        BroodFrames = reader.ReadInt(body, "brood_frames"),
        StoreFrames = reader.ReadInt(body, "store_frames"),
        SupersAdded = reader.ReadInt(body, "supers_added"),
        SupersRemoved = reader.ReadInt(body, "supers_removed"),
        SwarmCellsFound = reader.ReadInt(body, "swarm_cells_found"),
        SwarmCellsDestroyed = reader.ReadInt(body, "swarm_cells_destroyed"),
        FeedingType = reader.ReadString(body, "feeding_type"),
        FeedingKg = reader.ReadDecimal(body, "feeding_kg"),
        StrengthScore = reader.ReadInt(body, "strength_score"),
        Observations = reader.ReadString(body, "observations"),
    };
}
