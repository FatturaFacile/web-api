// <copyright file="PlatformRowWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Text.Json;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Writes rows one by one as CSV, JSON, NDJSON or XML, so memory stays flat.</summary>
public sealed class PlatformRowWriter
{
    /// <summary>The supported formats.</summary>
    public static readonly IReadOnlyList<string> Formats = ["csv", "json", "ndjson", "xml"];

    private static readonly UTF8Encoding Utf8 = new(encoderShouldEmitUTF8Identifier: false);

    private readonly Stream _output;

    private readonly string _format;

    private readonly IReadOnlyList<string> _columns;

    private bool _first = true;

    /// <summary>Initializes a new instance of the <see cref="PlatformRowWriter"/> class.</summary>
    /// <param name="output">The target stream.</param>
    /// <param name="format">One of <see cref="Formats"/>.</param>
    /// <param name="columns">The column names.</param>
    public PlatformRowWriter(Stream output, string format, IReadOnlyList<string> columns)
    {
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(format);
        ArgumentNullException.ThrowIfNull(columns);
        _output = output;
        _format = format;
        _columns = columns;
    }

    /// <summary>Gets the content type of a format.</summary>
    /// <param name="format">The format.</param>
    /// <returns>The content type.</returns>
    public static string ContentType(string format) => format switch
    {
        "json" => "application/json",
        "ndjson" => "application/x-ndjson",
        "xml" => "application/xml; charset=utf-8",
        _ => "text/csv; charset=utf-8",
    };

    /// <summary>Writes the preamble.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    public Task BeginAsync(CancellationToken cancellationToken) => WriteAsync(
        _format switch
        {
            "json" => "[",
            "xml" => "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n<export>",
            "ndjson" => string.Empty,
            _ => (char)0xFEFF + CsvLine(_columns),
        },
        cancellationToken);

    /// <summary>Writes one row.</summary>
    /// <param name="cells">The values in column order.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    public Task RowAsync(IReadOnlyList<object?> cells, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(cells);
        var text = _format switch
        {
            "json" => (_first ? "\n" : ",\n") + Json(cells),
            "ndjson" => Json(cells) + "\n",
            "xml" => Xml(cells),
            _ => CsvLine(cells),
        };
        _first = false;
        return WriteAsync(text, cancellationToken);
    }

    /// <summary>Writes the closing part.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    public Task EndAsync(CancellationToken cancellationToken) => WriteAsync(
        _format switch
        {
            "json" => "\n]\n",
            "xml" => "</export>",
            _ => string.Empty,
        },
        cancellationToken);

    private static string Text(object? value) => value switch
    {
        null => string.Empty,
        bool flag => flag ? "1" : "0",
        DateOnly day => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        DateTime instant => instant.ToString("yyyy-MM-ddTHH:mm:ssK", CultureInfo.InvariantCulture),
        IFormattable formattable => formattable.ToString(format: null, CultureInfo.InvariantCulture),
        _ => value.ToString() ?? string.Empty,
    };

    private static string CsvCell(object? value)
    {
        var text = Text(value);

        // Free text starting like a formula is neutralised (CSV injection); numbers stay numbers.
        if (value is string && text.Length > 0 && "=+-@\t\r".AsSpan().Contains(text[0]) && !decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out _))
        {
            text = "'" + text;
        }

        return text.AsSpan().IndexOfAny(",\"\r\n") >= 0 ? "\"" + text.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"" : text;
    }

    private static string CsvLine(IEnumerable<object?> cells) => string.Join(',', cells.Select(CsvCell)) + "\r\n";

    private static string Escape(string text) => System.Security.SecurityElement.Escape(new string([.. text.Where(IsXmlCharacter)])) ?? string.Empty;

    private static bool IsXmlCharacter(char c) => c switch
    {
        '\t' or '\n' or '\r' => true,
        '\uFFFE' or '\uFFFF' => false,
        _ => c >= ' ',
    };

    private string Json(IReadOnlyList<object?> cells)
    {
        var row = new Dictionary<string, object?>(StringComparer.Ordinal);
        for (var i = 0; i < _columns.Count; i++)
        {
            row[_columns[i]] = cells[i];
        }

        return JsonSerializer.Serialize(row);
    }

    private string Xml(IReadOnlyList<object?> cells)
    {
        var text = new StringBuilder("<row>");
        for (var i = 0; i < _columns.Count; i++)
        {
            _ = text.Append('<').Append(_columns[i]).Append('>').Append(Escape(Text(cells[i]))).Append("</").Append(_columns[i]).Append('>');
        }

        return text.Append("</row>").ToString();
    }

    private Task WriteAsync(string text, CancellationToken cancellationToken) => _output.WriteAsync(Utf8.GetBytes(text), cancellationToken).AsTask();
}
