// <copyright file="WmsPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Wms.CarrierServices;
using FatturaFacile.Application.Wms.CartonTypes;
using FatturaFacile.Application.Wms.DockDoors;
using FatturaFacile.Application.Wms.ItemProfiles;
using FatturaFacile.Application.Wms.PackingStations;
using FatturaFacile.Application.Wms.PickingCarts;
using FatturaFacile.Application.Wms.SlottingRules;
using FatturaFacile.Application.Wms.WaveRules;
using FluentValidation;

namespace FatturaFacile.Api.Wms;

/// <summary>
/// Reads the JSON bodies of the WMS forms, reporting values of the wrong type with the validation errors.
/// </summary>
public static class WmsPayload
{
    /// <summary>Reads a new dock door.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateDockDoorCommand> CreateDockDoorAsync(JsonElement body, IValidator<CreateDockDoorCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateDockDoorCommand
        {
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Direction = reader.ReadString(body, "direction"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a dock door.</summary>
    /// <param name="id">The door.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateDockDoorCommand> UpdateDockDoorAsync(Guid id, JsonElement body, IValidator<UpdateDockDoorCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateDockDoorCommand(id)
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Direction = reader.ReadString(body, "direction"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new wave rule.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateWaveRuleCommand> CreateWaveRuleAsync(JsonElement body, IValidator<CreateWaveRuleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateWaveRuleCommand
        {
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            Name = reader.ReadString(body, "name"),
            MinPriority = reader.ReadInt(body, "min_priority"),
            DueWithinHours = reader.ReadInt(body, "due_within_hours"),
            ReferencePrefix = reader.ReadString(body, "reference_prefix"),
            MinTasks = reader.ReadInt(body, "min_tasks"),
            MaxTasks = reader.ReadInt(body, "max_tasks"),
            Priority = reader.ReadInt(body, "priority"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a wave rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateWaveRuleCommand> UpdateWaveRuleAsync(Guid id, JsonElement body, IValidator<UpdateWaveRuleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateWaveRuleCommand(id)
        {
            Name = reader.ReadString(body, "name"),
            MinPriority = reader.ReadInt(body, "min_priority"),
            DueWithinHours = reader.ReadInt(body, "due_within_hours"),
            ReferencePrefix = reader.ReadString(body, "reference_prefix"),
            MinTasks = reader.ReadInt(body, "min_tasks"),
            MaxTasks = reader.ReadInt(body, "max_tasks"),
            Priority = reader.ReadInt(body, "priority"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new slotting rule.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateSlottingRuleCommand> CreateSlottingRuleAsync(JsonElement body, IValidator<CreateSlottingRuleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateSlottingRuleCommand
        {
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            Name = reader.ReadString(body, "name"),
            AbcClass = reader.ReadString(body, "abc_class"),
            MinVelocity = reader.ReadDecimal(body, "min_velocity"),
            MaxVelocity = reader.ReadDecimal(body, "max_velocity"),
            TargetBinType = reader.ReadString(body, "target_bin_type"),
            TargetZoneId = reader.ReadGuid(body, "target_zone_id"),
            Priority = reader.ReadInt(body, "priority"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a slotting rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateSlottingRuleCommand> UpdateSlottingRuleAsync(Guid id, JsonElement body, IValidator<UpdateSlottingRuleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateSlottingRuleCommand(id)
        {
            Name = reader.ReadString(body, "name"),
            AbcClass = reader.ReadString(body, "abc_class"),
            MinVelocity = reader.ReadDecimal(body, "min_velocity"),
            MaxVelocity = reader.ReadDecimal(body, "max_velocity"),
            TargetBinType = reader.ReadString(body, "target_bin_type"),
            TargetZoneId = reader.ReadGuid(body, "target_zone_id"),
            Priority = reader.ReadInt(body, "priority"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new carrier service.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateCarrierServiceCommand> CreateCarrierServiceAsync(JsonElement body, IValidator<CreateCarrierServiceCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateCarrierServiceCommand
        {
            ShippingCarrierId = reader.ReadGuid(body, "shipping_carrier_id"),
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            CutoffTime = reader.ReadString(body, "cutoff_time"),
            VolumetricDivisor = reader.ReadInt(body, "volumetric_divisor"),
            MaxWeightKg = reader.ReadDecimal(body, "max_weight_kg"),
            TransitDays = reader.ReadInt(body, "transit_days"),
            TrackingUrlTemplate = reader.ReadString(body, "tracking_url_template"),
            Currency = reader.ReadString(body, "currency"),
            RateCard = RateCard(reader, body),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a carrier service.</summary>
    /// <param name="id">The service.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateCarrierServiceCommand> UpdateCarrierServiceAsync(Guid id, JsonElement body, IValidator<UpdateCarrierServiceCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateCarrierServiceCommand(id)
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            CutoffTime = reader.ReadString(body, "cutoff_time"),
            VolumetricDivisor = reader.ReadInt(body, "volumetric_divisor"),
            MaxWeightKg = reader.ReadDecimal(body, "max_weight_kg"),
            TransitDays = reader.ReadInt(body, "transit_days"),
            TrackingUrlTemplate = reader.ReadString(body, "tracking_url_template"),
            Currency = reader.ReadString(body, "currency"),
            RateCard = RateCard(reader, body),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new carton type.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateCartonTypeCommand> CreateCartonTypeAsync(JsonElement body, IValidator<CreateCartonTypeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateCartonTypeCommand
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            LengthCm = reader.ReadDecimal(body, "length_cm"),
            WidthCm = reader.ReadDecimal(body, "width_cm"),
            HeightCm = reader.ReadDecimal(body, "height_cm"),
            TareWeightKg = reader.ReadDecimal(body, "tare_weight_kg"),
            MaxWeightKg = reader.ReadDecimal(body, "max_weight_kg"),
            UnitCost = reader.ReadDecimal(body, "unit_cost"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a carton type.</summary>
    /// <param name="id">The carton type.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateCartonTypeCommand> UpdateCartonTypeAsync(Guid id, JsonElement body, IValidator<UpdateCartonTypeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateCartonTypeCommand(id)
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            LengthCm = reader.ReadDecimal(body, "length_cm"),
            WidthCm = reader.ReadDecimal(body, "width_cm"),
            HeightCm = reader.ReadDecimal(body, "height_cm"),
            TareWeightKg = reader.ReadDecimal(body, "tare_weight_kg"),
            MaxWeightKg = reader.ReadDecimal(body, "max_weight_kg"),
            UnitCost = reader.ReadDecimal(body, "unit_cost"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of UpdateItemProfile.</summary>
    /// <param name="id">The resource addressed by the route.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateItemProfileCommand> UpdateItemProfileAsync(Guid id, JsonElement body, IValidator<UpdateItemProfileCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateItemProfileCommand(id)
        {
            LengthCm = reader.ReadDecimal(body, "length_cm"),
            WidthCm = reader.ReadDecimal(body, "width_cm"),
            HeightCm = reader.ReadDecimal(body, "height_cm"),
            IsStackable = reader.ReadBoolean(body, "is_stackable"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of CreatePickingCart.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreatePickingCartCommand> CreatePickingCartAsync(JsonElement body, IValidator<CreatePickingCartCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreatePickingCartCommand
        {
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            Code = reader.ReadString(body, "code"),
            Barcode = reader.ReadString(body, "barcode"),
            SlotCount = reader.ReadInt(body, "slot_count"),
            Status = reader.ReadString(body, "status"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of UpdatePickingCart.</summary>
    /// <param name="id">The resource addressed by the route.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdatePickingCartCommand> UpdatePickingCartAsync(Guid id, JsonElement body, IValidator<UpdatePickingCartCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdatePickingCartCommand(id)
        {
            Code = reader.ReadString(body, "code"),
            Barcode = reader.ReadString(body, "barcode"),
            SlotCount = reader.ReadInt(body, "slot_count"),
            Status = reader.ReadString(body, "status"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of CreatePackingStation.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreatePackingStationCommand> CreatePackingStationAsync(JsonElement body, IValidator<CreatePackingStationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreatePackingStationCommand
        {
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            ScaleMode = reader.ReadString(body, "scale_mode"),
            ScaleEndpoint = reader.ReadString(body, "scale_endpoint"),
            LabelPrinterName = reader.ReadString(body, "label_printer_name"),
            DocPrinterName = reader.ReadString(body, "doc_printer_name"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of UpdatePackingStation.</summary>
    /// <param name="id">The resource addressed by the route.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdatePackingStationCommand> UpdatePackingStationAsync(Guid id, JsonElement body, IValidator<UpdatePackingStationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdatePackingStationCommand(id)
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            ScaleMode = reader.ReadString(body, "scale_mode"),
            ScaleEndpoint = reader.ReadString(body, "scale_endpoint"),
            LabelPrinterName = reader.ReadString(body, "label_printer_name"),
            DocPrinterName = reader.ReadString(body, "doc_printer_name"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of PushScaleReading.</summary>
    /// <param name="id">The resource addressed by the route.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<PushScaleReadingCommand> PushScaleReadingAsync(Guid id, JsonElement body, IValidator<PushScaleReadingCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new PushScaleReadingCommand(id)
        {
            WeightKg = reader.ReadDecimal(body, "weight_kg"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static string Path(int index, string field) => $"rate_card.{index.ToString(CultureInfo.InvariantCulture)}.{field}";

    private static Optional<IReadOnlyList<CarrierRateBandInput>?> RateCard(JsonFieldReader reader, JsonElement body) =>
        reader.ReadArray(body, "rate_card").Select((item, index) => new CarrierRateBandInput(
            reader.ReadString(item, "zone", Path(index, "zone")),
            reader.ReadDecimal(item, "max_weight_kg", Path(index, "max_weight_kg")),
            reader.ReadDecimal(item, "price", Path(index, "price"))));
}
