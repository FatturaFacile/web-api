// <copyright file="LotRecallCsvWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// Writes a recall dossier as CSV (the legacy "LotRecallService@exportCsv"): a UTF-8 byte order mark for Excel, then the lot,
/// the key figures, the affected customers and the warehouse stock.
/// </summary>
public static class LotRecallCsvWriter
{
    private static readonly char[] QuotedCharacters = [',', '"', '\\', '\n', '\r', '\t', ' '];

    /// <summary>
    /// Writes the CSV of a dossier.
    /// </summary>
    /// <param name="report">The dossier.</param>
    /// <returns>The CSV text, starting with the byte order mark.</returns>
    public static string Write(LotRecallReportDto report)
    {
        ArgumentNullException.ThrowIfNull(report);
        var builder = new StringBuilder("\uFEFF");
        Row(builder, "REGULATORY RECALL DOSSIER", report.LotNumber, "Generated At", report.GeneratedAt.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture));
        Row(builder, "SKU", report.Sku, "Item", report.ItemName, "Compliance Status", report.ComplianceStatus);
        Row(builder, "Block Reason", report.BlockReason, "Supplier", report.SupplierName, "CoA Reference", report.CoaReference);
        Row(builder);
        Row(builder, "KPI SUMMARY");
        Row(builder, "Total Received", "Total Produced", "Consumed in Production", "Total Shipped", "Remaining On Hand", "Quarantined/Blocked Qty", "Affected Customers", "Affected DDTs");
        var kpis = report.Kpis;
        Row(
            builder,
            Number(kpis.TotalReceived),
            Number(kpis.TotalProduced),
            Number(kpis.TotalConsumedInProduction),
            Number(kpis.TotalShipped),
            Number(kpis.RemainingOnHand),
            Number(kpis.QuarantinedOrBlockedQty),
            kpis.AffectedCustomersCount.ToString(CultureInfo.InvariantCulture),
            kpis.AffectedDdtsCount.ToString(CultureInfo.InvariantCulture));
        Row(builder);
        Row(builder, "AFFECTED CUSTOMERS & DELIVERIES");
        Row(builder, "Customer", "VAT Number", "Email", "DDT Number", "DDT Date", "Invoice Number", "Invoice Date", "Lot Number", "SKU", "Item", "Quantity Delivered");
        foreach (var delivery in report.CustomerDeliveries)
        {
            Row(
                builder,
                delivery.CustomerName,
                delivery.CustomerVat,
                delivery.CustomerEmail,
                delivery.DdtNumber,
                delivery.DdtDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                delivery.InvoiceNumber,
                delivery.InvoiceDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                delivery.LotNumber,
                delivery.Sku,
                delivery.ItemName,
                Number(delivery.QuantityDelivered));
        }

        Row(builder);
        Row(builder, "WAREHOUSE STOCK BREAKDOWN");
        Row(builder, "Lot Number", "SKU", "Item", "Compliance Status", "Warehouse", "Bin Code", "On Hand", "Reserved", "Available");
        foreach (var row in report.WarehouseBreakdown)
        {
            var stock = row.Stock;
            Row(
                builder,
                row.LotNumber,
                row.Sku,
                row.ItemName,
                row.ComplianceStatus,
                stock.WarehouseName ?? stock.WarehouseId?.ToString(),
                stock.BinCode ?? stock.BinBarcode,
                Number(stock.OnHand),
                Number(stock.Reserved),
                Number(stock.Available));
        }

        return builder.ToString();
    }

    private static string Number(decimal value) => value.ToString("0.0000", CultureInfo.InvariantCulture);

    private static void Row(StringBuilder builder, params string?[] fields)
    {
        for (var index = 0; index < fields.Length; index++)
        {
            if (index > 0)
            {
                _ = builder.Append(',');
            }

            _ = builder.Append(Escape(fields[index] ?? string.Empty));
        }

        _ = builder.Append('\n');
    }

    private static string Escape(string field) =>
        field.IndexOfAny(QuotedCharacters) < 0 ? field : "\"" + field.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"";
}
