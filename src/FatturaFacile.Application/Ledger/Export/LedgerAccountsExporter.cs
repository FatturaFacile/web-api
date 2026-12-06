// <copyright file="LedgerAccountsExporter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Xml.Linq;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Export;

/// <summary>
/// Audit-ready export of the chart of accounts and of the cross-standard mappings in Excel, CSV and XML (Laravel
/// "ChartOfAccountsExporter"). Spreadsheet cells that would run as a formula are neutralized with a leading apostrophe.
/// </summary>
public static class LedgerAccountsExporter
{
    private const string TrueText = "true";
    private const string FalseText = "false";
    private const string AllocationFormat = "0.0000";
    private const int LevelColumn = 5;

    private static readonly char[] FormulaPrefixes = ['=', '+', '-', '@', '\t', '\r'];

    /// <summary>
    /// Gets the columns of the accounts sheet and of the CSV file.
    /// </summary>
    public static IReadOnlyList<string> AccountColumns { get; } =
    [
        "account_code",
        "account_name",
        "description",
        "account_type",
        "normal_balance",
        "level",
        "hierarchy_path",
        "parent_account_code",
        "is_postable",
        "is_active",
        "is_system",
        "open_items_enabled",
        "vat_code",
        "default_cost_center",
        "allowed_currencies",
        "template_code",
        "statutory_code",
        "mapped_targets",
    ];

    /// <summary>
    /// Gets the columns of the mappings sheet.
    /// </summary>
    public static IReadOnlyList<string> MappingColumns { get; } =
    [
        "source_account_code",
        "source_account_name",
        "source_standard",
        "target_standard",
        "target_account_code",
        "target_account_name",
        "mapping_type",
        "is_bidirectional",
        "allocation_percentage",
        "is_active",
        "notes",
    ];

    /// <summary>
    /// Neutralizes a cell that a spreadsheet would run as a formula (Laravel "CsvFormulaNeutralizer").
    /// </summary>
    /// <param name="value">The cell text.</param>
    /// <returns>The text, preceded by an apostrophe when it starts like a formula and is not a number.</returns>
    public static string Neutralize(string? value)
    {
        var text = value ?? string.Empty;
        return text.Length > 0
            && Array.IndexOf(FormulaPrefixes, text[0]) >= 0
            && !decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out _)
                ? "'" + text
                : text;
    }

    /// <summary>
    /// Builds the CSV file: semicolon separated, every cell quoted, UTF-8 with a byte order mark, one row per account.
    /// </summary>
    /// <param name="data">The data to export.</param>
    /// <returns>The bytes of the file.</returns>
    public static byte[] ToCsv(LedgerExportData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        var text = new StringBuilder();
        _ = text.Append(CsvLine(AccountColumns)).Append("\r\n");
        foreach (var account in data.Accounts)
        {
            _ = text.Append(CsvLine(AccountRow(account, data))).Append("\r\n");
        }

        return [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(text.ToString())];
    }

    /// <summary>
    /// Builds the Excel workbook: the sheet "Chart of Accounts" and the sheet "Account Mappings".
    /// </summary>
    /// <param name="data">The data to export.</param>
    /// <returns>The bytes of the ".xlsx" file.</returns>
    public static byte[] ToXlsx(LedgerExportData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        IReadOnlyList<IReadOnlyList<object?>> accountRows =
        [
            .. data.Accounts.Select(account =>
            {
                var row = AccountRow(account, data);
                return (IReadOnlyList<object?>)[.. row.Select((cell, index) => index == LevelColumn ? (object?)int.Parse(cell, CultureInfo.InvariantCulture) : Neutralize(cell))];
            }),
        ];
        IReadOnlyList<IReadOnlyList<object?>> mappingRows = [.. data.Mappings.Select(m => MappingCells(m, data))];
        return new XlsxWorkbookWriter()
            .AddSheet("Chart of Accounts", AccountColumns, accountRows)
            .AddSheet("Account Mappings", MappingColumns, mappingRows)
            .ToArray();
    }

    /// <summary>
    /// Builds the audit XML document.
    /// </summary>
    /// <param name="data">The data to export.</param>
    /// <param name="tenantId">The tenant, for the metadata.</param>
    /// <param name="templateCode">The template filter, or <see langword="null"/> when the whole chart is exported.</param>
    /// <param name="generatedAt">The generation time.</param>
    /// <returns>The bytes of the XML file (UTF-8).</returns>
    public static byte[] ToXml(LedgerExportData data, Guid? tenantId, string? templateCode, DateTimeOffset generatedAt)
    {
        ArgumentNullException.ThrowIfNull(data);
        var root = new XElement(
            "ChartOfAccountsAuditExport",
            new XAttribute("schemaVersion", "1.0"),
            new XAttribute("generatedAt", generatedAt.ToString("yyyy-MM-dd'T'HH:mm:sszzz", CultureInfo.InvariantCulture)),
            new XElement(
                "Metadata",
                new XElement("TenantId", tenantId?.ToString() ?? string.Empty),
                new XElement("TemplateFilter", templateCode ?? "all"),
                new XElement("TotalAccounts", data.Accounts.Count.ToString(CultureInfo.InvariantCulture)),
                new XElement("TotalMappings", data.Mappings.Count.ToString(CultureInfo.InvariantCulture))),
            new XElement("Accounts", data.Accounts.Select(account => AccountElement(account, data))),
            new XElement("Mappings", data.Mappings.Select(mapping => MappingElement(mapping, data))));
        var document = new XDocument(new XDeclaration("1.0", "UTF-8", standalone: null), root);
        using var stream = new MemoryStream();
        using (var writer = System.Xml.XmlWriter.Create(stream, new System.Xml.XmlWriterSettings { Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), Indent = true, CloseOutput = false }))
        {
            document.Save(writer);
        }

        return stream.ToArray();
    }

    private static string Flag(bool value) => value ? TrueText : FalseText;

    private static string CsvLine(IEnumerable<string> cells) =>
        string.Join(';', cells.Select(cell => "\"" + Neutralize(cell).Replace("\"", "\"\"", StringComparison.Ordinal) + "\""));

    private static string ParentCode(LedgerAccount account, LedgerExportData data) =>
        account.ParentAccountId is { } parent && data.AccountsById.TryGetValue(parent, out var parentAccount) ? parentAccount.AccountCode : string.Empty;

    private static string Targets(LedgerAccount account, LedgerExportData data) =>
        string.Join(
            " | ",
            data.AllMappings
                .Where(m => m.SourceAccountId == account.Id)
                .Select(m => $"{m.TargetStandard}:{m.TargetAccountCode} ({m.AllocationPercentage.ToString(AllocationFormat, CultureInfo.InvariantCulture)}%)"));

    private static List<string> AccountRow(LedgerAccount account, LedgerExportData data) =>
    [
        account.AccountCode,
        account.Name,
        account.Description ?? string.Empty,
        account.AccountType,
        account.NormalBalance,
        Math.Max(1, account.Level).ToString(CultureInfo.InvariantCulture),
        account.HierarchyPath ?? account.AccountCode,
        ParentCode(account, data),
        Flag(account.IsPostable),
        Flag(account.IsActive),
        Flag(account.IsSystem),
        Flag(account.OpenItemsEnabled),
        data.Codes.VatCode(account.VatCodeId) ?? string.Empty,
        data.Codes.CostCenter(account.DefaultCostCenterId) ?? string.Empty,
        string.Join(',', account.AllowedCurrencies),
        account.TemplateCode ?? string.Empty,
        account.StatutoryCode ?? string.Empty,
        Targets(account, data),
    ];

    private static List<object?> MappingCells(LedgerAccountMapping mapping, LedgerExportData data)
    {
        var source = data.AccountsById.GetValueOrDefault(mapping.SourceAccountId);
        return
        [
            Neutralize(source?.AccountCode),
            Neutralize(source?.Name),
            Neutralize(mapping.SourceStandard),
            Neutralize(mapping.TargetStandard),
            Neutralize(mapping.TargetAccountCode),
            Neutralize(mapping.TargetAccountName),
            Neutralize(mapping.MappingType),
            Flag(mapping.IsBidirectional),
            mapping.AllocationPercentage,
            Flag(mapping.IsActive),
            Neutralize(mapping.Notes),
        ];
    }

    private static XElement AccountElement(LedgerAccount account, LedgerExportData data) =>
        new(
            "Account",
            new XAttribute("id", account.Id.ToString()),
            new XElement("Code", account.AccountCode),
            new XElement("Name", account.Name),
            new XElement("Description", account.Description ?? string.Empty),
            new XElement("Type", account.AccountType),
            new XElement("NormalBalance", account.NormalBalance),
            new XElement("Level", Math.Max(1, account.Level).ToString(CultureInfo.InvariantCulture)),
            new XElement("HierarchyPath", account.HierarchyPath ?? account.AccountCode),
            new XElement("ParentCode", ParentCode(account, data)),
            new XElement("IsPostable", Flag(account.IsPostable)),
            new XElement("IsActive", Flag(account.IsActive)),
            new XElement("IsSystem", Flag(account.IsSystem)),
            new XElement("OpenItemsEnabled", Flag(account.OpenItemsEnabled)),
            new XElement("VatCode", data.Codes.VatCode(account.VatCodeId) ?? string.Empty),
            new XElement("DefaultCostCenter", data.Codes.CostCenter(account.DefaultCostCenterId) ?? string.Empty),
            new XElement("AllowedCurrencies", string.Join(',', account.AllowedCurrencies)),
            new XElement("TemplateCode", account.TemplateCode ?? string.Empty),
            new XElement("StatutoryCode", account.StatutoryCode ?? string.Empty));

    private static XElement MappingElement(LedgerAccountMapping mapping, LedgerExportData data) =>
        new(
            "Mapping",
            new XAttribute("id", mapping.Id.ToString()),
            new XElement("SourceCode", data.AccountsById.GetValueOrDefault(mapping.SourceAccountId)?.AccountCode ?? string.Empty),
            new XElement("SourceStandard", mapping.SourceStandard),
            new XElement("TargetStandard", mapping.TargetStandard),
            new XElement("TargetCode", mapping.TargetAccountCode),
            new XElement("TargetName", mapping.TargetAccountName),
            new XElement("MappingType", mapping.MappingType),
            new XElement("IsBidirectional", Flag(mapping.IsBidirectional)),
            new XElement("AllocationPercentage", mapping.AllocationPercentage.ToString(AllocationFormat, CultureInfo.InvariantCulture)),
            new XElement("IsActive", Flag(mapping.IsActive)));
}
