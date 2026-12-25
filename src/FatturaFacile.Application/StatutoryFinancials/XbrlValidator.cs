// <copyright file="XbrlValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json.Nodes;
using System.Xml;
using System.Xml.Linq;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Checks the structure of an XBRL instance and reconciles the statements and notes behind it.</summary>
public sealed class XbrlValidator
{
    private readonly List<ValidationIssueDto> _issues = [];
    private readonly StatutoryTexts _texts;

    private XbrlValidator(StatutoryTexts texts)
    {
        _texts = texts;
    }

    /// <summary>Validates an instance.</summary>
    /// <param name="instance">The bytes of the instance.</param>
    /// <param name="source">What it was written from.</param>
    /// <param name="bundle">The statements.</param>
    /// <param name="cashFlow">The cash flow statement.</param>
    /// <param name="notesRequired">Whether the standard requires notes.</param>
    /// <param name="texts">The messages.</param>
    /// <param name="at">The time of the validation.</param>
    /// <returns>The report.</returns>
    public static ValidationReportDto Validate(
        byte[] instance,
        XbrlSource source,
        StatementBundle bundle,
        CashFlowStatementDto? cashFlow,
        bool notesRequired,
        StatutoryTexts texts,
        DateTime at)
    {
        ArgumentNullException.ThrowIfNull(instance);
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(bundle);
        ArgumentNullException.ThrowIfNull(texts);
        var validator = new XbrlValidator(texts);
        var facts = validator.Structure(instance, source);
        validator.Statements(bundle, cashFlow);
        validator.Notes(bundle, source.Notes, notesRequired);
        foreach (var warning in bundle.Report.Warnings)
        {
            validator.Add(string.Equals(warning.Severity, "info", StringComparison.Ordinal) ? "info" : "warning", "reclassification", warning.Code, warning.Params);
        }

        List<ValidationIssueDto> Of(string severity) => [.. validator._issues.Where(i => string.Equals(i.Severity, severity, StringComparison.Ordinal))];
        var errors = Of("error");
        var warnings = Of("warning");
        var passed = warnings.Count > 0 ? "warnings" : "valid";
        return new ValidationReportDto
        {
            Status = errors.Count > 0 ? "invalid" : passed,
            TaxonomyVersion = source.Taxonomy.Version,
            EntryPoint = source.Taxonomy.EntryPoint,
            Facts = facts,
            Errors = errors,
            Warnings = warnings,
            Info = Of("info"),
            ValidatedAt = at,
        };
    }

    private static IReadOnlyDictionary<string, string> Parameters(params (string Name, string Value)[] values) =>
        values.ToDictionary(v => v.Name, v => v.Value, StringComparer.Ordinal);

    private static string Text(decimal value) => SfMoney.Text(value);

    private static bool IsSourced(JsonNode? table) => table?["fallback"] is JsonValue value && value.TryGetValue<bool>(out var fallback) && !fallback;

    private void Add(string severity, string category, string code, IReadOnlyDictionary<string, string>? parameters = null)
    {
        var values = parameters ?? new Dictionary<string, string>(StringComparer.Ordinal);
        _issues.Add(new ValidationIssueDto { Severity = severity, Category = category, Code = code, Params = values, Message = _texts.Render(code, values).Body });
    }

    private int Structure(byte[] instance, XbrlSource source)
    {
        XDocument document;
        try
        {
            using var stream = new MemoryStream(instance, writable: false);
            using var reader = XmlReader.Create(stream, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
            document = XDocument.Load(reader);
        }
        catch (XmlException exception)
        {
            Add("error", "schema", "validation.xbrl_not_well_formed", Parameters(("error", exception.Message)));
            return 0;
        }

        var root = document.Root!;
        if (root.Element(XbrlInstanceBuilder.Link + "schemaRef") is null)
        {
            Add("error", "schema", "validation.xbrl_missing_schema_ref");
        }

        var contexts = root.Elements(XbrlInstanceBuilder.Xbrli + "context").Select(c => (string?)c.Attribute("id")).ToHashSet(StringComparer.Ordinal);
        var units = root.Elements(XbrlInstanceBuilder.Xbrli + "unit").Select(u => (string?)u.Attribute("id")).ToHashSet(StringComparer.Ordinal);
        var decimals = source.Scale.ToString(CultureInfo.InvariantCulture);
        var seen = new Dictionary<string, string>(StringComparer.Ordinal);
        var facts = root.Elements().Where(e => string.Equals(e.Name.NamespaceName, source.Taxonomy.Namespace, StringComparison.Ordinal)).ToList();
        foreach (var fact in facts)
        {
            var name = source.Taxonomy.Prefix + ":" + fact.Name.LocalName;
            var context = (string?)fact.Attribute("contextRef") ?? string.Empty;
            var unit = (string?)fact.Attribute("unitRef") ?? string.Empty;
            if (!contexts.Contains(context))
            {
                Add("error", "schema", "validation.xbrl_missing_context", Parameters(("element", name), ("context", context)));
            }

            if (!units.Contains(unit))
            {
                Add("error", "schema", "validation.xbrl_unknown_unit", Parameters(("element", name), ("unit", unit)));
            }

            if (string.Equals(unit, "u_money", StringComparison.Ordinal) && !string.Equals((string?)fact.Attribute("decimals"), decimals, StringComparison.Ordinal))
            {
                Add("error", "taxonomy", "validation.xbrl_decimals", Parameters(("element", name), ("decimals", decimals)));
            }

            var key = name + "@" + context;
            if (seen.TryGetValue(key, out var value) && !string.Equals(value, fact.Value, StringComparison.Ordinal))
            {
                Add("error", "taxonomy", "validation.xbrl_duplicate_fact", Parameters(("element", name), ("context", context)));
            }

            seen[key] = fact.Value;
        }

        foreach (var line in source.BalanceSheet.Concat(source.IncomeStatement).Where(l => l.IsLeaf && l.XbrlElement is null && SfMoney.Parse(l.Amount) != 0m))
        {
            Add("error", "taxonomy", "validation.unmapped_account", Parameters(("account", line.Code), ("line", line.Code)));
        }

        return facts.Count;
    }

    private void Statements(StatementBundle bundle, CashFlowStatementDto? cashFlow)
    {
        var balance = bundle.Quadrature.BalanceSheetTotals;
        var income = bundle.Quadrature.IncomeStatementTotals;
        var assets = balance.Of(bundle.Codes.BsAssets);
        var liabilities = balance.Of(bundle.Codes.BsLiabilities);
        if (assets != liabilities)
        {
            Add("error", "cross_statement", "validation.balance_equation", Parameters(("assets", Text(assets)), ("liabilities", Text(liabilities))));
        }

        var earned = income.Of(bundle.Codes.IsProfit);
        var booked = balance.Of(bundle.Codes.BsProfit);
        if (earned != booked)
        {
            Add("error", "cross_statement", "validation.net_profit_alignment", Parameters(("income_statement", Text(earned)), ("balance_sheet", Text(booked))));
        }

        Subtotals(bundle.BalanceSheet, balance, "balance_sheet");
        Subtotals(bundle.IncomeStatement, income, "income_statement");
        if (cashFlow is { Reconciled: false })
        {
            Add("error", "cross_statement", "validation.cash_reconciliation", Parameters(("cash_flow", cashFlow.ClosingCash), ("balance_sheet", cashFlow.BalanceSheetCash)));
        }
    }

    private void Subtotals(LineCatalog catalog, IReadOnlyDictionary<string, decimal> totals, string statement)
    {
        var leaves = catalog.Leaves.ToDictionary(l => l.Code, l => totals.Of(l.Code), StringComparer.Ordinal);
        var wrong = catalog.Totals(leaves).Where(p => p.Value != totals.Of(p.Key)).Take(1);
        foreach (var (code, amount) in wrong)
        {
            Add("error", "cross_statement", "validation.subtotal_residual", Parameters(("statement", statement), ("residual", Text(amount - totals.Of(code)))));
        }
    }

    private void Notes(StatementBundle bundle, JsonObject? tables, bool required)
    {
        if (tables is null || tables.Count == 0)
        {
            if (required)
            {
                Add("warning", "notes", "validation.missing_notes");
            }

            return;
        }

        var tolerance = bundle.Scale == 0 ? 1m : 0.01m;
        var balance = bundle.Quadrature.BalanceSheetTotals;
        var italian = string.Equals(StatutoryStandards.For(bundle.Standard).Jurisdiction, "IT", StringComparison.Ordinal);
        decimal Sum(params string[] codes) => codes.Sum(balance.Of);
        if (IsSourced(tables["fixed_assets"]))
        {
            var books = italian
                ? Sum("it.bs.b") - Sum("it.bs.b.iii")
                : Sum("ch.bs.nca") - Sum("ch.bs.fin_assets", "ch.bs.participations", "ch.bs.unpaid_capital");
            var declared = SfMoney.Parse(tables["fixed_assets"]?["totals"]?["net_book_value"]?.ToString());
            if (Math.Abs(declared - books) > tolerance)
            {
                Add("warning", "notes", "validation.notes_fixed_assets", Parameters(("notes", Text(declared)), ("balance_sheet", Text(books))));
            }
        }

        if (tables["equity"]?["totals"]?["closing"] is { } closing)
        {
            var books = balance.Of(italian ? "it.bs.pn" : "ch.bs.equity");
            var declared = SfMoney.Parse(closing.ToString());
            if (Math.Abs(declared - books) > tolerance)
            {
                Add("error", "notes", "validation.notes_equity", Parameters(("notes", Text(declared)), ("balance_sheet", Text(books))));
            }
        }

        if (IsSourced(tables["maturity"]))
        {
            var books = balance.Of(italian ? "it.bs.c.ii" : "ch.bs.trade_rec");
            var declared = SfMoney.Parse(tables["maturity"]?["receivables"]?["total"]?.ToString());
            if (books > 0m && Math.Abs(declared - books) > books * 0.5m)
            {
                Add("warning", "notes", "validation.notes_receivables", Parameters(("notes", Text(declared)), ("balance_sheet", Text(books))));
            }
        }
    }
}
