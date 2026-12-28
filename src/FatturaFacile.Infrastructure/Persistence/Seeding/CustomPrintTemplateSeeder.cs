// <copyright file="CustomPrintTemplateSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.CustomFields;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>Creates the four read only system print templates of invoices, quotes and delivery notes.</summary>
/// <param name="context">The database.</param>
public sealed class CustomPrintTemplateSeeder(ApplicationDbContext context) : IDataSeeder
{
    private const string Margins = /*lang=json,strict*/ """{"top":15,"right":15,"bottom":18,"left":15}""";
    private const string Fonts = /*lang=json,strict*/ """{"body":"Helvetica","heading":"Helvetica","size":9.5,"source":"system"}""";
    private const string BrandedFonts = /*lang=json,strict*/ """{"body":"Inter","heading":"Montserrat","size":9.5,"source":"google"}""";
    private const string Palette = /*lang=json,strict*/ """{"primary":"#1d4ed8","secondary":"#cbd5e1","accent":"#0f172a"}""";
    private const string BrandedPalette = /*lang=json,strict*/ """{"primary":"#0f766e","secondary":"#99f6e4","accent":"#134e4a"}""";

    /// <inheritdoc/>
    public int Order => 87;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var templates = context.Set<CustomPrintTemplate>();
        var existing = await templates
            .IgnoreQueryFilters()
            .Where(t => t.TenantId == null)
            .Select(t => t.Code)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        templates.AddRange(Definitions().Where(t => !existing.Contains(t.Code, StringComparer.Ordinal)));
        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private static CustomPrintTemplate Template(string documentType, string code, bool isDefault, params object[] blocks) => new()
    {
        DocumentType = documentType,
        Code = code,
        Name = "CUSTOM_FIELDS.TPL." + code + ".name",
        Description = "CUSTOM_FIELDS.TPL." + code + ".description",
        MarginsJson = Margins,
        FontsJson = Fonts,
        PaletteJson = Palette,
        BlocksJson = JsonSerializer.Serialize(blocks),
        IsDefault = isDefault,
        IsSystem = true,
    };

    private static object Block(string id, string type, object? props = null, object? style = null) =>
        new { id, type, props = props ?? new { }, style = style ?? new { } };

    private static object Header() => Block("header", "company_header", new { show_logo = true, logo_height = 18 });

    private static object Rule() => Block("rule-1", "divider", new { thickness = 2 });

    private static object Customer(string title, object? style = null) =>
        Block("customer", "customer_details", new { title_key = title, custom_fields = Array.Empty<string>() }, style);

    private static object Meta(params string[] fields) => Block("meta", "document_meta", new { fields });

    private static object Space() => Block("space-1", "spacer", new { height = 4 });

    private static object Lines() => Block("lines", "line_items", new { zebra = true, show_subtotal = true });

    private static object Totals(params string[] rows) => Block("totals", "totals", new { rows });

    private static object Bank() => Block("bank", "bank_details", new { show_method = true, show_terms = true });

    private static object Footer(string key) => Block("footer", "footer", new { text_key = key, page_numbers = true });

    private static List<CustomPrintTemplate> Definitions()
    {
        var branded = Template(
            "invoice",
            "modern-branded-qr-invoice",
            isDefault: false,
            Header(),
            Customer("bill_to", new { background = "#f0fdfa", padding = 3 }),
            Meta("number", "date", "due_date", "reference"),
            Lines(),
            Totals("net", "tax", "gross", "due"),
            Block("vat", "vat_summary"),
            Block("pension", "pension_withholding"),
            Bank(),
            Footer("footer_thanks"),
            Block("qr", "swiss_qr_bill", new { show_scissors = true, page_break_before = true }));
        branded.FontsJson = BrandedFonts;
        branded.PaletteJson = BrandedPalette;
        return
        [
            Template(
                "invoice",
                "standard-clean-invoice",
                isDefault: true,
                Header(),
                Rule(),
                Customer("bill_to"),
                Meta("number", "date", "due_date", "reference"),
                Space(),
                Lines(),
                Totals("net", "tax", "gross", "due"),
                Block("vat", "vat_summary"),
                Block("pension", "pension_withholding"),
                Bank(),
                Footer("footer_thanks")),
            branded,
            Template(
                "quote",
                "standard-quote",
                isDefault: true,
                Header(),
                Rule(),
                Customer("bill_to"),
                Meta("number", "date", "valid_until", "reference"),
                Space(),
                Lines(),
                Totals("net", "tax", "gross"),
                Block("vat", "vat_summary"),
                Footer("footer_quote_validity")),
            Template(
                "delivery_note",
                "standard-delivery-note",
                isDefault: true,
                Header(),
                Rule(),
                Customer("ship_to"),
                Meta("number", "date", "reference"),
                Space(),
                Block("lines", "line_items", new { columns = new[] { "description", "quantity" }, zebra = true, show_subtotal = false }),
                Footer("footer_delivery_note")),
        ];
    }
}
