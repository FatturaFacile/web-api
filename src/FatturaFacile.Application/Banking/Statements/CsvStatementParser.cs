// <copyright file="CsvStatementParser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Reads the CSV export of a bank through an explicit <see cref="CsvStatementMapping"/> (Laravel "CsvStatementParser"). Nothing is
/// guessed: a mapped column that is missing, an unreadable date or amount refuses the whole file with the row number. Amounts are read as
/// exact decimals, cut to cents.
/// </summary>
public static partial class CsvStatementParser
{
    /// <summary>The problem code of an empty file.</summary>
    public const string EmptyFileCode = "csv_empty_file";

    /// <summary>The problem code of a mapping without an account IBAN.</summary>
    public const string MissingAccountCode = "csv_missing_account";

    /// <summary>The problem code of a mapped column the file does not have.</summary>
    public const string InvalidMappingCode = "csv_invalid_mapping";

    /// <summary>The problem code of a row that cannot be read.</summary>
    public const string InvalidRowCode = "csv_invalid_row";

    /// <summary>The problem code of a file without a movement.</summary>
    public const string NoRowsCode = "csv_no_rows";

    private const char Quote = '"';
    private const char ByteOrderMark = (char)0xFEFF;
    private const char NoBreakSpace = (char)0xA0;

    [GeneratedRegex(@"\s+", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex WhiteSpace { get; }

    [GeneratedRegex(@"^-?\d+(\.\d+)?$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Number { get; }

    /// <summary>
    /// Reads a file.
    /// </summary>
    /// <param name="content">The text of the file.</param>
    /// <param name="mapping">The mapping of the columns.</param>
    /// <returns>The statement.</returns>
    /// <exception cref="BusinessRuleViolationException">The file cannot be read through the mapping.</exception>
    public static ParsedBankStatement Parse(string content, CsvStatementMapping mapping)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentNullException.ThrowIfNull(mapping);
        var text = content.TrimStart(ByteOrderMark);
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new BusinessRuleViolationException(EmptyFileCode, "The file is empty.");
        }

        if (mapping.AccountIban.Length == 0)
        {
            throw new BusinessRuleViolationException(MissingAccountCode, "The IBAN of the account is missing.");
        }

        var rows = Rows(text, mapping.Delimiter[0]);
        IReadOnlyList<string>? header = null;
        if (mapping.HasHeader)
        {
            header = rows[0];
            rows.RemoveAt(0);
        }

        var positions = Positions(mapping, header);
        var lines = new List<ParsedBankLine>();
        var number = mapping.HasHeader ? 1 : 0;
        foreach (var row in rows)
        {
            number++;
            if (!row.TrueForAll(string.IsNullOrWhiteSpace))
            {
                lines.Add(ReadLine(row, number, positions, mapping));
            }
        }

        if (lines.Count == 0)
        {
            throw new BusinessRuleViolationException(NoRowsCode, "The file has no movement.");
        }

        var latest = lines.Max(l => l.BookingDate);
        return new ParsedBankStatement(BankingVocabulary.Csv, mapping.AccountIban, mapping.Currency, latest, OpeningBalance: null, ClosingBalance: null, WithDedupeKeys(mapping.AccountIban, lines));
    }

    /// <summary>
    /// Normalises an IBAN or a reference: no spaces, upper case.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns>The normalised text.</returns>
    public static string Compact(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return WhiteSpace.Replace(value, string.Empty).ToUpperInvariant();
    }

    private static List<List<string>> Rows(string content, char delimiter)
    {
        var text = content.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n');
        var rows = new List<List<string>>();
        var row = new List<string>();
        var cell = new StringBuilder();
        var quoted = false;
        var index = 0;
        while (index < text.Length)
        {
            var c = text[index];
            var next = index + 1 < text.Length ? text[index + 1] : '\0';
            index++;
            if (quoted && c == Quote && next == Quote)
            {
                _ = cell.Append(Quote);
                index++;
            }
            else if (quoted && c == Quote)
            {
                quoted = false;
            }
            else if (quoted)
            {
                _ = cell.Append(c);
            }
            else if (c == Quote && cell.Length == 0)
            {
                quoted = true;
            }
            else if (c == delimiter || c == '\n')
            {
                row.Add(cell.ToString());
                _ = cell.Clear();
                if (c == '\n')
                {
                    rows.Add(row);
                    row = [];
                }
            }
            else
            {
                _ = cell.Append(c);
            }
        }

        if (cell.Length > 0 || row.Count > 0)
        {
            row.Add(cell.ToString());
            rows.Add(row);
        }

        return rows;
    }

    private static Dictionary<string, int> Positions(CsvStatementMapping mapping, IReadOnlyList<string>? header)
    {
        var names = header?.Select(h => h.Trim().ToLowerInvariant()).ToList() ?? [];
        var positions = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var (field, column) in mapping.Columns.Where(c => CsvStatementMapping.Fields.Contains(c.Key, StringComparer.Ordinal)))
        {
            positions[field] = mapping.HasHeader ? HeaderIndex(names, column) : Math.Max(0, ParsePosition(column) - 1);
        }

        RequireColumn(positions.ContainsKey("booking_date"), "booking_date");
        RequireColumn(positions.ContainsKey("amount") || positions.ContainsKey("debit") || positions.ContainsKey("credit"), "amount");
        return positions;
    }

    private static void RequireColumn(bool mapped, string field)
    {
        if (!mapped)
        {
            throw Mapping(field);
        }
    }

    private static int ParsePosition(string column) =>
        int.TryParse(column, NumberStyles.Integer, CultureInfo.InvariantCulture, out var position) ? position : 0;

    private static int HeaderIndex(List<string> names, string column)
    {
        var index = names.IndexOf(column.Trim().ToLowerInvariant());
        return index >= 0 ? index : throw Mapping(column);
    }

    private static BusinessRuleViolationException Mapping(string column) =>
        new(InvalidMappingCode, $"The column \"{column}\" of the mapping is not in the file.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["column"] = column });

    private static ParsedBankLine ReadLine(IReadOnlyList<string> row, int number, Dictionary<string, int> positions, CsvStatementMapping mapping)
    {
        string? Cell(string field)
        {
            var text = positions.TryGetValue(field, out var index) && index < row.Count ? row[index].Trim() : string.Empty;
            return text.Length == 0 ? null : text;
        }

        try
        {
            var booking = ReadDate(Cell("booking_date") ?? string.Empty, mapping.DateFormat);
            var value = Cell("value_date") is { } valueText ? ReadDate(valueText, mapping.DateFormat) : booking;
            var (direction, amount) = ReadAmount(Cell("amount"), Cell("debit"), Cell("credit"), mapping);
            var fee = Cell("fee") is { } feeText ? Math.Abs(ReadDecimal(feeText, mapping)) : 0m;
            var qr = Cell("qr_reference");
            var iban = Cell("counterpart_iban");
            return new ParsedBankLine(
                direction,
                booking,
                value,
                amount,
                fee,
                mapping.Currency,
                Cell("reference"),
                qr is null ? null : Compact(qr),
                Cell("description"),
                Cell("counterpart_name"),
                iban is null ? null : Compact(iban),
                Cell("entry_reference"),
                DedupeKey: string.Empty);
        }
        catch (FormatException e)
        {
            throw new BusinessRuleViolationException(
                InvalidRowCode,
                $"Row {number.ToString(CultureInfo.InvariantCulture)} cannot be read: {e.Message}",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["line"] = number, ["reason"] = e.Message });
        }
    }

    private static DateOnly ReadDate(string value, string phpFormat)
    {
        var format = DotNetFormat(phpFormat);
        var read = DateTime.TryParseExact(value, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date);
        return read && string.Equals(date.ToString(format, CultureInfo.InvariantCulture), value, StringComparison.Ordinal)
            ? DateOnly.FromDateTime(date)
            : throw new FormatException($"unreadable date '{value}'");
    }

    private static string DotNetFormat(string php)
    {
        var builder = new StringBuilder();
        foreach (var c in php)
        {
            _ = c switch
            {
                'd' => builder.Append("dd"),
                'j' => builder.Append('d'),
                'm' => builder.Append("MM"),
                'n' => builder.Append('M'),
                'Y' => builder.Append("yyyy"),
                'y' => builder.Append("yy"),
                'H' => builder.Append("HH"),
                'i' => builder.Append("mm"),
                's' => builder.Append("ss"),
                _ => builder.Append('\\').Append(c),
            };
        }

        return builder.ToString();
    }

    private static (string Direction, decimal Amount) ReadAmount(string? signedText, string? debitText, string? creditText, CsvStatementMapping mapping)
    {
        if (signedText is not null)
        {
            var signed = ReadDecimal(signedText, mapping);
            return signed < 0m ? (BankingVocabulary.Debit, -signed) : (BankingVocabulary.Credit, signed);
        }

        var credit = creditText is null ? 0m : ReadDecimal(creditText, mapping);
        var debit = debitText is null ? 0m : ReadDecimal(debitText, mapping);
        if (credit != 0m)
        {
            return (BankingVocabulary.Credit, Math.Abs(credit));
        }

        return debit != 0m ? (BankingVocabulary.Debit, Math.Abs(debit)) : throw new FormatException("the row has no value to read");
    }

    private static decimal ReadDecimal(string value, CsvStatementMapping mapping)
    {
        var clean = value.Replace(" ", string.Empty, StringComparison.Ordinal).Replace(NoBreakSpace.ToString(), string.Empty, StringComparison.Ordinal).Replace("+", string.Empty, StringComparison.Ordinal);
        if (!string.IsNullOrEmpty(mapping.ThousandsSeparator))
        {
            clean = clean.Replace(mapping.ThousandsSeparator, string.Empty, StringComparison.Ordinal);
        }

        clean = clean.Replace(mapping.DecimalSeparator, ".", StringComparison.Ordinal);
        return Number.IsMatch(clean)
            ? Math.Round(decimal.Parse(clean, NumberStyles.Number, CultureInfo.InvariantCulture), 2, MidpointRounding.ToZero)
            : throw new FormatException($"unreadable amount '{value}'");
    }

    private static List<ParsedBankLine> WithDedupeKeys(string iban, List<ParsedBankLine> lines)
    {
        var seen = new Dictionary<string, int>(StringComparer.Ordinal);
        var keyed = new List<ParsedBankLine>(lines.Count);
        foreach (var line in lines)
        {
            var amount = line.Amount.ToString("0.00", CultureInfo.InvariantCulture);
            var tail = line.EntryReference is not null
                ? line.EntryReference + "|" + amount
                : string.Join('|', line.BookingDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), amount, line.Reference, line.QrReference, line.CounterpartIban, line.Description);
            var key = string.Join('|', iban, line.Direction, tail);
            seen[key] = seen.GetValueOrDefault(key) + 1;
            var hash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(key + "#" + seen[key].ToString(CultureInfo.InvariantCulture))));
            keyed.Add(line with { DedupeKey = hash });
        }

        return keyed;
    }
}
