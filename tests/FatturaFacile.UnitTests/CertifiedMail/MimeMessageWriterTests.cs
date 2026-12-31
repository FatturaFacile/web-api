// <copyright file="MimeMessageWriterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.CertifiedMail;
using FatturaFacile.Application.CertifiedMail.Mime;

namespace FatturaFacile.UnitTests.CertifiedMail;

/// <summary>Tests of the source of a certified reply.</summary>
public sealed class MimeMessageWriterTests
{
    /// <summary>The written message is read back by the parser with its text and attachment.</summary>
    [Fact]
    public void Write_IsReadBackByTheParser()
    {
        var source = MimeMessageWriter.Write(
            "1@example.it",
            "ufficio@pec.example.it",
            ["a@pec.it", "b@pec.it"],
            "Opposizione all'atto n. 12 – già notificato",
            "Testo con accento: è.",
            [new OutboundAttachment("prova è.txt", "text/plain", Encoding.UTF8.GetBytes("contenuto"))],
            "<orig@studio.it>",
            new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc));

        var parsed = MimeEnvelopeParser.Parse(source);

        Assert.Equal("Opposizione all'atto n. 12 – già notificato", parsed.Subject);
        Assert.Contains("Testo con accento: è.", parsed.BodyText, StringComparison.Ordinal);
        Assert.Single(parsed.Attachments);
        Assert.All(source, b => Assert.InRange(b, (byte)0, (byte)127));
    }

    /// <summary>A line break in a header value cannot add a header.</summary>
    [Fact]
    public void Write_StripsLineBreaksFromHeaders()
    {
        var source = Encoding.ASCII.GetString(MimeMessageWriter.Write(
            "1@example.it", "a@pec.it", ["b@pec.it"], "Oggetto\r\nBcc: x@evil.example", "Testo", [], inReplyTo: null, DateTime.UtcNow));

        Assert.DoesNotContain("\r\nBcc:", source, StringComparison.Ordinal);
    }
}
