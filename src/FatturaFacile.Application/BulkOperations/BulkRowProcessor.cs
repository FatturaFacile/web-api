// <copyright file="BulkRowProcessor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Turns the cells of a row into values and issues.</summary>
public sealed class BulkRowProcessor
{
    private const decimal OutlierLimit = 1_000_000m;

    private static readonly string[] FiscalIdentifiers = ["vat_number", "fiscal_code", "uid_number"];

    private static readonly string[] SwissSuffixes = [string.Empty, "MWST", "TVA", "IVA"];

    private readonly BulkEntityDefinition _entity;
    private readonly IReadOnlyList<string> _headers;
    private readonly Dictionary<string, int> _columns = [with(StringComparer.Ordinal)];
    private readonly HashSet<string> _normalizers;
    private readonly IReadOnlyDictionary<string, IReadOnlyDictionary<string, Guid>> _lookups;
    private readonly BulkQualityRuleSet _rules;

    /// <summary>Initializes a new instance of the <see cref="BulkRowProcessor"/> class.</summary>
    /// <param name="entity">The entity.</param>
    /// <param name="headers">The file headers.</param>
    /// <param name="mapping">The field of every header.</param>
    /// <param name="normalizers">The enabled normalizers; all when null.</param>
    /// <param name="lookups">The ids by lower-case label of every looked-up entity.</param>
    /// <param name="rules">The quality rules; the catalog defaults when omitted.</param>
    public BulkRowProcessor(
        BulkEntityDefinition entity,
        IReadOnlyList<string> headers,
        IReadOnlyDictionary<string, string?> mapping,
        IReadOnlyList<string>? normalizers,
        IReadOnlyDictionary<string, IReadOnlyDictionary<string, Guid>> lookups,
        BulkQualityRuleSet? rules = null)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(headers);
        ArgumentNullException.ThrowIfNull(mapping);
        ArgumentNullException.ThrowIfNull(lookups);
        _entity = entity;
        _headers = headers;
        _lookups = lookups;
        _rules = rules ?? BulkQualityRuleSet.For(entity);
        _normalizers = new HashSet<string>(normalizers ?? _rules.Normalizers(), StringComparer.Ordinal);
        for (var index = 0; index < headers.Count; index++)
        {
            if (mapping.GetValueOrDefault(headers[index]) is { } field && entity.Field(field) is not null)
            {
                _ = _columns.TryAdd(field, index);
            }
        }
    }

    /// <summary>Processes one row.</summary>
    /// <param name="number">The row number.</param>
    /// <param name="cells">The cells.</param>
    /// <returns>The row.</returns>
    public BulkRow Process(int number, IReadOnlyList<string> cells)
    {
        ArgumentNullException.ThrowIfNull(cells);
        var row = new BulkRow(number);
        for (var index = 0; index < _headers.Count; index++)
        {
            row.Raw[_headers[index]] = index < cells.Count ? cells[index] : null;
        }

        var country = Country(cells);
        foreach (var field in _entity.Fields)
        {
            if (!_columns.TryGetValue(field.Name, out var index))
            {
                AddDefault(row, field);
                continue;
            }

            var text = BulkNormalizer.Normalize(field, index < cells.Count ? cells[index] : null, _normalizers, country);
            row.Display[field.Name] = text;
            Fill(row, field, _headers[index], text, country);
        }

        CheckEntity(row);
        return row;
    }

    private static void AddDefault(BulkRow row, BulkField field)
    {
        if (field.Default is { } value && field.LookupEntity is null)
        {
            row.Defaults[field.Column] = value;
        }
    }

    private static void Add(BulkRow row, string? column, string? field, string code, string severity, IReadOnlyDictionary<string, string>? parameters = null) =>
        row.Issues.Add(new BulkIssue(column, field, code, severity, parameters));

    private static bool VatLooksInvalid(string text)
    {
        var compact = BulkChecksums.Compact(text);
        var national = compact.StartsWith("IT", StringComparison.Ordinal) ? compact[2..] : compact;
        if (national.Length == 11 && national.All(char.IsAsciiDigit))
        {
            return !BulkChecksums.ItalianVat(national);
        }

        if (compact.StartsWith("CHE", StringComparison.Ordinal))
        {
            var rest = compact[3..];
            return rest.Length < 9 || !SwissSuffixes.Contains(rest[9..], StringComparer.Ordinal) || !BulkChecksums.SwissUid(rest[..9]);
        }

        // Other countries carry formats the engine does not check.
        return compact.StartsWith("IT", StringComparison.Ordinal);
    }

    [SuppressMessage("Style", "IDE0072:Populate switch", Justification = "Other types have no check.")]
    private static bool IsInvalid(BulkFieldType type, string text, string country) => type switch
    {
        BulkFieldType.Iban => !BulkChecksums.Iban(text),
        BulkFieldType.Vat => VatLooksInvalid(text),
        BulkFieldType.FiscalCode => BulkChecksums.Compact(text) is var code && code.Length == 11 ? !BulkChecksums.ItalianVat(code) : !BulkChecksums.ItalianFiscalCode(text),
        BulkFieldType.Phone => text.Count(char.IsAsciiDigit) is < 6 or > 15,
        BulkFieldType.PostalCode => country switch
        {
            "IT" => text.Length != 5 || !text.All(char.IsAsciiDigit),
            "CH" or "LI" => text.Length != 4 || !text.All(char.IsAsciiDigit),
            _ => false,
        },
        _ => false,
    };

    [SuppressMessage("Style", "IDE0072:Populate switch", Justification = "Only checked types arrive here.")]
    private static string CheckCode(BulkFieldType type) => type switch
    {
        BulkFieldType.Iban => "invalid_iban",
        BulkFieldType.Vat => "invalid_vat",
        BulkFieldType.FiscalCode => "invalid_fiscal_code",
        BulkFieldType.Phone => "invalid_phone",
        _ => "invalid_postal_code",
    };

    private static decimal? Number(BulkRow row, string column) =>
        decimal.TryParse(row.Values.GetValueOrDefault(column), NumberStyles.Number, CultureInfo.InvariantCulture, out var number) ? number : null;

    private void Check(BulkRow row, string? column, string? field, string code, IReadOnlyDictionary<string, string>? parameters = null)
    {
        if (_rules.IsEnabled(BulkQualityRuleSet.Integrity, code))
        {
            Add(row, column, field, code, _rules.Severity(code), parameters);
        }
    }

    private string Country(IReadOnlyList<string> cells)
    {
        var value = _columns.TryGetValue("country", out var index) && index < cells.Count ? cells[index].Trim() : string.Empty;
        return value.Length == 0 ? "IT" : value.ToUpper(CultureInfo.InvariantCulture);
    }

    private void Fill(BulkRow row, BulkField field, string header, string? text, string country)
    {
        row.Values[field.Column] = null;
        if (text is null)
        {
            if (field.Required)
            {
                Add(row, header, field.Name, "required", BulkQualityCatalog.Error);
            }

            AddDefault(row, field);
            return;
        }

        if (field.LookupEntity is { } source)
        {
            if (_lookups.GetValueOrDefault(source)?.TryGetValue(text.Trim().ToUpperInvariant(), out var id) == true)
            {
                row.Values[field.Column] = id.ToString("D");
            }
            else
            {
                Check(row, header, field.Name, "orphan_reference", new Dictionary<string, string>(StringComparer.Ordinal) { ["value"] = text });
            }

            return;
        }

        var parsed = BulkValueParser.Parse(field, text);
        if (parsed.Error is { } code)
        {
            Add(row, header, field.Name, code, BulkQualityCatalog.Error, parsed.Parameters);
            return;
        }

        row.Values[field.Column] = parsed.Value;
        if (IsInvalid(field.Type, text, country))
        {
            Check(row, header, field.Name, CheckCode(field.Type));
        }
    }

    private void CheckEntity(BulkRow row)
    {
        if (_entity.AtLeastOne.Count > 0 && _entity.AtLeastOne.All(name => row.Display.GetValueOrDefault(name) is null))
        {
            Add(row, column: null, field: null, "missing_identity", BulkQualityCatalog.Error, new Dictionary<string, string>(StringComparer.Ordinal) { ["fields"] = string.Join(", ", _entity.AtLeastOne) });
        }

        if (_entity.QualityChecks.Contains("missing_fiscal_identifier", StringComparer.Ordinal)
            && FiscalIdentifiers.Any(_columns.ContainsKey)
            && FiscalIdentifiers.All(name => row.Display.GetValueOrDefault(name) is null))
        {
            Check(row, column: null, field: null, "missing_fiscal_identifier");
        }

        var sale = Number(row, "sale_price");
        var cost = Number(row, "cost_price");
        var prices = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["sale"] = row.Values.GetValueOrDefault("sale_price") ?? string.Empty,
            ["cost"] = row.Values.GetValueOrDefault("cost_price") ?? string.Empty,
        };
        var loss = sale is not null && cost > 0 && sale < cost;
        var huge = sale > OutlierLimit || cost > OutlierLimit;
        if (loss || huge)
        {
            Check(row, column: null, "sale_price", "price_outlier", prices);
        }

        if (Number(row, "min_stock") > OutlierLimit)
        {
            Check(row, column: null, "min_stock", "quantity_outlier", new Dictionary<string, string>(StringComparer.Ordinal) { ["value"] = row.Values["min_stock"]! });
        }
    }
}
