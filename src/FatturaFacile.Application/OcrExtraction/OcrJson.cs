// <copyright file="OcrJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json.Nodes;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Builds and reads the JSON documents of the extraction jobs.</summary>
public static class OcrJson
{
    private const int ExcerptLength = 2000;
    private const string DateFormat = "yyyy-MM-dd";

    private static readonly string[] KeyFields = ["invoice_number", "document_date", "total_amount", "currency"];

    /// <summary>Parses a stored JSON document.</summary>
    /// <param name="json">The stored JSON.</param>
    /// <returns>The document, an empty object when there is none.</returns>
    public static JsonNode Parse(string? json) =>
        string.IsNullOrWhiteSpace(json) ? new JsonObject() : JsonNode.Parse(json) ?? new JsonObject();

    /// <summary>Parses a stored JSON document that may be missing.</summary>
    /// <param name="json">The stored JSON.</param>
    /// <returns>The document, or <see langword="null"/> when there is none.</returns>
    public static JsonNode? ParseOptional(string? json) =>
        string.IsNullOrWhiteSpace(json) ? null : JsonNode.Parse(json);

    /// <summary>Builds what the engine read, in the shape of a reviewed document.</summary>
    /// <param name="result">The result of the engine.</param>
    /// <returns>The JSON to store.</returns>
    public static string BuildExtracted(OcrProviderResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        var fields = result.Fields;
        var text = result.Text ?? string.Empty;
        var document = new JsonObject
        {
            ["header"] = new JsonObject
            {
                ["number"] = Field(fields, "invoice_number"),
                ["issue_date"] = Field(fields, "document_date"),
                ["due_date"] = Field(fields, "due_date"),
                ["currency"] = Field(fields, "currency"),
                ["qr_reference"] = Field(fields, "qr_reference"),
            },
            ["vendor"] = new JsonObject
            {
                ["vat_number"] = Field(fields, "vat_number"),
                ["iban"] = Field(fields, "iban"),
            },
            ["totals"] = new JsonObject
            {
                ["net"] = Amount(fields, "net_amount"),
                ["vat"] = Amount(fields, "vat_amount"),
                ["gross"] = Amount(fields, "total_amount"),
            },
            ["lines"] = new JsonArray(),
            ["text_excerpt"] = text.Length > ExcerptLength ? text[..ExcerptLength] : text,
        };
        return document.ToJsonString();
    }

    /// <summary>Gets the confidence of a reading: the confidence of the engine, scaled by how many of the key fields it found.</summary>
    /// <param name="result">The result of the engine.</param>
    /// <returns>The confidence, from 0 to 100.</returns>
    public static decimal Confidence(OcrProviderResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        var found = KeyFields.Count(name => result.Fields.TryGetValue(name, out var value) && !string.IsNullOrWhiteSpace(value));
        var score = Math.Clamp(result.Confidence, 0m, 100m) * found / KeyFields.Length;
        return Math.Round(score, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>Gets the VAT number of the supplier an engine found.</summary>
    /// <param name="result">The result of the engine.</param>
    /// <returns>The VAT number, or <see langword="null"/>.</returns>
    public static string? VendorVatNumber(OcrProviderResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        return Field(result.Fields, "vat_number")?.GetValue<string>();
    }

    /// <summary>Writes a reviewed document.</summary>
    /// <param name="document">The document.</param>
    /// <returns>The JSON to store.</returns>
    public static string WriteReviewed(OcrReviewedDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        var lines = new JsonArray();
        foreach (var line in document.Lines ?? [])
        {
            lines.Add(new JsonObject
            {
                ["description"] = line.Description,
                ["quantity"] = Number(line.Quantity),
                ["unit_price"] = Number(line.UnitPrice),
                ["net_amount"] = Number(line.NetAmount),
                ["vat_rate"] = Number(line.VatRate),
                ["gl_account_id"] = Id(line.GlAccountId),
                ["vat_code_id"] = Id(line.VatCodeId),
                ["cost_center_id"] = Id(line.CostCenterId),
                ["purchase_order_line_id"] = Id(line.PurchaseOrderLineId),
                ["rfq_line_id"] = Id(line.RfqLineId),
                ["source_line_index"] = line.SourceLineIndex is { } index ? JsonValue.Create(index) : null,
            });
        }

        var header = document.Header;
        var totals = document.Totals;
        var reviewed = new JsonObject
        {
            ["category"] = document.Category,
            ["vendor_id"] = Id(document.VendorId),
            ["header"] = new JsonObject
            {
                ["number"] = header?.Number,
                ["issue_date"] = Date(header?.IssueDate),
                ["due_date"] = Date(header?.DueDate),
                ["currency"] = header?.Currency?.ToUpperInvariant(),
                ["qr_reference"] = header?.QrReference,
            },
            ["totals"] = new JsonObject
            {
                ["net"] = Number(totals?.Net),
                ["vat"] = Number(totals?.Vat),
                ["gross"] = Number(totals?.Gross),
            },
            ["lines"] = lines,
            ["purchase_order_ids"] = Ids(document.PurchaseOrderIds),
            ["goods_receipt_ids"] = Ids(document.GoodsReceiptIds),
            ["match_override_reason"] = document.MatchOverrideReason,
            ["expense_category_id"] = Id(document.ExpenseCategoryId),
            ["rfq_id"] = Id(document.RfqId),
            ["warehouse_id"] = Id(document.WarehouseId),
        };
        return reviewed.ToJsonString();
    }

    private static JsonValue? Field(IReadOnlyDictionary<string, string> fields, string name) =>
        fields.TryGetValue(name, out var value) && !string.IsNullOrWhiteSpace(value) ? JsonValue.Create(value.Trim()) : null;

    private static JsonValue? Amount(IReadOnlyDictionary<string, string> fields, string name) =>
        fields.TryGetValue(name, out var value) && decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var amount)
            ? JsonValue.Create(amount)
            : null;

    private static JsonValue? Number(decimal? value) => value is { } number ? JsonValue.Create(number) : null;

    private static JsonValue? Id(Guid? value) => value is { } id ? JsonValue.Create(id.ToString("D")) : null;

    private static JsonValue? Date(DateOnly? value) => value is { } date ? JsonValue.Create(date.ToString(DateFormat, CultureInfo.InvariantCulture)) : null;

    private static JsonArray? Ids(IReadOnlyList<Guid?>? values)
    {
        if (values is null)
        {
            return null;
        }

        var array = new JsonArray();
        foreach (var value in values)
        {
            array.Add(Id(value));
        }

        return array;
    }
}
