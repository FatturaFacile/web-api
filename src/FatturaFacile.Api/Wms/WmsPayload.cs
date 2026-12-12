// <copyright file="WmsPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Wms.CarrierServices;
using FatturaFacile.Application.Wms.CartonTypes;
using FatturaFacile.Application.Wms.DockAppointments;
using FatturaFacile.Application.Wms.DockDoors;
using FatturaFacile.Application.Wms.ItemProfiles;
using FatturaFacile.Application.Wms.LoadUnits;
using FatturaFacile.Application.Wms.PackingStations;
using FatturaFacile.Application.Wms.PickingCarts;
using FatturaFacile.Application.Wms.PickingWaveRules;
using FatturaFacile.Application.Wms.SlottingRecommendations;
using FatturaFacile.Application.Wms.SlottingRules;
using FatturaFacile.Application.Wms.Tasks;
using FatturaFacile.Application.Wms.WaveRules;
using FatturaFacile.Application.Wms.Waves;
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

    /// <summary>Reads a new picking wave rule.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreatePickingWaveRuleCommand> CreatePickingWaveRuleAsync(JsonElement body, IValidator<CreatePickingWaveRuleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreatePickingWaveRuleCommand
        {
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            Name = reader.ReadString(body, "name"),
            Code = reader.ReadString(body, "code"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Priority = reader.ReadInt(body, "priority"),
            CarrierIds = reader.ReadStringList(body, "carrier_ids"),
            CutoffTime = reader.ReadString(body, "cutoff_time"),
            DeliveryPriority = reader.ReadString(body, "delivery_priority"),
            ShippingZone = reader.ReadString(body, "shipping_zone"),
            CountryCodes = reader.ReadStringList(body, "country_codes"),
            PostalCodePrefixes = reader.ReadStringList(body, "postal_code_prefixes"),
            SingleLineOnly = reader.ReadBoolean(body, "single_line_only"),
            MaxOrdersPerWave = reader.ReadInt(body, "max_orders_per_wave"),
            MaxLinesPerWave = reader.ReadInt(body, "max_lines_per_wave"),
            MaxTotalWeightKg = reader.ReadDecimal(body, "max_total_weight_kg"),
            DefaultPickingStrategy = reader.ReadString(body, "default_picking_strategy"),
            AutoRelease = reader.ReadBoolean(body, "auto_release"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a picking wave rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdatePickingWaveRuleCommand> UpdatePickingWaveRuleAsync(Guid id, JsonElement body, IValidator<UpdatePickingWaveRuleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdatePickingWaveRuleCommand(id)
        {
            Name = reader.ReadString(body, "name"),
            Code = reader.ReadString(body, "code"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Priority = reader.ReadInt(body, "priority"),
            CarrierIds = reader.ReadStringList(body, "carrier_ids"),
            CutoffTime = reader.ReadString(body, "cutoff_time"),
            DeliveryPriority = reader.ReadString(body, "delivery_priority"),
            ShippingZone = reader.ReadString(body, "shipping_zone"),
            CountryCodes = reader.ReadStringList(body, "country_codes"),
            PostalCodePrefixes = reader.ReadStringList(body, "postal_code_prefixes"),
            SingleLineOnly = reader.ReadBoolean(body, "single_line_only"),
            MaxOrdersPerWave = reader.ReadInt(body, "max_orders_per_wave"),
            MaxLinesPerWave = reader.ReadInt(body, "max_lines_per_wave"),
            MaxTotalWeightKg = reader.ReadDecimal(body, "max_total_weight_kg"),
            DefaultPickingStrategy = reader.ReadString(body, "default_picking_strategy"),
            AutoRelease = reader.ReadBoolean(body, "auto_release"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the filters of a wave preview.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="body">The body (may be empty).</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<PreviewPickingWaveQuery> PreviewPickingWaveAsync(Guid id, JsonElement? body, IValidator<PreviewPickingWaveQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var json = JsonBody.OrEmpty(body);
        var query = new PreviewPickingWaveQuery(id)
        {
            WarehouseId = reader.ReadGuid(json, "warehouse_id"),
            Strategy = reader.ReadString(json, "strategy"),
            CustomerId = reader.ReadGuid(json, "customer_id"),
            CarrierIds = reader.ReadStringList(json, "carrier_ids"),
            DeliveryDateFrom = reader.ReadDate(json, "delivery_date_from"),
            DeliveryDateTo = reader.ReadDate(json, "delivery_date_to"),
            CutoffTime = reader.ReadString(json, "cutoff_time"),
            ProductCategoryId = reader.ReadGuid(json, "product_category_id"),
            SingleLineOnly = reader.ReadBoolean(json, "single_line_only"),
            ShippingZone = reader.ReadString(json, "shipping_zone"),
            CountryCodes = reader.ReadStringList(json, "country_codes"),
            PostalCodePrefixes = reader.ReadStringList(json, "postal_code_prefixes"),
            DeliveryPriority = reader.ReadString(json, "delivery_priority"),
            MaxOrders = reader.ReadInt(json, "max_orders"),
            MaxLines = reader.ReadInt(json, "max_lines"),
            MaxWeightKg = reader.ReadDecimal(json, "max_weight_kg"),
            SalesOrderIds = reader.ReadStringList(json, "sales_order_ids"),
            CartId = reader.ReadGuid(json, "cart_id"),
        };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads a new dock appointment.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateDockAppointmentCommand> CreateDockAppointmentAsync(JsonElement body, IValidator<CreateDockAppointmentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateDockAppointmentCommand
        {
            DockDoorId = reader.ReadGuid(body, "dock_door_id"),
            CarrierName = reader.ReadString(body, "carrier_name"),
            Reference = reader.ReadString(body, "reference"),
            Direction = reader.ReadString(body, "direction"),
            StartsAt = reader.ReadDate(body, "starts_at"),
            EndsAt = reader.ReadDate(body, "ends_at"),
            CrossDockOrderId = reader.ReadGuid(body, "cross_dock_order_id"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a dock appointment.</summary>
    /// <param name="id">The appointment.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateDockAppointmentCommand> UpdateDockAppointmentAsync(Guid id, JsonElement body, IValidator<UpdateDockAppointmentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateDockAppointmentCommand(id)
        {
            CarrierName = reader.ReadString(body, "carrier_name"),
            Reference = reader.ReadString(body, "reference"),
            Direction = reader.ReadString(body, "direction"),
            StartsAt = reader.ReadDate(body, "starts_at"),
            EndsAt = reader.ReadDate(body, "ends_at"),
            CrossDockOrderId = reader.ReadGuid(body, "cross_dock_order_id"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the wave rule a wave is planned from.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<PlanWaveCommand> PlanWaveAsync(JsonElement body, IValidator<PlanWaveCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new PlanWaveCommand { WaveRuleId = reader.ReadGuid(body, "wave_rule_id") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the warehouse and the period of a slotting analysis.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<GenerateSlottingRecommendationsCommand> GenerateSlottingAsync(JsonElement body, IValidator<GenerateSlottingRecommendationsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new GenerateSlottingRecommendationsCommand
        {
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            PeriodDays = reader.ReadInt(body, "period_days"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new load unit.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateLoadUnitCommand> CreateLoadUnitAsync(JsonElement body, IValidator<CreateLoadUnitCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateLoadUnitCommand
        {
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            BinId = reader.ReadGuid(body, "bin_id"),
            ContainerType = reader.ReadString(body, "container_type"),
            Lpn = reader.ReadString(body, "lpn"),
            TareWeightKg = reader.ReadDecimal(body, "tare_weight_kg"),
            MaxWeightKg = reader.ReadDecimal(body, "max_weight_kg"),
            LengthCm = reader.ReadDecimal(body, "length_cm"),
            WidthCm = reader.ReadDecimal(body, "width_cm"),
            HeightCm = reader.ReadDecimal(body, "height_cm"),
            IsHazmat = reader.ReadBoolean(body, "is_hazmat"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a new task.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateTaskCommand> CreateTaskAsync(JsonElement body, IValidator<CreateTaskCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateTaskCommand
        {
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            TaskType = reader.ReadString(body, "task_type"),
            Priority = reader.ReadInt(body, "priority"),
            StockItemId = reader.ReadGuid(body, "stock_item_id"),
            SourceBinId = reader.ReadGuid(body, "source_bin_id"),
            DestinationBinId = reader.ReadGuid(body, "destination_bin_id"),
            PlannedQuantity = reader.ReadDecimal(body, "planned_quantity"),
            AssignedTo = reader.ReadGuid(body, "assigned_to"),
            Reference = reader.ReadString(body, "reference"),
            DueAt = reader.ReadDate(body, "due_at"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a task change.</summary>
    /// <param name="id">The task.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateTaskCommand> UpdateTaskAsync(Guid id, JsonElement body, IValidator<UpdateTaskCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateTaskCommand(id)
        {
            Priority = reader.ReadInt(body, "priority"),
            StockItemId = reader.ReadGuid(body, "stock_item_id"),
            SourceBinId = reader.ReadGuid(body, "source_bin_id"),
            DestinationBinId = reader.ReadGuid(body, "destination_bin_id"),
            PlannedQuantity = reader.ReadDecimal(body, "planned_quantity"),
            AssignedTo = reader.ReadGuid(body, "assigned_to"),
            Reference = reader.ReadString(body, "reference"),
            DueAt = reader.ReadDate(body, "due_at"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a claim.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ClaimNextTaskCommand> ClaimNextTaskAsync(JsonElement body, IValidator<ClaimNextTaskCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ClaimNextTaskCommand
        {
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of an assignment.</summary>
    /// <param name="id">The task.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AssignTaskCommand> AssignTaskAsync(Guid id, JsonElement body, IValidator<AssignTaskCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AssignTaskCommand(id)
        {
            UserId = reader.ReadGuid(body, "user_id"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a confirmation.</summary>
    /// <param name="id">The task.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ConfirmTaskCommand> ConfirmTaskAsync(Guid id, JsonElement body, IValidator<ConfirmTaskCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ConfirmTaskCommand(id)
        {
            Quantity = reader.ReadDecimal(body, "quantity"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a short close.</summary>
    /// <param name="id">The task.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ShortTaskCommand> ShortTaskAsync(Guid id, JsonElement body, IValidator<ShortTaskCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ShortTaskCommand(id)
        {
            Quantity = reader.ReadDecimal(body, "quantity"),
            Reason = reader.ReadString(body, "reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a skip.</summary>
    /// <param name="id">The task.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SkipTaskCommand> SkipTaskAsync(Guid id, JsonElement body, IValidator<SkipTaskCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SkipTaskCommand(id)
        {
            Reason = reader.ReadString(body, "reason"),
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
