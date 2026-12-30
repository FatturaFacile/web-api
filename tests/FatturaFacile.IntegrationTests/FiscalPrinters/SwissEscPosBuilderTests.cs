// <copyright file="SwissEscPosBuilderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.FiscalPrinters;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Infrastructure.FiscalPrinters;

namespace FatturaFacile.IntegrationTests.FiscalPrinters;

/// <summary>The ESC/POS dialect of the Swiss receipt printers.</summary>
public sealed class SwissEscPosBuilderTests
{
    private const int Columns = 42;

    private readonly SwissEscPosBuilder _builder = new();

    [Theory]
    [InlineData(FiscalDocumentTypes.SaleReceipt, "KASSENBON")]
    [InlineData(FiscalDocumentTypes.VoidReceipt, "STORNO")]
    [InlineData(FiscalDocumentTypes.ReturnReceipt, "RETOUR")]
    public void Receipt_PrintsTheTitleOfTheDocument(string documentType, string title)
    {
        var receipt = FiscalReceiptSamples.Receipt(documentType, lines: FiscalReceiptSamples.Water);

        var text = Decode(_builder.BuildReceipt(receipt, FiscalReceiptSamples.Device()));

        Assert.Contains("\n" + title + "\n", text.Replace("\u001bE\u0000", string.Empty, StringComparison.Ordinal), StringComparison.Ordinal);
    }

    [Fact]
    public void Receipt_PrintsRowsInColumnsAndPlainAscii()
    {
        var line = new ReceiptLine("Croissant with almond cream", 2m, 3.50m, 8.1m);
        var receipt = new PreparedReceipt(
            new ReceiptDraft(FiscalDocumentTypes.SaleReceipt, [line]),
            "CH",
            7.55m,
            5m,
            2.55m,
            [new VatBreakdownRow(8.1m, null, null, 7m, 0.57m, 7.57m)])
        {
            CashRoundingDelta = -0.02m,
            UidMwst = "CHE-123.456.789 MWST",
            OriginalReferenceText = "Zürich Nr. 5",
        };

        var text = Decode(_builder.BuildReceipt(receipt, FiscalReceiptSamples.Device("Bäckerei Ölé ß € Über Ärger\u001b")));

        Assert.StartsWith("\u001b@\u001ba\u0001\u001bE\u0001Baeckerei Oele ss ? Ueber Aerger\n", text, StringComparison.Ordinal);
        Assert.Contains("CHE-123.456.789 MWST\n", text, StringComparison.Ordinal);
        Assert.Contains("Zuerich Nr. 5\n", text, StringComparison.Ordinal);
        Assert.Contains(Row("Croissant with almond cr 2 x 3.50", "7.57"), text, StringComparison.Ordinal);
        Assert.Contains(Row("MWST 8.10% / NETTO 7.00", "0.57"), text, StringComparison.Ordinal);
        Assert.Contains(Row("TOTAL CHF", "7.55"), text, StringComparison.Ordinal);
        Assert.Contains(Row("RUNDUNG 0.05", "-0.02"), text, StringComparison.Ordinal);
        Assert.Contains(Row("BAR", "5.00"), text, StringComparison.Ordinal);
        Assert.Contains(Row("KARTE / TWINT", "2.55"), text, StringComparison.Ordinal);
        Assert.EndsWith("\n\n\u001dVB\u0000", text, StringComparison.Ordinal);
    }

    [Fact]
    public void Receipt_OmitsTheRowsWithoutAnAmountAndKeepsOneSpaceInLongRows()
    {
        var line = new ReceiptLine("A very long description of a thing", 1000.5m, 1_234_567m, 0m);
        var receipt = FiscalReceiptSamples.Receipt(FiscalDocumentTypes.SaleReceipt, lines: line);

        var text = Decode(_builder.BuildReceipt(receipt, FiscalReceiptSamples.Device()));

        Assert.Contains("A very long description  1000.5 x 1234567.00 1235184283.50\n", text, StringComparison.Ordinal);
        Assert.DoesNotContain("RUNDUNG", text, StringComparison.Ordinal);
        Assert.DoesNotContain("BAR", text, StringComparison.Ordinal);
        Assert.DoesNotContain("KARTE", text, StringComparison.Ordinal);
    }

    [Fact]
    public void Requests_AreEncodedCommands()
    {
        var closure = Decode(_builder.BuildZClosure(FiscalReceiptSamples.Device("Kasse"), new DateOnly(2026, 3, 2)));

        Assert.Contains("TAGESABSCHLUSS 2026-03-02\n", closure, StringComparison.Ordinal);
        Assert.Contains("Kasse\n", closure, StringComparison.Ordinal);
        Assert.Equal("\u0010\u0004\u0001", Decode(_builder.BuildStatusRequest()));
        Assert.Equal(FiscalDriverProtocols.SwissEscPos, _builder.Protocol);
        Assert.False(_builder.ReportsZClosure);
    }

    [Fact]
    public void ZReport_IsNeverReported()
    {
        var refused = Assert.Throws<FieldRuleViolationException>(() => _builder.ParseZReport("OK"));

        Assert.Equal("fiscal_z_closure_not_reported", refused.Code);
    }

    [Theory]
    [InlineData(null, true, true, null, null, null)]
    [InlineData("  ", true, true, null, null, null)]
    [InlineData(" OK;12;3 ", true, true, 12, 3, null)]
    [InlineData("ok", true, true, null, null, null)]
    [InlineData("OK;x", true, true, null, null, null)]
    [InlineData("ERROR;no paper", true, false, null, null, "no paper")]
    [InlineData("error", true, false, null, null, "error")]
    [InlineData("??", false, false, null, null, null)]
    public void ReceiptResponse_ReadsTheAnswerOfThePrinter(string? raw, bool understood, bool accepted, int? progressive, int? closure, string? message)
    {
        var result = _builder.ParseReceiptResponse(raw!);

        Assert.Equal(new DeviceReceiptResult(understood, accepted, progressive, closure, message), result);
    }

    [Theory]
    [InlineData(null, FiscalDeviceStatuses.Online, null, 0, true, false)]
    [InlineData("garbage", FiscalDeviceStatuses.Error, null, 0, true, false)]
    [InlineData("STATUS", FiscalDeviceStatuses.Error, null, 0, true, false)]
    [InlineData("STATUS;Online", FiscalDeviceStatuses.Online, null, 0, true, false)]
    [InlineData("STATUS;Sleeping;out;55;1.2;1", FiscalDeviceStatuses.Error, "1.2", 55, false, true)]
    [InlineData("STATUS;Online;ok;x;;0", FiscalDeviceStatuses.Online, null, 0, true, false)]
    public void Status_ReadsTheAnswerOfThePrinter(string? raw, string status, string? firmware, int memory, bool paper, bool closureDue)
    {
        var report = _builder.ParseStatus(raw!);

        Assert.Equal(new DeviceStatusReport(status, firmware, memory, paper, closureDue), report);
    }

    [Theory]
    [InlineData(FiscalDeviceStatuses.Online, true, false)]
    [InlineData(FiscalDeviceStatuses.PaperOut, false, true)]
    public void Simulated_AnswersRoundTrip(string status, bool paper, bool closureDue)
    {
        var expected = new DeviceStatusReport(status, "3.1", 12, paper, closureDue);

        Assert.Equal(expected, _builder.ParseStatus(_builder.SimulateStatusResponse(expected)));
        Assert.Equal(new DeviceReceiptResult(Understood: true, Accepted: true, 42, 5), _builder.ParseReceiptResponse(_builder.SimulateReceiptResponse(5, 42)));
    }

    private static string Decode(string payload) => Encoding.Latin1.GetString(Convert.FromBase64String(payload));

    private static string Row(string left, string right) => left + new string(' ', Columns - left.Length - right.Length) + right + "\n";
}
