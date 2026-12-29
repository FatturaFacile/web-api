// <copyright file="MimeMessageWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;

namespace FatturaFacile.Application.CertifiedMail.Mime;

/// <summary>Writes the MIME source of a certified reply. Every header value is encoded or stripped of line breaks.</summary>
public static class MimeMessageWriter
{
    private const int LineLength = 76;

    /// <summary>45 bytes give an encoded word of 72 characters, under the limit of 75.</summary>
    private const int WordBytes = 45;

    /// <summary>The source of a message.</summary>
    /// <param name="messageId">The Message-ID, without angle brackets.</param>
    /// <param name="from">The sender.</param>
    /// <param name="to">The recipients.</param>
    /// <param name="subject">The subject.</param>
    /// <param name="body">The plain text.</param>
    /// <param name="attachments">The files.</param>
    /// <param name="inReplyTo">The message answered.</param>
    /// <param name="date">The date.</param>
    /// <returns>The source, ASCII with CRLF line ends.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The parts of one message.")]
    public static byte[] Write(
        string messageId,
        string from,
        IReadOnlyList<string> to,
        string subject,
        string body,
        IReadOnlyList<OutboundAttachment> attachments,
        string? inReplyTo,
        DateTime date)
    {
        ArgumentNullException.ThrowIfNull(messageId);
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);
        ArgumentNullException.ThrowIfNull(attachments);
        var text = new StringBuilder();
        Line(text, "Date: " + date.ToString("ddd, dd MMM yyyy HH:mm:ss '+0000'", CultureInfo.InvariantCulture));
        Line(text, "From: " + Clean(from));
        Line(text, "To: " + string.Join(",\r\n ", to.Select(Clean)));
        Line(text, "Subject: " + Encode(subject));
        Line(text, "Message-ID: <" + Clean(messageId) + ">");
        if (!string.IsNullOrWhiteSpace(inReplyTo))
        {
            Line(text, "In-Reply-To: <" + Clean(inReplyTo).Trim('<', '>', ' ') + ">");
        }

        Line(text, "MIME-Version: 1.0");
        var boundary = "----=_" + Guid.NewGuid().ToString("N");
        if (attachments.Count > 0)
        {
            Line(text, $"Content-Type: multipart/mixed; boundary=\"{boundary}\"");
            Line(text, string.Empty);
            Line(text, "--" + boundary);
        }

        Line(text, "Content-Type: text/plain; charset=utf-8");
        Line(text, "Content-Transfer-Encoding: base64");
        Line(text, string.Empty);
        Base64(text, Encoding.UTF8.GetBytes(body ?? string.Empty));
        foreach (var file in attachments)
        {
            var name = Encode(file.Name).Replace('"', '\'');
            Line(text, "--" + boundary);
            Line(text, $"Content-Type: {Clean(file.MimeType)}; name=\"{name}\"");
            Line(text, "Content-Transfer-Encoding: base64");
            Line(text, $"Content-Disposition: attachment; filename=\"{name}\"");
            Line(text, string.Empty);
            Base64(text, file.Content.Span);
        }

        if (attachments.Count > 0)
        {
            Line(text, "--" + boundary + "--");
        }

        return Encoding.ASCII.GetBytes(text.ToString());
    }

    private static void Line(StringBuilder text, string value) => _ = text.Append(value).Append("\r\n");

    private static string Clean(string value) => value.ReplaceLineEndings(" ").Replace("\0", string.Empty, StringComparison.Ordinal);

    private static void Base64(StringBuilder text, ReadOnlySpan<byte> content)
    {
        var encoded = Convert.ToBase64String(content);
        for (var index = 0; index < encoded.Length; index += LineLength)
        {
            _ = text.Append(encoded.AsSpan(index, Math.Min(LineLength, encoded.Length - index))).Append("\r\n");
        }
    }

    private static string Encode(string value)
    {
        var clean = Clean(value);
        if (clean.All(c => c is >= ' ' and <= '~') && clean.Length <= LineLength && !clean.Contains("=?", StringComparison.Ordinal))
        {
            return clean;
        }

        var words = new List<string>();
        var chunk = new List<byte>(WordBytes);
        Span<byte> buffer = stackalloc byte[4];
#pragma warning disable IDISP004 // The rune enumerator holds nothing to release.
        foreach (var rune in clean.EnumerateRunes())
        {
            var length = rune.EncodeToUtf8(buffer);
            if (chunk.Count + length > WordBytes)
            {
                words.Add(Word(chunk));
                chunk.Clear();
            }

            chunk.AddRange(buffer[..length]);
        }

#pragma warning restore IDISP004

        words.Add(Word(chunk));
        return string.Join("\r\n ", words);
    }

    private static string Word(List<byte> chunk) => $"=?utf-8?B?{Convert.ToBase64String([.. chunk])}?=";
}
