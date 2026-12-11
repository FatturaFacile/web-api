// <copyright file="SerialPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Serials;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Reads the JSON bodies of the serial number endpoints. "stock_lot_id" is the alias of "lot_id" and "current_location_id" the alias of
/// "current_warehouse_bin_id": the first one that is sent wins.
/// </summary>
public static class SerialPayload
{
    /// <summary>
    /// Reads the body that records a serial number.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="reader">The field reader.</param>
    /// <returns>The command.</returns>
    public static CreateStockSerialCommand Create(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new CreateStockSerialCommand
        {
            StockItemId = reader.ReadGuid(body, "stock_item_id"),
            SerialNumber = reader.ReadString(body, "serial_number"),
            PurchaseDate = reader.ReadDateOnly(body, "purchase_date"),
            PurchaseValue = reader.ReadDecimal(body, "purchase_value"),
            PurchaseCurrency = reader.ReadString(body, "purchase_currency"),
            LotId = Either(reader.ReadGuid(body, "lot_id"), reader.ReadGuid(body, "stock_lot_id")),
            Status = reader.ReadString(body, "status"),
            ComplianceStatus = reader.ReadString(body, "compliance_status"),
            CurrentWarehouseId = reader.ReadGuid(body, "current_warehouse_id"),
            CurrentWarehouseBinId = Either(reader.ReadGuid(body, "current_warehouse_bin_id"), reader.ReadGuid(body, "current_location_id")),
            WarrantyMonths = reader.ReadInt(body, "warranty_months"),
            WarrantyStartDate = reader.ReadDateOnly(body, "warranty_start_date"),
            WarrantyEndDate = reader.ReadDateOnly(body, "warranty_end_date"),
            WarrantyTerms = reader.ReadString(body, "warranty_terms"),
            CustomerId = reader.ReadGuid(body, "customer_id"),
            SalesDdtId = reader.ReadGuid(body, "sales_ddt_id"),
            InvoiceId = reader.ReadGuid(body, "invoice_id"),
            Notes = reader.ReadString(body, "notes"),
        };
    }

    /// <summary>
    /// Reads the body that changes a serial number.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="reader">The field reader.</param>
    /// <param name="id">The serial number record.</param>
    /// <returns>The command.</returns>
    public static UpdateStockSerialCommand Update(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new UpdateStockSerialCommand(id)
        {
            LotId = Either(reader.ReadGuid(body, "lot_id"), reader.ReadGuid(body, "stock_lot_id")),
            Status = reader.ReadString(body, "status"),
            ComplianceStatus = reader.ReadString(body, "compliance_status"),
            CurrentWarehouseId = reader.ReadGuid(body, "current_warehouse_id"),
            CurrentWarehouseBinId = Either(reader.ReadGuid(body, "current_warehouse_bin_id"), reader.ReadGuid(body, "current_location_id")),
            WarrantyMonths = reader.ReadInt(body, "warranty_months"),
            WarrantyStartDate = reader.ReadDateOnly(body, "warranty_start_date"),
            WarrantyEndDate = reader.ReadDateOnly(body, "warranty_end_date"),
            WarrantyTerms = reader.ReadString(body, "warranty_terms"),
            CustomerId = reader.ReadGuid(body, "customer_id"),
            SalesDdtId = reader.ReadGuid(body, "sales_ddt_id"),
            InvoiceId = reader.ReadGuid(body, "invoice_id"),
            Notes = reader.ReadString(body, "notes"),
        };
    }

    /// <summary>
    /// Reads the body that blocks a serial number.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="reader">The field reader.</param>
    /// <param name="id">The serial number record.</param>
    /// <returns>The command.</returns>
    public static BlockStockSerialCommand Block(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new BlockStockSerialCommand(id)
        {
            Reason = reader.ReadString(body, "reason"),
            ComplianceStatus = reader.ReadString(body, "compliance_status"),
            CascadeDownstream = reader.ReadBoolean(body, "cascade_downstream"),
        };
    }

    /// <summary>
    /// Reads the body that quarantines a serial number.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="reader">The field reader.</param>
    /// <param name="id">The serial number record.</param>
    /// <returns>The command.</returns>
    public static QuarantineStockSerialCommand Quarantine(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new QuarantineStockSerialCommand(id)
        {
            Reason = reader.ReadString(body, "reason"),
            ComplianceStatus = reader.ReadString(body, "compliance_status"),
        };
    }

    /// <summary>
    /// Reads the body that releases a serial number.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="reader">The field reader.</param>
    /// <param name="id">The serial number record.</param>
    /// <returns>The command.</returns>
    public static ReleaseStockSerialCommand Release(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new ReleaseStockSerialCommand(id)
        {
            Reason = reader.ReadString(body, "reason"),
        };
    }

    /// <summary>
    /// Reads the query string that looks a serial number up.
    /// </summary>
    /// <param name="query">The query string as a JSON object.</param>
    /// <param name="reader">The field reader.</param>
    /// <returns>The query.</returns>
    public static LookupStockSerialQuery Lookup(JsonElement query, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new LookupStockSerialQuery
        {
            Id = reader.ReadGuid(query, "id"),
            SerialNumber = reader.ReadString(query, "serial_number"),
        };
    }

    /// <summary>
    /// Reads the body that overrides or extends the warranty of a serial number.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="reader">The field reader.</param>
    /// <param name="id">The serial number record.</param>
    /// <returns>The command.</returns>
    public static UpdateSerialWarrantyCommand Warranty(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new UpdateSerialWarrantyCommand(id)
        {
            WarrantyMonths = reader.ReadInt(body, "warranty_months"),
            WarrantyStartDate = reader.ReadDateOnly(body, "warranty_start_date"),
            WarrantyEndDate = reader.ReadDateOnly(body, "warranty_end_date"),
            WarrantyTerms = reader.ReadString(body, "warranty_terms"),
            Notes = reader.ReadString(body, "notes"),
        };
    }

    /// <summary>
    /// Reads the body that records the sale and the warranty of a serial number.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="reader">The field reader.</param>
    /// <param name="id">The serial number record.</param>
    /// <returns>The command.</returns>
    public static RecordSerialWarrantyCommand RecordWarranty(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new RecordSerialWarrantyCommand(id)
        {
            ContactId = reader.ReadGuid(body, "contact_id"),
            PurchaseDate = reader.ReadDateOnly(body, "purchase_date"),
            PurchaseValue = reader.ReadDecimal(body, "purchase_value"),
            PurchaseCurrency = reader.ReadString(body, "purchase_currency"),
            WarrantyStartDate = reader.ReadDateOnly(body, "warranty_start_date"),
            WarrantyEndDate = reader.ReadDateOnly(body, "warranty_end_date"),
            WarrantyTerms = reader.ReadString(body, "warranty_terms"),
        };
    }

    private static Optional<Guid?> Either(Optional<Guid?> first, Optional<Guid?> second) =>
        first.HasValue ? first : second;
}
