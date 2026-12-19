// <copyright file="DmsPlainTextOcrEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>
/// The built-in OCR engine: it reads the text of plain text files and the text layer of PDF files. Scans and office files need a
/// scanning engine registered in its place.
/// </summary>
public sealed partial class DmsPlainTextOcrEngine : IDmsOcrEngine
{
    /// <summary>The engine name of plain text files.</summary>
    public const string PlainText = "plain-text";

    /// <summary>The engine name of PDF files.</summary>
    public const string PdfText = "pdf-text";

    /// <summary>The engine name used when no engine can read the file.</summary>
    public const string NoEngine = "none";

    /// <summary>The reason given when no engine can read the type of the file.</summary>
    public const string NoEngineReason = "no_ocr_engine";

    /// <summary>The reason given when the file has no text.</summary>
    public const string NoTextReason = "no_text_layer";

    private const int TimeoutMilliseconds = 2000;

    private static readonly HashSet<string> TextTypes = new(["application/xml", "message/rfc822"], StringComparer.Ordinal);

    [GeneratedRegex(@"(?<arg>\[(?:[^\]\\]|\\.)*\]|\((?:\\.|[^\\()])*\))\s*T[jJ]", RegexOptions.None, TimeoutMilliseconds)]
    private static partial Regex ShowRegex { get; }

    [GeneratedRegex(@"\((?<t>(?:\\.|[^\\()])*)\)", RegexOptions.ExplicitCapture, TimeoutMilliseconds)]
    private static partial Regex StringRegex { get; }

    [GeneratedRegex(@"/Type\s*/Page(?![A-Za-z])", RegexOptions.None, TimeoutMilliseconds)]
    private static partial Regex PageRegex { get; }

    /// <inheritdoc/>
    public Task<DmsOcrResult> ReadAsync(ReadOnlyMemory<byte> content, string contentType, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contentType);
        return Task.FromResult(Read(content.Span, contentType));
    }

    private static DmsOcrResult Read(ReadOnlySpan<byte> content, string contentType)
    {
        if (contentType.StartsWith("text/", StringComparison.Ordinal) || TextTypes.Contains(contentType))
        {
            var text = Encoding.UTF8.GetString(content).Trim();
            return text.Length == 0 ? Failed(PlainText, NoTextReason) : new DmsOcrResult(PlainText, PageCount: 1, Confidence: 100m, text, FailureReason: null);
        }

        return string.Equals(contentType, "application/pdf", StringComparison.Ordinal) ? ReadPdf(content) : Failed(NoEngine, NoEngineReason);
    }

    private static DmsOcrResult ReadPdf(ReadOnlySpan<byte> content)
    {
        var raw = Encoding.Latin1.GetString(content);
        var lines = ShowRegex.Matches(raw)
            .Select(show => string.Concat(StringRegex.Matches(show.Groups["arg"].Value).Select(literal => Unescape(literal.Groups["t"].Value))))
            .Where(line => line.Trim().Length > 0)
            .ToList();
        return lines.Count == 0
            ? Failed(PdfText, NoTextReason)
            : new DmsOcrResult(PdfText, Math.Max(1, PageRegex.Count(raw)), Confidence: 90m, string.Join('\n', lines), FailureReason: null);
    }

    private static string Unescape(string literal)
    {
        var builder = new StringBuilder(literal.Length);
        var escaped = false;
        foreach (var current in literal)
        {
            if (escaped)
            {
                _ = builder.Append(current switch
                {
                    'n' => '\n',
                    'r' => '\r',
                    't' => '\t',
                    _ => current,
                });
                escaped = false;
            }
            else if (current == '\\')
            {
                escaped = true;
            }
            else
            {
                _ = builder.Append(current);
            }
        }

        return builder.ToString();
    }

    private static DmsOcrResult Failed(string engine, string reason) => new(engine, PageCount: 0, Confidence: 0m, Text: null, reason);
}
