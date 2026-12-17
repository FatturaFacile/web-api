// <copyright file="QmcPlantPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.QualityMaintenance.Assets;
using FluentValidation;

namespace FatturaFacile.Api.QualityMaintenance;

/// <summary>Reads the bodies of the plant asset requests.</summary>
public static class QmcPlantPayload
{
    /// <summary>Reads the body of a plant profile.</summary>
    /// <param name="assetId">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SavePlantAssetProfileCommand> ProfileAsync(Guid assetId, JsonElement body, IValidator<SavePlantAssetProfileCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SavePlantAssetProfileCommand
        {
            AssetId = assetId,
            Criticality = reader.ReadString(body, "criticality"),
            OperationalStatus = reader.ReadString(body, "operational_status"),
            NodeType = reader.ReadString(body, "node_type"),
            Manufacturer = reader.ReadString(body, "manufacturer"),
            Model = reader.ReadString(body, "model"),
            OperatingHours = reader.ReadDecimal(body, "operating_hours"),
            CycleCount = reader.ReadInt(body, "cycle_count"),
            HoursMeterCode = reader.ReadString(body, "hours_meter_code"),
            SpareParts = SpareParts(reader, body),
            TechnicalSpecs = reader.ReadObject(body, "technical_specs"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a meter update.</summary>
    /// <param name="assetId">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordPlantMeterCommand> MeterAsync(Guid assetId, JsonElement body, IValidator<RecordPlantMeterCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordPlantMeterCommand(
            assetId,
            reader.ReadDecimal(body, "operating_hours"),
            reader.ReadInt(body, "cycle_count"),
            reader.ReadDate(body, "read_at"),
            reader.ReadString(body, "notes"));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static Application.Messaging.Optional<IReadOnlyList<PlantSparePart>?> SpareParts(JsonFieldReader reader, JsonElement body)
    {
        var rows = reader.ReadArray(body, "spare_parts");
        if (!rows.HasValue)
        {
            return default;
        }

        IReadOnlyList<PlantSparePart>? parts = rows.Value?.Select((row, index) =>
        {
            string Key(string name) => string.Create(System.Globalization.CultureInfo.InvariantCulture, $"spare_parts.{index}.{name}");
            return new PlantSparePart
            {
                ProductId = reader.ReadGuid(row, "product_id", Key("product_id")).Value,
                Quantity = reader.ReadDecimal(row, "quantity", Key("quantity")).Value,
                Notes = reader.ReadString(row, "notes", Key("notes")).Value,
            };
        }).ToList();
        return new Application.Messaging.Optional<IReadOnlyList<PlantSparePart>?>(parts);
    }
}
