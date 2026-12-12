// <copyright file="RepairPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Repairs;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Reads the JSON bodies and queries of the repair order and warranty endpoints.
/// </summary>
public static class RepairPayload
{
    /// <summary>
    /// Reads the body that opens a repair.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="reader">The field reader.</param>
    /// <returns>The command.</returns>
    public static OpenRepairOrderCommand Open(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new OpenRepairOrderCommand
        {
            StockSerialNumberId = reader.ReadGuid(body, "stock_serial_number_id"),
            ContactId = reader.ReadGuid(body, "contact_id"),
            FaultDescription = reader.ReadString(body, "fault_description"),
        };
    }

    /// <summary>
    /// Reads the body that moves a repair to another status.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="reader">The field reader.</param>
    /// <param name="id">The repair.</param>
    /// <returns>The command.</returns>
    public static AdvanceRepairOrderCommand Advance(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new AdvanceRepairOrderCommand(id)
        {
            Status = reader.ReadString(body, "status"),
            Diagnosis = reader.ReadString(body, "diagnosis"),
            Resolution = reader.ReadString(body, "resolution"),
            LabourAmount = reader.ReadDecimal(body, "labour_amount"),
        };
    }

    /// <summary>
    /// Reads the body that adds a spare part to a repair.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="reader">The field reader.</param>
    /// <param name="id">The repair.</param>
    /// <returns>The command.</returns>
    public static AddRepairPartCommand AddPart(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new AddRepairPartCommand(id)
        {
            StockItemId = reader.ReadGuid(body, "stock_item_id"),
            Quantity = reader.ReadDecimal(body, "quantity"),
            SourceBinId = reader.ReadGuid(body, "source_bin_id"),
            LotId = reader.ReadGuid(body, "lot_id"),
        };
    }

    /// <summary>
    /// Reads the body that invoices a repair.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="reader">The field reader.</param>
    /// <param name="id">The repair.</param>
    /// <returns>The command.</returns>
    public static InvoiceRepairOrderCommand Invoice(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        var parts = reader.ReadArray(body, "parts");
        return new InvoiceRepairOrderCommand(id)
        {
            TaxRate = reader.ReadDecimal(body, "tax_rate"),
            Date = reader.ReadDateOnly(body, "date"),
            Currency = reader.ReadString(body, "currency"),
            Parts = parts.HasValue && parts.Value is not null
                ? new Optional<IReadOnlyList<RepairInvoicePartInput>?>([.. parts.Value.Select((part, index) => InvoicePart(part, index, reader))])
                : default,
        };
    }

    /// <summary>
    /// Reads the query of a warranty lookup.
    /// </summary>
    /// <param name="query">The query string as an object.</param>
    /// <param name="reader">The field reader.</param>
    /// <returns>The query.</returns>
    public static LookupWarrantyQuery Lookup(JsonElement query, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new LookupWarrantyQuery { SerialNumber = reader.ReadString(query, "serial_number") };
    }

    private static RepairInvoicePartInput InvoicePart(JsonElement element, int index, JsonFieldReader reader)
    {
        var prefix = "parts." + index.ToString(CultureInfo.InvariantCulture) + ".";
        return new RepairInvoicePartInput(
            reader.ReadGuid(element, "line_id", prefix + "line_id"),
            reader.ReadDecimal(element, "unit_price", prefix + "unit_price"),
            reader.ReadDecimal(element, "tax_rate", prefix + "tax_rate"));
    }
}
