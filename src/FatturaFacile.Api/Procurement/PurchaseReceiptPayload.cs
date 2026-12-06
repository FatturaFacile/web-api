// <copyright file="PurchaseReceiptPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.Fulfilment;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The body of a goods receipt request: supplier_delivery_note_ref, received_date, warehouse_id, inspection_required,
/// inspection_status, notes, receipt_number (prohibited) and the lines (purchase_order_line_id, quantity_received,
/// quantity_accepted, quantity_rejected, serial_numbers, warehouse_bin_id, lot_number, serial_number, warehouse_location_id,
/// rejection_reason).
/// </summary>
public sealed class PurchaseReceiptPayload
{
    private readonly JsonFieldReader _reader;
    private readonly ReceiptInput _input;

    private PurchaseReceiptPayload(JsonFieldReader reader, ReceiptInput input)
    {
        _reader = reader;
        _input = input;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static PurchaseReceiptPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var lines = reader.ReadArray(body, "lines");
        var input = new ReceiptInput
        {
            SupplierDeliveryNoteRef = reader.ReadString(body, "supplier_delivery_note_ref").Value,
            ReceivedDate = reader.ReadDateOnly(body, "received_date").Value,
            WarehouseId = reader.ReadGuid(body, "warehouse_id").Value,
            InspectionRequired = reader.ReadBoolean(body, "inspection_required").Value ?? false,
            InspectionStatus = reader.ReadString(body, "inspection_status").Value,
            Notes = reader.ReadString(body, "notes").Value,
            ReceiptNumber = reader.ReadString(body, "receipt_number").Value,
            Lines = lines.Value?.Select((line, index) => ReadLine(reader, line, index)).ToList(),
        };
        return new PurchaseReceiptPayload(reader, input);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="id">The order of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<ReceiveProcurementGoodsCommand> EnsureAsync(Guid id, IValidator<ReceiveProcurementGoodsCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new ReceiveProcurementGoodsCommand(id, _input), validator, cancellationToken);

    private static ReceiptLineInput ReadLine(JsonFieldReader reader, JsonElement line, int index)
    {
        var key = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
        var serials = reader.ReadArray(line, "serial_numbers", key + "serial_numbers");
        return new ReceiptLineInput
        {
            PurchaseOrderLineId = reader.ReadGuid(line, "purchase_order_line_id", key + "purchase_order_line_id").Value,
            QuantityReceived = reader.ReadDecimal(line, "quantity_received", key + "quantity_received").Value,
            QuantityAccepted = reader.ReadDecimal(line, "quantity_accepted", key + "quantity_accepted").Value,
            QuantityRejected = reader.ReadDecimal(line, "quantity_rejected", key + "quantity_rejected").Value,
            SerialNumbers = serials.Value?.Select(serial => serial.ValueKind == JsonValueKind.String ? serial.GetString() ?? string.Empty : serial.ToString()).ToList(),
            WarehouseBinId = reader.ReadGuid(line, "warehouse_bin_id", key + "warehouse_bin_id").Value,
            LotNumber = reader.ReadString(line, "lot_number", key + "lot_number").Value,
            SerialNumber = reader.ReadString(line, "serial_number", key + "serial_number").Value,
            WarehouseLocationId = reader.ReadGuid(line, "warehouse_location_id", key + "warehouse_location_id").Value,
            RejectionReason = reader.ReadString(line, "rejection_reason", key + "rejection_reason").Value,
        };
    }
}
