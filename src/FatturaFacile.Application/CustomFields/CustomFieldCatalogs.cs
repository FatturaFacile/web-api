// <copyright file="CustomFieldCatalogs.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CustomFields.Formula;
using FatturaFacile.Domain.CustomFields;

namespace FatturaFacile.Application.CustomFields;

/// <summary>The closed lists served by the dictionary.</summary>
public static class CustomFieldCatalogs
{
    private static readonly string[] Invoices = ["invoice"];
    private static readonly string[] Priced = ["invoice", "quote"];
    private static readonly string[] Every = ["invoice", "quote", "delivery_note"];

    /// <summary>Gets the printable documents.</summary>
    public static IReadOnlyList<string> DocumentTypes => Every;

    /// <summary>Gets the grid filter operators.</summary>
    public static IReadOnlyList<string> FilterOperators { get; } = ["eq", "neq", "gt", "gte", "lt", "lte", "like", "in", "contains", "empty", "not_empty"];

    /// <summary>Gets the template blocks by type.</summary>
    public static IReadOnlyDictionary<string, CustomFieldBlockDto> Blocks { get; } = new Dictionary<string, CustomFieldBlockDto>(StringComparer.Ordinal)
    {
        ["company_header"] = Block(Every, ("show_logo", true), ("logo_height", 18), ("show_vat", true), ("show_contacts", true)),
        ["customer_details"] = Block(Every, ("title_key", "bill_to"), ("show_vat", true), ("show_fiscal_code", true), ("custom_fields", Array.Empty<string>())),
        ["document_meta"] = Block(Every, ("fields", new[] { "number", "date", "due_date", "reference" })),
        ["line_items"] = Block(Every, ("columns", new[] { "description", "quantity", "unit_price", "discount_percentage", "tax_rate", "line_total" }), ("show_subtotal", true), ("zebra", true)),
        ["totals"] = Block(Priced, ("rows", new[] { "net", "tax", "gross", "due" })),
        ["vat_summary"] = Block(Priced),
        ["pension_withholding"] = Block(Invoices),
        ["bank_details"] = Block(Priced, ("show_method", true), ("show_terms", true)),
        ["swiss_qr_bill"] = Block(Invoices, ("show_scissors", true), ("page_break_before", true)),
        ["rich_text"] = Block(Every, ("html", string.Empty)),
        ["custom_html"] = Block(Every, ("html", string.Empty)),
        ["divider"] = Block(Every, ("thickness", 1)),
        ["spacer"] = Block(Every, ("height", 8)),
        ["footer"] = Block(Every, ("text_key", string.Empty), ("html", string.Empty), ("page_numbers", true)),
    };

    /// <summary>Gets the variables a template can read, by group.</summary>
    public static IReadOnlyDictionary<string, IReadOnlyList<string>> Variables { get; } = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
    {
        ["document"] = ["number", "type", "date", "due_date", "valid_until", "currency", "notes", "custom_text"],
        ["tenant"] = ["name", "vat_number", "fiscal_code", "iban", "email", "phone", "website"],
        ["customer"] = ["name", "vat_number", "fiscal_code", "email", "phone"],
        ["totals"] = ["net", "fund", "tax", "gross", "rounding", "stamp_duty", "withholding_tax", "enasarco", "split_payment", "due", "paid", "balance"],
        ["payment"] = ["method", "terms", "bank_name", "iban"],
        ["line"] = ["description", "quantity", "unit_price", "tax_rate", "discount_percentage", "line_total"],
        ["qr"] = ["iban", "reference", "currency", "amount", "message"],
    };

    /// <summary>Builds the lists.</summary>
    /// <returns>The lists.</returns>
    public static CustomFieldCatalogsDto Build() => new(
        [.. CustomFieldEntities.All.Select(e => new CustomFieldEntityDto(e, CustomFieldEntities.StandardFields(e)))],
        CustomFieldTypes.All,
        CustomFieldReferences.Targets,
        ConditionRuleInspector.Operators,
        FilterOperators,
        FormulaFunctions.All,
        DocumentTypes,
        Blocks,
        Variables,
        ["A4", "A5", "Letter", "Legal"],
        ["it", "de", "fr", "en"]);

    private static CustomFieldBlockDto Block(string[] documents, params (string Name, object Value)[] props) =>
        new(props.ToDictionary(p => p.Name, p => p.Value, StringComparer.Ordinal), documents);
}
