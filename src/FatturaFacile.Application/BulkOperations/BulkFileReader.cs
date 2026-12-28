// <copyright file="BulkFileReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Budgeting.Exchange;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Reads CSV and XLSX import files. Empty rows and rows starting with "#" are skipped.</summary>
public static class BulkFileReader
{
    /// <summary>The most data rows one import may carry.</summary>
    public const int MaxRows = 20_000;

    private const int SampleBytes = 65_536;

    /// <summary>Gets the delimiters a CSV file may use.</summary>
    public static IReadOnlyList<string> Delimiters { get; } = [",", ";", "\t", "|"];

    /// <summary>Gets the encodings a CSV file may use.</summary>
    public static IReadOnlyList<string> Encodings { get; } = ["UTF-8", "ISO-8859-1", "Windows-1252"];

    /// <summary>Gets the file kind of a name.</summary>
    /// <param name="fileName">The file name.</param>
    /// <returns>"csv", "xlsx", or null when unsupported.</returns>
    public static string? Extension(string? fileName) => Path.GetExtension(fileName ?? string.Empty).ToUpperInvariant() switch
    {
        ".XLSX" => "xlsx",
        ".CSV" or ".TXT" or ".TSV" => "csv",
        _ => null,
    };

    /// <summary>Detects UTF-8, else Windows-1252.</summary>
    /// <param name="content">The file.</param>
    /// <returns>The encoding name.</returns>
    public static string DetectEncoding(ReadOnlySpan<byte> content)
    {
        var sample = content.Length > SampleBytes ? content[..SampleBytes] : content;
        var decoder = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true).GetDecoder();
        try
        {
            // Not flushing tolerates a character cut by the sample limit.
            _ = decoder.GetCharCount(sample, flush: sample.Length == content.Length);
            return "UTF-8";
        }
        catch (DecoderFallbackException)
        {
            return "Windows-1252";
        }
    }

    /// <summary>Detects the delimiter from the first meaningful line.</summary>
    /// <param name="content">The file.</param>
    /// <param name="encoding">The encoding name.</param>
    /// <returns>The delimiter.</returns>
    public static string DetectDelimiter(ReadOnlySpan<byte> content, string encoding)
    {
        var text = Decode(content.Length > SampleBytes ? content[..SampleBytes] : content, encoding);
        var line = text.Split('\n').FirstOrDefault(l => l.Trim().Length > 0 && l.TrimStart(' ', '"') is not ['#', ..]) ?? string.Empty;
        var best = ",";
        var bestCount = 0;
        foreach (var delimiter in new[] { ";", ",", "\t", "|" })
        {
            var quoted = false;
            var count = 0;
            foreach (var character in line)
            {
                if (character == '"')
                {
                    quoted = !quoted;
                }
                else if (!quoted && character == delimiter[0])
                {
                    count++;
                }
            }

            if (count > bestCount)
            {
                best = delimiter;
                bestCount = count;
            }
        }

        return best;
    }

    /// <summary>Reads the file.</summary>
    /// <param name="content">The file.</param>
    /// <param name="extension">"csv" or "xlsx".</param>
    /// <param name="delimiter">The CSV delimiter.</param>
    /// <param name="encoding">The CSV encoding.</param>
    /// <returns>The sheet; at most one row more than <see cref="MaxRows"/>.</returns>
    /// <exception cref="InvalidDataException">The file cannot be read.</exception>
    public static BulkSheet Read(byte[] content, string extension, string delimiter, string encoding)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrEmpty(delimiter);

        // Comment rows and the header come on top of the data rows.
        const int Limit = MaxRows + 20;
        var raw = string.Equals(extension, "xlsx", StringComparison.Ordinal)
            ? BudgetXlsxReader.Read(content, Limit)
            : BudgetCsvReader.ReadText(Decode(content, encoding), delimiter[0], Limit);
        var rows = raw.Where(r => r.Cells.Count > 0 && r.Cells[0] is not ['#', ..]).ToList();
        if (rows.Count == 0)
        {
            return new BulkSheet([], []);
        }

        var headers = rows[0].Cells.Select(c => c.Trim()).ToList();
        return new BulkSheet(headers, [.. rows.Skip(1).Take(MaxRows + 1).Select(r => new BulkSheetRow(r.Number, r.Cells))]);
    }

    private static string Decode(ReadOnlySpan<byte> content, string encoding)
    {
        var decoder = encoding switch
        {
            "ISO-8859-1" => Encoding.Latin1,
            "Windows-1252" => CodePagesEncodingProvider.Instance.GetEncoding(1252)!,
            _ => Encoding.UTF8,
        };
        return decoder.GetString(content).TrimStart((char)0xFEFF);
    }
}
