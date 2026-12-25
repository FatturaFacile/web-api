// <copyright file="GroupPackageParser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Budgeting.Exchange;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Reads a reporting package from a CSV, XLSX or JSON file.</summary>
public static partial class GroupPackageParser
{
    /// <summary>The largest number of rows of a package.</summary>
    public const int MaxRows = 20_000;

    private const string AccountCodeColumn = "account_code";
    private const decimal MaxAmount = 999_999_999_999_999m;

    [GeneratedRegex("[\\s'\u00A0\u2019]", RegexOptions.None, matchTimeoutMilliseconds: 200)]
    private static partial Regex Separators { get; }

    [GeneratedRegex(@"^-?[0-9]+(\.[0-9]+)?([eE][+-]?[0-9]{1,2})?$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 200)]
    private static partial Regex NumberPattern { get; }

    /// <summary>Parses a file.</summary>
    /// <param name="fileName">The file name.</param>
    /// <param name="content">The content.</param>
    /// <returns>The rows and their origin.</returns>
    /// <exception cref="BusinessRuleViolationException">The file cannot be turned into a package.</exception>
    public static GroupPackageContent Parse(string? fileName, ReadOnlyMemory<byte> content)
    {
        var source = Source(fileName, content.Span);
        IReadOnlyList<GroupPackageRow> rows = source switch
        {
            "xlsx" => FromGrid(ReadWorkbook(content)),
            "json" => FromJson(content),
            _ => FromGrid(ReadCsv(content.Span)),
        };
        return rows.Count switch
        {
            0 => throw GroupConsolidationErrors.PackageEmpty(),
            > MaxRows => throw GroupConsolidationErrors.PackageTooLarge(MaxRows),
            _ => new GroupPackageContent(source, Path.GetFileName(fileName), rows),
        };
    }

    private static string Source(string? fileName, ReadOnlySpan<byte> content)
    {
        if (content.StartsWith("PK\u0003\u0004"u8))
        {
            return "xlsx";
        }

        var start = content.StartsWith("\uFEFF"u8) ? content[3..] : content;
        start = start.TrimStart(" \t\r\n"u8);
        var json = string.Equals(Path.GetExtension(fileName), ".json", StringComparison.OrdinalIgnoreCase)
            || (!start.IsEmpty && (start[0] == (byte)'{' || start[0] == (byte)'['));
        return json ? "json" : "csv";
    }

    private static IReadOnlyList<BudgetSheetRow> ReadWorkbook(ReadOnlyMemory<byte> content)
    {
        try
        {
            return BudgetXlsxReader.Read(content, MaxRows + 2);
        }
        catch (Exception exception) when (exception is InvalidDataException or System.Xml.XmlException)
        {
            throw GroupConsolidationErrors.PackageUnreadable();
        }
    }

    private static IReadOnlyList<BudgetSheetRow> ReadCsv(ReadOnlySpan<byte> content)
    {
        var text = Decode(content).TrimStart((char)0xFEFF);
        var end = text.IndexOf('\n', StringComparison.Ordinal);
        var first = (end < 0 ? text : text[..end]).AsSpan();
        var semicolons = first.Count(';');
        var commas = first.Count(',');
        var delimiter = semicolons >= commas ? ';' : ',';
        if (first.Count('\t') > Math.Max(semicolons, commas))
        {
            delimiter = '\t';
        }

        return BudgetCsvReader.ReadText(text, delimiter, MaxRows + 2);
    }

    private static string Decode(ReadOnlySpan<byte> content)
    {
        try
        {
            return new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true).GetString(content);
        }
        catch (DecoderFallbackException)
        {
            // Spreadsheets on Windows still export in the ANSI code page.
            return CodePagesEncodingProvider.Instance.GetEncoding(1252)!.GetString(content);
        }
    }

    private static List<GroupPackageRow> FromGrid(IReadOnlyList<BudgetSheetRow> grid)
    {
        List<BudgetSheetRow> filled = [.. grid.Where(r => r.Cells.Any(c => !string.IsNullOrWhiteSpace(c)))];
        if (filled.Count < 2)
        {
            return [];
        }

        List<string> header = [.. filled[0].Cells.Select(Key)];
        if (!header.Contains(AccountCodeColumn, StringComparer.Ordinal))
        {
            throw GroupConsolidationErrors.PackageHeaderMissing(AccountCodeColumn);
        }

        List<GroupPackageRow> rows = [];
        for (var index = 1; index < filled.Count; index++)
        {
            var values = new Dictionary<string, string>(StringComparer.Ordinal);
            for (var column = 0; column < Math.Min(header.Count, filled[index].Cells.Count); column++)
            {
                _ = values.TryAdd(header[column], filled[index].Cells[column].Trim());
            }

            rows.Add(Row(values, index + 1));
        }

        return rows;
    }

    private static List<GroupPackageRow> FromJson(ReadOnlyMemory<byte> content)
    {
        var bytes = content.Span.StartsWith("\uFEFF"u8) ? content[3..] : content;
        try
        {
            using var document = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 16 });
            var root = document.RootElement;
            if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("lines", out var lines))
            {
                root = lines;
            }

            if (root.ValueKind != JsonValueKind.Array)
            {
                throw GroupConsolidationErrors.PackageJsonInvalid();
            }

            if (root.GetArrayLength() > MaxRows)
            {
                throw GroupConsolidationErrors.PackageTooLarge(MaxRows);
            }

            using var items = root.EnumerateArray();
            return [.. items.Select((item, index) => JsonRow(item, index + 1))];
        }
        catch (JsonException)
        {
            throw GroupConsolidationErrors.PackageJsonInvalid();
        }
    }

    private static GroupPackageRow JsonRow(JsonElement item, int number)
    {
        if (item.ValueKind != JsonValueKind.Object)
        {
            throw GroupConsolidationErrors.PackageRowInvalid(number);
        }

        var values = new Dictionary<string, string>(StringComparer.Ordinal);
        using var properties = item.EnumerateObject();
        foreach (var property in properties)
        {
            var value = property.Value;
            var text = value.ValueKind is JsonValueKind.String or JsonValueKind.Number or JsonValueKind.Null
                ? value.ToString()
                : throw GroupConsolidationErrors.PackageRowInvalid(number);
            values[Key(property.Name)] = text.Trim();
        }

        return Row(values, number);
    }

    private static string Key(string header) => header.Trim().ToLowerInvariant().Replace(' ', '_').Replace('-', '_');

    private static GroupPackageRow Row(Dictionary<string, string> values, int number)
    {
        var code = Text(values, AccountCodeColumn) ?? throw GroupConsolidationErrors.PackageRowInvalid(number);
        var group = Text(values, "group_account_code");
        if (code.Length > 40 || group?.Length > 20)
        {
            throw GroupConsolidationErrors.PackageRowInvalid(number);
        }

        var debit = Number(values, "debit", number) ?? 0m;
        var credit = Number(values, "credit", number) ?? 0m;
        if (debit == 0m && credit == 0m && Number(values, "balance", number) is { } balance)
        {
            debit = Math.Max(0m, balance);
            credit = Math.Max(0m, -balance);
        }

        var name = Text(values, "account_name") ?? code;
        return new GroupPackageRow
        {
            Row = number,
            AccountCode = code,
            AccountName = name.Length > 160 ? name[..160] : name,
            GroupAccountCode = group,
            Nature = Text(values, "nature")?.ToLowerInvariant(),
            Debit = debit,
            Credit = credit,
            OpeningBalance = Number(values, "opening_balance", number),
            Counterparty = Text(values, "counterparty"),
            IcTag = Text(values, "ic_tag")?.ToLowerInvariant(),
        };
    }

    private static string? Text(Dictionary<string, string> values, string key) =>
        values.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value) ? value : null;

    /// <summary>Accepts plain, Swiss (1'234.50) and continental (1.234,50) notations.</summary>
    /// <param name="values">The cells of the row.</param>
    /// <param name="key">The column.</param>
    /// <param name="row">The row number.</param>
    /// <returns>The number, or null for an empty cell.</returns>
    /// <exception cref="BusinessRuleViolationException">The cell is not a number.</exception>
    private static decimal? Number(Dictionary<string, string> values, string key, int row)
    {
        if (Text(values, key) is not { } raw)
        {
            return null;
        }

        var text = Separators.Replace(raw, string.Empty);
        var comma = text.AsSpan().LastIndexOf(',');
        var dot = text.AsSpan().LastIndexOf('.');
        if (comma >= 0 && dot >= 0)
        {
            text = text.Replace(comma > dot ? "." : ",", string.Empty, StringComparison.Ordinal);
        }

        text = text.Replace(',', '.');
        return NumberPattern.IsMatch(text)
            && decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
            && Math.Abs(value) <= MaxAmount
                ? GroupMath.Round(value)
                : throw GroupConsolidationErrors.PackageNumberInvalid(row, Excerpt(raw));
    }

    private static string Excerpt(string value) => value.Length > 40 ? value[..40] : value;
}
