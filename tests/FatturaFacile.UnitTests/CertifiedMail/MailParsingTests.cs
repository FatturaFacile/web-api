// <copyright file="MailParsingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using FatturaFacile.Application.CertifiedMail.Mime;
using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Infrastructure.CertifiedMail;

namespace FatturaFacile.UnitTests.CertifiedMail;

/// <summary>
/// Tests of the MIME reader, the daticert reader, the signature verifier and the text extractor.
/// </summary>
public sealed class MailParsingTests
{
    /// <summary>Encoded words, quoted printable and attachments are decoded.</summary>
    [Fact]
    public void Parse_DecodesHeadersBodyAndAttachments()
    {
        const string Raw = "From: =?utf-8?B?U3R1ZGlv?= <Studio@Example.it>\r\nTo: a@example.it, b@example.it\r\nSubject: =?utf-8?Q?Atto_uno?=\r\n"
            + "Date: Mon, 05 Jan 2026 10:00:00 +0100 (CET)\r\nMessage-ID: <m1@example.it>\r\nContent-Type: multipart/mixed; boundary=\"b\"\r\n\r\n"
            + "--b\r\nContent-Type: text/plain; charset=utf-8\r\nContent-Transfer-Encoding: quoted-printable\r\n\r\nPerch=C3=A9\r\n"
            + "--b\r\nContent-Type: text/plain; name=\"note.txt\"\r\nContent-Transfer-Encoding: base64\r\nContent-Disposition: attachment\r\n\r\ndGVzdG8=\r\n--b--\r\n";

        var envelope = MimeEnvelopeParser.Parse(Encoding.ASCII.GetBytes(Raw));

        Assert.Equal("m1@example.it", envelope.MessageId);
        Assert.Equal("Atto uno", envelope.Subject);
        Assert.Equal("studio@example.it", envelope.From);
        Assert.Equal(2, envelope.To.Count);
        Assert.Equal("Perché", envelope.BodyText);
        Assert.Equal("testo", Encoding.UTF8.GetString(Assert.Single(envelope.Attachments).Content.Span));
        Assert.Equal(new DateTime(2026, 1, 5, 9, 0, 0, DateTimeKind.Utc), envelope.Date);
        Assert.False(envelope.IsSigned);
    }

    /// <summary>The daticert gives the legal date in UTC; other XML is ignored.</summary>
    [Fact]
    public void Daticert_IsRead()
    {
        var parsed = DaticertParser.Parse(
            "<postacert tipo=\"avvenuta-consegna\" errore=\"nessuno\"><intestazione><mittente>a@pec.it</mittente><destinatari>b@pec.it</destinatari></intestazione>"
            + "<dati><data zona=\"+0200\"><giorno>05/07/2026</giorno><ora>12:30:00</ora></data><identificativo>x1</identificativo></dati></postacert>");

        Assert.NotNull(parsed);
        Assert.Equal(new DateTime(2026, 7, 5, 10, 30, 0, DateTimeKind.Utc), parsed.IssuedAt);
        Assert.Equal("x1", parsed.Identifier);
        Assert.Equal("b@pec.it", Assert.Single(parsed.Recipients));
        Assert.Null(DaticertParser.Parse("<other/>"));
        Assert.Null(DaticertParser.Parse("<broken"));
        Assert.Null(DaticertParser.Parse(xml: null));
    }

    /// <summary>A self-signed signature verifies cryptographically but is not trusted; changed content is invalid.</summary>
    [Fact]
    public void Signature_IsJudged()
    {
        using var key = RSA.Create(2048);
        var request = new CertificateRequest("CN=Provider", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        using var certificate = request.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(30));
        const string Content = "Content-Type: text/plain\r\n\r\nSigned text";
        var cms = new SignedCms(new ContentInfo(Encoding.ASCII.GetBytes(Content)), detached: true);
        cms.ComputeSignature(new CmsSigner(certificate));
        var envelope = "Content-Type: multipart/signed; boundary=\"s\"\r\n\r\n--s\r\n" + Content
            + "\r\n--s\r\nContent-Type: application/pkcs7-signature\r\nContent-Transfer-Encoding: base64\r\n\r\n"
            + Convert.ToBase64String(cms.Encode()) + "\r\n--s--\r\n";
        var verifier = new SmimeSignatureVerifier();

        var untrusted = verifier.Verify(Encoding.ASCII.GetBytes(envelope), DateTime.UtcNow);
        var expired = verifier.Verify(Encoding.ASCII.GetBytes(envelope), DateTime.UtcNow.AddYears(1));
        var tampered = verifier.Verify(Encoding.ASCII.GetBytes(envelope.Replace("Signed text", "Changed text", StringComparison.Ordinal)), DateTime.UtcNow);
        var none = verifier.Verify(Encoding.ASCII.GetBytes("Content-Type: text/plain\r\n\r\nx"), DateTime.UtcNow);

        Assert.Equal(CertifiedMailVocabulary.SignatureUntrustedCa, untrusted.Status);
        Assert.Equal(CertifiedMailVocabulary.SignatureExpiredCert, expired.Status);
        Assert.Equal(CertifiedMailVocabulary.SignatureInvalid, tampered.Status);
        Assert.Equal(CertifiedMailVocabulary.SignatureMissing, none.Status);
    }

    /// <summary>Text is read from plain files; binary and damaged files have none.</summary>
    [Fact]
    public void Extractor_ReadsText()
    {
        var extractor = new PdfPigAttachmentTextExtractor();

        Assert.Equal("hello", extractor.Extract("a.txt", "text/plain", " hello "u8.ToArray()));
        Assert.Null(extractor.Extract("a.bin", "application/octet-stream", [1, 2, 3]));
        Assert.Null(extractor.Extract("a.pdf", "application/pdf", "%PDF-broken"u8.ToArray()));
        Assert.Null(extractor.Extract("a.p7m", "application/pkcs7-mime", [1, 2, 3]));
    }
}
