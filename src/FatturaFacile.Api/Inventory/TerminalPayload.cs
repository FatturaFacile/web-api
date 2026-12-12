// <copyright file="TerminalPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Terminal;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Reads the bodies of the handheld terminal routes.
/// </summary>
public static class TerminalPayload
{
    /// <summary>
    /// Reads the body of a goods receipt scan.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <returns>The command.</returns>
    public static ScanTerminalReceiptCommand Receipt(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new ScanTerminalReceiptCommand
        {
            DeviceId = reader.ReadString(body, "device_id"),
            ClientScanId = reader.ReadString(body, "client_scan_id"),
            ItemCode = reader.ReadString(body, "item_code"),
            BinCode = reader.ReadString(body, "bin_code"),
            Quantity = reader.ReadDecimal(body, "quantity"),
            LotNumber = reader.ReadString(body, "lot_number"),
            ExpirationDate = reader.ReadDateOnly(body, "expiration_date"),
            SerialNumber = reader.ReadString(body, "serial_number"),
            PurchaseReceiptId = reader.ReadGuid(body, "purchase_receipt_id"),
        };
    }

    /// <summary>
    /// Reads the body of a pick scan.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <returns>The command.</returns>
    public static ScanTerminalPickCommand Pick(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new ScanTerminalPickCommand
        {
            DeviceId = reader.ReadString(body, "device_id"),
            ClientScanId = reader.ReadString(body, "client_scan_id"),
            PickLineId = reader.ReadGuid(body, "pick_line_id"),
            ItemCode = reader.ReadString(body, "item_code"),
            BinCode = reader.ReadString(body, "bin_code"),
            Quantity = reader.ReadDecimal(body, "quantity"),
            LotNumber = reader.ReadString(body, "lot_number"),
            DestinationBinCode = reader.ReadString(body, "destination_bin_code"),
        };
    }

    /// <summary>
    /// Reads the body of a transfer scan.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <returns>The command.</returns>
    public static ScanTerminalTransferCommand Transfer(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new ScanTerminalTransferCommand
        {
            DeviceId = reader.ReadString(body, "device_id"),
            ClientScanId = reader.ReadString(body, "client_scan_id"),
            ItemCode = reader.ReadString(body, "item_code"),
            FromBinCode = reader.ReadString(body, "from_bin_code"),
            ToBinCode = reader.ReadString(body, "to_bin_code"),
            Quantity = reader.ReadDecimal(body, "quantity"),
            LotNumber = reader.ReadString(body, "lot_number"),
        };
    }

    /// <summary>
    /// Reads the body of a count scan.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <returns>The command.</returns>
    public static ScanTerminalCountCommand Count(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new ScanTerminalCountCommand
        {
            DeviceId = reader.ReadString(body, "device_id"),
            ClientScanId = reader.ReadString(body, "client_scan_id"),
            SessionId = reader.ReadGuid(body, "session_id"),
            ItemCode = reader.ReadString(body, "item_code"),
            BinCode = reader.ReadString(body, "bin_code"),
            Quantity = reader.ReadDecimal(body, "quantity"),
            LotNumber = reader.ReadString(body, "lot_number"),
        };
    }
}
