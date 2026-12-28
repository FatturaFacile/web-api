// <copyright file="ToolVcardTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Common.Models;
using FatturaFacile.Application.Tools.VcardQr;
using FatturaFacile.Domain.Exceptions;
using Moq;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The business card of the vCard QR tool.</summary>
public sealed class ToolVcardTests
{
    private static readonly VcardInput Person = new()
    {
        FirstName = "Anna",
        LastName = "Rossi; Neri",
        JobTitle = "Director",
        Company = "Test, SA",
        Street = "Via Test 1",
        PostalCode = "6900",
        City = "Lugano",
        Country = "IT",
        CountryName = "Italy",
        Phone = "+41 91 000 00 00",
        Mobile = "+41 79 000 00 00",
        Email = "anna@example.ch",
        Website = "example.ch/",
    };

    /// <summary>The vCard 3.0 escapes separators and completes the website.</summary>
    [Fact]
    public void Build_WritesAVcard()
    {
        var card = VcardBuilder.Build(Person);

        Assert.Equal("Anna-Rossi-Neri", card.FileName);
        Assert.True(card.Printable);
        Assert.Empty(card.Issues);
        Assert.Equal(
            "BEGIN:VCARD\r\nVERSION:3.0\r\nN:Rossi\\; Neri;Anna;;;\r\nFN:Anna Rossi\\; Neri\r\nORG:Test\\, SA\r\nTITLE:Director\r\n"
            + "TEL;TYPE=WORK,VOICE:+41 91 000 00 00\r\nTEL;TYPE=CELL:+41 79 000 00 00\r\nEMAIL;TYPE=INTERNET,WORK:anna@example.ch\r\n"
            + "URL:https://example.ch/\r\nADR;TYPE=WORK:;;Via Test 1;Lugano;;6900;Italy\r\nEND:VCARD",
            card.Vcard);
    }

    /// <summary>A company without a person is shown as a company; no address without street or town.</summary>
    [Fact]
    public void Build_CompanyOnly()
    {
        var card = VcardBuilder.Build(new VcardInput { Company = "Test SA", Country = "CH", PostalCode = "6900" });

        Assert.Contains("FN:Test SA\r\n", card.Vcard, StringComparison.Ordinal);
        Assert.Contains("X-ABShowAs:COMPANY", card.Vcard, StringComparison.Ordinal);
        Assert.DoesNotContain("ADR", card.Vcard, StringComparison.Ordinal);
        Assert.Equal("vcard", VcardBuilder.Build(new VcardInput { Company = "&&" }).FileName);
    }

    /// <summary>A name or company is needed and the e-mail must be an address; other alphabets cannot be printed.</summary>
    [Fact]
    public void Build_NamesIssues()
    {
        var card = VcardBuilder.Build(new VcardInput { Email = "x" });

        Assert.Null(card.Vcard);
        Assert.Equal([VcardIssues.NameMissing, VcardIssues.EmailInvalid], card.Issues);
        Assert.False(VcardBuilder.Build(new VcardInput { Company = "\u4E2D" }).Printable);
    }

    /// <summary>The logo is a JPEG data address whose size is read from its frame.</summary>
    [Fact]
    public void Logo_IsRead()
    {
        Assert.True(VcardLogo.TryParse(Jpeg(40, 20, 3), out var logo));
        Assert.Equal((40, 20, 3), (logo.Width, logo.Height, logo.Components));
        Assert.False(VcardLogo.TryParse(null, out _));
        Assert.False(VcardLogo.TryParse("data:image/png;base64,AAAA", out _));
        Assert.False(VcardLogo.TryParse("data:image/jpeg;base64,@@@@", out _));
        Assert.False(VcardLogo.TryParse("data:image/jpeg;base64,AAAAAAAA", out _));
        Assert.False(VcardLogo.TryParse("data:image/jpeg;base64,/9j/2Q==", out _));
        Assert.False(VcardLogo.TryParse(Jpeg(0, 20, 3), out _));
        Assert.False(VcardLogo.TryParse(Jpeg(40, 20, 4), out _));
        Assert.False(VcardLogo.TryParse("data:image/jpeg;base64," + new string('A', VcardLogo.MaximumLength), out _));
    }

    /// <summary>A sheet carries ten cards, the code and one copy of the logo; a single card has its own page size.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Export_PrintsSheetAndCard()
    {
        var encoder = new Mock<IQrCodeEncoder>();
        _ = encoder.Setup(e => e.Encode(It.IsAny<string>())).Returns(Matrix());
        var handler = new ExportVcardPdfQueryHandler(encoder.Object);

        var sheet = await handler.Handle(new ExportVcardPdfQuery(new VcardPdfInput { Card = Person, Logo = Jpeg(40, 20, 1) }), CancellationToken.None);
        var card = await handler.Handle(new ExportVcardPdfQuery(new VcardPdfInput { Card = Person, Format = VcardCardFormats.Card, IncludeQr = false }), CancellationToken.None);

        var sheetText = Encoding.Latin1.GetString(sheet.Content.Span);
        var cardText = Encoding.Latin1.GetString(card.Content.Span);
        Assert.Equal("Anna-Rossi-Neri.pdf", sheet.FileName);
        Assert.Equal("application/pdf", sheet.ContentType);
        Assert.Equal(10, Occurrences(sheetText, "(Anna Rossi; Neri) Tj"));
        Assert.Equal(10, Occurrences(sheetText, "/I1 Do"));
        Assert.Equal(1, Occurrences(sheetText, "/Filter /DCTDecode"));
        Assert.Contains("/MediaBox [0 0 595.28 841.89]", sheetText, StringComparison.Ordinal);
        Assert.Contains("(IT-6900 Lugano)", sheetText, StringComparison.Ordinal);
        Assert.Contains("(example.ch)", sheetText, StringComparison.Ordinal);
        Assert.Equal(1, Occurrences(cardText, "(Anna Rossi; Neri) Tj"));
        Assert.Contains("/MediaBox [0 0 240.94 155.91]", cardText, StringComparison.Ordinal);
        Assert.DoesNotContain("/XObject", cardText, StringComparison.Ordinal);
        encoder.Verify(e => e.Encode(It.IsAny<string>()), Times.Once);
    }

    /// <summary>Texts too long for the card are shrunk and then cut.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Export_CutsWhatDoesNotFit()
    {
        var handler = new ExportVcardPdfQueryHandler(Mock.Of<IQrCodeEncoder>());
        var input = new VcardInput { Company = new string('W', 70), JobTitle = "Head" };

        var file = await handler.Handle(new ExportVcardPdfQuery(new VcardPdfInput { Card = input, Format = VcardCardFormats.Card, IncludeQr = false }), CancellationToken.None);

        Assert.Contains("W...) Tj", Encoding.Latin1.GetString(file.Content.Span), StringComparison.Ordinal);
    }

    /// <summary>An incomplete or unprintable card is refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Export_Refuses()
    {
        var handler = new ExportVcardPdfQueryHandler(Mock.Of<IQrCodeEncoder>());

        var incomplete = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(new ExportVcardPdfQuery(new VcardPdfInput { Card = new VcardInput() }), CancellationToken.None));
        var unprintable = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(new ExportVcardPdfQuery(new VcardPdfInput { Card = new VcardInput { Company = "\u4E2D" } }), CancellationToken.None));

        Assert.NotEqual(incomplete.Message, unprintable.Message);
    }

    /// <summary>The queries limit the lengths, the format and the logo.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Queries_AreValidated()
    {
        var calculate = new CalculateVcardQueryValidator();
        var export = new ExportVcardPdfQueryValidator();
        var long51 = new string('a', 51);

        var answer = await new CalculateVcardQueryHandler().Handle(new CalculateVcardQuery(Person), CancellationToken.None);

        Assert.NotNull(answer.Vcard);
        Assert.True((await calculate.ValidateAsync(new CalculateVcardQuery(Person))).IsValid);
        Assert.False((await calculate.ValidateAsync(new CalculateVcardQuery(new VcardInput { FirstName = long51 }))).IsValid);
        Assert.True((await export.ValidateAsync(new ExportVcardPdfQuery(new VcardPdfInput { Card = Person, Logo = string.Empty }))).IsValid);
        Assert.False((await export.ValidateAsync(new ExportVcardPdfQuery(new VcardPdfInput()))).IsValid);
        Assert.False((await export.ValidateAsync(new ExportVcardPdfQuery(new VcardPdfInput { Card = Person, Format = "a3" }))).IsValid);
        Assert.False((await export.ValidateAsync(new ExportVcardPdfQuery(new VcardPdfInput { Card = Person, Logo = "x" }))).IsValid);
    }

    /// <summary>Text widths follow the metrics of Helvetica.</summary>
    [Fact]
    public void Metrics()
    {
        Assert.Equal(HelveticaMetrics.Width("e", 10, bold: false), HelveticaMetrics.Width("\u00E9", 10, bold: false));
        Assert.True(HelveticaMetrics.Width("WW", 10, bold: true) > HelveticaMetrics.Width("ii", 10, bold: true));
        Assert.Equal(0.556 * 10 * 25.4 / 72, HelveticaMetrics.Width("0", 10, bold: false), 6);
        Assert.True(HelveticaMetrics.Width("\u00DF", 10, bold: false) > 0);
    }

    private static QrCodeMatrix Matrix()
    {
        var matrix = new QrCodeMatrix(2);
        matrix.Set(0, 0, dark: true);
        matrix.Set(1, 1, dark: true);
        return matrix;
    }

    private static string Jpeg(int width, int height, byte components)
    {
        // Start of image, an application segment and the baseline frame header.
        byte[] bytes =
        [
            0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x04, 0x00, 0x00,
            0xFF, 0xC0, 0x00, 0x11, 0x08, (byte)(height >> 8), (byte)height, (byte)(width >> 8), (byte)width, components,
            0xFF, 0xD9,
        ];
        return "data:image/jpeg;base64," + Convert.ToBase64String(bytes);
    }

    private static int Occurrences(string text, string part) => text.Split(part).Length - 1;
}
