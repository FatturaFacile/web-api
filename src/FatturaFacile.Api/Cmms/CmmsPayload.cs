// <copyright file="CmmsPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Cmms.Assets;
using FatturaFacile.Application.Cmms.Meters;
using FluentValidation;

namespace FatturaFacile.Api.Cmms;

/// <summary>Reads the bodies of the CMMS requests.</summary>
public static class CmmsPayload
{
    /// <summary>Reads the body of a new asset.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The command.</returns>
    public static CreateCmmsAssetCommand Create(JsonElement body, IValidator<CreateCmmsAssetCommand> validator)
    {
        var reader = new JsonFieldReader();
        var command = Fields(new CreateCmmsAssetCommand { ParentId = reader.ReadGuid(body, "parent_id").Value }, reader, body);
        return reader.EnsureTypes(command, validator);
    }

    /// <summary>Reads the body of an asset change.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The command.</returns>
    public static UpdateCmmsAssetCommand Update(Guid id, JsonElement body, IValidator<UpdateCmmsAssetCommand> validator)
    {
        var reader = new JsonFieldReader();
        var command = Fields(new UpdateCmmsAssetCommand { Id = id, ParentId = reader.ReadGuid(body, "parent_id") }, reader, body);
        return reader.EnsureTypes(command, validator);
    }

    /// <summary>Reads the body of a move.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The command.</returns>
    public static MoveCmmsAssetCommand Move(Guid id, JsonElement body, IValidator<MoveCmmsAssetCommand> validator)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypes(new MoveCmmsAssetCommand { Id = id, ParentId = reader.ReadGuid(body, "parent_id") }, validator);
    }

    /// <summary>Reads the body of a manual reading.</summary>
    /// <param name="assetId">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The command.</returns>
    public static RecordCmmsReadingCommand Reading(Guid assetId, JsonElement body, IValidator<RecordCmmsReadingCommand> validator)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypes(new RecordCmmsReadingCommand(assetId, Message(reader, body, string.Empty)), validator);
    }

    /// <summary>Reads the body of a telemetry reading.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The command.</returns>
    public static IngestTelemetryReadingCommand Telemetry(JsonElement body, IValidator<IngestTelemetryReadingCommand> validator)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypes(new IngestTelemetryReadingCommand(Message(reader, body, string.Empty)), validator);
    }

    /// <summary>Reads the body of a telemetry batch.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The command.</returns>
    public static IngestTelemetryBatchCommand Batch(JsonElement body, IValidator<IngestTelemetryBatchCommand> validator)
    {
        var reader = new JsonFieldReader();
        var rows = reader.ReadArray(body, "readings").Value?
            .Select((row, index) => Message(reader, row, string.Create(CultureInfo.InvariantCulture, $"readings.{index}.")))
            .ToList();
        return reader.EnsureTypes(new IngestTelemetryBatchCommand(rows), validator);
    }

    private static TelemetryMessage Message(JsonFieldReader reader, JsonElement body, string prefix) => new()
    {
        AssetId = reader.ReadGuid(body, "asset_id", prefix + "asset_id").Value,
        AssetCode = reader.ReadString(body, "asset_code", prefix + "asset_code").Value,
        Barcode = reader.ReadString(body, "barcode", prefix + "barcode").Value,
        ReadingValue = reader.ReadDecimal(body, "reading_value", prefix + "reading_value").Value,
        RecordedAt = reader.ReadDate(body, "recorded_at", prefix + "recorded_at").Value,
        Source = reader.ReadString(body, "source", prefix + "source").Value,
        ExternalRef = reader.ReadString(body, "external_ref", prefix + "external_ref").Value,
        Notes = reader.ReadString(body, "notes", prefix + "notes").Value,
    };

    private static T Fields<T>(T command, JsonFieldReader reader, JsonElement body)
        where T : CmmsAssetFields => command with
        {
            AssetLevel = reader.ReadString(body, "asset_level"),
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Description = reader.ReadString(body, "description"),
            SerialNumber = reader.ReadString(body, "serial_number"),
            Manufacturer = reader.ReadString(body, "manufacturer"),
            Model = reader.ReadString(body, "model"),
            ManufactureYear = reader.ReadInt(body, "manufacture_year"),
            InstallationDate = reader.ReadDateOnly(body, "installation_date"),
            WarrantyExpiresAt = reader.ReadDateOnly(body, "warranty_expires_at"),
            Criticality = reader.ReadString(body, "criticality"),
            OperationalStatus = reader.ReadString(body, "operational_status"),
            Location = reader.ReadString(body, "location"),
            Department = reader.ReadString(body, "department"),
            Specs = reader.ReadObject(body, "specs"),
            Barcode = reader.ReadString(body, "barcode"),
            MeterType = reader.ReadString(body, "meter_type"),
            MeterUnit = reader.ReadString(body, "meter_unit"),
            OperatingHoursPerDay = reader.ReadDecimal(body, "operating_hours_per_day"),
        };
}
