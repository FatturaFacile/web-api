// <copyright file="GoodsReceivingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.GoodsReceiving.Quality;
using FatturaFacile.Application.GoodsReceiving.Receipts;
using FatturaFacile.Application.GoodsReceiving.Settings;
using FluentValidation;

namespace FatturaFacile.Api.GoodsReceiving;

/// <summary>
/// Reads the JSON bodies of the goods receiving endpoints, reporting values of the wrong type with the validation errors.
/// </summary>
public static class GoodsReceivingPayload
{
    /// <summary>Reads the body of a goods receipt.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateGoodsReceiptCommand> ReceiptAsync(JsonElement body, IValidator<CreateGoodsReceiptCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateGoodsReceiptCommand
        {
            PurchaseOrderId = reader.ReadGuid(body, "purchase_order_id"),
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            SupplierDdtNumber = reader.ReadString(body, "supplier_ddt_number"),
            SupplierDdtDate = reader.ReadDateOnly(body, "supplier_ddt_date"),
            PhysicalArrivalDate = reader.ReadDateOnly(body, "physical_arrival_date"),
            CarrierName = reader.ReadString(body, "carrier_name"),
            TrackingNumber = reader.ReadString(body, "tracking_number"),
            PackageCount = reader.ReadInt(body, "package_count"),
            PackageCondition = reader.ReadString(body, "package_condition"),
            PackageConditionNotes = reader.ReadString(body, "package_condition_notes"),
            Notes = reader.ReadString(body, "notes"),
            Lines = reader.ReadArray(body, "lines").Select((row, index) => ReadLine(reader, row, "lines." + index.ToString(CultureInfo.InvariantCulture) + ".")),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a tolerance setting.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveToleranceSettingCommand> ToleranceAsync(JsonElement body, IValidator<SaveToleranceSettingCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveToleranceSettingCommand
        {
            ScopeType = reader.ReadString(body, "scope_type"),
            ScopeId = reader.ReadGuid(body, "scope_id"),
            OverDeliveryTolerancePct = reader.ReadDecimal(body, "over_delivery_tolerance_pct"),
            UnderDeliveryTolerancePct = reader.ReadDecimal(body, "under_delivery_tolerance_pct"),
            EnforcementMode = reader.ReadString(body, "enforcement_mode"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a quality-control rule.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveQcRuleCommand> QcRuleAsync(JsonElement body, IValidator<SaveQcRuleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveQcRuleCommand
        {
            ScopeType = reader.ReadString(body, "scope_type"),
            ScopeId = reader.ReadGuid(body, "scope_id"),
            IsRequired = reader.ReadBoolean(body, "is_required"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads and validates the decision of a buyer on an out-of-tolerance delivery.
    /// </summary>
    /// <param name="id">The receipt.</param>
    /// <param name="approve">Whether the delivery is authorised (otherwise refused).</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The valid command.</returns>
    public static Task<DecideGoodsReceiptToleranceCommand> DecisionAsync(Guid id, bool approve, JsonElement body, IValidator<DecideGoodsReceiptToleranceCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new DecideGoodsReceiptToleranceCommand { Id = id, Approve = approve, Notes = reader.ReadString(body, "notes") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads and validates the outcome of the incoming inspection of a line.
    /// </summary>
    /// <param name="id">The receipt.</param>
    /// <param name="lineId">The line.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The valid command.</returns>
    public static Task<ResolveQualityCommand> QualityAsync(Guid id, Guid lineId, JsonElement body, IValidator<ResolveQualityCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ResolveQualityCommand
        {
            Id = id,
            LineId = lineId,
            Outcome = reader.ReadString(body, "outcome"),
            Quantity = reader.ReadDecimal(body, "quantity"),
            DestinationLocationId = reader.ReadGuid(body, "destination_location_id"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads and validates a Non-Conformity Report raised from a line.
    /// </summary>
    /// <param name="id">The receipt.</param>
    /// <param name="lineId">The line.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The valid command.</returns>
    public static Task<RaiseNcrCommand> NcrAsync(Guid id, Guid lineId, JsonElement body, IValidator<RaiseNcrCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RaiseNcrCommand
        {
            Id = id,
            LineId = lineId,
            Severity = reader.ReadString(body, "severity"),
            Title = reader.ReadString(body, "title"),
            Description = reader.ReadString(body, "description"),
            Quantity = reader.ReadDecimal(body, "quantity"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static GoodsReceiptLineInput ReadLine(JsonFieldReader reader, JsonElement row, string prefix) =>
        new()
        {
            PurchaseOrderLineId = reader.ReadGuid(row, "purchase_order_line_id", prefix + "purchase_order_line_id"),
            ReceivedQuantity = reader.ReadDecimal(row, "received_quantity", prefix + "received_quantity"),
            RejectedQuantity = reader.ReadDecimal(row, "rejected_quantity", prefix + "rejected_quantity"),
            IsFinalDelivery = reader.ReadBoolean(row, "is_final_delivery", prefix + "is_final_delivery"),
            DestinationLocationId = reader.ReadGuid(row, "destination_location_id", prefix + "destination_location_id"),
            Notes = reader.ReadString(row, "notes", prefix + "notes"),
            Tracking = reader.ReadArray(row, "tracking", prefix + "tracking")
                .Select((entry, index) => ReadTracking(reader, entry, prefix + "tracking." + index.ToString(CultureInfo.InvariantCulture) + ".")),
        };

    private static GoodsReceiptTrackingInput ReadTracking(JsonFieldReader reader, JsonElement entry, string prefix) =>
        new()
        {
            LotNumber = reader.ReadString(entry, "lot_number", prefix + "lot_number"),
            SerialNumber = reader.ReadString(entry, "serial_number", prefix + "serial_number"),
            ExpirationDate = reader.ReadDateOnly(entry, "expiration_date", prefix + "expiration_date"),
            ManufacturingDate = reader.ReadDateOnly(entry, "manufacturing_date", prefix + "manufacturing_date"),
            Quantity = reader.ReadDecimal(entry, "quantity", prefix + "quantity"),
            StorageLocationId = reader.ReadGuid(entry, "storage_location_id", prefix + "storage_location_id"),
        };
}
