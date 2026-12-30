// <copyright file="AttachmentTextExtractorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography.X509Certificates;
using System.Text;
using FatturaFacile.Infrastructure.CertifiedMail;
using FatturaFacile.IntegrationTests.Support;
using UglyToad.PdfPig.Content;
using UglyToad.PdfPig.Core;
using UglyToad.PdfPig.Fonts.Standard14Fonts;
using UglyToad.PdfPig.Writer;

namespace FatturaFacile.IntegrationTests.CertifiedMail;

/// <summary>
/// The text of attachments: plain text, XML, PDF and signed envelopes.
/// </summary>
public sealed class AttachmentTextExtractorTests
{
    private const int Cap = 200_000;

    private static readonly PdfPigAttachmentTextExtractor Extractor = new();

    [Theory]
    [InlineData("note.bin", "text/plain", "Hello")]
    [InlineData("note.TXT", "application/octet-stream", "Hello")]
    [InlineData("data.xml", "application/octet-stream", "Hello")]
    [InlineData("data.bin", "application/octet-stream", null)]
    public void PlainTextIsRecognisedByTypeOrExtension(string name, string mimeType, string? expected)
    {
        var text = Extractor.Extract(name, mimeType, Encoding.UTF8.GetBytes("  Hello \r\n"));

        Assert.Equal(expected, text);
    }

    [Fact]
    public void BlankTextHasNoContent_AndLongTextIsCut()
    {
        Assert.Null(Extractor.Extract("a.txt", "text/plain", Encoding.UTF8.GetBytes("   ")));
        Assert.Equal(Cap, Extractor.Extract("a.txt", "text/plain", Encoding.UTF8.GetBytes(new string('a', Cap + 10)))!.Length);
    }

    [Fact]
    public void Pdfs_AreReadPageByPage_UpToTheCap()
    {
        var line = new string('x', 300);

        Assert.Contains("Atto di precetto", Extractor.Extract("a.pdf", "application/pdf", Pdf(1, 1, "Atto di precetto")), StringComparison.Ordinal);
        Assert.Null(Extractor.Extract("blank.pdf", "application/pdf", Pdf(1, 0, string.Empty)));
        Assert.Equal(Cap, Extractor.Extract("long.pdf", "application/pdf", Pdf(75, 10, line))!.Length);
    }

    [Fact]
    public void SignedEnvelopes_AreOpenedUpToThreeTimes()
    {
        using var signer = SignatureCertificates.SelfSigned("Extractor");
        var once = Envelope(Encoding.UTF8.GetBytes("inside"), 1, signer);
        var thrice = Envelope(Encoding.UTF8.GetBytes("inside"), 3, signer);
        var four = Envelope(Encoding.UTF8.GetBytes("inside"), 4, signer);

        Assert.Equal("inside", Extractor.Extract("a.txt.p7m", "application/pkcs7-mime", once));
        Assert.Equal("inside", Extractor.Extract("a.txt.p7m.p7m.P7M", "application/pkcs7-mime", thrice));
        Assert.Null(Extractor.Extract("a.txt.p7m.p7m.p7m.p7m", "application/pkcs7-mime", four));
    }

    [Fact]
    public void DamagedAttachments_HaveNoText()
    {
        Assert.Null(Extractor.Extract("a.p7m", "application/pkcs7-mime", [1, 2, 3]));
        Assert.Null(Extractor.Extract("a.pdf", "application/pdf", Encoding.ASCII.GetBytes("%PDF-garbage")));
    }

    [Fact]
    public void Arguments_AreRequired()
    {
        Assert.Throws<ArgumentNullException>(() => Extractor.Extract(null!, "text/plain", []));
        Assert.Throws<ArgumentNullException>(() => Extractor.Extract("a", null!, []));
        Assert.Throws<ArgumentNullException>(() => Extractor.Extract("a", "text/plain", null!));
    }

    private static byte[] Envelope(byte[] content, int layers, X509Certificate2 signer)
    {
        for (var layer = 0; layer < layers; layer++)
        {
            content = SignatureCertificates.SignP7m(content, signer);
        }

        return content;
    }

    private static byte[] Pdf(int pages, int lines, string text)
    {
        using var builder = new PdfDocumentBuilder();
        var font = builder.AddStandard14Font(Standard14Font.Helvetica);
        for (var page = 0; page < pages; page++)
        {
            var added = builder.AddPage(PageSize.A4);
            for (var line = 0; line < lines; line++)
            {
                _ = added.AddText(text, 2, new PdfPoint(25, 700 - (line * 10)), font);
            }
        }

        return builder.Build();
    }
}
