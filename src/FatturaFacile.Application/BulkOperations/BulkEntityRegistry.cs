// <copyright file="BulkEntityRegistry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Every entity the bulk engine knows.</summary>
public static class BulkEntityRegistry
{
    /// <summary>Gets the definitions in display order.</summary>
    public static IReadOnlyList<BulkEntityDefinition> All { get; } =
    [
        Contacts("customers"),
        Contacts("suppliers"),
        Products(),
        ProductCategories(),
        ChartOfAccounts(),
        VatCodes(),
        PaymentTerms(),
        Warehouses(),
        Employees(),
        Assets(),
        Invoices(),
        JournalEntries(),
    ];

    /// <summary>Finds a definition.</summary>
    /// <param name="key">The entity key.</param>
    /// <returns>The definition, or null.</returns>
    public static BulkEntityDefinition? Find(string? key) => All.FirstOrDefault(e => string.Equals(e.Key, key, StringComparison.Ordinal));

    private static Dictionary<string, IReadOnlyList<string>> Keys(params (string Code, string[] Fields)[] entries) =>
        entries.ToDictionary(k => k.Code, k => (IReadOnlyList<string>)k.Fields, StringComparer.Ordinal);

    private static BulkField Text(string name, int? maxLength, string example) => new(name) { MaxLength = maxLength, Example = example };

    private static BulkField Typed(string name, BulkFieldType type, string example) => new(name, type) { Example = example };

    private static BulkEntityDefinition Contacts(string key) => new(
        key,
        [
            Text("company_name", 255, "Rossi SA"),
            Text("first_name", 100, "Anna"),
            Text("last_name", 100, "Rossi"),
            new("email", BulkFieldType.Email) { MaxLength = 255, Example = "info@rossi.example" },
            new("phone", BulkFieldType.Phone) { MaxLength = 50, Example = "+41 91 123 45 67" },
            new("country") { MaxLength = 2, Example = "CH", Default = "IT", BulkUpdatable = true },
            new("vat_number", BulkFieldType.Vat) { MaxLength = 30, Example = "IT01234567890" },
            new("uid_number", BulkFieldType.Vat) { MaxLength = 30, Example = "CHE-123.456.789" },
            new("fiscal_code", BulkFieldType.FiscalCode) { MaxLength = 20, Example = "RSSMRA80A01H501U" },
            Text("sdi_code", 7, "0000000"),
            new("pec", BulkFieldType.Email) { MaxLength = 255, Example = "rossi@pec.example" },
            new("iban", BulkFieldType.Iban) { MaxLength = 34, Example = "CH9300762011623852957", Filterable = false },
            new("qr_iban", BulkFieldType.Iban) { MaxLength = 34, Example = "CH4431999123000889012", Filterable = false },
            new("payment_terms_days", BulkFieldType.WholeNumber) { Min = 0, Max = 365, Example = "30", Default = "30", BulkUpdatable = true },
            new("payment_term_code", BulkFieldType.Lookup) { MaxLength = 20, Example = "NET30", BulkUpdatable = true, LookupEntity = "payment_terms", LookupColumn = "payment_term_id" },
        ])
    {
        DedupeKeys = Keys(
            ("vat_number", ["vat_number"]),
            ("fiscal_code", ["fiscal_code"]),
            ("uid_number", ["uid_number"]),
            ("email", ["email"]),
            ("name_country", ["company_name", "country"])),
        AtLeastOne = ["company_name", "last_name"],
        QualityChecks = ["missing_fiscal_identifier", "invalid_iban", "invalid_vat", "invalid_fiscal_code"],
    };

    private static BulkEntityDefinition Products() => new(
        "products",
        [
            new("sku") { Required = true, MaxLength = 50, Example = "SKU-001" },
            Text("barcode", 50, "7612345678900"),
            new("name") { Required = true, MaxLength = 255, Example = "Consulting hour" },
            Text("description", 2000, "Hourly consulting"),
            new("unit_measure") { MaxLength = 20, Example = "PZ", Default = "PZ" },
            new("cost_price", BulkFieldType.Number) { Min = 0, Example = "40.00", BulkUpdatable = true },
            new("sale_price", BulkFieldType.Number) { Min = 0, Example = "80.00", BulkUpdatable = true },
            new("tax_rate", BulkFieldType.Number) { Min = 0, Max = 100, Example = "22", Default = "22", BulkUpdatable = true },
            new("track_inventory", BulkFieldType.Flag) { Example = "true", Default = "true" },
            new("is_active", BulkFieldType.Flag) { Example = "true", Default = "true", BulkUpdatable = true },
            new("min_stock", BulkFieldType.Number) { Min = 0, Example = "5" },
            new("category_name", BulkFieldType.Lookup) { MaxLength = 100, Example = "Services", BulkUpdatable = true, LookupEntity = "product_categories", LookupColumn = "category_id" },
        ])
    {
        DedupeKeys = Keys(("sku", ["sku"]), ("barcode", ["barcode"]), ("name", ["name"])),
        QualityChecks = ["price_outlier", "quantity_outlier"],
    };

    private static BulkEntityDefinition ProductCategories() => new(
        "product_categories",
        [
            new("name") { Required = true, MaxLength = 100, Example = "Services" },
            new("parent_name", BulkFieldType.Lookup) { MaxLength = 100, Example = "Root", LookupEntity = "product_categories", LookupColumn = "parent_id" },
        ])
    {
        DedupeKeys = Keys(("name", ["name"])),
    };

    private static BulkEntityDefinition ChartOfAccounts() => new(
        "chart_of_accounts",
        [
            new("code") { Required = true, MaxLength = 50, Example = "1000" },
            new("name") { Required = true, MaxLength = 255, Example = "Cash" },
            new("type", BulkFieldType.Choice) { Required = true, Example = "asset", AcceptedValues = LedgerAccountTypes.All, BulkUpdatable = true },
            Text("standard", 50, "it_general_ledger"),
            Text("description", 2000, "Cash on hand"),
            Text("currency", 3, "CHF"),
            new("is_active", BulkFieldType.Flag) { Example = "true", Default = "true", BulkUpdatable = true },
            new("is_postable", BulkFieldType.Flag) { Example = "true", BulkUpdatable = true },
            new("parent_code", BulkFieldType.Lookup) { MaxLength = 50, Example = "1", LookupEntity = "chart_of_accounts", LookupColumn = "parent_account_id" },
        ])
    {
        DedupeKeys = Keys(("code", ["code"])),
    };

    private static BulkEntityDefinition VatCodes() => new(
        "vat_codes",
        [
            new("code") { Required = true, MaxLength = 30, Example = "IVA22" },
            new("country_iso") { Required = true, MaxLength = 2, Example = "IT" },
            new("rate", BulkFieldType.Number) { Required = true, Min = 0, Max = 100, Example = "22", BulkUpdatable = true },
            Text("description", 255, "Standard rate"),
            Text("nature", 30, "N1"),
            new("is_split_payment", BulkFieldType.Flag) { Example = "false", Default = "false" },
            new("is_reverse_charge", BulkFieldType.Flag) { Example = "false", Default = "false" },
            new("is_active", BulkFieldType.Flag) { Example = "true", Default = "true", BulkUpdatable = true },
        ])
    {
        DedupeKeys = Keys(("code_country", ["code", "country_iso"])),
    };

    private static BulkEntityDefinition PaymentTerms() => new(
        "payment_terms",
        [
            new("code") { Required = true, MaxLength = 20, Example = "NET30" },
            new("name") { Required = true, MaxLength = 100, Example = "Net 30 days" },
            new("days", BulkFieldType.WholeNumber) { Min = 0, Max = 365, Example = "30", BulkUpdatable = true },
            new("end_of_month", BulkFieldType.Flag) { Example = "false", Default = "false" },
            new("discount_percent", BulkFieldType.Number) { Min = 0, Max = 100, Example = "2", BulkUpdatable = true },
            new("discount_days", BulkFieldType.WholeNumber) { Min = 0, Max = 365, Example = "10" },
        ])
    {
        DedupeKeys = Keys(("code", ["code"])),
    };

    private static BulkEntityDefinition Warehouses() => new(
        "warehouses",
        [
            new("code") { Required = true, MaxLength = 50, Example = "WH-MAIN" },
            new("name") { Required = true, MaxLength = 255, Example = "Main warehouse" },
            Text("address", 255, "Via Roma 1"),
            Text("city", 120, "Lugano"),
            Typed("postal_code", BulkFieldType.PostalCode, "6900"),
            Text("country", 2, "CH"),
            new("is_active", BulkFieldType.Flag) { Example = "true", Default = "true", BulkUpdatable = true },
        ])
    {
        DedupeKeys = Keys(("code", ["code"])),
    };

    private static BulkEntityDefinition Employees() => new(
        "employees",
        [
            Text("employee_number", 50, "EMP-001"),
            Text("first_name", 100, "Anna"),
            Text("last_name", 100, "Rossi"),
            Typed("work_email", BulkFieldType.Email, "anna.rossi@example.com"),
            Typed("hire_date", BulkFieldType.Date, "2026-01-15"),
            Typed("termination_date", BulkFieldType.Date, string.Empty),
            Typed("base_salary", BulkFieldType.Number, "65000.00"),
            Text("currency", 3, "CHF"),
        ])
    {
        Importable = false,
        DedupeKeys = Keys(("employee_number", ["employee_number"])),
    };

    private static BulkEntityDefinition Assets() => new(
        "assets",
        [
            Text("asset_number", 60, "FA-0001"),
            Text("name", 255, "Laptop"),
            Text("serial_number", 120, "SN-123"),
            Text("status", 30, "in_service"),
            Typed("acquisition_date", BulkFieldType.Date, "2026-01-10"),
            Text("currency", 3, "CHF"),
            Typed("acquisition_cost", BulkFieldType.Number, "1500.00"),
            Typed("carrying_amount", BulkFieldType.Number, "1200.00"),
            Typed("useful_life_years", BulkFieldType.WholeNumber, "5"),
        ])
    {
        Importable = false,
        DedupeKeys = Keys(("asset_number", ["asset_number"])),
    };

    private static BulkEntityDefinition Invoices() => new(
        "invoices",
        [
            Text("invoice_number", maxLength: null, "2026/0001"),
            Text("invoice_type", maxLength: null, "sales"),
            Typed("date", BulkFieldType.Date, "2026-03-01"),
            Typed("due_date", BulkFieldType.Date, "2026-03-31"),
            Text("currency", 3, "CHF"),
            Typed("total_net", BulkFieldType.Number, "100.00"),
            Typed("total_tax", BulkFieldType.Number, "8.10"),
            Typed("total_gross", BulkFieldType.Number, "108.10"),
            Text("payment_status", maxLength: null, "unpaid"),
            Text("status", maxLength: null, "issued"),
            Text("notes", maxLength: null, string.Empty),
        ])
    {
        Importable = false,
        DedupeKeys = Keys(("invoice_number", ["invoice_number"])),
    };

    private static BulkEntityDefinition JournalEntries() => new(
        "journal_entries",
        [
            Text("entry_number", maxLength: null, "JE-0001"),
            Typed("posting_date", BulkFieldType.Date, "2026-03-01"),
            Typed("document_date", BulkFieldType.Date, "2026-03-01"),
            Text("journal_type", maxLength: null, "general"),
            Text("description", maxLength: null, "Opening balance"),
            Text("status", maxLength: null, "posted"),
            Typed("total_amount", BulkFieldType.Number, "1000.00"),
        ])
    {
        Importable = false,
        DedupeKeys = Keys(("entry_number", ["entry_number"])),
    };
}
