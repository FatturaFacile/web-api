// <copyright file="StockLotPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Lots;
using FatturaFacile.Application.Inventory.Traceability;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Builds the stock lot commands from request bodies.
/// </summary>
public static class StockLotPayload
{
    /// <summary>
    /// Reads the body of the creation of a lot.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <returns>The command.</returns>
    public static CreateStockLotCommand Create(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new CreateStockLotCommand
        {
            StockItemId = reader.ReadGuid(body, "stock_item_id"),
            ProductId = reader.ReadGuid(body, "product_id"),
            LotNumber = reader.ReadString(body, "lot_number"),
            LotLevel = reader.ReadString(body, "lot_level"),
            SupplierLotNumber = reader.ReadString(body, "supplier_lot_number"),
            SupplierId = reader.ReadGuid(body, "supplier_id"),
            ManufacturingDate = reader.ReadDateOnly(body, "manufacturing_date"),
            ProductionDate = reader.ReadDateOnly(body, "production_date"),
            ExpirationDate = reader.ReadDateOnly(body, "expiration_date"),
            BestBeforeDate = reader.ReadDateOnly(body, "best_before_date"),
            RemovalAlertDate = reader.ReadDateOnly(body, "removal_alert_date"),
            SerialOrSscc = reader.ReadString(body, "serial_or_sscc"),
            ReceivedAt = reader.ReadDateOnly(body, "received_at"),
            IsQuarantined = reader.ReadBoolean(body, "is_quarantined"),
            ComplianceStatus = reader.ReadString(body, "compliance_status"),
            BlockReason = reader.ReadString(body, "block_reason"),
            CertificationScheme = reader.ReadString(body, "certification_scheme"),
            CertificationReference = reader.ReadString(body, "certification_reference"),
            CertificationDate = reader.ReadDateOnly(body, "certification_date"),
            CoaReference = reader.ReadString(body, "coa_reference"),
            Notes = reader.ReadString(body, "notes"),
        };
    }

    /// <summary>
    /// Reads the body of the change of a lot.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <param name="id">The lot.</param>
    /// <returns>The command.</returns>
    public static UpdateStockLotCommand Update(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new UpdateStockLotCommand(id)
        {
            StockItemId = reader.ReadGuid(body, "stock_item_id"),
            ProductId = reader.ReadGuid(body, "product_id"),
            LotNumber = reader.ReadString(body, "lot_number"),
            LotLevel = reader.ReadString(body, "lot_level"),
            SupplierLotNumber = reader.ReadString(body, "supplier_lot_number"),
            SupplierId = reader.ReadGuid(body, "supplier_id"),
            ManufacturingDate = reader.ReadDateOnly(body, "manufacturing_date"),
            ProductionDate = reader.ReadDateOnly(body, "production_date"),
            ExpirationDate = reader.ReadDateOnly(body, "expiration_date"),
            BestBeforeDate = reader.ReadDateOnly(body, "best_before_date"),
            RemovalAlertDate = reader.ReadDateOnly(body, "removal_alert_date"),
            SerialOrSscc = reader.ReadString(body, "serial_or_sscc"),
            ReceivedAt = reader.ReadDateOnly(body, "received_at"),
            IsQuarantined = reader.ReadBoolean(body, "is_quarantined"),
            ComplianceStatus = reader.ReadString(body, "compliance_status"),
            BlockReason = reader.ReadString(body, "block_reason"),
            CertificationScheme = reader.ReadString(body, "certification_scheme"),
            CertificationReference = reader.ReadString(body, "certification_reference"),
            CertificationDate = reader.ReadDateOnly(body, "certification_date"),
            CoaReference = reader.ReadString(body, "coa_reference"),
            Notes = reader.ReadString(body, "notes"),
        };
    }

    /// <summary>
    /// Reads the body of a quarantine.
    /// </summary>
    /// <param name="body">The JSON body, or an undefined element when the request has none.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <param name="id">The lot.</param>
    /// <returns>The command.</returns>
    public static QuarantineStockLotCommand Quarantine(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new QuarantineStockLotCommand(id)
        {
            Reason = reader.ReadString(body, "reason"),
            ComplianceStatus = reader.ReadString(body, "compliance_status"),
            CascadeDownstream = reader.ReadBoolean(body, "cascade_downstream"),
        };
    }

    /// <summary>
    /// Reads the body of a precautionary block.
    /// </summary>
    /// <param name="body">The JSON body, or an undefined element when the request has none.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <param name="id">The lot.</param>
    /// <returns>The command.</returns>
    public static BlockStockLotCommand Block(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new BlockStockLotCommand(id)
        {
            Reason = reader.ReadString(body, "reason"),
            ComplianceStatus = reader.ReadString(body, "compliance_status"),
            CascadeDownstream = reader.ReadBoolean(body, "cascade_downstream"),
        };
    }

    /// <summary>
    /// Reads the body of a recall.
    /// </summary>
    /// <param name="body">The JSON body, or an undefined element when the request has none.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <param name="id">The lot.</param>
    /// <returns>The command.</returns>
    public static RecallLotCommand Recall(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new RecallLotCommand(id)
        {
            Quarantine = reader.ReadBoolean(body, "quarantine"),
            Reason = reader.ReadString(body, "reason"),
            ComplianceStatus = reader.ReadString(body, "compliance_status"),
            CascadeDownstream = reader.ReadBoolean(body, "cascade_downstream"),
        };
    }

    /// <summary>
    /// Reads the body of a release.
    /// </summary>
    /// <param name="body">The JSON body, or an undefined element when the request has none.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <param name="id">The lot.</param>
    /// <returns>The command.</returns>
    public static ReleaseStockLotCommand Release(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new ReleaseStockLotCommand(id)
        {
            Reason = reader.ReadString(body, "reason"),
            CascadeDownstream = reader.ReadBoolean(body, "cascade_downstream"),
        };
    }

    /// <summary>
    /// Reads the body of the recording of a component lot.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <param name="id">The lot that was made.</param>
    /// <returns>The command.</returns>
    public static AddStockLotComponentCommand Component(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new AddStockLotComponentCommand(id)
        {
            ComponentLotId = reader.ReadGuid(body, "component_lot_id"),
            QuantityConsumed = reader.ReadDecimal(body, "quantity_consumed"),
            ProductionOrderId = reader.ReadGuid(body, "production_order_id"),
            Notes = reader.ReadString(body, "notes"),
        };
    }
}
