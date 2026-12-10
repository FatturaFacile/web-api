// <copyright file="InventoryBookSerializer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace FatturaFacile.Application.Inventory.Book;

/// <summary>
/// Writes and reads the stored payload of an inventory book, computes its checksum and renders the CSV of a book.
/// </summary>
public static class InventoryBookSerializer
{
    /// <summary>
    /// The header line of the CSV of an inventory book.
    /// </summary>
    public const string CsvHeader = "sku;name;uom;warehouse;lot;quantity;unit_cost;total_value;method";

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DictionaryKeyPolicy = JsonNamingPolicy.SnakeCaseLower,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    /// <summary>
    /// Formats a quantity or unit cost with four decimals.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The text.</returns>
    public static string Four(decimal value) => value.ToString("0.0000", CultureInfo.InvariantCulture);

    /// <summary>
    /// Formats an amount with two decimals.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The text.</returns>
    public static string Two(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    /// <summary>
    /// Writes a book as the JSON payload of an export.
    /// </summary>
    /// <param name="book">The book.</param>
    /// <returns>The JSON.</returns>
    public static string Serialize(InventoryBookDto book) => JsonSerializer.Serialize(book, Options);

    /// <summary>
    /// Writes the totals per valuation method as JSON.
    /// </summary>
    /// <param name="breakdown">The totals.</param>
    /// <returns>The JSON.</returns>
    public static string SerializeBreakdown(IReadOnlyDictionary<string, InventoryBookMethodDto> breakdown) => JsonSerializer.Serialize(breakdown, Options);

    /// <summary>
    /// Reads the JSON of the totals per valuation method.
    /// </summary>
    /// <param name="json">The JSON.</param>
    /// <returns>The totals (empty for a blank text).</returns>
    public static IReadOnlyDictionary<string, InventoryBookMethodDto> ReadBreakdown(string json)
    {
        var parsed = string.IsNullOrWhiteSpace(json) ? null : JsonSerializer.Deserialize<Dictionary<string, InventoryBookMethodDto>>(json, Options);
        return parsed ?? [with(StringComparer.Ordinal)];
    }

    /// <summary>
    /// Reads the JSON payload of an export.
    /// </summary>
    /// <param name="payload">The JSON.</param>
    /// <returns>The book.</returns>
    /// <exception cref="JsonException">The payload is empty or not an inventory book.</exception>
    public static InventoryBookDto Deserialize(string payload) =>
        JsonSerializer.Deserialize<InventoryBookDto>(payload, Options) ?? throw new JsonException("The inventory book payload is empty.");

    /// <summary>
    /// Computes the checksum of a payload.
    /// </summary>
    /// <param name="payload">The JSON.</param>
    /// <returns>The SHA-256 as lower-case hexadecimal.</returns>
    public static string Checksum(string payload) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(payload)));

    /// <summary>
    /// Renders the rows of a book as CSV (UTF-8, ";" separator, CRLF line ends, a field with a separator, quote or line break quoted).
    /// </summary>
    /// <param name="book">The book.</param>
    /// <returns>The CSV text.</returns>
    public static string ToCsv(InventoryBookDto book)
    {
        ArgumentNullException.ThrowIfNull(book);
        var builder = new StringBuilder(CsvHeader).Append("\r\n");
        foreach (var row in book.Rows)
        {
            builder.AppendJoin(';', Field(row.Sku), Field(row.Name), Field(row.Uom), Field(row.WarehouseCode ?? row.WarehouseId?.ToString() ?? string.Empty), Field(row.LotNumber ?? string.Empty), Field(row.Quantity), Field(row.UnitCost), Field(row.TotalValue), Field(row.ValuationMethod));
            _ = builder.Append("\r\n");
        }

        return builder.ToString();
    }

    private static string Field(string value) =>
        value.AsSpan().IndexOfAny(";\"\r\n") >= 0 ? "\"" + value.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"" : value;
}
