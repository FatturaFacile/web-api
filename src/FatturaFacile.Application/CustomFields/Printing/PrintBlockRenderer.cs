// <copyright file="PrintBlockRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>
/// Turns the blocks of a template into the parts of a page. Labels come from the "t" map of the data (the seeded
/// CUSTOM_FIELDS.LBL texts); the free texts go through the template engine and then the HTML sanitizer.
/// </summary>
public static class PrintBlockRenderer
{
    private static readonly string[] DateFields = ["date", "due_date", "valid_until"];
    private static readonly string[] StrongTotals = ["gross", "due"];
    private static readonly string[] LineColumns = ["description", "quantity", "unit_price", "discount_percentage", "tax_rate", "line_total"];

    /// <summary>Writes every visible block of a template.</summary>
    /// <param name="layout">The template.</param>
    /// <param name="data">The document.</param>
    /// <param name="writer">The output.</param>
    public static void Render(PrintTemplateLayout layout, PrintDocumentData data, IPrintBlockWriter writer)
    {
        ArgumentNullException.ThrowIfNull(layout);
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(writer);
        if (layout.Blocks.ValueKind != JsonValueKind.Array)
        {
            return;
        }

        for (var index = 0; index < layout.Blocks.GetArrayLength() && index < PrintTemplateRules.MaxBlocks; index++)
        {
            var block = layout.Blocks[index];
            var type = PrintJson.Text(block, "type");
            if (!CustomFieldCatalogs.Blocks.ContainsKey(type) || !ConditionEvaluator.Passes(PrintJson.Get(block, "visibility"), data.Variables))
            {
                continue;
            }

            var empty = CustomFieldJson.ParseObject(json: null);
            writer.Begin(type, PrintJson.Text(block, "id"), PrintJson.Get(block, "style") ?? empty);
            Write(type, PrintJson.Get(block, "props") ?? empty, data, writer);
            writer.End();
        }
    }

    private static void Write(string type, JsonElement props, PrintDocumentData data, IPrintBlockWriter writer)
    {
        switch (type)
        {
            case "company_header":
                Header(props, data, writer);
                break;
            case "customer_details":
                Customer(props, data, writer);
                break;
            case "document_meta":
                Meta(props, data, writer);
                break;
            case "line_items":
                Lines(props, data, writer);
                break;
            case "totals":
                Totals(props, data, writer);
                break;
            case "vat_summary":
                VatSummary(data, writer);
                break;
            case "pension_withholding":
                Charges(data, writer);
                break;
            case "bank_details":
                Bank(props, data, writer);
                break;
            case "swiss_qr_bill":
                if (data.QrBill is not null)
                {
                    writer.QrSlip(data, PrintJson.Flag(props, "show_scissors", fallback: true), PrintJson.Flag(props, "page_break_before", fallback: true));
                }

                break;
            case "rich_text":
            case "custom_html":
                writer.RichText(Free(props, data));
                break;
            case "divider":
                writer.Divider(PrintJson.Clamped(props, "thickness", 1, 0, 10));
                break;
            case "spacer":
                writer.Spacer(PrintJson.Clamped(props, "height", 8, 0, 250));
                break;
            default:
                Footer(props, data, writer);
                break;
        }
    }

    private static string Free(JsonElement props, PrintDocumentData data) =>
        PrintHtmlSanitizer.Html(PrintTemplateEngine.Render(PrintJson.Text(props, "html"), data.Variables));

    private static object? Read(PrintDocumentData data, string path) => PrintTemplateEngine.Lookup(path, data.Variables);

    private static string Text(PrintDocumentData data, string path) => CustomFieldScalars.Text(Read(data, path));

    private static string Label(PrintDocumentData data, string key) => Read(data, "t") is IReadOnlyDictionary<string, object?> labels && labels.GetValueOrDefault(key) is string text ? text : key;

    private static string Format(PrintDocumentData data, string filter, object? value) =>
        CustomFieldScalars.Text(PrintTemplateEngine.Filter(filter, value, data.Variables));

    private static List<string> Strings(PrintDocumentData data, string path) =>
        Read(data, path) is IEnumerable<object?> list ? [.. list.Select(CustomFieldScalars.Text).Where(t => t.Length > 0)] : [];

    private static List<IReadOnlyDictionary<string, object?>> LineRows(PrintDocumentData data) =>
        Read(data, "lines") is IEnumerable<object?> list ? [.. list.OfType<IReadOnlyDictionary<string, object?>>()] : [];

    private static decimal Amount(object? value) => CustomFieldScalars.TryNumber(value, out var number) ? (decimal)number : 0m;

    private static void Header(JsonElement props, PrintDocumentData data, IPrintBlockWriter writer)
    {
        var lines = Strings(data, "tenant.address_lines");
        if (PrintJson.Flag(props, "show_vat", fallback: true))
        {
            lines.Add(Text(data, "tenant.vat_number"));
        }

        if (PrintJson.Flag(props, "show_contacts", fallback: true))
        {
            lines.AddRange([Text(data, "tenant.email"), Text(data, "tenant.phone")]);
        }

        writer.Header(
            PrintJson.Flag(props, "show_logo", fallback: true) ? data.Logo : null,
            PrintJson.Clamped(props, "logo_height", 18, 5, 60),
            Text(data, "tenant.name"),
            [.. lines.Where(l => l.Length > 0)]);
    }

    private static void Customer(JsonElement props, PrintDocumentData data, IPrintBlockWriter writer)
    {
        var lines = new List<string> { Text(data, "customer.name") };
        lines.AddRange(Strings(data, "customer.address_lines"));
        foreach (var (flag, field) in new[] { ("show_vat", "vat_number"), ("show_fiscal_code", "fiscal_code") })
        {
            var value = Text(data, "customer." + field);
            if (PrintJson.Flag(props, flag, fallback: true) && value.Length > 0)
            {
                lines.Add(Label(data, field) + ": " + value);
            }
        }

        foreach (var key in PrintJson.Texts(props, "custom_fields", []))
        {
            var value = Read(data, "customer.custom_fields_display." + key) ?? Read(data, "customer.custom_fields." + key);
            var text = value switch
            {
                bool flag => flag ? "\u2713" : "\u2014",
                IEnumerable<object?> many => string.Join(", ", many.Select(CustomFieldScalars.Text)),
                _ => CustomFieldScalars.Text(value),
            };
            if (text.Length > 0)
            {
                var label = Text(data, "customer.custom_field_labels." + key);
                lines.Add((label.Length > 0 ? label : key) + ": " + text);
            }
        }

        var title = PrintJson.Text(props, "title_key");
        writer.Box(Label(data, title.Length > 0 ? title : "bill_to"), lines);
    }

    private static void Meta(JsonElement props, PrintDocumentData data, IPrintBlockWriter writer)
    {
        var rows = new List<PrintRow>();
        foreach (var field in PrintJson.Texts(props, "fields", ["number", "date", "due_date", "reference"]))
        {
            var value = Read(data, "document." + field);
            var text = DateFields.Contains(field, StringComparer.Ordinal) ? Format(data, "date", value) : CustomFieldScalars.Text(value);
            if (text.Length > 0)
            {
                rows.Add(new PrintRow(Label(data, "meta_" + field), text));
            }
        }

        writer.Rows(title: null, rows);
    }

    private static void Lines(JsonElement props, PrintDocumentData data, IPrintBlockWriter writer)
    {
        List<string> columns = [.. PrintJson.Texts(props, "columns", LineColumns).Where(c => LineColumns.Contains(c, StringComparer.Ordinal)).Distinct(StringComparer.Ordinal)];
        if (columns.Count == 0)
        {
            return;
        }

        var lines = LineRows(data);
        var rows = lines.ConvertAll(line => (IReadOnlyList<string>)columns.ConvertAll(column => Cell(data, column, line.GetValueOrDefault(column))));
        var subtotal = PrintJson.Flag(props, "show_subtotal", fallback: true) && columns.Contains("line_total", StringComparer.Ordinal)
            ? new PrintRow(Label(data, "subtotal"), Format(data, "money", lines.Sum(l => Amount(l.GetValueOrDefault("line_total")))), Strong: true)
            : null;
        writer.Table(
            title: null,
            columns.ConvertAll(c => new PrintColumn(Label(data, "col_" + c), !string.Equals(c, "description", StringComparison.Ordinal))),
            rows,
            subtotal,
            PrintJson.Flag(props, "zebra", fallback: true));
    }

    private static string Cell(PrintDocumentData data, string column, object? value) => column switch
    {
        "unit_price" or "line_total" => Format(data, "money", value),
        "quantity" => Format(data, "number", value),
        "tax_rate" or "discount_percentage" => Amount(value) > 0m ? Format(data, "number", value) + " %" : string.Empty,
        _ => CustomFieldScalars.Text(value),
    };

    private static void Totals(JsonElement props, PrintDocumentData data, IPrintBlockWriter writer)
    {
        var rows = new List<PrintRow>();
        foreach (var row in PrintJson.Texts(props, "rows", ["net", "tax", "gross", "due"]))
        {
            if (Read(data, "totals." + row) is { } value)
            {
                rows.Add(new PrintRow(Label(data, "total_" + row), Format(data, "money", value), StrongTotals.Contains(row, StringComparer.Ordinal)));
            }
        }

        writer.Rows(title: null, rows);
    }

    private static void VatSummary(PrintDocumentData data, IPrintBlockWriter writer)
    {
        var rows = LineRows(data)
            .GroupBy(l => Amount(l.GetValueOrDefault("tax_rate")))
            .OrderBy(g => g.Key)
            .Select(g => VatRow(data, g.Key, g.Sum(l => Amount(l.GetValueOrDefault("line_total")))))
            .ToList();
        writer.Table(
            Label(data, "vat_summary"),
            [new PrintColumn(Label(data, "vat_rate"), Right: true), new PrintColumn(Label(data, "vat_base"), Right: true), new PrintColumn(Label(data, "vat_amount"), Right: true)],
            rows,
            footer: null,
            zebra: false);
    }

    private static List<string> VatRow(PrintDocumentData data, decimal rate, decimal taxable) =>
    [
        Format(data, "number", rate) + " %",
        Format(data, "money", taxable),
        Format(data, "money", Math.Round(taxable * rate / 100m, 2, MidpointRounding.AwayFromZero)),
    ];

    private static void Charges(PrintDocumentData data, IPrintBlockWriter writer)
    {
        var rows = new List<PrintRow>();
        foreach (var row in new[] { "fund", "withholding_tax", "enasarco", "stamp_duty" })
        {
            if (Amount(Read(data, "totals." + row)) != 0m)
            {
                rows.Add(new PrintRow(Label(data, row), Format(data, "money", Read(data, "totals." + row))));
            }
        }

        writer.Rows(title: null, rows);
    }

    private static void Bank(JsonElement props, PrintDocumentData data, IPrintBlockWriter writer)
    {
        var rows = new List<PrintRow>();
        foreach (var (field, label, shown) in new[]
        {
            ("bank_name", "bank_name", true),
            ("iban", "iban", true),
            ("method", "payment_method", PrintJson.Flag(props, "show_method", fallback: true)),
            ("terms", "payment_terms", PrintJson.Flag(props, "show_terms", fallback: true)),
        })
        {
            var value = Text(data, "payment." + field);
            if (shown && value.Length > 0)
            {
                rows.Add(new PrintRow(Label(data, label), value));
            }
        }

        if (rows.Count > 0)
        {
            writer.Rows(Label(data, "bank_details"), rows);
        }
    }

    private static void Footer(JsonElement props, PrintDocumentData data, IPrintBlockWriter writer)
    {
        var key = PrintJson.Text(props, "text_key");
        writer.Footer(
            key.Length > 0 ? Label(data, key) : string.Empty,
            Free(props, data),
            Text(data, "branding.footer"),
            PrintJson.Flag(props, "page_numbers", fallback: true));
    }
}
