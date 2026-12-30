// <copyright file="CampaignListParser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Domain.Communication;

namespace FatturaFacile.Application.Communication;

/// <summary>
/// Reads recipients from CSV text or from cells copied out of a spreadsheet. The separator is the tab, the semicolon or the
/// comma of the first line; quoted values may hold separators and line breaks. Values are kept as written, so that an amount
/// such as "1.234,50" is never reinterpreted.
/// </summary>
public static class CampaignListParser
{
    private const string Email = "email";

    private static readonly string[] EmailNames =
        [Email, "e_mail", "mail", "email_address", "indirizzo_email", "indirizzo_e_mail", "e_mail_adresse", "adresse_email", "adresse_e_mail", "courriel"];

    /// <summary>Reads a list.</summary>
    /// <param name="text">The text; its first line names the fields unless it already holds an address.</param>
    /// <param name="emailColumn">The field of the address, detected when omitted.</param>
    /// <returns>The list.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The list cannot be used.</exception>
    public static CampaignListParse Parse(string text, string? emailColumn)
    {
        ArgumentNullException.ThrowIfNull(text);
        var records = Records(text.TrimStart('\uFEFF'));
        if (records.Count == 0)
        {
            throw CommunicationErrors.ListInvalid();
        }

        var first = records[0].Values;
        var headless = first.Exists(v => IsAddress(v.Trim()));
        var headers = headless
            ? [.. first.Select((v, i) => IsAddress(v.Trim()) ? Email : string.Create(CultureInfo.InvariantCulture, $"field_{i + 1}"))]
            : first.ConvertAll(v => v.Trim());
        var data = headless ? records : records[1..];
        if (headers.Count > CampaignListLimits.MaxColumns || data.Count > CampaignListLimits.MaxRecipients)
        {
            throw CommunicationErrors.ListTooLarge();
        }

        var columns = Columns(headers);
        var addressAt = AddressColumn(columns, data, emailColumn);
        return Rows(columns, addressAt, data);
    }

    private static bool IsAddress(string value) => CommunicationRules.IsRecipient(CommunicationChannelCodes.Email, value);

    private static CampaignListParse Rows(List<CampaignListColumn> columns, int addressAt, List<(int Line, List<string> Values)> data)
    {
        List<IReadOnlyList<string>> rows = [];
        List<CampaignListIssue> issues = [];
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var duplicates = 0;
        foreach (var (line, values) in data)
        {
            var row = Enumerable.Range(0, columns.Count).Select(i => i < values.Count ? values[i].Trim() : string.Empty).ToArray();
            var address = row[addressAt];
            var reason = Refusal(values, columns.Count, row, address);
            if (reason is not null)
            {
                issues.Add(new CampaignListIssue(line, reason, address.Length > CampaignListLimits.MaxValueLength ? string.Empty : address));
            }
            else if (!seen.Add(address))
            {
                duplicates++;
            }
            else
            {
                rows.Add(row);
            }
        }

        return new CampaignListParse(columns, columns[addressAt].Name, rows, issues, duplicates);
    }

    private static string? Refusal(List<string> values, int columns, string[] row, string address) => address switch
    {
        _ when values.Skip(columns).Any(v => !string.IsNullOrWhiteSpace(v)) => "too_many_values",
        _ when Array.Exists(row, v => v.Length > CampaignListLimits.MaxValueLength) => "value_too_long",
        { Length: 0 } => "missing_email",
        _ when IsAddress(address) => null,
        _ => "invalid_email",
    };

    private static int AddressColumn(List<CampaignListColumn> columns, List<(int Line, List<string> Values)> data, string? requested)
    {
        if (!string.IsNullOrWhiteSpace(requested))
        {
            var chosen = columns.FindIndex(c => string.Equals(c.Name, requested, StringComparison.Ordinal));
            return chosen >= 0 ? chosen : throw CommunicationErrors.UnknownEmailColumn();
        }

        var named = columns.FindIndex(c => EmailNames.Contains(c.Name, StringComparer.Ordinal));
        if (named >= 0)
        {
            return named;
        }

        var best = Enumerable.Range(0, columns.Count)
            .Select(i => (Index: i, Count: data.Count(r => i < r.Values.Count && IsAddress(r.Values[i].Trim()))))
            .OrderByDescending(c => c.Count)
            .FirstOrDefault();
        return best.Count > 0 ? best.Index : throw CommunicationErrors.ListInvalid();
    }

    private static List<CampaignListColumn> Columns(List<string> headers)
    {
        var taken = new HashSet<string>(StringComparer.Ordinal);
        List<CampaignListColumn> columns = [];
        for (var i = 0; i < headers.Count; i++)
        {
            var name = FieldName(headers[i], i + 1);
            var unique = name;
            var suffix = 1;
            while (!taken.Add(unique))
            {
                suffix++;
                unique = string.Create(CultureInfo.InvariantCulture, $"{name}_{suffix}");
            }

            columns.Add(new CampaignListColumn(unique, headers[i].Length > 0 ? Cut(headers[i]) : unique));
        }

        return columns;
    }

    private static string FieldName(string header, int position)
    {
        var name = new StringBuilder(header.Length);
        foreach (var character in header.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            if (char.IsAsciiLetterOrDigit(character))
            {
                _ = name.Append(char.ToLowerInvariant(character));
            }
            else if (name.Length > 0 && name[^1] != '_')
            {
                _ = name.Append('_');
            }
        }

        var result = name.ToString().Trim('_');
        var field = result.Length > 0 && !char.IsAsciiLetter(result[0]) ? "f_" + result : result;
        return field.Length == 0 ? string.Create(CultureInfo.InvariantCulture, $"field_{position}") : Cut(field);
    }

    private static string Cut(string value) => value.Length > CampaignListLimits.MaxNameLength - 4 ? value[..(CampaignListLimits.MaxNameLength - 4)] : value;

    private static char Separator(string text)
    {
        var tabs = 0;
        var semicolons = 0;
        var commas = 0;
        var quoted = false;
        foreach (var character in text)
        {
            if (character == '"')
            {
                quoted = !quoted;
            }
            else if (!quoted && character is '\n' or '\r')
            {
                break;
            }
            else if (!quoted)
            {
                tabs += character == '\t' ? 1 : 0;
                semicolons += character == ';' ? 1 : 0;
                commas += character == ',' ? 1 : 0;
            }
        }

        var written = commas > semicolons ? ',' : ';';
        return tabs > 0 ? '\t' : written;
    }

    private static List<(int Line, List<string> Values)> Records(string text)
    {
        var separator = Separator(text);
        List<(int Line, List<string> Values)> records = [];
        List<string> values = [];
        var value = new StringBuilder();
        var quoted = false;
        var line = 1;
        var start = 1;

        void End()
        {
            values.Add(value.ToString());
            _ = value.Clear();
            if (values.Exists(v => !string.IsNullOrWhiteSpace(v)))
            {
                records.Add((start, values));
            }

            values = [];
        }

        var escaped = false;
        for (var i = 0; i < text.Length; i++)
        {
            var character = text[i];
            line += character == '\n' ? 1 : 0;
            if (escaped)
            {
                // The second quote of a doubled one is already written.
                escaped = false;
            }
            else if (quoted)
            {
                if (character != '"')
                {
                    _ = value.Append(character);
                }
                else if (i + 1 < text.Length && text[i + 1] == '"')
                {
                    _ = value.Append('"');
                    escaped = true;
                }
                else
                {
                    quoted = false;
                }
            }
            else if (character == '"' && value.Length == 0)
            {
                quoted = true;
            }
            else if (character == separator)
            {
                values.Add(value.ToString());
                _ = value.Clear();
            }
            else if (character == '\n')
            {
                End();
                start = line;
            }
            else if (character != '\r')
            {
                _ = value.Append(character);
            }
        }

        End();
        return records;
    }
}
