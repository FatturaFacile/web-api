// <copyright file="MimeEnvelopeParser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.CertifiedMail.Mime;

/// <summary>
/// MIME and S/MIME reader of certified messages. A PEC message is a signed transport envelope (text, daticert.xml, the
/// original message as postacert.eml and smime.p7s); other messages are plain MIME. The raw bytes are handled as
/// Latin-1 text so that binary parts survive, and text parts are decoded with their charset.
/// </summary>
public static class MimeEnvelopeParser
{
    private const int MaxDepth = 8;

    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

    /// <summary>Parses a message.</summary>
    /// <param name="raw">The raw bytes.</param>
    /// <returns>The parts.</returns>
    public static ParsedEnvelope Parse(ReadOnlyMemory<byte> raw)
    {
        var (headers, body) = Split(Encoding.Latin1.GetString(raw.Span));
        var state = new State();
        Walk(headers, body, state, 0, insideInner: false, nesting: 0);
        var source = state.InnerHeaders.Count > 0 ? state.InnerHeaders : headers;
        var text = state.InnerText.Length > 0 ? state.InnerText : state.Text;
        var contentType = headers.GetValueOrDefault("content-type", string.Empty);
        var signed = state.Signature is not null
            || contentType.Contains("multipart/signed", StringComparison.OrdinalIgnoreCase)
            || contentType.Contains("pkcs7", StringComparison.OrdinalIgnoreCase);
        return new ParsedEnvelope(
            headers.ToDictionary(h => h.Key, h => DecodeHeader(h.Value) ?? string.Empty, StringComparer.Ordinal),
            MessageId(headers.GetValueOrDefault("message-id")),
            DecodeHeader(source.GetValueOrDefault("subject") ?? headers.GetValueOrDefault("subject")),
            Address(source.GetValueOrDefault("from") ?? headers.GetValueOrDefault("from")),
            Addresses(source.GetValueOrDefault("to") ?? headers.GetValueOrDefault("to")),
            ParseDate(headers.GetValueOrDefault("date") ?? source.GetValueOrDefault("date")),
            text.ToString().Trim(),
            headers.GetValueOrDefault("x-ricevuta")?.Trim(),
            MessageId(headers.GetValueOrDefault("x-riferimento-message-id")),
            (ReadOnlyMemory<byte>?)state.Daticert is { Length: > 0 } daticert ? daticert : null,
            (ReadOnlyMemory<byte>?)state.Postacert is { Length: > 0 } postacert ? postacert : null,
            (ReadOnlyMemory<byte>?)state.Signature is { Length: > 0 } signature ? signature : null,
            state.InnerHeaders,
            state.Attachments,
            signed);
    }

    /// <summary>Parses the date of a header, ignoring a trailing zone comment.</summary>
    /// <param name="value">The header value.</param>
    /// <returns>The instant in UTC, or null.</returns>
    public static DateTime? ParseDate(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var comment = value.IndexOf('(', StringComparison.Ordinal);
        var text = (comment < 0 ? value : value[..comment]).Trim();
        return DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeUniversal, out var parsed)
            ? parsed.UtcDateTime
            : null;
    }

    private static void Walk(Dictionary<string, string> headers, string body, State state, int depth, bool insideInner, int nesting)
    {
        if (nesting > MaxDepth)
        {
            return;
        }

        var contentType = headers.GetValueOrDefault("content-type", "text/plain");
#pragma warning disable CA1308 // Media types are compared lower case and shown that way.
        var type = contentType.Split(';')[0].Trim().ToLowerInvariant();
#pragma warning restore CA1308
        if (type.StartsWith("multipart/", StringComparison.Ordinal))
        {
            foreach (var part in Parts(body, Parameter(contentType, "boundary")))
            {
                var (partHeaders, partBody) = Split(part);
                Walk(partHeaders, partBody, state, depth, insideInner, nesting + 1);
            }

            return;
        }

        var content = Decode(body, headers.GetValueOrDefault("content-transfer-encoding", string.Empty));
        var name = FileName(headers);
        if (string.Equals(type, "message/rfc822", StringComparison.Ordinal))
        {
            if (depth == 0 && string.Equals(name, "postacert.eml", StringComparison.OrdinalIgnoreCase))
            {
                state.Postacert = content;
                var (innerHeaders, innerBody) = Split(Encoding.Latin1.GetString(content));
                state.InnerHeaders = innerHeaders;
                Walk(innerHeaders, innerBody, state, depth + 1, insideInner: true, nesting + 1);
                return;
            }

            state.Attachments.Add(new ParsedAttachment(name ?? "message.eml", type, content, Inline: false));
            return;
        }

        var target = insideInner ? state.InnerText : state.Text;
        if (name is null)
        {
            var html = string.Equals(type, "text/html", StringComparison.Ordinal);
            if (type.StartsWith("text/plain", StringComparison.Ordinal) || (html && target.ToString().Trim().Length == 0))
            {
                var text = Charset(content, contentType);
                _ = target.Append('\n').Append(html ? StripHtml(text) : text);
            }

            return;
        }

        if (depth == 0 && string.Equals(name, "daticert.xml", StringComparison.OrdinalIgnoreCase) && state.Daticert is null)
        {
            state.Daticert = content;
        }
        else if (depth == 0 && string.Equals(name, "smime.p7s", StringComparison.OrdinalIgnoreCase))
        {
            state.Signature = content;
        }
        else if (depth != 0 || !string.Equals(name, "postacert.eml", StringComparison.OrdinalIgnoreCase))
        {
            var inline = headers.GetValueOrDefault("content-disposition", string.Empty).StartsWith("inline", StringComparison.OrdinalIgnoreCase);
            state.Attachments.Add(new ParsedAttachment(name, type, content, inline));
        }
    }

    private static (Dictionary<string, string> Headers, string Body) Split(string raw)
    {
        var message = raw.TrimStart('\r', '\n');
        var separator = Regex.Match(message, @"\r?\n\r?\n", RegexOptions.ExplicitCapture, Timeout);
        var head = separator.Success ? message[..separator.Index] : message;
        var block = Regex.Replace(head, @"\r?\n[ \t]+", " ", RegexOptions.ExplicitCapture, Timeout);
        var headers = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var line in block.Split('\n'))
        {
            var colon = line.IndexOf(':', StringComparison.Ordinal);
            if (colon > 0)
            {
#pragma warning disable CA1308 // Header names are case insensitive.
                _ = headers.TryAdd(line[..colon].Trim().ToLowerInvariant(), line[(colon + 1)..].Trim());
#pragma warning restore CA1308
            }
        }

        var body = separator.Success ? message[(separator.Index + separator.Length)..] : string.Empty;
        return (headers, body);
    }

    private static IEnumerable<string> Parts(string body, string? boundary)
    {
        if (string.IsNullOrEmpty(boundary))
        {
            return [];
        }

        var chunks = Regex.Split(body, "^--" + Regex.Escape(boundary) + @"(?:--)?[ \t]*\r?$", RegexOptions.Multiline | RegexOptions.ExplicitCapture, Timeout);
        return chunks.Skip(1).Take(Math.Max(0, chunks.Length - 2)).Select(TrimPart);
    }

    /// <summary>The line break before a boundary belongs to the boundary.</summary>
    /// <param name="chunk">The chunk.</param>
    /// <returns>The part.</returns>
    private static string TrimPart(string chunk)
    {
        var part = chunk.TrimStart('\r', '\n');
        if (part.Length > 0 && part[^1] == '\n')
        {
            part = part[..^1];
        }

        return part.Length > 0 && part[^1] == '\r' ? part[..^1] : part;
    }

    private static byte[] Decode(string body, string encoding)
    {
        if (encoding.Trim().Equals("base64", StringComparison.OrdinalIgnoreCase))
        {
            var compact = Regex.Replace(body, @"\s+", string.Empty, RegexOptions.ExplicitCapture, Timeout);
            var buffer = new byte[(compact.Length / 4 * 3) + 3];
            return Convert.TryFromBase64String(compact, buffer, out var written) ? buffer[..written] : [];
        }

        return encoding.Trim().Equals("quoted-printable", StringComparison.OrdinalIgnoreCase)
            ? QuotedPrintable(body)
            : Encoding.Latin1.GetBytes(body);
    }

    private static byte[] QuotedPrintable(string body)
    {
        var output = new List<byte>(body.Length);
        var i = 0;
        while (i < body.Length)
        {
            i += DecodeAt(body, i, output);
        }

        return [.. output];
    }

    /// <summary>Decodes the character or escape at a position.</summary>
    /// <param name="body">The text.</param>
    /// <param name="i">The position.</param>
    /// <param name="output">The decoded bytes.</param>
    /// <returns>The characters consumed.</returns>
    private static int DecodeAt(string body, int i, List<byte> output)
    {
        if (body[i] != '=')
        {
            output.Add((byte)body[i]);
            return 1;
        }

        if (i + 2 < body.Length && byte.TryParse(body.AsSpan(i + 1, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var value))
        {
            output.Add(value);
            return 3;
        }

        if (body.AsSpan(i + 1).StartsWith("\r\n", StringComparison.Ordinal))
        {
            return 3;
        }

        if (i + 1 < body.Length && body[i + 1] is '\r' or '\n')
        {
            return 2;
        }

        output.Add((byte)'=');
        return 1;
    }

    private static string Charset(byte[] content, string contentType)
    {
        var charset = Parameter(contentType, "charset")?.ToUpperInvariant() ?? "UTF-8";
        if (charset is not ("UTF-8" or "US-ASCII"))
        {
            return Encoding.Latin1.GetString(content);
        }

        try
        {
            return new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true).GetString(content);
        }
        catch (DecoderFallbackException)
        {
            return Encoding.Latin1.GetString(content);
        }
    }

    private static string StripHtml(string html)
    {
        var text = Regex.Replace(html, @"<(?<tag>script|style)\b.*?</\k<tag>>", string.Empty, RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.ExplicitCapture, Timeout);
        text = Regex.Replace(text, @"<(?:br|/p|/div|/tr|/li)\s*/?>", "\n", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture, Timeout);
        return WebUtility.HtmlDecode(Regex.Replace(text, "<[^>]*>", string.Empty, RegexOptions.ExplicitCapture, Timeout));
    }

    private static string? FileName(Dictionary<string, string> headers)
    {
        foreach (var header in new[] { "content-disposition", "content-type" })
        {
            var value = headers.GetValueOrDefault(header, string.Empty);
            var name = Parameter(value, "filename") ?? Parameter(value, "name");
            if (!string.IsNullOrEmpty(name))
            {
                return Leaf(DecodeHeader(name)!);
            }

            var extended = Regex.Match(value, @"filename\*=(?:[\w-]*'[\w-]*')?""?(?<name>[^"";]+)""?", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture, Timeout);
            if (extended.Success)
            {
                return Leaf(Uri.UnescapeDataString(extended.Groups["name"].Value));
            }
        }

        return null;
    }

    private static string Leaf(string name) => name[(name.LastIndexOfAny(['/', '\\']) + 1)..];

    private static string? Parameter(string header, string name)
    {
        var match = Regex.Match(header, @"(?:^|;)\s*" + name + @"\s*=\s*(?:""(?<q>[^""]*)""|(?<u>[^;\s]+))", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture, Timeout);
        var found = match.Groups["q"].Value.Length > 0 ? match.Groups["q"].Value : match.Groups["u"].Value;
        return match.Success ? found : null;
    }

    /// <summary>RFC 2047 encoded words; the rest of the header is raw UTF-8 read as Latin-1.</summary>
    /// <param name="value">The header value.</param>
    /// <returns>The text.</returns>
    private static string? DecodeHeader(string? value)
    {
        if (value is null)
        {
            return null;
        }

        var text = Charset(Encoding.Latin1.GetBytes(value), "text/plain");
        text = Regex.Replace(text, @"(?<=\?=)\s+(?==\?)", string.Empty, RegexOptions.ExplicitCapture, Timeout);
        return Regex.Replace(
            text,
            @"=\?(?<charset>[^?]+)\?(?<kind>[bBqQ])\?(?<data>[^?]*)\?=",
            match =>
            {
                var data = match.Groups["data"].Value;
                var bytes = string.Equals(match.Groups["kind"].Value, "b", StringComparison.OrdinalIgnoreCase)
                    ? Decode(data, "base64")
                    : QuotedPrintable(data.Replace('_', ' '));
                return Charset(bytes, "text/plain; charset=" + match.Groups["charset"].Value);
            },
            RegexOptions.ExplicitCapture,
            Timeout).Trim();
    }

    private static string? MessageId(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim(' ', '\t', '<', '>');

    private static string? Address(string? header)
    {
        var value = DecodeHeader(header);
        if (value is null)
        {
            return null;
        }

        var bracketed = Regex.Match(value, @"<(?<address>[^<>@\s]+@[^<>\s]+)>", RegexOptions.ExplicitCapture, Timeout);
        var candidate = bracketed.Success ? bracketed.Groups["address"].Value : value.Trim();
#pragma warning disable CA1308 // Addresses are stored lower case.
        return Regex.IsMatch(candidate, @"^[^@\s<>,;""]+@[^@\s<>,;""]+$", RegexOptions.ExplicitCapture, Timeout) ? candidate.ToLowerInvariant() : null;
#pragma warning restore CA1308
    }

    private static List<string> Addresses(string? header)
    {
        if (header is null)
        {
            return [];
        }

        var items = Regex.Split(header, @",(?=(?:[^""]*""[^""]*"")*[^""]*$)", RegexOptions.ExplicitCapture, Timeout);
        return [.. items.Select(Address).OfType<string>().Distinct(StringComparer.Ordinal)];
    }

    private sealed class State
    {
        public StringBuilder Text { get; } = new();

        public StringBuilder InnerText { get; } = new();

        public byte[]? Daticert { get; set; }

        public byte[]? Postacert { get; set; }

        public byte[]? Signature { get; set; }

        public Dictionary<string, string> InnerHeaders { get; set; } = [with(StringComparer.Ordinal)];

        public List<ParsedAttachment> Attachments { get; } = [];
    }
}
