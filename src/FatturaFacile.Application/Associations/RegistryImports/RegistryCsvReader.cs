// <copyright file="RegistryCsvReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;

namespace FatturaFacile.Application.Associations.RegistryImports;

/// <summary>Reads the CSV of a registry: comma or semicolon, quoted values, UTF-8 or Windows-1252.</summary>
public static class RegistryCsvReader
{
    /// <summary>Reads the rows keyed by the lowercase header names.</summary>
    /// <param name="content">The file.</param>
    /// <param name="maximumRows">Reading stops after one row more than this.</param>
    /// <returns>The rows.</returns>
    public static IReadOnlyList<IReadOnlyDictionary<string, string>> Read(ReadOnlySpan<byte> content, int maximumRows)
    {
        var text = Decode(content);
        var end = text.IndexOf('\n', StringComparison.Ordinal);
        var first = end < 0 ? text : text[..end];
        var delimiter = first.AsSpan().Count(';') > first.AsSpan().Count(',') ? ';' : ',';
        var records = Records(text, delimiter, maximumRows + 2);
        if (records.Count == 0)
        {
            return [];
        }

        var keys = records[0].ConvertAll(name => name.Trim().ToLowerInvariant());
        var rows = new List<IReadOnlyDictionary<string, string>>();
        foreach (var values in records.Skip(1))
        {
            var row = new Dictionary<string, string>(StringComparer.Ordinal);
            for (var index = 0; index < keys.Count; index++)
            {
                row[keys[index]] = index < values.Count ? values[index].Trim() : string.Empty;
            }

            rows.Add(row);
        }

        return rows;
    }

    private static string Decode(ReadOnlySpan<byte> content)
    {
        var body = content.StartsWith(Encoding.UTF8.Preamble) ? content[Encoding.UTF8.Preamble.Length..] : content;
        try
        {
            return new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true).GetString(body);
        }
        catch (DecoderFallbackException)
        {
            return CodePagesEncodingProvider.Instance.GetEncoding(1252)!.GetString(body);
        }
    }

    private static List<List<string>> Records(string text, char delimiter, int limit)
    {
        var records = new List<List<string>>();
        var record = new List<string>();
        var value = new StringBuilder();
        var quoted = false;
        var index = 0;
        while (index < text.Length && records.Count < limit)
        {
            var current = text[index++];
            if (quoted)
            {
                if (current != '"')
                {
                    _ = value.Append(current);
                }
                else if (index < text.Length && text[index] == '"')
                {
                    _ = value.Append('"');
                    index++;
                }
                else
                {
                    quoted = false;
                }
            }
            else if (current == '"' && value.Length == 0)
            {
                quoted = true;
            }
            else if (current == delimiter)
            {
                record.Add(value.ToString());
                _ = value.Clear();
            }
            else if (current == '\n')
            {
                Close(records, record, value);
                record = [];
            }
            else if (current != '\r')
            {
                _ = value.Append(current);
            }
        }

        if (records.Count < limit)
        {
            Close(records, record, value);
        }

        return records;
    }

    /// <summary>A line without any separator nor text is not a row.</summary>
    /// <param name="records">The rows read so far.</param>
    /// <param name="record">The values of the line.</param>
    /// <param name="value">The last value of the line.</param>
    private static void Close(List<List<string>> records, List<string> record, StringBuilder value)
    {
        if (record.Count > 0 || value.Length > 0)
        {
            record.Add(value.ToString());
            records.Add(record);
        }

        _ = value.Clear();
    }
}
