// <copyright file="DmsOcrAndExtractionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.DocumentManagement;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The built-in OCR engine and the rule driver of the document manager.</summary>
public sealed class DmsOcrAndExtractionTests
{
    private readonly DmsPlainTextOcrEngine _engine = new();
    private readonly DmsRuleExtractionDriver _driver = new();

    /// <summary>Plain text, XML and e-mail files are read as they are.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Engine_ReadsTextFiles()
    {
        var plain = await _engine.ReadAsync(Encoding.UTF8.GetBytes("  hello world \n"), "text/plain", CancellationToken.None);
        var xml = await _engine.ReadAsync(Encoding.UTF8.GetBytes("<a>x</a>"), "application/xml", CancellationToken.None);
        var mail = await _engine.ReadAsync(Encoding.UTF8.GetBytes("Subject: x"), "message/rfc822", CancellationToken.None);
        var empty = await _engine.ReadAsync(Encoding.UTF8.GetBytes("   "), "text/csv", CancellationToken.None);

        Assert.Equal("hello world", plain.Text);
        Assert.Equal(DmsPlainTextOcrEngine.PlainText, plain.Engine);
        Assert.Equal(1, plain.PageCount);
        Assert.Equal(100m, plain.Confidence);
        Assert.Null(plain.FailureReason);
        Assert.Equal("<a>x</a>", xml.Text);
        Assert.Equal("Subject: x", mail.Text);
        Assert.Null(empty.Text);
        Assert.Equal(DmsPlainTextOcrEngine.NoTextReason, empty.FailureReason);
    }

    /// <summary>The text layer of a PDF is read, with escapes, arrays and pages counted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Engine_ReadsThePdfTextLayer()
    {
        const string pdf = "%PDF-1.4\n1 0 obj << /Type /Page >> endobj\n2 0 obj << /Type /Pages >> endobj\n3 0 obj << /Type /Page >> endobj\n"
            + "BT (Invoice 2026-001 \\(draft\\)) Tj\n[(Tot) 20 (al: 10.00) ] TJ\n(Line\\nbreak\\tTab\\\\) Tj\n( ) Tj ET\n%%EOF";

        var result = await _engine.ReadAsync(Encoding.Latin1.GetBytes(pdf), "application/pdf", CancellationToken.None);

        Assert.Null(result.FailureReason);
        Assert.Equal(DmsPlainTextOcrEngine.PdfText, result.Engine);
        Assert.Equal(2, result.PageCount);
        Assert.Equal(90m, result.Confidence);
        Assert.Equal("Invoice 2026-001 (draft)\nTotal: 10.00\nLine\nbreak\tTab\\", result.Text);
    }

    /// <summary>A PDF without text and a file of another type give the reason the engine failed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Engine_FailsWithoutATextLayerOrAnEngine()
    {
        var scan = await _engine.ReadAsync(Encoding.ASCII.GetBytes("%PDF-1.4 stream scanned endstream %%EOF"), "application/pdf", CancellationToken.None);
        var image = await _engine.ReadAsync(new byte[] { 0x89, 0x50 }, "image/png", CancellationToken.None);

        Assert.Equal(DmsPlainTextOcrEngine.NoTextReason, scan.FailureReason);
        Assert.Null(scan.Text);
        Assert.Equal(DmsPlainTextOcrEngine.NoEngineReason, image.FailureReason);
        Assert.Equal(DmsPlainTextOcrEngine.NoEngine, image.Engine);
        await Assert.ThrowsAsync<ArgumentNullException>(() => _engine.ReadAsync(ReadOnlyMemory<byte>.Empty, null!, CancellationToken.None));
    }

    /// <summary>The driver finds the number, the date, the total, the currency, the VAT number and the IBAN.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Driver_ProposesTheUsualFields()
    {
        const string text = "ACME SA CHE-123.456.789 MWST\nInvoice no. 2026-0042 of 12.03.2026\nPay to CH93 0076 2011 6238 5295 7\nTotal CHF 1'234.50\n";

        var proposal = await _driver.ProposeAsync(text, CancellationToken.None);

        Assert.Equal(DmsRuleExtractionDriver.DriverName, proposal.Driver);
        Assert.Equal("2026-0042", proposal.Fields["invoice_number"]);
        Assert.Equal("2026-03-12", proposal.Fields["document_date"]);
        Assert.Equal("1234.50", proposal.Fields["total_amount"]);
        Assert.Equal("CHF", proposal.Fields["currency"]);
        Assert.Equal("CHE-123.456.789", proposal.Fields["vat_number"]);
        Assert.Equal("CH9300762011623852957", proposal.Fields["iban"]);
    }

    /// <summary>Amounts are read with a decimal comma or point and with thousands separators; the last total wins.</summary>
    /// <param name="line">The line of the document.</param>
    /// <param name="expected">The expected amount.</param>
    /// <returns>A task.</returns>
    [Theory]
    [InlineData("Totale EUR 1.234,56", "1234.56")]
    [InlineData("Total: 99", "99")]
    [InlineData("Gesamt 1,234.5", "1234.5")]
    [InlineData("Total 1.234", "1234")]
    [InlineData("Total 10,5.", "10.5")]
    [InlineData("Total 1.234.567", "1234567")]
    [InlineData("Montant 12'000", "12000")]
    public async Task Driver_ReadsAmounts(string line, string expected)
    {
        var proposal = await _driver.ProposeAsync("Total 1\n" + line, CancellationToken.None);

        Assert.Equal(expected, proposal.Fields["total_amount"]);
    }

    /// <summary>Dates are read in both formats, the first one in the text wins, and impossible dates are skipped.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Driver_ReadsTheFirstValidDate()
    {
        var iso = await _driver.ProposeAsync("on 2026-01-05 and 06.02.2026", CancellationToken.None);
        var dayFirst = await _driver.ProposeAsync("on 06/02/2026 and 2026-01-05", CancellationToken.None);
        var onlyDayFirst = await _driver.ProposeAsync("on 31.02.2026 then 01.03.2026", CancellationToken.None);
        var onlyIso = await _driver.ProposeAsync("on 2026-13-01 then 2026-03-01", CancellationToken.None);
        var invalid = await _driver.ProposeAsync("on 2026-13-45 and 99.99.2026", CancellationToken.None);

        Assert.Equal("2026-01-05", iso.Fields["document_date"]);
        Assert.Equal("2026-02-06", dayFirst.Fields["document_date"]);
        Assert.Equal("2026-03-01", onlyDayFirst.Fields["document_date"]);
        Assert.Equal("2026-03-01", onlyIso.Fields["document_date"]);
        Assert.False(invalid.Fields.ContainsKey("document_date"));
    }

    /// <summary>The currency symbol, the Italian VAT number and the invoice number rules are applied; a text without fields gives none.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Driver_HandlesTheOtherFormats()
    {
        var euro = await _driver.ProposeAsync("Fattura n. FT/2026/17 IT01234567890 totale 50,00 €", CancellationToken.None);
        var noDigits = await _driver.ProposeAsync("Invoice date follows. Rechnung 77-A", CancellationToken.None);
        var badIban = await _driver.ProposeAsync("IBAN CH93 0076 2011 6238 5295 8 and XX", CancellationToken.None);
        var tiny = await _driver.ProposeAsync("AB12 3456", CancellationToken.None);
        var nothing = await _driver.ProposeAsync("hello", CancellationToken.None);

        Assert.Equal("FT/2026/17", euro.Fields["invoice_number"]);
        Assert.Equal("IT01234567890", euro.Fields["vat_number"]);
        Assert.Equal("EUR", euro.Fields["currency"]);
        Assert.Equal("50.00", euro.Fields["total_amount"]);
        Assert.Equal("77-A", noDigits.Fields["invoice_number"]);
        Assert.False(badIban.Fields.ContainsKey("iban"));
        Assert.Empty(tiny.Fields);
        Assert.Empty(nothing.Fields);
        await Assert.ThrowsAsync<ArgumentNullException>(() => _driver.ProposeAsync(null!, CancellationToken.None));
    }

    /// <summary>Only PDF files, pictures and plain text are shown inline.</summary>
    [Fact]
    public void Preview_IsLimitedToSafeTypes()
    {
        Assert.True(DmsFileRules.IsPreviewable("application/pdf"));
        Assert.True(DmsFileRules.IsPreviewable("image/png"));
        Assert.True(DmsFileRules.IsPreviewable("text/plain"));
        Assert.False(DmsFileRules.IsPreviewable("application/xml"));
        Assert.False(DmsFileRules.IsPreviewable("text/html"));
        Assert.False(DmsFileRules.IsPreviewable("application/zip"));
    }
}
